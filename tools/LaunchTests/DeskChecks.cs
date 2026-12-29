using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ReCivil {
    // Small data providers for the real DestinationIndex, independent of the
    // game scene, Unity meshes and the KSP path resolver.
    static class LaunchCatalog {
        internal static Task<LaunchDirectory> Source;
        internal static Task<LaunchDirectory> Read()=>Source;
    }
    sealed class TestSight {
        internal string Id,Name;
        internal double Lat,Lon;
        internal int Kind;
    }
    static class Landmark {
        internal static readonly TestSight[] All={
            new TestSight{Id="ChinaZun",Name="China Zun",Lat=39.91,Lon=116.53}
        };
    }
    static class Classic {
        internal static readonly TestSight[] Towers={
            new TestSight{Id="OldNorth",Name="Original WTC · North Tower",Lat=40.712140,Lon=-74.013176},
            new TestSight{Id="OldSouth",Name="Original WTC · South Tower",Lat=40.711030,Lon=-74.013082}
        };
    }
    static class Cascades { internal static readonly TestSight[] All=Array.Empty<TestSight>(); }
    sealed class Flyway {
        internal static readonly Flyway[] Routes=Array.Empty<Flyway>();
        internal double Station(double ut,int flock)=>ut;
        internal TestSight Sample(double station)=>new TestSight();
    }
    static class Geology {
        internal static readonly TestSight[] Parks={
            new TestSight{Name="OldFaithful",Kind=3,Lat=44.46,Lon=-110.83},
            new TestSight{Name="Everest",Kind=5,Lat=27.9881,Lon=86.9250}
        };
    }

    static class DeskChecks {
        sealed class Canvas : ILaunchCanvas {
            internal int X=-1,Y=-1;
            internal string Air,Pad;
            public void Fill(int x,int y,int w,int h,int rgb){}
            public void Label(int x,int y,int w,int h,string text,int rgb,int size,bool bold=false){}
            public bool Button(int x,int y,int w,int h,string text,int background,int colour){
                return x==X && y==Y;
            }
            public string Input(int x,int y,int w,string key,string value,string hint){
                return (key=="ReCivil.PadQuery"?Pad:Air)??value;
            }
        }
        static void Require(bool ok,string message){
            if(!ok)throw new Exception("Desk: "+message);
        }
        static LaunchDesk Desk(LaunchDirectory airports,LaunchDirectory pads){
            return new LaunchDesk(airports,pads,new HashSet<string>(),new HashSet<string>(),
                new HashSet<string>(),new HashSet<string>());
        }
        static void BrowseChecks(LaunchDirectory airports){
            var offline=new PlaceBook();
            var city=new Place(39.90,116.40,"Beijing","CN",null,new[]{"","","","","zh-cn=北京"});
            var sight=new Place(39.91,116.53,"China Zun","CN",city,new[]{"","","","","=Old directory alias"});
            offline.All.Add(city);offline.All.Add(sight);
            var index=new DestinationIndex(airports,offline);
            var rows=new List<Place>();
            index.Browse(DestinationCategory.All,"",rows);
            int total=rows.Count,listed=0;
            foreach(DestinationCategory c in Enum.GetValues(typeof(DestinationCategory))){
                if(c==DestinationCategory.All)continue;
                index.Browse(c,"   ",rows);
                listed+=rows.Count;
                Require(rows.Count>0 && rows.All(r=>r.Category==c),"category leak "+c);
            }
            Require(total==listed && offline.All.Count==2 && !sight.ModelReference,"offline survey changed");
            foreach(var q in new[]{"CITIC","Old directory alias","北京 ChinaZun"}){
                index.Browse(DestinationCategory.Buildings,q,rows);
                Require(rows.Count==1 && rows[0].DestinationId=="ChinaZun" && rows[0].City==city,"merged alias "+q);
            }
            index.Browse(DestinationCategory.Airports,"",rows);
            Require(rows.Count==airports.Count && rows[0].LaunchCode=="ZSPD","untruncated airport order");
            index.Browse(DestinationCategory.Migration,"",rows);
            foreach(var route in MigrationRoute.All){
                var row=rows.Single(p=>p.DestinationId==route.Id);
                foreach(double ut in new[]{-86400,0,137*86400.0}){
                    row.CoordinatesAt(ut,out double lat,out double lon);
                    var actual=route.At(route.Front(ut,out _),0,0);
                    Require(actual.Lat==lat && actual.Lon==lon,"migration position "+route.Id);
                }
            }
            var pending=new TaskCompletionSource<LaunchDirectory>();
            LaunchCatalog.Source=pending.Task;
            var before=DestinationIndex.Read();
            Require(before.Wait(10000) && !before.Result.AirportsReady,"airport loading blocked base categories");
            before.Result.Browse(DestinationCategory.Pads,"",rows);
            Require(rows.Count==RocketPad.All.Length,"pending airports hid pads");
            pending.SetException(new IOException("failed fixture"));
            Require(System.Threading.SpinWait.SpinUntil(()=>DestinationIndex.Read()!=before,10000),"faulted directory stalled");
            var after=DestinationIndex.Read().Result;
            Require(after.AirportsReady && after.AirportError=="failed fixture","isolated source fault");
            Console.WriteLine("PASS category totals, alias merge, moving targets and pending or faulted airports");
        }
        internal static void Run(string root,LaunchDirectory airports,LaunchDirectory pads){
            BrowseChecks(airports);
            var sample=Desk(airports,pads);
            sample.Issue=id=>id=="KSC39A"?"launch.slope":"launch.unsafe";
            sample.Select(true,"KSC39A");
            var pick=sample.Detail;
            Require(pick!=null && sample.LastIssue(pick)==null,"diagnostic on a disabled pad");
            sample.Toggle(sample.Pads,pick);
            Require(sample.LastIssue(pick)=="launch.slope","slope warning not shown");
            sample.Toggle(sample.Pads,pick);
            Require(sample.LastIssue(pick)==null,"stale warning after disabling");
            var indexTest=new DestinationIndex(airports);
            foreach(string name in new[]{"Singapore","Sydney","Sao Paulo"}){
                var city=new Place(0,0,name,"",null,new string[0]);
                var results=new List<Place>{city};
                indexTest.Append(name,results);
                Require(results[0]==city,"airport alias displaced "+name);
            }
            var codeHit=new List<Place>{new Place(0,0,"SIN","",null,new string[0])};
            indexTest.Append("SIN",codeHit);
            Require(codeHit[0].LaunchCode=="WSSS","exact airport code first");
            var empty=new List<Place>();
            indexTest.Append("---",empty);
            Require(empty.Count==0,"punctuation yielded every launch site");
            var matching=new List<LaunchEntry>();
            airports.Find("London",null,matching);
            Require(matching[0].Code=="EGLL" && matching.Any(row=>row.Country=="CA"),"London disambiguation");
            airports.Find("London GB",null,matching);
            Require(matching.Count>0 && matching[0].Country=="GB","country-qualified search");
            airports.Find("YXU",null,matching);
            Require(matching[0].Code=="CYXU" && matching[0].Country=="CA","direct code outranks survey priority");
            var ui=Desk(airports,pads);
            Require(ui.Airports.Matches.Take(4).Select(x=>x.Code).SequenceEqual(new[]{"ZSPD","ZBAD","KSFO","EGLL"}),"surveyed airport first page");
            ui.Draw(new Canvas{X=368,Y=375});
            Require(ui.Airports.Page==ui.Airports.Pages-1 && ui.Airports.First<airports.Count,"last page range");
            Require(!ui.Navigate(ui.Airports,int.MaxValue),"page exceeded upper bound");
            ui.Draw(new Canvas{X=170,Y=375});
            Require(ui.Airports.First==0 && !ui.Navigate(ui.Airports,-1),"first page range");
            ui.Draw(new Canvas{Pad="KSC39A"});
            ui.Inspect(ui.Pads);
            Require(ui.Detail?.Id=="KSC39A" && ui.Pads.Enabled.Count==0,"inspect must not enable a start");
            ui.Draw(new Canvas{X=710,Y=136});
            ui.Draw(new Canvas{X=654,Y=98});
            Require(ui.Pads.OnlyStars && ui.PadFavorites.SetEquals(new[]{"KSC39A"}) && ui.Favorites.Count==0,"independent pad favorites");
            ui.Draw(new Canvas{X=321,Y=98});
            Require(ui.Detail?.Id=="KSC39A" && ui.Pads.OnlyStars,"reset cleared the opposite selection");
            ui.Draw(new Canvas{X=737,Y=98});
            Require(ui.Detail==null && !ui.Pads.OnlyStars && ui.Pads.Query=="" && ui.Pads.Matches.Count==pads.Count,"reset pad list");
            Require(ui.Pads.Enabled.Count==0 && ui.PadFavorites.Count==1,"reset mutated preferences");
            MigrationChecks.Run();
            VehicleChecks.Run();
            ui.Select(false,"ZSPD");
            ui.Draw(new Canvas{Pad="KSC39A"});
            Require(ui.Detail?.Id=="ZSPD","unrelated pad filter hid the airport");
            ui.Draw(new Canvas{Air="no such airport"});
            Require(ui.Detail==null,"stale detail after empty search");
            ui.Select(false,"ZSPD");
            ui.Draw(new Canvas{Air="ZBAA"});
            Require(ui.Detail==null,"stale detail after different search");
            ui.Select(true,"KSC39A");
            ui.Select(false,"");
            Require(ui.Detail==null,"shortcut selected an arbitrary airport");
            ui.Draw(new Canvas{X=20,Y=136});
            Require(ui.Detail==ui.Airports.Matches[0],"click first row");
            ui.Draw(new Canvas{X=326,Y=375});
            Require(ui.Detail==null && ui.Airports.First==4,"stale detail on next page");
            ui.Select(false,"ZSPD");
            ui.Toggle(ui.Airports,ui.Detail);
            ui.Draw(new Canvas{X=22,Y=98});
            ui.Draw(new Canvas{X=332,Y=144});
            Require(ui.Detail==null && ui.Airports.Matches.Count==0,"disable last filtered start");
            ui.Select(false,"ZBAA");
            ui.Draw(new Canvas{X=294,Y=136});
            ui.Draw(new Canvas{X=238,Y=98});
            ui.Draw(new Canvas{X=294,Y=136});
            Require(ui.Detail==null && ui.Favorites.Count==0,"remove last visible favorite");
            ui.Select(true,"KSC39A");
            ui.Draw(new Canvas{Pad="WSLC201"});
            Require(ui.Detail==null,"stale pad after search");
            ui.Select(false,"ZSPD");
            ui.Select(true,"WSLC201");
            Require(ui.Detail?.Id=="WSLC201" && ui.Airports.Query=="ZSPD" &&
                ui.Airports.Enabled.Count==0 && ui.Pads.Enabled.Count==0,"reused shortcut isolation");

            var path=Path.Combine(Path.GetTempPath(),"ReCivil-Desk-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            string file=Path.Combine(path,"airports.tsv");
            try{
                foreach(var data in new[]{null,"","invalid row",File.ReadLines(Path.Combine(root,"airports.tsv")).First()+Environment.NewLine+"invalid row"}){
                    if(data!=null)File.WriteAllText(file,data);
                    var degraded=LaunchDirectory.ReadAirports(path);
                    Require(degraded.Error!=null && degraded.Count==0,"missing or corrupt file");
                    var fallback=Desk(degraded,pads);
                    string changed=null;
                    fallback.Changed=(values,key)=>changed=key;
                    fallback.Airports.Enabled.Add("ZSPD");
                    fallback.Select(true,"KSC39A");
                    fallback.Draw(new Canvas{X=748,Y=144});
                    Require(changed=="padStarts.v2" && fallback.Pads.Enabled.SetEquals(new[]{"KSC39A"}) &&
                        fallback.Airports.Enabled.SetEquals(new[]{"ZSPD"}),"pad toggle in degraded mode");
                    LaunchCatalog.Source=Task.FromResult(degraded);
                    var index=DestinationIndex.Read().GetAwaiter().GetResult();
                    var hits=new List<Place>();
                    index.Append("KSC39A",hits);
                    Require(hits.Any(p=>p.Rocket && p.LaunchCode=="KSC39A"),"missing pad in Position");
                    hits.Clear();index.Append("中国尊",hits);
                    Require(hits.Any(p=>p.Name=="China Zun"),"missing landmark in Position");
                    hits.Clear();index.Append("ZSPD",hits);
                    Require(hits.Count==0,"bad catalogue leaked a partial airport");
                }
                File.Copy(Path.Combine(root,"airports.tsv"),file,true);
                var restored=LaunchDirectory.ReadAirports(path);
                Require(restored.Error==null && restored.Count==airports.Count,"recovery without aliases");
                LaunchCatalog.Source=Task.FromResult(restored);
                var rows=new List<Place>();
                DestinationIndex.Read().GetAwaiter().GetResult().Append("ZSPD",rows);
                Require(rows.Count>0 && rows[0].LaunchCode=="ZSPD","Position cache after recovery");
            }finally{
                if(File.Exists(file))File.Delete(file);
                Directory.Delete(path);
            }
            Console.WriteLine("PASS desk paging, filtering, reused shortcuts, airport failure isolation and recovery");
        }
    }
}
