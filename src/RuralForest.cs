using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ReCivil {
    // Only for otherwise unclassified, nonempty near tiles outside migration routes.
    // Keep every vector feature so District still masks trails and water normally.
    internal static class RuralForest {
        internal static bool Background(Grid g,List<Feature> map){
            if(g.Distant || g.Cover!=null || g.Ortho!=null || g.TreePoints!=null || g.Lidar!=null ||
               g.Vision!=null || g.Lanes!=null || g.Sites!=null || g.Beds!=null || g.NearBridge ||
               g.Clearances!=null || g.RouteExclusions!=null || g.TerminalPlots!=null ||
               g.DeckDatums!=null || g.FloorSources!=null || g.BridgeSources!=null)return false;
            if(map==null || map.Count==0)return false;
            foreach(var f in map){
                if(f==null || f.Hide || f.Survey || f.FromImage || f.StreamedRoof ||
                   f.Level!=0 || f.Bridge!="" || f.Oneway!=0)return false;
                switch(f.Layer){
                    case "transportation":
                        if(f.Type!=2 || (f.Class!="path" && f.Class!="track"))return false;
                        if(f.Sub!="" && f.Sub!=f.Class && !(f.Class=="path" && f.Sub=="bridleway"))return false;
                        break;
                    case "water":
                        if(f.Type!=3 || f.Sub!="" || (f.Class!="lake" && f.Class!="pond" &&
                           f.Class!="river" && f.Class!="reservoir" && f.Class!="water"))return false;
                        break;
                    case "park":
                        if(f.Type!=3 || f.Sub!="" || (f.Class!="park" && f.Class!="nature_reserve" &&
                           f.Class!="national_park" && f.Class!="protected_area"))return false;
                        break;
                    default:return false;
                }
            }
            // Source attaches the global rules array to every tile.
            if(g.Rules!=null)foreach(var rule in g.Rules){
                var p=g.Local(rule.Lat,rule.Lon);
                if(Math.Max(Math.Abs(p.x),Math.Abs(p.y))<=g.Size*.5f+rule.Radius)return false;
            }
            foreach(var mark in Landmark.Around(g))return false;
            return true;
        }

        // The tile spans less than one reduced PTC cell. Reject any unknown or
        // marine input, then check its interpolated extent, including the edges.
        internal static bool Predominant(TreeCoverMap.Window window){
            if(window.Codes==null || window.Codes.Length!=9)return false;
            foreach(byte value in window.Codes)if(value>100)return false;
            int sum=0;
            for(int j=0;j<5;j++){
                var row=window.At((j*255+2)/4);
                for(int i=0;i<5;i++){
                    int cover=row.Percent((i*255+2)/4);
                    if(cover<50)return false;
                    sum+=cover;
                }
            }
            return sum>=25*70;
        }

        internal static async Task TryFill(Grid g,Lazy<ClimateMap> lookup){
            try{
                var climate=lookup.Value;
                byte zone=climate?.Zone(g.X,g.Y)??0;
                if(zone==0 || zone>=29 || Wilderness.Arid(zone))return;
                var canopy=climate.TreeCover.Value;
                if(canopy==null || !Predominant(canopy.ForTile(g.X,g.Y,Grid.N)))return;
                var book=await PlaceBook.Offline.Value.ConfigureAwait(false);
                if(book==null || book.All.Count==0 || !Habitats.Rural(g,book))return;
                g.TreeCover=climate.TreeCover;
                g.Climate=zone;
            }
            // Optional local data must never invalidate a successful vector read.
            catch(IOException){}
            catch(InvalidDataException){}
            catch(UnauthorizedAccessException){}
            catch(ArgumentException){}
        }
    }
}
