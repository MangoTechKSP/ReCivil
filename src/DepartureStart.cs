using System;
using System.Collections.Generic;

namespace ReCivil {
    // A site is identified by airport and direction, independently of the
    // language, preview cursor, sort order, bookmarks and previous versions.
    internal sealed class DepartureStart {
        internal readonly Runway Strip;
        internal readonly bool Reverse,Apron;
        internal readonly string Key;
        internal DepartureStart(Runway strip,bool reverse,bool apron){
            Strip=strip;Reverse=reverse;Apron=apron;
            Key="ReCivil "+strip.Code+" "+(apron?"Apron":"RWY "+(reverse?strip.High:strip.Low));
        }
        internal static List<DepartureStart> Selected(IEnumerable<Runway> catalogue,HashSet<string> enabled,
                                                        HashSet<string> aprons,bool allowApron){
            var result=new List<DepartureStart>();
            if(enabled.Count==0)return result;
            var keys=new HashSet<string>(StringComparer.Ordinal);
            foreach(var strip in catalogue){
                if(!enabled.Contains(strip.Code))continue;
                void Add(bool high,bool ramp){
                    var site=new DepartureStart(strip,high,ramp);
                    if(!keys.Add(site.Key))throw new InvalidOperationException("Duplicate launch direction "+site.Key);
                    result.Add(site);
                }
                Add(false,false);Add(true,false);
                if(allowApron && strip.Primary && aprons.Contains(strip.Code) && !strip.ApronObstructed)Add(false,true);
            }
            return result;
        }
    }
}
