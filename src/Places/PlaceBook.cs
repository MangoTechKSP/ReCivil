using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

namespace ReCivil
{
    internal enum DestinationCategory { All, Buildings, Cities, Airports, Pads, Migration, Nature }
    internal delegate void DestinationPosition(double ut,out double lat,out double lon);

    internal sealed class Place
    {
        public readonly double Lat,Lon;
        public readonly string Name,Region,CoordinatesText;
        public readonly Place City;
        internal string LaunchCode;
        internal bool Rocket,ModelReference;
        internal DestinationCategory Category;
        internal string DestinationId;
        internal DestinationPosition Dynamic;
        internal void CoordinatesAt(double ut,out double lat,out double lon)
        {
            if(Dynamic!=null && !double.IsNaN(ut) && !double.IsInfinity(ut))Dynamic(ut,out lat,out lon);
            else {lat=Lat;lon=Lon;}
        }
        public int Landmarks {get;internal set;}
        readonly string keys;
        readonly Dictionary<string,string> names;

        public Place(double lat,double lon,string name,string region,Place city=null,string[] fields=null)
        {
            Lat=lat;Lon=lon;Name=name;Region=region;City=city;
            CoordinatesText=lat.ToString("F5",CultureInfo.InvariantCulture)+"   "+lon.ToString("F5",CultureInfo.InvariantCulture);
            Category=city==null?DestinationCategory.Cities:DestinationCategory.Buildings;
            DestinationId=region+"|"+name+"|"+CoordinatesText;
            if(fields==null){keys="\n"+Normalize(name)+"\n";return;}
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
        // An overlay may add aliases and resolve a model anchor. The survey and
        // its city references stay immutable for the separate habitat lookup.
        internal Place(Place source,Place model)
        {
            Lat=model.Lat;Lon=model.Lon;CoordinatesText=model.CoordinatesText;
            Name=source.Name;Region=model.Region;City=source.City??model.City;
            Category=model.Category;DestinationId=model.DestinationId;ModelReference=model.ModelReference;
            keys=source.keys+model.keys;
            names=new Dictionary<string,string>(StringComparer.Ordinal);
            if(source.names!=null)foreach(var p in source.names)names[p.Key]=p.Value;
            if(model.names!=null)foreach(var p in model.names)names[p.Key]=p.Value;
        }
        internal bool SameSight(Place other)
        {
            double dy=Math.Abs(Lat-other.Lat),dx=Math.Abs(Lon-other.Lon);
            if(dy>.00065 || dx>.00085)return false;
            if(dy<.00000051 && dx<.00000051)return true;
            foreach(var key in keys.Split('\n'))
                if(key.Length>=2 && other.Has("\n"+key+"\n"))return true;
            return false;
        }
        public string Display(string code)
        {
            if(names==null || string.IsNullOrEmpty(code))return Name;
            if(names.TryGetValue(code,out var title))return title;
            code=code.Trim().ToLowerInvariant().Replace('_','-');
            if(code.StartsWith("zh",StringComparison.Ordinal))code=code.Contains("hant")||code=="zh-hk"||code=="zh-mo"?"zh-tw":"zh-cn";
            int i=code.IndexOf('-');
            if(names.TryGetValue(code,out title) || i>0 && names.TryGetValue(code.Substring(0,i),out title))return title;
            string prefix=(i>0?code.Substring(0,i):code)+"-";
            foreach(var pair in names)
                if(pair.Key.StartsWith(prefix,StringComparison.Ordinal))return pair.Value;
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
            if(string.IsNullOrEmpty(text))return "";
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
                // Places.targets concatenates towns first, then Sights.tsv.
                // The first sight is city-linked. Later sights can be standalone.
                bool sights=false;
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
                    if(city!=null){city.Landmarks++;sights=true;}
                    if(sights)row.Category=DestinationCategory.Buildings;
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
            Filter(text,DestinationCategory.All,result);
        }
        internal void Filter(string text,DestinationCategory category,List<Place> result)
        {
            result.Clear();
            string key=Place.Normalize(text);
            if(key.Length==0){
                if(!string.IsNullOrWhiteSpace(text))return;
                if(category==DestinationCategory.All)result.AddRange(All);
                else foreach(var row in All)if(row.Category==category)result.Add(row);
                return;
            }
            var tokens=text.Split(new[]{' ','　',',','，','/'},StringSplitOptions.RemoveEmptyEntries);
            for(int t=0;t<tokens.Length;t++)tokens[t]=Place.Normalize(tokens[t]);
            var ranks=new List<Place>[6];
            string prefix="\n"+key,whole=prefix+"\n";
            foreach(var p in All)
            {
                if(category!=DestinationCategory.All && category!=p.Category)continue;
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
