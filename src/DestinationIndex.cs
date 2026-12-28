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
        internal static Task<DestinationIndex> Read(){
            if(task!=null)return task;
            var source=LaunchCatalog.Read();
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
            return new Place(lat,lon,name,area,null,f.ToArray());
        }
        internal DestinationIndex(LaunchDirectory directory){
            airports=directory;pads=new LaunchDirectory(RocketPad.All);
            foreach(var mark in Landmark.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            foreach(var mark in Cascades.All)
                sights.All.Add(Row(mark.Lat,mark.Lon,mark.Id,mark.Name,Texts.SiteLabels(mark.Id),mark.Id));
            string[] parks={"El Capitan","Yellowstone Gibbon Rim","Grand Prismatic Spring","Old Faithful"};
            string[] tags={"酋长岩","黄石国家公园","大棱镜温泉","老忠实间歇泉"};
            foreach(var p in Geology.Parks)sights.All.Add(Row(p.Lat,p.Lon,p.Name,parks[p.Kind],new[]{tags[p.Kind]},p.Name));
            sights.All.Add(Row(40.4319,116.5704,"GreatWall","Great Wall of China",new[]{"慕田峪长城","Great Wall","慕田峪長城","万里の長城","Великая Китайская стена","Gran Muralla China","Grande Muraille","Chinesische Mauer","Grande muraglia cinese","Grande Muralha da China"},"CN"));
            foreach(var group in new[]{airports,pads})foreach(var entry in group.Entries){
                var labels=Array.ConvertAll(Texts.Codes,entry.Label);
                var pad=entry.Pad;
                double lat=pad==null?entry.Strips[0].Lat:pad.MountLat;
                double lon=pad==null?entry.Strips[0].Lon:pad.MountLon;
                var row=Row(lat,lon,entry.Id,entry.Name,labels,entry.Codes);
                row.LaunchCode=entry.Id;row.Rocket=pad!=null;
                points.Add(entry,row);
            }
        }
        internal void Append(string query,List<Place> output){
            if(string.IsNullOrWhiteSpace(query))return;
            var hits=new List<Place>();
            sights.Search(query,hits);
            string key=Place.Normalize(query),exact="\n"+key+"\n";
            var sites=new List<LaunchEntry>();
            var front=new List<Place>();
            foreach(var group in new[]{airports,pads}){
                group.Find(query,null,sites);
                foreach(var item in sites){
                    var p=points[item];
                    if(string.Equals(item.Code,key,StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(item.Id,key,StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(item.Iata,key,StringComparison.OrdinalIgnoreCase))front.Add(p);
                    else hits.Add(p);
                }
            }
            foreach(var row in hits){
                bool matched=false;
                if(row.LaunchCode==null)for(int i=0;i<output.Count;i++){
                    var p=output[i];
                    if(Math.Abs(p.Lat-row.Lat)<.00045 && Math.Abs(p.Lon-row.Lon)<.00045 &&
                       (p.Name==row.Name || p.Has(exact) && row.Has(exact))){matched=true;break;}
                }
                if(matched)continue;
                if(row.Has(exact))front.Add(row);else output.Add(row);
            }
            output.InsertRange(0,front);
        }
    }
}
