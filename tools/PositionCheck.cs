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
    static void Main(string[] args){
        string data=Path.GetFullPath("GameData/ReCivil/PluginData");
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            string file=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(file)?Assembly.LoadFrom(file):null;
        };
        lib=Assembly.LoadFrom(Path.GetFullPath("GameData/ReCivil/Plugins/ReCivil.dll"));
        Call(T("Texts"),"Load",null,data,"en-us");
        var strips=Call(T("Runway"),"Read",null,Path.Combine(data,"airports.tsv"));
        var dir=Activator.CreateInstance(T("LaunchDirectory"),All,null,new object[]{strips,Path.Combine(data,"airport-names.tsv")},null);
        var index=Activator.CreateInstance(T("DestinationIndex"),All,null,new object[]{dir},null);
        var book=Call(T("PlaceBook"),"Read",null);
        foreach(var test in new[]{"中国尊|China Zun","中信大厦|China Zun","CITIC|China Zun","ZSPD|Shanghai Pudong","PVG|Shanghai Pudong","浦東機場|Shanghai Pudong","KSC39A|Kennedy","文昌|Wenchang","Starbase|Starbase","ZBAA|Beijing Capital","羽田空港|Tokyo"}){
            string[] parts=test.Split('|');
            var rows=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(T("Place")));
            Call(T("PlaceBook"),"Search",book,parts[0],rows);
            Call(T("DestinationIndex"),"Append",index,parts[0],rows);
            var results=rows.Cast<object>().Select(p=>(string)T("Place").GetField("Name",All).GetValue(p)).ToList();
            Console.WriteLine(parts[0]+" -> "+string.Join(" / ",results.Take(4)));
            if(!results.Any(s=>s.IndexOf(parts[1],StringComparison.OrdinalIgnoreCase)>=0)){Console.WriteLine("FAIL "+test);Environment.ExitCode=1;}
        }
        if(Environment.ExitCode==0)Console.WriteLine("PASS multilingual Position and launch search");
    }
}
