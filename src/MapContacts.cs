using System;
using System.Collections.Generic;

namespace ReCivil {
    internal sealed partial class BuildingContacts {
        // In map view visual districts keep their last flight transform. Reject
        // remote candidates in geographic coordinates before reading that transform.
        // A streamed airport or launch facility owns a separate terrain frame.
        internal readonly struct Window {
            readonly double lat,lon,cos;
            public Window(double latitude,double longitude){
                lat=latitude;lon=longitude;cos=Math.Cos(latitude*Grid.Rad);
            }
            const double Margin=.002;
            public bool Covers(Window other){
                return Math.Abs(lat-other.lat)<=Margin &&
                       Math.Abs(Math.IEEERemainder(lon-other.lon,360))<=Margin;
            }
            public bool MayReach(Grid g,double reach,bool expanded=false){
                // Reach bounds each horizontal axis. On the near hemisphere the
                // chord is at most sqrt(2) times the tangent displacement, so
                // 2 * reach covers the square. The chord lower bound follows
                // from sin(d/2) >= d/pi. Use a radius below the lowest Sol
                // terrain, plus slack for float transforms and surveyed volumes.
                // Expand both angular bounds by the maximum displacement. Cosine
                // changes by at most the change of latitude in radians.
                double limit=2*(reach+32)+(expanded?Margin*70000:0);
                if(Math.Abs(g.Lat-lat)*70000>limit)return false;
                double d=Math.Abs(Math.IEEERemainder(g.Lon-lon,360));
                return !(d*70000*Math.Min(expanded?cos-Margin*Grid.Rad:cos,g.Cos)>limit);
            }
        }

        // Keep the outer selection until the vessel leaves a small rectangle.
        // Attach/detach also invalidates it, including equal-count replacements.
        // The exact test, active state and lot queries still run at every refresh.
        readonly List<Area> vicinity=new List<Area>();
        Window anchor;
        Destruction source;
        int revision;
        internal void ForgetWindow(){
            source=null;vicinity.Clear();
        }
        internal List<Area> NearbyAreas(Destruction areas,Window window){
            if(source==areas && revision==areas.AreaRevision && anchor.Covers(window))return vicinity;
            ForgetWindow();
            for(int i=0;i<areas.AreaCount;i++){
                var a=areas.At(i);
                if(a.IsFacility || window.MayReach(a.G,a.Housing.Reach+Range,true))vicinity.Add(a);
            }
            anchor=window;revision=areas.AreaRevision;source=areas;
            return vicinity;
        }

        readonly HashSet<Area> followed=new HashSet<Area>();
        public void Follow(CelestialBody body){
            // No tile scan. Live is capped by the regular collider budget.
            foreach(var face in live.Values){
                if(!face)continue;
                var area=face.Owner;
                if(area==null || area.IsFacility || area.HasPlatform || !area.Root || !followed.Add(area))continue;
                area.Rebase(body);
            }
            followed.Clear();
        }
    }
}
