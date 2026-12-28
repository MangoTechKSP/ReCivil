using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

namespace ReCivil
{
    internal sealed class Place
    {
        public readonly double Lat,Lon;
        public readonly string Name,Region,CoordinatesText;
        public readonly Place City;
        internal string LaunchCode;
        internal bool Rocket,ModelReference;
        public int Landmarks {get;internal set;}
        readonly string keys;
        readonly Dictionary<string,string> names;

        public Place(double lat,double lon,string name,string region,Place city=null,string[] fields=null)
        {
            Lat=lat;Lon=lon;Name=name;Region=region;City=city;
            CoordinatesText=lat.ToString("F5",CultureInfo.InvariantCulture)+"   "+lon.ToString("F5",CultureInfo.InvariantCulture);
            if(fields==null)return;
            names=new Dictionary<string,string>(StringComparer.Ordinal);
            var tags=new HashSet<string>(StringComparer.Ordinal) { Normalize(name) };
            for(int n=4;n<fields.Length;n++)
            {
                string column=fields[n];
                int eq=column.IndexOf('=');
                if(eq<0 || column.Length==eq+1 || column[0]=='@')continue;
                string label=column.Substring(eq+1);
                if(eq>0)
                {
                    string code=column.Substring(0,eq);
                    if(!names.ContainsKey(code))names.Add(code,label);
                }
                tags.Add(Normalize(label));
            }
            keys="\n"+string.Join("\n",tags)+"\n";
        }
        public string Display(string code)
        {
            if(names==null)return Name;
            if(names.TryGetValue(code,out var title))return title;
            if(code.StartsWith("zh",StringComparison.Ordinal))code=code.Contains("hant")||code=="zh-hk"||code=="zh-mo"?"zh-tw":"zh-cn";
            int i=code.IndexOf('-');
            if(names.TryGetValue(code,out title) || i>0 && names.TryGetValue(code.Substring(0,i),out title))return title;
            return Name;
        }
        internal string Description(string language)
        {
            string name=Display(language);
            string context=City!=null?City.Display(language):ModelReference?null:Region;
            return string.IsNullOrWhiteSpace(context) || context==name ? name : name+"    ·    "+context;
        }
        internal static string Normalize(string text)
        {
            var b=new StringBuilder(text.Length);
            foreach(char c in text.Normalize(NormalizationForm.FormKD))
            {
                // Strip Latin accents without dropping the vowel marks of other scripts.
                if(c>=0x300 && c<=0x36f)continue;
                if(char.IsLetterOrDigit(c) || char.GetUnicodeCategory(c)==UnicodeCategory.NonSpacingMark ||
                   char.GetUnicodeCategory(c)==UnicodeCategory.SpacingCombiningMark)b.Append(char.ToLowerInvariant(c));
            }
            return b.Replace("ß","ss").Replace('ł','l').Replace('ø','o').ToString();
        }
        internal bool Has(string text) => keys.IndexOf(text,StringComparison.Ordinal)>=0;
    }

    internal sealed class PlaceBook
    {
        internal static readonly Lazy<Task<PlaceBook>> Offline=new Lazy<Task<PlaceBook>>(()=>Task.Run(Read));
        internal readonly List<Place> All=new List<Place>();
        internal static PlaceBook Read()
        {
            var book=new PlaceBook();
            var cities=new Dictionary<string,Place>(StringComparer.Ordinal);
            using(var resource=typeof(PlaceBook).Assembly.GetManifestResourceStream("ReCivil.Places.gz"))
            using(var zip=new GZipStream(resource,CompressionMode.Decompress))
            using(var reader=new StreamReader(zip,Encoding.UTF8))
            {
                string line;
                while((line=reader.ReadLine())!=null)
                {
                    var parts=line.Split('\t');
                    if(parts.Length<4 || !Coordinates.Number(parts[0],out double lat) ||
                       !Coordinates.Number(parts[1],out double lon) || !Coordinates.Valid(lat,lon))
                        throw new InvalidDataException("Invalid place at "+(book.All.Count+1));
                    string tag=parts[parts.Length-1];
                    Place city=null;
                    if(tag.StartsWith("@=",StringComparison.Ordinal) && !cities.TryGetValue(tag.Substring(2),out city))
                        throw new InvalidDataException("Missing city "+tag);
                    var row=new Place(lat,lon,parts[3],parts[2],city,parts);
                    if(city!=null)city.Landmarks++;
                    book.All.Add(row);
                    if(city==null && !cities.ContainsKey(row.Name))cities.Add(row.Name,row);
                }
            }
            return book;
        }

        // Look up every language regardless of the current display locale. Group results
        // for exact city queries ahead of unrelated cities whose names share a prefix.
        public void Search(string text,List<Place> result)
        {
            result.Clear();
            string key=Place.Normalize(text);
            if(key.Length==0){if(string.IsNullOrWhiteSpace(text))result.AddRange(All);return;}
            var tokens=text.Split(new[]{' ','　',',','，','/'},StringSplitOptions.RemoveEmptyEntries);
            for(int t=0;t<tokens.Length;t++)tokens[t]=Place.Normalize(tokens[t]);
            var ranks=new List<Place>[6];
            string prefix="\n"+key,whole=prefix+"\n";
            foreach(var p in All)
            {
                int rank;
                if(p.Has(whole))rank=0;
                else if(p.City!=null && p.City.Has(whole))rank=1;
                else if(p.Has(prefix))rank=2;
                else if(p.Has(key))rank=3;
                else if(tokens.Length>1)
                {
                    bool ok=true;
                    foreach(var token in tokens)
                        if(!p.Has(token) && (p.City==null || !p.City.Has(token))){ok=false;break;}
                    if(!ok)continue;
                    rank=4;
                }
                else if(p.City!=null && p.City.Has(key))rank=5;
                else continue;
                if(ranks[rank]==null)ranks[rank]=new List<Place>();
                ranks[rank].Add(p);
            }
            foreach(var part in ranks)if(part!=null)result.AddRange(part);
        }
    }
}
