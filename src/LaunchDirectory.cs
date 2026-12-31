using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ReCivil {
    // One visible result per stable OurAirports identifier or launch complex.
    // The same normalized aliases are used in every UI language.
    internal sealed class LaunchEntry {
        internal readonly string Id,Code,Iata,Name,Country;
        // The first twelve pages show the surveyed airport programme.
        // Explicit matches retain their rank. Resolve ties by survey priority.
        static readonly string[] Highlights=("ZSPD ZBAD KSFO EGLL VHHH WSSS KJFK OMDB RJTT LFPG KLAX EDDF "+
            "ZBAA RJAA RKSI RCTP VTBS VABB VIDP OTHH KDEN KATL KORD KDFW KSEA KMIA CYYZ CYVR MMMX EHAM "+
            "LEMD EDDM LSZH LIMC LTFM LIRF LEBL EKCH SBGR SBGL SAEZ SCEL FAOR HECA FACT YSSY NZAA YMML").Split(' ');
        internal readonly int BrowseOrder;
        internal readonly List<Runway> Strips=new List<Runway>();
        internal readonly RocketPad Pad;
        readonly string[] labels;
        readonly string words;
        internal LaunchEntry(Runway r,string[] fields){
            Id=r.Code;Code=fields!=null && fields[1].Length>0?fields[1]:Id;
            Iata=r.Iata;Name=r.Name;Country=r.Country;labels=fields;
            int priority=Array.IndexOf(Highlights,Code);
            BrowseOrder=priority<0?int.MaxValue:priority;
            var tags=new HashSet<string>{Name,r.Municipality,Code,Id,Iata};
            if(fields!=null)for(int i=3;i<fields.Length;i++)tags.Add(fields[i]);
            words=Index(tags);
        }
        internal LaunchEntry(RocketPad pad){
            Pad=pad;Id=Code=pad.Id;Iata="";Name=pad.Name;
            labels=Texts.SiteLabels(Id);
            var options=new HashSet<string>{Id,Name,pad.Aliases??""};
            if(labels!=null)options.UnionWith(labels);
            words=Index(options);
        }
        static string Index(IEnumerable<string> aliases){
            var s=new StringBuilder("\n");
            foreach(var alias in aliases)if(alias.Length>0)s.Append(Place.Normalize(alias)).Append('\n');
            return s.ToString();
        }
        internal string Label(string language){
            if(labels==null)return Name;
            int index=Texts.LanguageIndex(language)+(Pad==null?3:0);
            if(labels[index].Length!=0)return labels[index];
            return Name;
        }
        internal string Codes=>Code+(Iata.Length==0?"":" / "+Iata);
        internal bool StartsWithAlias(string key)=>words.IndexOf("\n"+key,StringComparison.Ordinal)>=0;
        internal bool MatchesCode(string key)=>
            string.Equals(key,Code,StringComparison.OrdinalIgnoreCase) ||
            string.Equals(key,Iata,StringComparison.OrdinalIgnoreCase) ||
            string.Equals(key,Id,StringComparison.OrdinalIgnoreCase);
        internal int Rank(string key,string prefix,string exact,string[] tokens,string cityStart){
            if(key.Length==0 || MatchesCode(key))return 0;
            if(words.IndexOf(exact,StringComparison.Ordinal)>=0)return 1;
            if(words.IndexOf(prefix,StringComparison.Ordinal)>=0)return 2;
            if(words.IndexOf(key,StringComparison.Ordinal)>=0)return 3;
            if(tokens.Length<2){
                // City names and airport names are often typed together in Chinese.
                // Only split after an exact alias, never between arbitrary substrings.
                if(cityStart!=null && words.IndexOf(cityStart,StringComparison.Ordinal)>=0){
                    for(int i=2;i<=Math.Min(8,key.Length-2);i++)
                        if(words.IndexOf("\n"+key.Substring(0,i)+"\n",StringComparison.Ordinal)>=0
                            && words.IndexOf(key.Substring(i),StringComparison.Ordinal)>=0)return 4;
                }
                return -1;
            }
            foreach(string token in tokens)if(!string.Equals(token,Country,StringComparison.OrdinalIgnoreCase) &&
                words.IndexOf(token,StringComparison.Ordinal)<0)return -1;
            return 4;
        }
        internal Runway Resolve(string choice,out bool reverse){
            reverse=false;
            if(choice=="")return Strips[0];
            if(choice==Runway.ApronChoice)return Strips[0].ApronObstructed?null:Strips[0];
            foreach(var r in Strips)if(r.IsChoice(choice,out reverse))return r;
            return null;
        }
    }

    internal sealed class LaunchDirectory {
        readonly List<LaunchEntry> entries=new List<LaunchEntry>();
        readonly List<LaunchEntry> browse;
        internal int Count=>entries.Count;
        internal string Error{get;private set;}
        internal static LaunchDirectory ReadAirports(string root){
            // Reject a corrupt catalogue as a unit. Pads, sights and saved
            // selections remain independent of this optional data source.
            try{
                var rows=Runway.Read(Path.Combine(root,"airports.tsv"));
                if(rows.Count==0)throw new InvalidDataException("Empty airports.tsv");
                try{return new LaunchDirectory(rows,Path.Combine(root,"airport-names.tsv"));}
                catch(IOException){return new LaunchDirectory(rows,null);}
                catch(UnauthorizedAccessException){return new LaunchDirectory(rows,null);}
            }catch(Exception e) when(e is IOException || e is UnauthorizedAccessException ||
                e is InvalidDataException || e is FormatException || e is OverflowException || e is ArgumentException){
                return new LaunchDirectory(Array.Empty<Runway>(),null){Error=e.Message};
            }
        }
        internal IEnumerable<LaunchEntry> Entries=>entries;
        internal LaunchDirectory(IEnumerable<RocketPad> pads){
            foreach(var pad in pads)entries.Add(new LaunchEntry(pad));
        }
        internal LaunchDirectory(IEnumerable<Runway> rows,string path){
            var names=new Dictionary<string,string[]>(StringComparer.Ordinal);
            if(path!=null && File.Exists(path)){
                foreach(string line in File.ReadLines(path,Encoding.UTF8)){
                    var fields=line.Split('\t');
                    if(fields.Length>=13)names[fields[0]]=fields;
                }
            }
            var byId=new Dictionary<string,LaunchEntry>(StringComparer.Ordinal);
            foreach(var r in rows){
                if(!byId.TryGetValue(r.Code,out var entry)){
                    names.TryGetValue(r.Code,out var fields);
                    entry=new LaunchEntry(r,fields);
                    entries.Add(entry);byId.Add(entry.Id,entry);
                }
                entry.Strips.Add(r);
            }
            browse=new List<LaunchEntry>(entries);
            browse.Sort((a,b)=>a.BrowseOrder!=b.BrowseOrder?a.BrowseOrder.CompareTo(b.BrowseOrder):string.CompareOrdinal(a.Code,b.Code));
        }
        internal void Find(string text,HashSet<string> filter,List<LaunchEntry> output){
            output.Clear();
            string key=Place.Normalize(text);
            if(key.Length==0 && !string.IsNullOrWhiteSpace(text))return;
            if(key.Length==0){
                foreach(var row in browse??entries)if(filter==null || filter.Contains(row.Id))output.Add(row);
                return;
            }
            string prefix="\n"+key,whole=prefix+"\n";
            string[] tokens=text.Split(new[]{' ','　','/','，',','},StringSplitOptions.RemoveEmptyEntries);
            for(int i=0;i<tokens.Length;i++)tokens[i]=Place.Normalize(tokens[i]);
            // Any eligible city split must begin with these two characters at an
            // alias boundary. Skip substring construction for unrelated entries.
            string cityStart=tokens.Length<2 && key.Length>=4 && key[0]>=0x3400 && key[0]<=0x9fff
                ?prefix.Substring(0,3):null;
            var bins=new List<LaunchEntry>[5];
            foreach(var entry in browse??entries){
                if(filter!=null && !filter.Contains(entry.Id))continue;
                int rank=entry.Rank(key,prefix,whole,tokens,cityStart);
                if(rank<0)continue;
                if(bins[rank]==null)bins[rank]=new List<LaunchEntry>();
                bins[rank].Add(entry);
            }
            foreach(var bin in bins)if(bin!=null)output.AddRange(bin);
        }
    }
}
