using System;
using System.Reflection;
using System.Linq;
using System.IO;
using System.Collections;
using System.Collections.Generic;
class PositionCheck {
    const BindingFlags All=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    static Type T(string name){return lib.GetType("ReCivil."+name,true);}
    static Assembly lib;
    static object Call(Type t,string name,object target,params object[] args){return t.GetMethod(name,All).Invoke(target,args);}
    static void CheckLabels(object index,string data){
        var codes=(string[])T("Texts").GetField("Codes",All).GetValue(null);
        if(codes.Length!=10)throw new Exception("Missing display languages");
        var sights=T("DestinationIndex").GetField("sights",All).GetValue(index);
        var points=(IEnumerable)T("PlaceBook").GetField("All",All).GetValue(sights);
        var models=(IEnumerable)T("Landmark").GetField("All",All).GetValue(null);
        var places=points.Cast<object>().Take(models.Cast<object>().Count()).ToDictionary(p=>(string)T("Place").GetField("Region",All).GetValue(p));
        int count=0;
        foreach(object mark in models){
            var id=(string)T("Mark").GetField("Id",All).GetValue(mark);
            object point=places[id];
            var labels=(string[])Call(T("Texts"),"SiteLabels",null,id);
            if(labels==null || labels.Length!=codes.Length)throw new Exception("No label for "+id);
            foreach(var coord in new[]{"Lat","Lon"}){
                double a=(double)T("Mark").GetField(coord,All).GetValue(mark);
                double b=(double)T("Place").GetField(coord,All).GetValue(point);
                if(a!=b)throw new Exception("Model position mismatch "+id);
            }
            for(int j=0;j<codes.Length;j++){
                var shown=(string)Call(T("Place"),"Display",point,codes[j]);
                var key=(string)Call(T("Place"),"Normalize",null,shown);
                if(string.IsNullOrWhiteSpace(shown) || shown!=labels[j] || key.Length==0 ||
                    !(bool)Call(T("Place"),"Has",point,"\n"+key+"\n"))
                    throw new Exception("Unsearchable label "+id+" "+codes[j]);
                count++;
            }
        }
        foreach(var lang in codes){
            Call(T("Texts"),"Load",null,data,lang);
            string label=(string)Call(T("Texts"),"Name",null,"ChinaZun","");
            if(label!=(string)Call(T("Place"),"Display",places["ChinaZun"],lang))
                throw new Exception("Language switch failed "+lang);
        }
        Call(T("Texts"),"Load",null,data,"en-us");
        Console.WriteLine("PASS "+count+" indexed model labels across "+codes.Length+" languages");
    }
    static void CheckCategories(object dir,object book){
        var index=Activator.CreateInstance(T("DestinationIndex"),All,null,new object[]{dir,book},null);
        var category=T("DestinationCategory");
        var rows=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(T("Place")));
        var ids=new HashSet<string>();
        var subsets=new HashSet<string>();
        int total=0;
        foreach(string name in new[]{"All","Buildings","Cities","Airports","Pads","Migration","Nature"}){
            var c=Enum.Parse(category,name);
            Call(T("DestinationIndex"),"Browse",index,c,"",rows);
            if(rows.Count==0)throw new Exception("Empty category "+name);
            if(name=="All")total=rows.Count;
            foreach(object row in rows){
                var kind=T("Place").GetField("Category",All).GetValue(row).ToString();
                string id=(string)T("Place").GetField("DestinationId",All).GetValue(row);
                if(string.IsNullOrWhiteSpace(id) || (name!="All" && kind!=name) ||
                   !(name=="All"?ids:subsets).Add(kind+"/"+id))throw new Exception("Invalid entry "+name+"/"+kind+"/"+id);
            }
            Console.WriteLine(name+" = "+rows.Count);
        }
        if(!subsets.SetEquals(ids) || total!=ids.Count)throw new Exception("Inconsistent category union");
        foreach(var row in new[]{"Airports|KSFO|KSFO","Airports|sfo|KSFO","Buildings|中国尊|ChinaZun",
            "Pads|肯尼迪 39A|KSC39A","Migration|斑马|ChobeNxai","Nature|珠峰|Everest"}){
            var test=row.Split('|');
            Call(T("DestinationIndex"),"Browse",index,Enum.Parse(category,test[0]),test[1],rows);
            if(rows.Count==0 || (test[0]=="Airports" && rows.Count!=1) ||
                (string)T("Place").GetField("DestinationId",All).GetValue(rows[0])!=test[2])
                throw new Exception("Category query "+row);
        }
        Console.WriteLine("PASS "+ids.Count+" unique destinations and a complete category union");
    }
    static void Main(string[] args){
        string data=Path.GetFullPath(args.Length>2?args[2]:"GameData/ReCivil/PluginData");
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            string file=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(file)?Assembly.LoadFrom(file):null;
        };
        lib=Assembly.LoadFrom(Path.GetFullPath(args.Length>1?args[1]:"GameData/ReCivil/Plugins/ReCivil.dll"));
        Call(T("Texts"),"Load",null,data,"en-us");
        var strips=Call(T("Runway"),"Read",null,Path.Combine(data,"airports.tsv"));
        var dir=Activator.CreateInstance(T("LaunchDirectory"),All,null,new object[]{strips,Path.Combine(data,"airport-names.tsv")},null);
        var index=Activator.CreateInstance(T("DestinationIndex"),All,null,new object[]{dir},null);
        CheckLabels(index,data);
        var book=Call(T("PlaceBook"),"Read",null);
        CheckCategories(dir,book);
        foreach(var test in new[]{"中国尊|China Zun","中信大厦|China Zun","CITIC|China Zun","ZSPD|Shanghai Pudong","PVG|Shanghai Pudong","浦東機場|Shanghai Pudong","KSC39A|Kennedy","文昌|Wenchang","Starbase|Starbase","ZBAA|Beijing Capital","羽田空港|Tokyo",
                "中國尊|China Zun","KATL|Atlanta","ORD|Hare","NRT|Narita","EDDF|Frankfurt","法蘭克福機場|Frankfurt",
                "国贸汇一期|One ITC","國貿匯二期|Two ITC","恭城路160号|Two ITC","Huashan Road ITC|One ITC",
                "港汇恒隆|Grand Gateway 66","港匯廣場|Grand Gateway 66","Grand Gateway Plaza II|Grand Gateway 66 Tower 2",
                "美罗城|Metro City","美羅城|Metro City","美罗城水晶球|Metro City","Meiluocheng|Metro City",
                "Lift 109|Battersea Power Station","巴特西电站|Battersea Power Station",
                "K11 ARTUS|K11 MUSEA","维港文化汇|K11 MUSEA","K11ムセア|K11 MUSEA",
                "銅鑼灣時代廣場|Times Square","Shell Tower|Times Square","铜锣湾时代广场|Times Square",
                "Omohara Forest|Omokado","おもはらの森|Omokado","东急广场表参道原宿|Omokado",
                "Time Warner Center|Deutsche Bank Center","哥伦布圆环|Deutsche Bank Center","時代華納中心|Deutsche Bank Center",
                "高迪圣家堂|Holy Family","Gaudi Barcelona|Holy Family","サグラダファミリア|Holy Family",
                "米兰主教座堂|Milan Cathedral","Mailänder Dom|Milan Cathedral","Duomo di Milano|Milan Cathedral",
                "静安寺苹果店|Apple Jing’an","Apple Jingan|Apple Jing’an","南京西路1699号|Apple Jing’an",
                "Apple Fifth Avenue|Apple Fifth Avenue","紐約第五大道 Apple 直營店|Apple Fifth Avenue",
                "通用汽车大厦|General Motors Building","EmiratesMall|Mall of the Emirates",
                "苹果总部|Apple Park","Spaceship|Apple Park","库比蒂诺|Apple Park",
                "乔布斯剧院|Steve Jobs Theater","賈伯斯劇院|Steve Jobs Theater","Steve Jobs Theatre|Steve Jobs Theater",
                "爱雍乌节|ION Orchard","The Orchard Residences|ION Orchard","アイオン・オーチャード|ION Orchard",
                "上海美罗大厦|Metro Tower","天钥桥路30号|Metro Tower","Метро Сити|Metro City",
                "ITC T1|Three ITC Tower A","ITC T2|Three ITC Tower B","徐家匯中心|Three ITC","Andaz Xujiahui|Andaz","上海ITC商场|ITC Maison",
                "靖國神社|Yasukuni","やすくにじんじゃ|Yasukuni","珠峰|Everest","Sagarmatha|Everest","布达拉宫|Potala","El Castillo|Kukul","普兰巴南|Prambanan","新天鹅堡|Neuschwanstein"}){
            string[] parts=test.Split('|');
            var rows=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(T("Place")));
            Call(T("PlaceBook"),"Search",book,parts[0],rows);
            Call(T("DestinationIndex"),"Append",index,parts[0],rows);
            var results=rows.Cast<object>().Select(p=>(string)T("Place").GetField("Name",All).GetValue(p)).ToList();
            if(parts[0]=="CITIC" && results.Count(s=>s.Contains("China Zun"))!=1)
                throw new Exception("CITIC must resolve to one China Zun entry");
            Console.WriteLine(parts[0]+" -> "+string.Join(" / ",results.Take(4)));
            if(!results.Any(s=>s.IndexOf(parts[1],StringComparison.OrdinalIgnoreCase)>=0)){Console.WriteLine("FAIL "+test);Environment.ExitCode=1;}
        }
        if(Environment.ExitCode==0)Console.WriteLine("PASS multilingual Position and launch search");
    }
}
