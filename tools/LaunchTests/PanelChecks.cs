using System;
using System.IO;
using System.Linq;
using System.Threading;
namespace ReCivil {
    internal static class PanelChecks {
        static void Check(bool value,string label){
            if(!value)throw new InvalidOperationException("Window navigation: "+label);
        }
        static void BackgroundValidation(){
            var check=new SiteValidation();
            int main=Thread.CurrentThread.ManagedThreadId,worker=0,commits=0;
            using(var entered=new ManualResetEventSlim())
            using(var release=new ManualResetEventSlim()){
                Check(check.Start("test.obj",1,(path,scale)=>{
                    worker=Thread.CurrentThread.ManagedThreadId;
                    entered.Set();
                    if(!release.Wait(5000))throw new TimeoutException();
                },()=>commits++),"start validation");
                Check(entered.Wait(5000) && main!=worker,"background worker");
                Check(check.Active && !check.Poll(out _),"nonblocking poll");
                Check(!check.Start("",1,(p,s)=>{},()=>commits++),"prevent duplicate save");
                Check(check.Cancel() && !check.Active && !check.Cancel(),"cancel save");
                Check(!check.Start("",1,(p,s)=>{},()=>commits++),"prevent simultaneous scans");
                release.Set();
                Check(SpinWait.SpinUntil(()=>check.Start("stable.obj",.75f,(p,s)=>{
                    if(p!="stable.obj" || s!=.75f)throw new Exception("stale parameters");
                },()=>{
                    Check(Thread.CurrentThread.ManagedThreadId==main,"apply thread");
                    commits++;
                }),5000),"start after cancellation");
            }
            Exception error=null;
            Check(SpinWait.SpinUntil(()=>check.Poll(out error),5000) && error==null,"publish completed check");
            Check(!check.Poll(out _) && !check.Active && commits==1,"exactly once");
            Check(check.Start("bad.obj",1,(p,s)=>{throw new InvalidDataException("bad mesh");},()=>commits++),"start invalid model");
            Check(SpinWait.SpinUntil(()=>check.Poll(out error),5000) && error is InvalidDataException &&
                  error.Message=="bad mesh" && commits==1 && !check.Active,"invalid model blocked");
            Console.WriteLine("Verified background site validation, cancellation, single commit and invalid model rejection.");
        }
        internal static void Run(string root){
            BackgroundValidation();
            for(int flags=0;flags<1024;flags++){
                bool Bit(int i)=>(flags&(1<<i))!=0;
                var before=new NatureRows(Bit(0),Bit(1),Bit(2),Bit(3),Bit(4),Bit(5),Bit(6),Bit(7),Bit(8),Bit(9));
                Check(before.Contacts==Bit(0) && before.Taxi==((flags&3)==3) &&
                    before.Landmarks==Bit(2) && before.Ash==Bit(3) && before.Forecast==((flags&24)==8) &&
                    before.Plants==Bit(5) && before.Forest==((flags&96)==96) &&
                    before.Counts==((flags&160)==160) && before.Reflections==((flags&768)==256),"nature group");
            }
            var labels=new[]{"UI.tsv","Status.tsv"}.SelectMany(path=>File.ReadLines(Path.Combine(root,path)))
                .Where(line=>line.Length!=0).Select(line=>line.Split('\t')).ToDictionary(row=>row[0]);
            int count=0;
            foreach(string lang in Texts.Codes){
                Texts.Load(root,lang);
                foreach(string key in new[]{"City","Nature","Cache","Sites","launch.imagery","Site editor","Position","browse.title","browse.back","browse.strips","browse.padDetails","launch.title","Save & close","nature.local","cape.access","cape.extend","cape.stow","site.validating","site.busy",
                    "contact.title","contact.solid","contact.tough","contact.structures","contact.trunks","contact.vehicles","contact.roads","contact.risk","contact.resist","contact.reset","contact.default"})
                    Check(labels.TryGetValue(key,out var row) && row.Length==Texts.Codes.Length+1 &&
                        !string.IsNullOrWhiteSpace(row[1+Texts.LanguageIndex(lang)]) &&
                        Texts.T(key)==row[1+Texts.LanguageIndex(lang)],lang+" "+key);
                for(int from=0;from<PanelRoute.Count;from++)for(int to=0;to<PanelRoute.Count;to++){
                    var route=new PanelRoute();
                    route.Open(from);
                    int width=route.Width,height=route.Height;
                    route.Select(to);
                    Check(route.Page==from && width==route.Width && height==route.Height,"size changed in click");
                    Check(route.Layout(out string code) && route.Page==to && code==null,"tab");
                    Check(route.Width==(to>=6?894:618) && route.Height==(to>=6?772:542),"layout");
                    Check(!route.Layout(out code),"replayed navigation");
                    route.ToggleLanguages();
                    Check(!route.Languages && route.Layout(out code) && route.Languages,"language overlay");
                    Check(route.Width==618 && route.Height==542,"overlay size");
                    route.Choose(lang);
                    Check(route.Languages && route.Layout(out code) && code==lang && !route.Languages && route.Page==to,"locale");
                    route.ToggleLanguages();route.Layout(out code);
                    route.Choose(lang);route.Close();
                    Check(!route.Languages && !route.Layout(out code) && code==null && route.Page==to,"close picker");
                    route.Select(from);route.Close();
                    Check(!route.Layout(out code) && route.Page==to,"close with pending site");
                    route.ToggleLanguages();route.Open(6);
                    Check(route.Page==6 && !route.Languages && !route.Layout(out code),"ReCam");
                    Check(route.UsesDirectory && !route.Coordinates,"browser keeps focus between frames");
                    route.EditCoordinates();
                    Check(route.UsesDirectory && !route.Coordinates,"defer coordinate form");
                    route.Layout(out code);
                    Check(route.Coordinates && !route.UsesDirectory,"coordinate form releases launch controls");
                    route.ToggleLanguages();route.Layout(out code);
                    route.ToggleLanguages();route.Layout(out code);
                    Check(route.Coordinates && !route.Languages,"back from language chooser");
                    route.ToggleLanguages();route.Layout(out code);
                    route.Choose(lang);route.Layout(out code);
                    Check(route.Coordinates && !route.Languages,"translate coordinate form");
                    route.Select(6);route.Layout(out code);
                    Check(route.UsesDirectory && !route.Coordinates,"explicit browser back");
                    route.Select(-1);route.Select(PanelRoute.Count);
                    Check(!route.Layout(out code),"invalid tab");
                    count++;
                }
            }
            Texts.Load(root,"en-us");
            Console.WriteLine("Verified "+count+" tab pairs, locale overlays, close and reopen.");
        }
    }
}
