using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    internal static class ForestChecks {
        static void Check(bool ok,string hint){if(!ok)throw new Exception("Forest: "+hint);}
        static Grid Tile(float h=80){
            var g=new Grid(5364,8304);
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=h;
            return g;
        }
        static Feature Strip(string layer,string kind,float left,float right){
            var f=new Feature{Layer=layer,Class=kind,Type=3};
            f.Paths.Add(new List<Vector2>{new Vector2(left,-1300),new Vector2(left,1300),
                new Vector2(right,1300),new Vector2(right,-1300)});
            return f;
        }
        static District Build(Grid g,List<Feature> map){
            var d=new District(g);
            d.Build(map);
            return d;
        }
        static District Rural(byte value,bool lite=false){
            var g=Tile();
            g.SparseHabitat=lite;
            var road=new Feature{Layer="transportation",Class="secondary",Type=2};
            road.Paths.Add(new List<Vector2>{new Vector2(-1300,0),new Vector2(1300,0)});
            var map=new List<Feature>{road,Strip("park","national_park",-1300,1300),
                Strip("landcover","wood",-1200,-900),Strip("landcover","meadow",-850,-600),
                Strip("water","river",600,850)};
            Check(RuralForest.Background(g,map),"rural eligibility");
            var book=new PlaceBook();
            book.All.Add(new Place(45,50,"control",""));
            var window=new TreeCoverMap.Window{Codes=Enumerable.Repeat(value,9).ToArray()};
            RuralForest.Attach(g,book,1,window);
            Check(g.MixedForest,"missing measured background");
            g.Clearances=new List<Grid.Clearance>{new Grid.Clearance(new Vector2(0,-1300),new Vector2(0,1300),100)};
            var d=Build(g,map);
            int wood=0;
            foreach(var tree in d.Plants){
                var p=tree.Position;
                Check(Math.Abs(p.x)>47 && Math.Abs(p.z)>5,"road or runway");
                Check(p.x<602 || p.x>848,"water");
                Check(p.x< -848 || p.x> -602,"open grass");
                if(p.x< -898)wood++;
                else Check(value!=0 && value!=254 && value!=255,"bare, marine or unknown background");
            }
            Check(wood>0,"mapped woodland lost");
            return d;
        }
        internal static void Run(string data){
            var climate=new ClimateMap(Path.Combine(data,"climate.rcc"));
            var g=Tile();
            var samples=climate.TreeCover.Value.ForTile(g.X,g.Y,Grid.N);
            Check(samples.At(128).Percent(128)>0,"bundled canopy sample");
            var book=new PlaceBook();
            book.All.Add(new Place(g.Lat,g.Lon,"local town",""));
            RuralForest.Attach(g,book,climate.Zone(g.X,g.Y),samples);
            Check(!g.MixedForest,"town reservation");
            foreach(var kind in new[]{"runway","aerodrome","parking","residential","farmland"})
                Check(!RuralForest.Background(g,new List<Feature>{Strip("landuse",kind,-200,200)}),kind);

            var bare=Rural(0);
            var sparse=Rural(23);
            var dense=Rural(89);
            Check(sparse.Plants.Count>bare.Plants.Count && dense.Plants.Count>sparse.Plants.Count,"measured ordering");
            Check(Rural(23).Plants.SequenceEqual(sparse.Plants),"repeatability");
            Check(Rural(89,true).Plants.Count<=92*92,"light budget");
            Rural(254);Rural(255);

            var wood=new List<Feature>{Strip("landcover","forest",-1300,1300)};
            Check(Build(Tile(0),wood).Plants.Count==0 && Build(Tile(3500),wood).Plants.Count==0,"terrain limits");
            var slope=Tile();
            for(int i=0;i<slope.Heights.Length;i++)slope.Heights[i]+=i%(Grid.Steps+1)*slope.Size/Grid.Steps;
            Check(Build(slope,wood).Plants.All(t=>t.Position.x>slope.Size*.5f-6),"steep terrain");
            var park=Tile();
            park.TreePoints=new byte[]{0,128,0,128,0,50};
            var surveyed=Build(park,new List<Feature>{Strip("park","park",-350,350)});
            Check(surveyed.Registered==1 && surveyed.Plants.Count>1 &&
                surveyed.Plants.All(t=>Math.Abs(t.Position.x)<353),"park and municipal inventory");
            var partial=Tile();
            partial.Cover=new byte[65536];
            partial.Ortho=new byte[1024*1024];
            for(int i=0;i<65536;i++)if((i&255)<128)partial.Cover[i]=30;
            for(int i=0;i<partial.Ortho.Length;i++)if((i&1023)>767)partial.Ortho[i]=2;
            var filled=Build(partial,wood);
            Check(filled.Plants.Count>0 && filled.Plants.All(t=>t.Position.x>=0 && t.Position.x<partial.Size/4),
                "unknown cells or imagery priority");
            var atlas=new Grid(4825,6158);
            atlas.ReadLidar(data);
            Check(atlas.Cover!=null && atlas.TreePoints!=null && !RuralForest.Background(atlas,wood),
                "bundled inventory and cover precedence");
            Console.WriteLine("PASS forest, stems at 0/23/89% cover: "+bare.Plants.Count+"/"+sparse.Plants.Count+"/"+dense.Plants.Count);
        }
    }
}
