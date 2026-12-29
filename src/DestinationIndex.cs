using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReCivil {
    // A search-only overlay. The habitat guard still reads the original town
    // catalogue, so a new airfield cannot clear a 12 km disk of vegetation.
    internal sealed class DestinationIndex {
        readonly PlaceBook sights=new PlaceBook();
        readonly PlaceBook browse=new PlaceBook();
        readonly LaunchDirectory airports,pads;
        readonly List<Place> airportOrder=new List<Place>(),padOrder=new List<Place>();
        readonly Dictionary<LaunchEntry,Place> points=new Dictionary<LaunchEntry,Place>();
        internal bool AirportsReady=>airports!=null || AirportError!=null;
        internal string AirportError {get;private set;}
        static Task<DestinationIndex> task,early;
        static Task<LaunchDirectory> catalog;
        static async Task<DestinationIndex> Build(Task<LaunchDirectory> source){
            PlaceBook book=null;
            // Lightweight launch checks supply fake landmarks and no resource.
            if(typeof(PlaceBook).Assembly.GetManifestResourceInfo("ReCivil.Places.gz")!=null)
                book=await PlaceBook.Offline.Value.ConfigureAwait(false);
            LaunchDirectory air=null;
            string error=null;
            if(source!=null){
                try{air=await source.ConfigureAwait(false);}
                catch(Exception e){error=e.GetBaseException().Message;}
            }
            var result=new DestinationIndex(air,book);
            if(error!=null)result.AirportError=error;
            return result;
        }
        // Poll on Layout. Only the task reference changes when the optional
        // airport lookup completes or is reloaded. Published lists never mutate.
        internal static Task<DestinationIndex> Read(){
            var source=LaunchCatalog.Read();
            if(task==null || source!=catalog){
                catalog=source;
                early=source!=null && !source.IsCompleted?Task.Run(()=>Build(null)):null;
                task=Task.Run(()=>Build(source));
            }
            return early!=null && !task.IsCompleted?early:task;
        }
        static Place Row(double lat,double lon,string id,string name,string[] names,string area,string aliases=null){
            var f=new List<string>{"","","","","="+id,"="+name};
            if(aliases!=null)foreach(string alias in aliases.Split('|'))f.Add("="+alias);
            if(names!=null)for(int i=0;i<names.Length;i++)if(!string.IsNullOrWhiteSpace(names[i])){
                f.Add(Texts.Codes[i]+"="+names[i]);
                foreach(var word in names[i].Split(new[]{'·','(',')','/','、'},StringSplitOptions.RemoveEmptyEntries))
                    f.Add("="+word.Trim());
            }
            if(id=="ChinaZun")f.AddRange(new[]{"=中信大厦","=中国尊","=中國尊","=CITIC","=Zhongguo Zun","=北京中国尊"});
            if(id=="Everest")f.AddRange(new[]{"=Mount Everest","=Qomolangma","=Chomolungma","=Sagarmatha","=珠穆朗玛峰","=珠穆朗瑪峰","=珠峰","=圣母峰","=聖母峰","=エベレスト","=Эверест","=Джомолунгма","=सगरमाथा"});
            if(id=="YellowstoneRim")f.AddRange(new[]{"=Yellowstone Gibbon Rim","=黄石国家公园","=黃石公園","=Yellowstone"});
            if(id=="Yasukuni")f.AddRange(new[]{"=靖国神社","=靖國神社","=靖國神社","=やすくにじんじゃ","=Yasukuni Jinja","=Tokyo Yasukuni","=东京靖国神社","=東京靖國神社","=Jingguo Shenshe"});
            if(id=="Potala")f.AddRange(new[]{"=布达拉宫","=布達拉宮","=Marpo Ri","=སྤོ་ཏ་ལ"});
            if(id=="Prambanan")f.AddRange(new[]{"=Rara Jonggrang","=Candi Prambanan","=普兰巴南","=普蘭巴南"});
            if(id=="Kukulkan")f.AddRange(new[]{"=El Castillo","=Chichen Itza","=Chichén Itzá","=奇琴伊察","=库库尔坎"});
            return new Place(lat,lon,name,area,null,f.ToArray()){ModelReference=area==id,DestinationId=id,Category=DestinationCategory.Buildings};
        }
        internal DestinationIndex(LaunchDirectory directory):this(directory,null){}
        internal DestinationIndex(LaunchDirectory directory,PlaceBook book){
            AirportError=directory?.Error;
            airports=directory;pads=new LaunchDirectory(RocketPad.All);
            foreach(var mark in Landmark.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            foreach(var mark in Classic.Towers){
                string alias=mark.Id=="OldNorth"?"北塔|Original WTC North|WTC 1":"南塔|Original WTC South|WTC 2";
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id,
                    alias+"|Original WTC|New York|纽约世贸双塔|紐約世貿雙塔|Twin Towers|World Trade Center 1973"));
            }
            int nature=sights.All.Count;
            foreach(var mark in Cascades.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            // Site kinds also select rendering paths and can be sparse.
            foreach(var p in Geology.Parks){
                var labels=Texts.SiteLabels("geo."+p.Name);
                string name=labels!=null && labels[1].Length!=0?labels[1]:p.Name;
                sights.All.Add(Row(p.Lat,p.Lon,p.Name,name,labels,p.Name));
            }
            for(int i=nature;i<sights.All.Count;i++)sights.All[i].Category=DestinationCategory.Nature;
            sights.All.Add(Row(40.4319,116.5704,"GreatWall","Great Wall of China",new[]{"慕田峪长城","Great Wall","慕田峪長城","万里の長城","Великая Китайская стена","Gran Muralla China","Grande Muraille","Chinesische Mauer","Grande muraglia cinese","Grande Muralha da China"},"CN"));
            AddRoutes();
            if(book!=null)browse.All.AddRange(book.All);
            Merge(sights.All,browse.All);
            IndexLaunch(pads);
            if(airports!=null)IndexLaunch(airports);
        }
        void IndexLaunch(LaunchDirectory group){
            var entries=new List<LaunchEntry>(group.Count);
            group.Find("",null,entries);
            var order=group==airports?airportOrder:padOrder;
            foreach(var entry in entries){
                var labels=Array.ConvertAll(Texts.Codes,entry.Label);
                var pad=entry.Pad;
                double lat=pad==null?entry.Strips[0].Lat:pad.MountLat;
                double lon=pad==null?entry.Strips[0].Lon:pad.MountLon;
                var row=Row(lat,lon,entry.Id,entry.Name,labels,entry.Codes);
                row.LaunchCode=entry.Id;row.Rocket=pad!=null;row.ModelReference=false;
                row.Category=pad==null?DestinationCategory.Airports:DestinationCategory.Pads;
                points.Add(entry,row);order.Add(row);
            }
        }
        static void Merge(List<Place> extras,List<Place> output){
            int initial=output.Count;
            foreach(var row in extras){
                bool merged=false;
                if(row.Category!=DestinationCategory.Migration)for(int i=0;i<initial;i++){
                    var p=output[i];
                    if(p.Category!=DestinationCategory.Buildings || p.ModelReference || !row.SameSight(p))continue;
                    output[i]=new Place(p,row);
                    merged=true;break;
                }
                if(!merged)output.Add(row);
            }
        }
        internal void Browse(DestinationCategory category,string query,List<Place> output){
            if(category==DestinationCategory.Airports || category==DestinationCategory.Pads)output.Clear();
            else browse.Filter(query,category,output);
            if(category==DestinationCategory.All || category==DestinationCategory.Pads || category==DestinationCategory.Airports)
                LaunchHits(query,category,output);
        }
        internal void Append(string query,List<Place> output){
            var hits=new List<Place>();
            sights.Search(query,hits);
            Merge(hits,output);
            LaunchHits(query,DestinationCategory.All,output);
        }
        void LaunchHits(string query,DestinationCategory category,List<Place> output){
            if(string.IsNullOrWhiteSpace(query)){
                if(category!=DestinationCategory.Pads)output.AddRange(airportOrder);
                if(category!=DestinationCategory.Airports)output.AddRange(padOrder);
                return;
            }
            var matches=new List<LaunchEntry>();
            string key=Place.Normalize(query);
            if(key.Length==0)return;
            string exact="\n"+key+"\n";
            int first=0;
            while(first<output.Count && output[first].Has(exact))first++;
            int codes=0;
            void Add(LaunchDirectory group){
                if(group==null)return;
                group.Find(query,null,matches);
                foreach(var item in matches){
                    var p=points[item];
                    if(string.Equals(item.Code,key,StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(item.Id,key,StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(item.Iata,key,StringComparison.OrdinalIgnoreCase)){
                        output.Insert(codes++,p);first++;
                    }else if(codes>0 && category==DestinationCategory.Airports && !item.StartsWithAlias(key)){
                        // "Los" is both an IATA code and a city prefix. Keep
                        // name prefixes while dropping unrelated mid-word hits.
                        continue;
                    }else if(p.Has(exact))output.Insert(first++,p);
                    else output.Add(p);
                }
            }
            if(category!=DestinationCategory.Pads)Add(airports);
            if(category!=DestinationCategory.Airports)Add(pads);
        }
        static readonly string[] HerdNames={
            "西部北极驯鹿迁徙|Western Arctic caribou|西部北極馴鹿遷徙|西部北極圏のカリブー|Карибу Западной Арктики|Caribúes del Ártico occidental|Caribous de l’Arctique occidental|Karibus der westlichen Arktis|Caribù dell’Artico occidentale|Caribus do Ártico ocidental",
            "乔贝至恩赛潘斑马迁徙|Chobe to Nxai Pan zebras|喬貝至恩賽潘斑馬遷徙|チョベからナイパンへのシマウマ|Зебры от Чобе до Нксай-Пан|Cebras de Chobe a Nxai Pan|Zèbres de Chobe à Nxai Pan|Zebras von Chobe nach Nxai Pan|Zebre dal Chobe a Nxai Pan|Zebras de Chobe a Nxai Pan",
            "萨布莱特叉角羚迁徙|Sublette pronghorn|薩布萊特叉角羚遷徙|サブレットのプロングホーン|Вилороги Саблетта|Berrendos de Sublette|Antilocapres de Sublette|Gabelböcke von Sublette|Antilocapre di Sublette|Antilocapras de Sublette"
        };
        static readonly string[] BirdAreas={
            "Hudson estuary|哈德逊河口|哈德遜河口|New York|纽约|紐約","Potomac|波托马克河|波托馬克河|Washington DC|华盛顿|華盛頓",
            "San Francisco Bay|旧金山湾|舊金山灣|San Francisco|三藩市","Lake Michigan|密歇根湖|密西根湖|Chicago|芝加哥",
            "Laguna Madre|马德雷潟湖|馬德雷潟湖|Starbase|Texas","Thames|泰晤士河|泰晤士河|London|伦敦|倫敦",
            "Paris basin|巴黎盆地|巴黎盆地|Paris|巴黎","IJmeer|艾湾湖|艾灣湖|Amsterdam|阿姆斯特丹",
            "Beijing|北京|北京|北京","Huangpu|黄浦江|黃浦江|Shanghai|上海",
            "Tokyo Bay|东京湾|東京灣|Tokyo|东京|東京","Pearl River delta|珠江三角洲|珠江三角洲|Hong Kong|香港|Shenzhen|深圳",
            "Sydney coast|悉尼海岸|雪梨海岸|Sydney|悉尼|雪梨","Cape wetlands|开普湿地|開普濕地|Cape Town|开普敦|開普敦"
        };
        void AddRoutes(){
            foreach(var route in MigrationRoute.All){
                int i=route.Id=="WesternArctic"?0:route.Id=="ChobeNxai"?1:route.Id=="Sublette"?2:-1;
                string[] names=i>=0?HerdNames[i].Split('|'):null;
                string extra=i==0?"Alaska|阿拉斯加|reindeer|caribou|驯鹿|馴鹿":
                    i==1?"Botswana|博茨瓦纳|波札那|斑马|斑馬|zebra":
                    i==2?"Wyoming|怀俄明|懷俄明|pronghorn|叉角羚":route.Species.ToString();
                void Position(double time,out double lat,out double lon){
                    var centre=route.At(route.Front(time,out _),0,0);
                    lat=centre.Lat;lon=centre.Lon;
                }
                AddRoute(route.Id,route.Name,names,extra,Position);
            }
            // Flyway.Routes has a named survey order. Use the lead flock on
            // the real circuit, including the curved turns on the return leg.
            for(int i=0;i<Flyway.Routes.Length && i<BirdAreas.Length;i++){
                var route=Flyway.Routes[i];
                var area=BirdAreas[i].Split('|');
                string name=area[0]+" · Migrating geese";
                string[] labels={area[1]+"雁群迁徙",name,area[2]+"雁群遷徙",area[0]+" · 渡り鳥",
                    area[0]+" · Перелётные гуси",area[0]+" · Gansos migratorios",area[0]+" · Oies migratrices",
                    area[0]+" · Wildgänse",area[0]+" · Oche migratrici",area[0]+" · Gansos migratórios"};
                void Position(double time,out double lat,out double lon){
                    var p=route.Sample(route.Station(time,0));
                    lat=p.Lat;lon=p.Lon;
                }
                AddRoute("Flyway."+Place.Normalize(area[0]),name,labels,BirdAreas[i]+"|flyway|birds|goose|geese|flock|候鸟|候鳥|鸟群|鳥群|大雁|雁群",Position);
            }
        }
        void AddRoute(string id,string name,string[] labels,string aliases,DestinationPosition locate){
            locate(0,out double lat,out double lon);
            var row=Row(lat,lon,id,name,labels,"",aliases+"|migration|迁徙|遷徙|渡り|миграция|migración|migrazione|migração|Wanderung");
            row.Category=DestinationCategory.Migration;row.Dynamic=locate;row.ModelReference=false;
            sights.All.Add(row);
        }


    }
}
