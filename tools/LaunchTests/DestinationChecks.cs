using System;
using System.Collections.Generic;
using System.Linq;

namespace ReCivil {
    // Drive the production drawing controller using its control rectangles.
    // A click on a search result never opts a launch site in or moves a vessel.
    internal sealed class DestinationChecks : ILaunchCanvas {
        int x,y,width,height;
        string input;
        int buttons;
        static void Check(bool ok,string reason){
            if(!ok)throw new Exception("Destination browser: "+reason);
        }
        void Bounds(int left,int top,int w,int h){
            Check(left>=0 && top>=0 && w>0 && h>0 && left+w<=width && top+h<=height,"control outside window");
        }
        public void Fill(int left,int top,int w,int h,int color)=>Bounds(left,top,w,h);
        public void Label(int left,int top,int w,int h,string text,int color,int size,bool bold=false){
            Bounds(left,top,w,h);Check(text!=null && !text.StartsWith("browse."),"missing label "+text);
        }
        public bool Button(int left,int top,int w,int h,string text,int bg,int fg){
            Bounds(left,top,w,h);
            if((uint)(x-left)>=w || (uint)(y-top)>=h)return false;
            buttons++;return true;
        }
        public string Input(int left,int top,int w,string key,string value,string hint){
            Bounds(left,top,w,32);
            Check(key==DestinationBrowser.Field && !hint.StartsWith("browse."),"search field");
            return input??value;
        }
        internal static void Run(string root,LaunchDirectory air,LaunchDirectory pads){
            var draw=new DestinationChecks();
            var browser=new DestinationBrowser();
            var desk=new LaunchDesk(air,pads,new HashSet<string>(),new HashSet<string>(),
                new HashSet<string>(),new HashSet<string>());
            var local=new PlaceBook();
            var city=new Place(39.90,116.40,"Beijing","CN",null,new[]{"","","","","zh-cn=北京"});
            local.All.Add(city);
            var index=new DestinationIndex(air,local);
            int saves=0;
            desk.Changed=(values,key)=>saves++;
            void Frame(int x=-1,int y=-1,int width=842,bool flight=true,string input=null){
                draw.x=x;draw.y=y;draw.input=input;draw.width=width;draw.height=width<775?616:470;draw.buttons=0;
                browser.Draw(draw,desk,flight,100*86400,width);
                Check(draw.buttons==(x<0?0:1),"click not unique");
            }
            Frame();browser.Source(index);
            int count=browser.Results.Count;
            Check(count>air.Count && browser.Selection!=null,"empty search");
            int visited=0;
            for(int i=0;i<browser.Pages;i++){
                browser.Jump(i);
                visited+=Math.Min(7,count-browser.Current.First);
                Check(browser.Page==i && browser.Selection==browser.Results[i*7],"paging drift");
            }
            Check(visited==count,"truncated search");
            browser.Step(7);Check(browser.Selection==browser.Results.Last(),"last row");
            browser.Step(-1);var remembered=browser.Selection;
            Frame(31,232);Frame(input:"sfo");
            Check(browser.Category==DestinationCategory.Airports && browser.Results.Count==1 &&
                  browser.Selection.LaunchCode=="KSFO","IATA precision");
            Frame(31,286);Frame(input:"Kennedy 39a");
            Check(browser.Category==DestinationCategory.Pads && browser.Selection?.LaunchCode=="KSC39A","pad code");
            Frame(31,81);
            Check(browser.Selection==remembered && browser.Current.Query=="","all state restored");
            Frame(31,232);
            Check(browser.Current.Query=="sfo" && browser.Selection.LaunchCode=="KSFO" && saves==0,"search opt-in leak");
            Frame(605,323);
            Check(desk.Airports.Enabled.SetEquals(new[]{"KSFO"}) && desk.Pads.Enabled.Count==0 && saves==1,"enable one airport");
            Frame(605,323);Frame(605,367);
            Check(saves==2 && desk.Airports.Enabled.Count==0 && browser.LaunchRequest==browser.Selection,"runway request");
            browser.Cancel();Frame(605,412);
            Check(browser.PositionRequest==browser.Selection && !browser.CoordinatesRequest,"position draft");
            browser.Cancel();Frame(720,18);
            Check(browser.CoordinatesRequest && browser.PositionRequest==null,"coordinate draft");
            browser.Cancel();Frame(input:"imaginary airport that never existed");
            Check(browser.Selection==null && browser.Results.Count==0,"stale selection");
            foreach(int w in new[]{510,774,775,842}){
                Frame(w-90,21,w,false);
                Check(browser.DirectoryRequest && browser.PositionRequest==null && !browser.CoordinatesRequest,
                    "editor shortcut without results");
                browser.Cancel();
                if(w>=775){
                    Frame(w-206,21,w,true);
                    Check(browser.DirectoryRequest && !browser.CoordinatesRequest,"flight shortcut");
                    browser.Cancel();
                }
            }
            desk.Select(false,"SFO");desk.Select(true,"KSC39A");
            desk.Airports.OnlyStars=true;desk.Pads.OnlyEnabled=true;
            desk.ShowAll();
            Check(desk.Airports.Matches.Count==air.Count && desk.Pads.Matches.Count==pads.Count &&
                desk.Detail==null && saves==2 && !browser.DirectoryRequest && browser.Selection==null,
                "unfiltered launch columns without changing permissions or destination search");
            Frame(190,166);Frame(input:"KSFO");
            Check(browser.Results.Count==1 && browser.Selection.LaunchCode=="KSFO","ICAO precision");
            Frame(input:"Los");
            Check(browser.Selection.LaunchCode=="DNMM" && browser.Results.Any(p=>p.LaunchCode=="KLAX"),"city prefix and coincident IATA");
            Frame(input:"San");
            Check(browser.Selection.LaunchCode=="KSAN" && browser.Results.Any(p=>p.LaunchCode=="KSFO"),"city prefix San");
            Frame(input:"SFO");
            browser.Source(new DestinationIndex(air,local));
            Check(browser.Selection?.LaunchCode=="KSFO","selection after refresh");
            browser.Select(DestinationCategory.Buildings);browser.Search("Original WTC");
            Check(browser.Results.Count==2 && browser.Results.Any(p=>p.DestinationId=="OldNorth"),"historical towers");
            Frame(31,286);Frame(600,321,842,false);
            Check(desk.Pads.Enabled.SetEquals(new[]{"KSC39A"}) && desk.Airports.Enabled.Count==0,"non-flight launch toggle");
            Frame(600,321,842,false);
            foreach(string lang in Texts.Codes){
                Texts.Load(root,lang);browser.Source(index);
                foreach(DestinationCategory category in Enum.GetValues(typeof(DestinationCategory))){
                    browser.Select(category);
                    foreach(int width in new[]{510,548,774,775,842}){
                        Frame(width:width);Frame(width:width,flight:false);
                        Check(browser.Selection!=null,"empty category "+category);
                    }
                }
            }
            Check(saves==4 && browser.PositionRequest==null && browser.LaunchRequest==null,"side effect in review");
            Console.WriteLine("PASS full destination pagination, state, IATA and ICAO, opt-in isolation, coordinate drafts and 700 localized layouts");
        }
    }
}
