using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ReCivil {
    internal sealed class ApproachLights {
        readonly Dictionary<string,PapiGuide> guides=new Dictionary<string,PapiGuide>(StringComparer.Ordinal);
        internal ApproachLights(string folder){
            foreach(string line in File.ReadLines(Path.Combine(folder,"papi.tsv"))){
                if(string.IsNullOrWhiteSpace(line))continue;
                var p=line.Split('\t');
                if(p.Length!=5 || p[0].Length<2 || p[1].Length<1 ||
                    !(p[2]=="other" || p[2]=="4L" || p[2]=="4R" || p[2]=="2L" || p[2]=="2R" || p[2]=="4B"))
                    throw new InvalidDataException("Invalid approach light record");
                var value=new PapiGuide{
                    Count=p[2]=="other"?0:p[2][0]-'0',
                    Side=p[2]=="other"?'-':p[2][1],
                    Degrees=float.Parse(p[3],NumberStyles.Float,CultureInfo.InvariantCulture),
                    Station=float.Parse(p[4],NumberStyles.Float,CultureInfo.InvariantCulture)};
                if(!(value.Degrees>=1.75f && value.Degrees<=9 && value.Station>=35 && value.Station<=900))
                    throw new InvalidDataException("Invalid approach light dimensions");
                guides.Add(p[0]+"/"+p[1],value);
            }
        }
        internal int Count=>guides.Count;
        internal PapiGuide Find(string code,string end){
            guides.TryGetValue(code+"/"+end,out var guide);
            return guide;
        }
    }
}
