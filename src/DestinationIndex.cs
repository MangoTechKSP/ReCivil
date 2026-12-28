using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReCivil {
    // A search-only overlay. The habitat guard still reads the original town
    // catalogue, so a new airfield cannot clear a 12 km disk of vegetation.
    internal sealed class DestinationIndex {
        readonly PlaceBook sights=new PlaceBook();
        readonly LaunchDirectory airports,pads;
        readonly Dictionary<LaunchEntry,Place> points=new Dictionary<LaunchEntry,Place>();
        static Task<DestinationIndex> task;
        static Task<LaunchDirectory> catalog;
        internal static Task<DestinationIndex> Read(){
            var source=LaunchCatalog.Read();
            if(task!=null && source==catalog)return task;
            catalog=source;
            return task=Task.Run(async ()=>new DestinationIndex(await source.ConfigureAwait(false)));
        }
        static Place Row(double lat,double lon,string id,string name,string[] names,string area){
            var f=new List<string>{"","","","","="+id,"="+name};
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
            return new Place(lat,lon,name,area,null,f.ToArray()){ModelReference=area==id};
        }
        internal DestinationIndex(LaunchDirectory directory){
            airports=directory;pads=new LaunchDirectory(RocketPad.All);
            foreach(var mark in Landmark.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            foreach(var mark in Cascades.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            // Site kinds also select rendering paths and can be sparse.
            foreach(var p in Geology.Parks){
                var labels=Texts.SiteLabels("geo."+p.Name);
                string name=labels!=null && labels[1].Length!=0?labels[1]:p.Name;
                sights.All.Add(Row(p.Lat,p.Lon,p.Name,name,labels,p.Name));
            }
            sights.All.Add(Row(40.4319,116.5704,"GreatWall","Great Wall of China",new[]{"慕田峪长城","Great Wall","慕田峪長城","万里の長城","Великая Китайская стена","Gran Muralla China","Grande Muraille","Chinesische Mauer","Grande muraglia cinese","Grande Muralha da China"},"CN"));
            foreach(var group in new[]{airports,pads})foreach(var entry in group.Entries){
                var labels=Array.ConvertAll(Texts.Codes,entry.Label);
                var pad=entry.Pad;
                double lat=pad==null?entry.Strips[0].Lat:pad.MountLat;
                double lon=pad==null?entry.Strips[0].Lon:pad.MountLon;
                var row=Row(lat,lon,entry.Id,entry.Name,labels,entry.Codes);
                row.LaunchCode=entry.Id;row.Rocket=pad!=null;row.ModelReference=false;
                points.Add(entry,row);
            }
        }
        internal void Append(string query,List<Place> output){
            if(string.IsNullOrWhiteSpace(query))return;
            string key=Place.Normalize(query),exact="\n"+key+"\n";
            if(key.Length==0)return;
            var hits=new List<Place>();
            sights.Search(query,hits);
            // Keep exact city rows ahead of airport aliases such as Singapore
            // and Sydney. Explicit launch codes still have highest priority.
            int primary=0;
            while(primary<output.Count && output[primary].Has(exact))primary++;
            var codes=new List<Place>();
            var sites=new List<LaunchEntry>();
            var front=new List<Place>();
            foreach(var group in new[]{airports,pads}){
                group.Find(query,null,sites);
                foreach(var item in sites){
                    var p=points[item];
                    if(string.Equals(item.Code,key,StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(item.Id,key,StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(item.Iata,key,StringComparison.OrdinalIgnoreCase))codes.Add(p);
                    else hits.Add(p);
                }
            }
            foreach(var row in hits){
                bool matched=false;
                if(row.LaunchCode==null)for(int i=0;i<output.Count;i++){
                    var p=output[i];
                    if(p.LaunchCode!=null)continue;
                    double dy=Math.Abs(p.Lat-row.Lat),dx=Math.Abs(p.Lon-row.Lon);
                    // The same model may use a short city-directory name and
                    // a bilingual browser label. Match their common survey
                    // anchor even when only one alias is an exact text hit.
                    if((dy<.00000051 && dx<.00000051) ||
                       (dy<.00045 && dx<.00045 && (p.Name==row.Name || p.Has(exact) && row.Has(exact)))){
                        matched=true;break;
                    }
                }
                if(matched)continue;
                if(row.Has(exact))front.Add(row);else output.Add(row);
            }
            output.InsertRange(primary,front);
            output.InsertRange(0,codes);
        }
    }
}
