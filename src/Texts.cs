using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ReCity {
    // Readers on the tile and prefetch threads see a complete immutable table.
    internal static class Texts {
        public static readonly string[] Codes={"zh-cn","en-us","zh-tw","ja","ru","es-es","fr-fr","de","it-it","pt-br"};
        public static readonly string[] Labels={"简体中文","English","繁體中文","日本語","Русский","Español","Français","Deutsch","Italiano","Português (Brasil)"};
        static volatile Dictionary<string,string> dict=new Dictionary<string,string>();
        static volatile Dictionary<string,string> names=new Dictionary<string,string>();
        static string[][] messages,sites;
        static string previous;
        public static string Language{get;private set;}="zh-cn";
        public static void Load(string folder,string lang){
            if(previous!=folder){
                var ui=new List<string[]>();var spots=new List<string[]>();
                foreach(string file in new[]{"UI","Status","Names"}){
                    string path=Path.Combine(folder,file+".tsv");
                    if(!File.Exists(path))continue;
                    foreach(var line in File.ReadLines(path,Encoding.UTF8)){
                        var v=line.Split('\t');
                        if(v.Length==(file=="Names"?10:11) && v[0].Length!=0)(file=="Names"?spots:ui).Add(v);
                    }
                }
                messages=ui.ToArray();sites=spots.ToArray();previous=folder;
            }
            string requested=(lang??"en-us").Trim().ToLowerInvariant().Replace('_','-');
            int index=Array.IndexOf(Codes,requested);
            if(index<0){
                if(requested=="zh-hant" || requested=="zh-hk")index=2;
                else index=Array.FindIndex(Codes,s=>s.Split('-')[0]==requested.Split('-')[0]);
                if(index<0)index=1;
            }
            var text=new Dictionary<string,string>(StringComparer.Ordinal);
            var places=new Dictionary<string,string>(StringComparer.Ordinal);
            foreach(var row in messages)text[row[0]]=row[index+1].Length==0?row[2]:row[index+1];
            if(index>0)foreach(var row in sites)places[row[0]]=row[index].Length==0?row[1]:row[index];
            names=places;dict=text;Language=Codes[index];
        }
        public static string Name(string id,string fallback)=>names.TryGetValue(id,out var result)?result:fallback;
        public static string T(string key)=>dict.TryGetValue(key,out var value)?value:key;
        public static string T(string key,params object[] args){
            string s=T(key);
            if(args==null || args.Length==0)return s;
            try{return string.Format(CultureInfo.CurrentCulture,s,args);}
            catch(FormatException){return s;}
        }
    }
}
