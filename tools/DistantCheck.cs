using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Test-only KSP adapters. Area itself and the mesh, bounds, renderer and texture
    // implementations run unmodified in a separate headless Unity editor process.
    sealed class CelestialBody {
        public Vector3 GetSurfaceNVector(double lat,double lon)=>new Vector3(0,1,(float)lat/100);
        public Vector3 GetWorldSurfacePosition(double lat,double lon,double height)=>Vector3.zero;
        public double GetLatitude(Vector3 position)=>0;
    }
    static class Planetarium { internal static double GetUniversalTime()=>0; }
    static class MigrationRoute { internal const double Day=86400,Days=365.2422; }
    internal sealed partial class Area {
        internal readonly RoadSpans RoadIndex;
        void RepairRoads(){}
    }
    sealed class GeologyScene {public bool Masks(int i)=>false;}
    sealed class VegetationBridge {
        public struct Site {
            public bool Enabled=>false;
            public float Radius=>0;
            public Vector3 Centre(CelestialBody body)=>Vector3.zero;
            public bool Excludes(Vector3 a,Vector3 b,float radius)=>false;
        }
    }
    static class TreeContacts {
        internal sealed class Clearings {
            internal bool Contains(Vector3 root)=>false;
        }
        public static float Range(bool lite)=>lite?45:85;
    }

    public static class DistantCheck {
        static string folder;
        static int tests,count,landmarks,nearTriangles,farTriangles;
        static void Check(bool ok,string why){
            if(!ok)throw new InvalidOperationException(why);
            tests++;
        }
        static Grid Tile(int x,int y,bool distant){
            var g=new Grid(x,y){Distant=distant};
            // A linear slope permits an exact comparison even when only the
            // far grid uses the flight scheduler's sparse terrain samples.
            for(int i=0;i<(distant?BuildingRange.CoarseCount:g.Heights.Length);i++){
                int sample=distant?BuildingRange.CoarseIndex(i):i;
                g.Heights[sample]=8+.25f*(sample%49)-.125f*(sample/49);
            }
            if(distant)BuildingRange.Interpolate(g.Heights);
            return g;
        }
        static District Build(Grid g,List<Feature> features){
            var district=new District(g);
            district.Build(features);
            if(g.Distant){
                Check(district.Mask==null && g.DeferredRoads==null && g.Lanes==null && g.Cover==null &&
                    g.Ortho==null && g.TreePoints==null && g.Lidar==null,g.Id+" retained layers");
                Check(district.Details.Triangles==0 && district.Roads.Triangles==0 &&
                    district.Lamps==0 && district.Routes==0 && district.Canopy.Count==0,g.Id+" distant detail");
                district.Flow.Step(.05f,Vector3.zero);
                Check(district.Flow.Drivers.Count==0,g.Id+" traffic");
            } else Check(district.Mask.Length==1024*1024,g.Id+" near grid missing");
            return district;
        }
        static Feature Box(float x,float y,string layer="building",bool inferred=false){
            var f=new Feature{Layer=layer,H=15,FromImage=inferred,StreamedRoof=inferred};
            f.Paths.Add(new List<Vector2>{
                new Vector2(x-8,y-10),new Vector2(x-8,y+10),new Vector2(x+8,y+10),new Vector2(x+8,y-10)});
            return f;
        }
        static District Synthetic(bool distant){
            var g=Tile(9000,8000,distant);
            var road=new Feature{Layer="transportation",Class="primary"};
            road.Paths.Add(new List<Vector2>{new Vector2(-240,0),new Vector2(240,0)});
            var water=Box(0,100,"water");
            var forest=Box(0,200,"landcover");forest.Class="forest";
            var f=new List<Feature>{road,water,forest,Box(140,100),Box(140,100,"building",true),
                Box(0,0,"building",true),Box(0,100,"building",true),Box(0,200,"building",true),
                Box(-140,100,"building",true)};
            var d=Build(g,f);
            Check(d.Count==2 && d.StreamedBuildings==1,"overlap, water, tree or road rejection");
            Check(distant || d.Routes>0,"near road construction");
            return d;
        }
        static District Custom(bool distant){
            var g=Tile(9000,8000,distant);
            string file=Path.Combine(Application.dataPath,"..","fixture.obj");
            File.WriteAllText(file,"v -2 0 -2\nv 2 0 -2\nv 0 0 2\nv 0 10 0\nf 1 2 4\nf 2 3 4\nf 3 1 4\nf 3 2 1\n");
            g.Sites=new[]{
                new PlacedSite{Id="fixture",Label="Model",Asset="obj",Path=file,
                    Lat=g.Lat,Lon=g.Lon,Level=true,Elevation=8,Radius=48},
                new PlacedSite{Id="plant",Asset="pine",Lat=g.Lat+.0001,Lon=g.Lon}
            };
            var d=Build(g,new List<Feature>{Box(0,0),Box(105,0)});
            Check(d.Count==1 && d.Special==1 && d.Pads.Triangles>0 && d.SiteError==null,
                "site, OBJ and pad "+d.SiteError);
            Check(distant || d.Canopy.Groups.SelectMany(group=>group.Items).Any(tree=>tree.Placed),
                "near placed tree");
            return d;
        }
        static District Seam(bool distant){
            var tokyo=Landmark.All.Single(m=>m.Id=="Tokyo");
            var g=Tile((int)Grid.TileX(tokyo.Lon)+1,(int)Grid.TileY(tokyo.Lat),distant);
            var p=g.Local(tokyo.Lat,tokyo.Lon);
            var d=Build(g,new List<Feature>{Box(p.x+72,p.y),Box(p.x+120,p.y+10)});
            Check(d.Count==1 && d.Housing.All.All(l=>l.Shell==null || l.Shell.Name!="Tokyo"),
                "seam reservation");
            return d;
        }
        static void Runtime(District d){
            d.Pads.Tri(Vector3.zero,Vector3.forward,Vector3.right,0x787878);
            var a=new Area(d,null,null,new CelestialBody());
            Check(a.Flags==null,d.G.Id+" GPU mask");
            var cone=new ViewCone();
            cone.Set(new Vector3(0,20,-4500),Quaternion.identity,Vector3.zero,45,1.778f,1);
            a.Visible(true,true,true,cone,false);
            var renderers=a.Root.GetComponentsInChildren<MeshRenderer>(true);
            foreach(var part in d.Structures){
                int before=renderers.Count(r=>r.enabled);
                a.Mark(part.LotId);
                a.Visible(true,true,true,cone,true);
                Check(renderers.Count(r=>r.enabled)<before,d.G.Id+" damage visibility");
                a.Repair();
                a.Visible(true,true,true,cone,false);
                Check(renderers.Count(r=>r.enabled)==before,d.G.Id+" repair visibility");
            }
            a.Visible(false,false,false,cone,false);
            var floor=a.Root.GetComponentInChildren<MeshCollider>(true);
            Check(a.Root.activeSelf && floor && floor.enabled && floor.gameObject.activeInHierarchy,d.G.Id+" map support");
            Check(renderers.All(r=>r.forceRenderingOff),d.G.Id+" map visibility");
            a.Visible(true,true,true,cone,false);
            Check(renderers.All(r=>!r.forceRenderingOff) && floor.enabled,d.G.Id+" map restore");
            var meshes=a.Root.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh).ToArray();
            Object.DestroyImmediate(a.Root);
            foreach(var mesh in meshes)Object.DestroyImmediate(mesh);
        }
        static int Geometry(District d){
            return d.Buildings.Triangles+d.Details.Triangles+d.Roads.Triangles+
                d.Structures.Sum(s=>d.G.Distant && s.Far.Triangles!=0 ? s.Far.Triangles : s.Near.Triangles+s.Glass.Triangles);
        }
        static void Compare(District near,District far){
            var id=near.G.Id;
            Check(near.Count==far.Count && near.Special==far.Special &&
                near.Housing.All.Count==far.Housing.All.Count,id+" parcel count");
            Check(near.Inferred==far.Inferred && near.Laser==far.Laser &&
                near.StreamedBuildings==far.StreamedBuildings,id+" inferred count");
            for(int i=0;i<near.Housing.All.Count;i++){
                var a=near.Housing.All[i];var b=far.Housing.All[i];
                Check(a.Stamp==b.Stamp && a.Id==b.Id,id+" damage key "+i);
                if(a.Shell!=null){
                    Check(b.Shell!=null && a.Shell.Name==b.Shell.Name && b.Shell.CollisionFaces.Length>0,id+" landmark shell");
                    Check((a.Centre-b.Centre).magnitude<Mathf.Max(10,(a.Max-a.Min).magnitude*.4f),id+" landmark alignment "+a.Shell.Name);
                }else Check(a.Min==b.Min && a.Max==b.Max && a.Top==b.Top && a.Floor==b.Floor,id+" height or foundation "+i);
            }
            count+=near.Count;landmarks+=near.Special;
            int n=Geometry(near),f=Geometry(far);
            nearTriangles+=n;farTriangles+=f;
            Debug.Log($"DistantCheck {id} buildings={far.Count} landmarks={far.Special} inferred={far.Inferred} LiDAR={far.Laser} triangles={n}->{f}");
            Runtime(far);
        }
        static District Read(int x,int y,bool far,bool historic,bool cached){
            var grid=Tile(x,y,far);
            grid.Historic=historic;
            grid.ReadLidar(folder);
            if(far)Check(grid.TreePoints==null && grid.Ortho==null,"unnecessary eager layer");
            var source=File.ReadAllBytes(Path.Combine(folder,"Atlas",grid.Id+".rcz"));
            var features=Map.Read(source,grid);
            if(cached){
                // The stream appends proposals after Map.Read returns, including
                // tiles that had no bundled image data in the first place.
                for(int z=-360;z<=360;z+=48)for(int i=-360;i<=360;i+=48)
                    features.Add(Box(i,z,"building",true));
            }
            return Build(grid,features);
        }
        static void Test(int x,int y,bool historic=false,bool cached=false){
            Compare(Read(x,y,false,historic,cached),Read(x,y,true,historic,cached));
        }
        static void SatelliteForestAndParking(){
            var grid=Tile(4520,6836,true);
            grid.ForestBackdrop=true;
            grid.Cover=new byte[256*256];
            for(int y=0;y<256;y++)for(int x=0;x<256;x++)
                grid.Cover[y*256+x]=x<84?(byte)10:x<166?(byte)80:(byte)40;
            var forest=Build(grid,new List<Feature>());
            Check(forest.Backdrop!=null && forest.Backdrop.Count>=300 &&
                forest.Backdrop.Count<=1800,"bounded satellite crown coverage");
            foreach(var group in forest.Backdrop.Groups)foreach(var stand in group.Items)
                Check(stand.Centre.x<-grid.Size*.16f,"forest leaked onto a lake or crop field");
            var shore=Tile(4520,6836,false);
            shore.ForestBackdrop=shore.Parking=true;
            Feature Polygon(string layer,string kind,float x,float y,float w,float h){
                var f=new Feature{Layer=layer,Class=kind,Type=3};
                f.Paths.Add(new List<Vector2>{new Vector2(x,y),new Vector2(x,y+h),
                    new Vector2(x+w,y+h),new Vector2(x+w,y)});
                return f;
            }
            var map=new List<Feature>{Polygon("landuse","parking",-120,-60,120,86),
                Polygon("water","lake",60,-48,100,90),Box(-62,-12)};
            var district=Build(shore,map);
            Check(district.ParkedCars!=null && district.ParkedCars.Count>35 &&
                district.ParkedCars.Count<=144,"stable parking slot population");
            Check(district.Understory!=null && district.Understory.Count>8,"bankside plants");
            foreach(var car in district.ParkedCars){
                Vector2 p=new Vector2(car.Position.x,car.Position.z);
                Check(p.x>-120 && p.x<0 && p.y>-60 && p.y<26 &&
                    (Mathf.Abs(p.x+62)>8 || Mathf.Abs(p.y+12)>10),"car outside clear parking");
            }
            foreach(var patch in district.Understory)
                Check((district.Zone(new Vector2(patch.Position.x,patch.Position.z))&District.Water)==0,"wet plant root");
            var florida=Tile(4520,6836,true);
            florida.ForestBackdrop=true;
            florida.ReadLidar(folder);
            var actual=Build(florida,Map.Read(File.ReadAllBytes(Path.Combine(folder,"Atlas",florida.Id+".rcz")),florida));
            Check(actual.Backdrop!=null && actual.Backdrop.Count>50,"Kennedy satellite crown coverage");
            Debug.Log($"DistantCheck Kennedy crowns={actual.Backdrop.Count} parking fixture cars={district.ParkedCars.Count} bank plants={district.Understory.Count}");
        }
        public static void Run(){
            folder=File.ReadAllText(Path.Combine(Application.dataPath,"..","data.txt"));
            Compare(Build(Tile(9000,8000,false),new List<Feature>()),Build(Tile(9000,8000,true),new List<Feature>()));
            Compare(Synthetic(false),Synthetic(true));
            SatelliteForestAndParking();
            Compare(Custom(false),Custom(true));
            Compare(Seam(false),Seam(true));
            var seen=new HashSet<string>();
            foreach(string name in new[]{"Shanghai","ESB","BrooklynBridge","Apple","White","Tokyo","Eiffel","Burj","Colosseum"}){
                var site=Landmark.All.Single(m=>m.Id==name);
                var g=new Grid((int)Grid.TileX(site.Lon),(int)Grid.TileY(site.Lat));
                if(seen.Add(g.Id))Test(g.X,g.Y);
            }
            Test(4823,6160,true);
            Test(4823,6160,false,true);
            Test(8186,5448);
            Test(10703,7009,false,true);
            Test(2621,6331,false,true);
            Check(farTriangles<nearTriangles && landmarks>0 && count>0,"geometry budget");
            Debug.Log($"DistantCheck PASS checks={tests} buildings={count} landmarks={landmarks} triangles={nearTriangles}->{farTriangles}");
        }
    }
}
