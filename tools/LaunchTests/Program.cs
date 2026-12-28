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
        static void Main(string[] args){
            var root=args.Length==0?"GameData/ReCivil/PluginData":args[0];
            var strips=Runway.Read(Path.Combine(root,"airports.tsv"));
            var directory=new LaunchDirectory(strips,Path.Combine(root,"airport-names.tsv"));
            var hits=new List<LaunchEntry>();
            directory.Find("",null,hits);
            Check(hits.Count==2763 && hits.Sum(h=>h.Strips.Count)==strips.Count,"Runway grouping");
            foreach(var h in hits){
                Check(h.Strips[0].Primary,"Primary strip: "+h.Id);
                foreach(var r in h.Strips)foreach(var reverse in new[]{true,false})
                    Check(h.Resolve(r.Choice(reverse),out bool hit)==r && hit==reverse,"End: "+h.Id);
                Check(h.Resolve("invalid",out _)==null,"Unsafe fallback: "+h.Id);
                Check(h.Resolve(Runway.ApronChoice,out _)==h.Strips[0],"Apron: "+h.Id);
                foreach(var language in Texts.Codes)Check(h.Label(language).Length>0,"Label: "+h.Id);
            }
            void Require(string query,params string[] codes){
                directory.Find(query,null,hits);
                foreach(var code in codes)Check(hits.Count(h=>h.Id==code)==1,"Search: "+query+" -> "+code);
            }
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
            Check(allStarts.Count==7558 && allStarts.Select(s=>s.Key).Distinct().Count()==7558,"Unique ends");
            Check(DepartureStart.Selected(strips,empty,empty,true).Count==0,"Default disabled");
            var rawPads=new LaunchDirectory(RocketPad.All);
            rawPads.Find("KSC39A",null,hits);
            Check(hits[0].Label("ja")=="Kennedy LC-39A","Pad fallback without localization");
            Texts.Load(root,"en-us");
            var pads=new LaunchDirectory(RocketPad.All);
            var ui=new LaunchDesk(directory,pads,new HashSet<string>(),new HashSet<string>(),
                new HashSet<string>{"ZSPD"},new HashSet<string>());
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
            Console.WriteLine("PASS defaults, favorites, independent toggles and 7558 unique runway ends");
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
            Console.WriteLine("Launch search passed: 2,763 airports, both directions on every strip, "+combinations+" localized pad labels and aliases.");
        }
    }
}
