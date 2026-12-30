using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using Section=ReCivil.GreatWall.Section;

namespace ReCivil {
    // This stream follows the vessel independently of atlas residency.
    internal sealed class GreatWallScene : IDisposable {
        sealed class Piece {
            public GameObject Root;
            public Mesh Mesh;
            public bool Near,MapHidden;
            public void Release(){
                if(Root)Object.Destroy(Root);
                if(Mesh)Object.Destroy(Mesh);
            }
        }
        struct Candidate {
            public Section Section;
            public float Distance2;
        }
        readonly Dictionary<Section,Piece> visible=new Dictionary<Section,Piece>();
        readonly List<Candidate> targets=new List<Candidate>();
        readonly List<Section> remove=new List<Section>();
        readonly HashSet<Section> selected=new HashSet<Section>();
        List<Section> all;
        float refresh;
        double lastLat,lastLon;
        bool wasLite,parked;
        internal void Park(){
            if(parked)return;
            parked=true;
            foreach(var piece in visible.Values){
                if(!piece.Root || !piece.Root.activeSelf)continue;
                piece.MapHidden=true;
                piece.Root.SetActive(false);
            }
        }
        public void Load(string folder){
            Dispose();
            string file=Path.Combine(folder,"great-wall.tsv");
            if(File.Exists(file))all=GreatWall.Read(file);
        }
        public void Protect(Grid g){
            if(all==null || !GreatWall.InRegion(g.Lat,g.Lon))return;
            var corner=Vector2.one*(g.Size*.5f);
            double radius=g.Size*.72+245;
            foreach(var section in all){
                if(section.Distance2(g.Lat,g.Lon)>radius*radius)continue;
                var path=section.Path;
                var a=g.Local(path[0].Lat,path[0].Lon);
                for(int i=1;i<path.Length;i++){
                    var b=g.Local(path[i].Lat,path[i].Lon);
                    var axis=(b-a).normalized;
                    bool tower=path[i-1].Tower || path[i].Tower;
                    var zone=new Grid.Clearance(a-axis*(path[i-1].Tower?9:1),b+axis*(path[i].Tower?9:1),tower?18:10);
                    if(zone.Overlaps(-corner,corner)){
                        if(g.Clearances==null)g.Clearances=new List<Grid.Clearance>();
                        g.Clearances.Add(zone);
                    }
                    a=b;
                }
            }
        }
        void Select(double lat,double lon,bool lite){
            lastLat=lat;lastLon=lon;wasLite=lite;
            refresh=Time.realtimeSinceStartup+.55f;
            targets.Clear();selected.Clear();remove.Clear();
            float radius=lite?3200:5500;
            foreach(var s in all){
                float d=s.Distance2(lat,lon);
                if(d<=radius*radius)targets.Add(new Candidate{Section=s,Distance2=d});
            }
            targets.Sort((a,b)=>a.Distance2.CompareTo(b.Distance2));
            int max=lite?38:72;
            if(targets.Count>max)targets.RemoveRange(max,targets.Count-max);
            foreach(var c in targets)selected.Add(c.Section);
            foreach(var pair in visible)if(!selected.Contains(pair.Key))remove.Add(pair.Key);
            foreach(var s in remove){visible[s].Release();visible.Remove(s);}
        }
        static bool Sample(Section s,CelestialBody earth,int budget){
            foreach(var k in s.Path){
                if(!float.IsNaN(k.Elevation))continue;
                if(budget--<=0)return false;
                var across=k.Right*(float)(2.68/GreatWall.Metres);
                double dy=across.y,dx=across.x/Math.Cos(k.Lat*Grid.Rad);
                double mid=earth.TerrainAltitude(k.Lat,k.Lon,true);
                double left=earth.TerrainAltitude(k.Lat-dy,k.Lon-dx,true);
                double right=earth.TerrainAltitude(k.Lat+dy,k.Lon+dx,true);
                double value=Math.Max(mid,Math.Max(left,right));
                if(!(Math.Abs(value)<20000))return false;
                k.Elevation=(float)value;
            }
            return true;
        }
        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,float precision=1){
            if(all==null || !active || !earth || !material || !GreatWall.InRegion(lat,lon)){
                if(parked || visible.Count!=0 || targets.Count!=0)Clear();
                return;
            }
            if(parked || wasLite!=lite || Time.realtimeSinceStartup>=refresh ||
              Math.Abs(lastLat-lat)>.006 || Math.Abs(lastLon-lon)>.008)Select(lat,lon,lite);
            parked=false;
            foreach(var t in targets){
                var s=t.Section;
                visible.TryGetValue(s,out Piece old);
                float range=((lite?345:775)+(old!=null && old.Near?145:0))*(.14f+.86f*precision);
                bool near=t.Distance2<range*range;
                if(old!=null && old.Near==near)continue;
                if(!Sample(s,earth,lite?6:11))break;
                var piece=new Piece{Near=near};
                try{
                    piece.Mesh=s.MeshData(near).Upload("Great Wall");
                    piece.Root=new GameObject("ReCivil Great Wall",typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                    piece.Root.GetComponent<MeshFilter>().sharedMesh=piece.Mesh;
                    var renderer=piece.Root.GetComponent<MeshRenderer>();
                    renderer.sharedMaterial=material;
                    renderer.shadowCastingMode=near?ShadowCastingMode.On:ShadowCastingMode.Off;
                    visible[s]=piece;
                    old?.Release();
                }catch{piece.Release();throw;}
                break;
            }
            foreach(var pair in visible){
                var s=pair.Key;
                var up=earth.GetSurfaceNVector(s.Lat,s.Lon);
                var north=earth.GetSurfaceNVector(s.Lat+.001,s.Lon)-up;
                pair.Value.Root.transform.SetPositionAndRotation((Vector3)earth.GetWorldSurfacePosition(s.Lat,s.Lon,0),
                    Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
                if(pair.Value.MapHidden){
                    pair.Value.MapHidden=false;
                    pair.Value.Root.SetActive(true);
                }
            }
        }
        void Clear(){
            foreach(var p in visible.Values)p.Release();
            visible.Clear();targets.Clear();selected.Clear();remove.Clear();refresh=0;parked=false;
        }
        public void Dispose(){Clear();all=null;}
    }
}
