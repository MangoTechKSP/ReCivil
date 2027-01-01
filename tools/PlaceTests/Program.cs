using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using ReCivil;

static class Program
{
    static int checks;
    static void Check(bool condition,string why)
    {
        ++checks;
        if(!condition)
        {
            Console.Error.WriteLine("FAILED "+why);
            throw new Exception(why);
        }
    }
    static void Main()
    {
        CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("fr-FR");
        var random=new Random(8);
        for(int i=0;i<3000;i++)
        {
            bool lat=i%2==0;
            double n=(random.NextDouble()-.5)*(lat?180:360);
            foreach(bool dms in new[]{false,true})
            {
                string s=Coordinates.Format(n,lat,dms);
                Check(Coordinates.Parse(s,lat,dms,out var back) && Math.Abs(back-n)<.00000015,s);
            }
        }
        foreach(var s in new[]{"31° 14′ 08.34″ N","北纬31度14分08.34秒","31:14:8.34","31 14 08,34"})
            Check(Coordinates.Parse(s,true,true,out var n) && Math.Abs(n-31.23565)<1e-8,s);
        Check(Coordinates.Parse("0° 3′ 00″ W",false,true,out var west) && west==-.05,"negative zero");
        Check(Coordinates.Parse("−121,501254",false,false,out var lon) && lon==-121.501254,"decimal");
        foreach(string s in new[]{"90 0 1","0 60 1","31 0 60","0 0 0 W","3 -2 0","-1 0 0 N","NaN","1",""})
            Check(!Coordinates.Parse(s,true,true,out _),s);
        foreach(string s in new[]{"90.0001","NaN","Infinity","3e2","-2S","+"})
            Check(!Coordinates.Parse(s,true,false,out _),s);
        Check(Coordinates.Distance(0,179.9999,0,-179.9999,6371010)<23,"antimeridian");
        Check(Math.Abs(Coordinates.Distance(31.23565,121.501254,31.235607482,121.501264111,6371010)-4.8245)<.001,"Shanghai neighbours");
        var book=PlaceBook.Offline.Value.Result;
        var hits=new List<Place>();
        var cities=book.All.Take(16).ToList();
        foreach(var city in cities)
        {
            int count=book.All.Count(p=>p.City==city);
            Check(count>=50,city.Name+" "+count);
            foreach(var tag in "en zh-cn zh-tw ja ko ru de es pt it pl fr ar".Split(' '))
            {
                string text=city.Display(tag);
                book.Search(text,hits);
                Check(hits.Contains(city) && hits.Count(p=>p.City==city)==count,text);
            }
        }
        foreach(string text in new[]{"纽约","紐約","ニューヨーク","New York","NYC","Нью-Йорк","뉴욕"})
        {
            book.Search(text,hits);
            Check(hits.Count>50 && hits[0].Name=="New York",text);
        }
        foreach(string text in new[]{"上海 金茂","Tokyo Tower","Burj Khalifa","胡夫金字塔","帝国大厦","Eiffel Tower","東京","موسكو","Sao Paulo","Istanbul"})
        {
            book.Search(text,hits);Check(hits.Count>0,text);
        }
        void Landmark(string name,double latitude,double longitude,params string[] aliases)
        {
            var place=book.All.Single(p=>p.Name==name);
            Check(place.Region=="US" && Math.Abs(place.Lat-latitude)<1e-8 && Math.Abs(place.Lon-longitude)<1e-8,name+" coordinates");
            foreach(string text in aliases)
            {
                book.Search(text,hits);
                Check(hits.Count>0 && hits[0]==place,name+" first for "+text);
            }
        }
        Landmark("The Pentagon",38.871000,-77.055962,"Pentagon","The Pentagon","五角大楼","五角大樓","五角大廈",
                 "五角大厦","华盛顿五角大楼","Arlington Pentagon","ペンタゴン","Пентагон","펜타곤",
                 "البنتاغون","El Pentagono","Pentagone","Il Pentagono","O Pentágono","Lầu Năm Góc");
        Landmark("Empire State Building",40.74844,-73.98566,"Empire State Building","ESB","帝国大厦","帝國大廈",
                 "纽约 帝国大厦","NYC ESB","エンパイア・ステート・ビルディング","뉴욕 엠파이어");
        var beijing=cities.Single(p=>p.Name=="Beijing");
        Check(beijing.Landmarks==79,"Beijing catalog size");
        void Beijing(double lat,double lng,params string[] aliases)
        {
            var p=book.All.Single(x=>x.City==beijing && Math.Abs(x.Lat-lat)<1e-8 && Math.Abs(x.Lon-lng)<1e-8);
            foreach(string text in aliases.Concat(new[]{p.Name,p.Display("zh-cn"),p.Display("zh-tw")}).Distinct())
            {
                book.Search(text,hits);
                Check(hits.Count>0 && hits[0]==p,p.Name+" first for "+text);
            }
        }
        Beijing(39.907338,116.391266,"天安门城楼","Tiananmen Gate");
        Beijing(39.903192,116.391428,"人民英雄纪念碑");
        Beijing(39.903502,116.387327,"Great Hall of the People");
        Beijing(39.903716,116.395392,"国博","国家博物馆");
        Beijing(39.901108,116.391543,"Chairman Mao Memorial Hall");
        Beijing(39.899185,116.391617,"前门","正阳门","正陽門","Qianmen");
        Beijing(39.897967,116.391659,"前门箭楼","Qianmen Archery Tower");
        Beijing(39.903343,116.383549,"NCPA","国家大剧院");
        Beijing(39.909003,116.391180,"Duanmen","端门");
        Beijing(39.912507,116.390996,"午门","午門","Meridian Gate");
        Beijing(39.915833,116.390830,"三大殿","太和殿","紫禁城","Palace Museum");
        Beijing(39.919159,116.390664,"故宫内廷","Inner Court");
        Beijing(39.939350,116.389745,"北京鼓楼和钟楼","Gulou and Zhonglou","鼓楼");
        Beijing(39.941022,116.389640,"钟楼","Zhonglou");
        Beijing(39.991578,116.384173,"水立方","Water Cube");
        Beijing(39.991416,116.39044,"鸟巢","Bird's Nest");
        Beijing(39.88225,116.4066,"祈年殿","Temple of Heaven");
        Beijing(39.91150,116.460236,"中信大厦","CITIC Tower","中国尊","中國尊","Zhongguo Zun");
        void Shanghai(string name,params string[] aliases)
        {
            var row=book.All.Single(p=>p.Name==name && p.City!=null && p.City.Name=="Shanghai");
            foreach(var label in aliases.Concat("en zh-cn zh-tw ja ru es fr de it pt".Split(' ').Select(row.Display)))
            {
                book.Search(label,hits);
                Check(hits.Count>0 && hits[0]==row,name+" first for "+label);
            }
        }
        Shanghai("Three ITC Tower B","Xujiahui Center Tower B","上海ITC","徐家汇中心","徐家匯中心","ITC T2");
        Shanghai("Three ITC Tower A","Xujiahui Center Tower A","ITC T1");
        Shanghai("Andaz Shanghai ITC","上海徐家汇中心安达仕酒店");
        Shanghai("ITC Maison, Shanghai","ITC Maison","徐家汇中心商场");
        Beijing(39.91381,116.457965,"央视总部","CCTV Headquarters");
        Beijing(39.910975,116.452366,"国贸三期A座","中国国际贸易中心3期","China World Trade Center Tower III");
        Beijing(39.911523,116.454590,"国贸三期B座","CWTC 3B");
        Beijing(39.905920,116.453060,"银泰中心","Yintai Center");
        Beijing(39.918888,116.454395,"京广中心","Jingguang Center");
        Beijing(39.916441,116.454297,"财富金融中心","Fortune Financial Center");
        Landmark("550 Madison Avenue",40.76139,-73.97333,"Sony Tower","550 Madison Avenue","麦迪逊大道550号");
        Landmark("W. R. Grace Building",40.75472,-73.9825,"WR Grace Building","格雷斯大厦");
        foreach(string query in new[]{"Cheesegrater","Walkie Talkie","Lloyds of London","擎天树林","Supertree Grove"}){
            book.Search(query,hits);
            Check(hits.Count>0 && hits[0].City!=null,"City pack sight "+query);
        }
        var singapore=book.All.Single(p=>p.City==null && p.Name=="Singapore");
        foreach(string name in new[]{"Marina Bay Sands","ArtScience Museum","Sands Expo and Convention Centre",
            "Marina Bay Sands Casino","Sands Theatre","The Shoppes at Marina Bay Sands","Crystal Pavilion North","Apple Marina Bay Sands"}){
            var row=book.All.Single(p=>p.City==singapore && p.Name==name);
            foreach(string tag in "en zh-cn zh-tw ja ru es fr de it pt".Split(' ')){
                string label=row.Display(tag);
                book.Search(label,hits);
                Check(hits.Count>0 && hits[0]==row,"Singapore "+label);
            }
        }
        var modelRow=new Place(0,0,"One IFC","OSM148554945"){ModelReference=true};
        Check(modelRow.Description("en")=="One IFC","model reference hidden from result");
        var airRow=new Place(0,0,"Heathrow","EGLL / LHR");
        Check(airRow.Description("en").EndsWith("EGLL / LHR"),"airport codes stay visible");
        // Match the integrated building anchor. City navigation must give
        // the same coordinates as the direct catalogue entry.
        void LinkedSite(string cityName,string siteName,double siteLat,double siteLon,params string[] aliases)
        {
            var row=book.All.Single(p=>p.City!=null && p.City.Name==cityName && p.Name==siteName);
            Check(Math.Abs(row.Lat-siteLat)<.00000051 && Math.Abs(row.Lon-siteLon)<.00000051,siteName+" anchor");
            foreach(var label in aliases.Concat("en zh-cn zh-tw ja ru es fr de it pt".Split(' ').Select(row.Display))){
                book.Search(label,hits);
                Check(hits.Count>0 && hits[0]==row,siteName+" lookup "+label);
            }
        }
        LinkedSite("Dubai","Burj Al Arab",25.141434,55.18537,"Sail","Burj Al Arab Jumeirah");
        LinkedSite("Dubai","Burj Khalifa",25.19722,55.27416,"Burj","Burj Dubai");
        LinkedSite("Dubai","Emirates Office Tower",25.2176177,55.283633533,"EmiratesOffice","Emirates Towers Office");
        LinkedSite("Dubai","Jumeirah Emirates Towers Hotel",25.217581576,55.282375894,"EmiratesHotel","Emirates Hotel Tower");
        LinkedSite("Dubai","The Boulevard at Emirates Towers",25.21755,55.28294,"EmiratesBoulevard","Emirates Towers Boulevard");
        LinkedSite("Hong Kong","Bank of China Tower, Hong Kong",22.27926815,114.16156814,"BOC","BOC Tower");
        LinkedSite("Hong Kong","Jardine House",22.28300027,114.15915370,"OSM42293714","Hong Kong Jardine House");
        LinkedSite("Hong Kong","Central Plaza",22.27996339,114.17364281,"OSM27087018","Hong Kong Central Plaza");
        LinkedSite("Hong Kong","One International Finance Centre",22.28511111,114.15695270,"OSM148554945","One IFC");
        LinkedSite("New York","One Manhattan West",40.75273056,-73.99768284,"OSM636861359","1 Manhattan West");
        LinkedSite("New York","Two Manhattan West",40.75204345,-73.99809355,"OSM413056165","2 Manhattan West");
        // Helsinki is an existing town outside the first sixteen featured cities.
        var helsinki=book.All.Single(p=>p.Category==DestinationCategory.Cities && p.Region=="FI" && p.Name=="Helsinki");
        var helsinkiSites=book.All.Where(p=>p.City==helsinki).ToList();
        Check(helsinki.Landmarks==50 && helsinkiSites.Count==50,"Helsinki city links");
        Check(helsinkiSites.Select(p=>p.CoordinatesText).Distinct().Count()==50,"Helsinki anchors");
        foreach(string text in new[]{"Helsinki","Helsingfors","赫尔辛基","赫爾辛基","ヘルシンキ","Хельсинки"}){
            book.Search(text,hits);
            Check(hits.First()==helsinki && hits.Count(p=>p.City==helsinki)==50,"Helsinki group "+text);
        }
        foreach(var row in helsinkiSites){
            Check(row.Region=="FI" && row.Category==DestinationCategory.Buildings,row.Name+" category");
            foreach(string label in "en-us zh-cn zh-tw ja ru es-es fr-fr de it-it pt-br fi sv".Split(' ').Select(row.Display).Distinct()){
                Check(!string.IsNullOrWhiteSpace(label) && row.Has("\n"+Place.Normalize(label)+"\n"),row.Name+" label "+label);
            }
        }
        void Helsinki(string id,params string[] queries)
        {
            book.Search(id,hits);
            Check(hits.Count>0 && hits[0].City==helsinki && hits[0].Has("\n"+Place.Normalize(id)+"\n"),id);
            var row=hits[0];
            foreach(string text in queries){
                book.Search(text,hits);
                Check(hits.Count>0 && hits[0]==row,"Helsinki "+id+" first for "+text);
            }
        }
        Helsinki("HELCathedral","Helsingin tuomiokirkko","Helsingfors domkyrka","白教堂","ヘルシンキ大聖堂");
        Helsinki("HELUspenski","Успенский собор в Хельсинки","Uspenskijkatedralen","红教堂");
        Helsinki("HELRock","Rock Church","Tempelplatsens kyrka","赫尔辛基 岩石教堂");
        Helsinki("HELEstates","Saatytalo","Ständerhuset");
        Helsinki("HELSenate","Senaatintori","Senatstorget","亚历山大二世雕像");
        Helsinki("HELStation","Helsingin päärautatieasema","Helsingfors centralstation","赫爾辛基中央車站");
        Helsinki("HELOodi","Oodi","Centrumbiblioteket Ode","Helsingfors 图书馆 颂歌");
        Helsinki("HELMarket","Kauppatori","Kejsarinnans sten");
        Helsinki("HELOldMarket","Vanha kauppahalli","Gamla saluhallen");
        Helsinki("HELLoyly","Loyly","Löyly","Löyly Sauna");
        Helsinki("HELSuomenlinna","Sveaborgs kyrka","芬兰堡灯塔");
        Helsinki("HELKingsGate","Kuninkaanportti","King's Gate","Kungsporten");
        Helsinki("HELStadium","Helsingin olympiastadion","赫尔辛基奥林匹克体育场");
        Helsinki("HELBolt","Sonera Stadium","Toolon jalkapallostadion");
        Helsinki("HELSibelius","Passio Musicae","西貝流士紀念碑");
        Helsinki("HELKaivopuisto","Brunnsparken","Ursa Observatory");
        Helsinki("HELSeurasaari","Bron till Fölisön","Seurasaaren silta");
        book.Search("",hits);
        Check(hits.Count==854+1256,"offline catalog size");
        Check(hits.Count(p=>p.Category==DestinationCategory.Cities)==854,"town rows");
        Check(hits.Count(p=>p.Category==DestinationCategory.Buildings)==1256,"all sight rows");
        using(var data=typeof(PlaceBook).Assembly.GetManifestResourceStream("ReCivil.Places.gz"))
            Console.WriteLine("PASS {0} checks, {1} places, {2} bytes",checks,hits.Count,data.Length);
    }
}
