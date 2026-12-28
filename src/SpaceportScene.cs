using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // A small independent layer. Nearby pads share one material and each owns
    // just one mesh. Their transforms follow the floating origin on every frame.
    internal sealed class SpaceportScene : IDisposable {
        sealed class Site {
            internal Mesh Mesh;
            internal GameObject Root;
            internal bool Close;
            internal double Ground;
            internal void Release(){
                if(Root)Object.Destroy(Root);
                if(Mesh)Object.Destroy(Mesh);
            }
        }
        readonly Dictionary<RocketPad,Site> showing=new Dictionary<RocketPad,Site>();
        float refresh;
        double lastLat,lastLon;
        bool wasLite;
        internal static void Protect(Grid grid,HashSet<string> launch){
            foreach(var pad in RocketPad.All){
                if(pad.Family==PadFamily.Starship || Math.Abs(grid.Lat-pad.MountLat)>.04 ||
                    Math.Abs(grid.Lon-pad.MountLon)>.06)continue;
                if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
                var centre=grid.Local(pad.MountLat,pad.MountLon);
                float half=pad.Family==PadFamily.Electron?24:pad.Family==PadFamily.Artemis?74:
                    pad.Family==PadFamily.Atlas || pad.Family==PadFamily.Falcon?46:70;
                float length=half==70?91:half;
                grid.Clearances.Add(new Grid.Clearance(centre-Vector2.up*length,centre+Vector2.up*length,half*2));
                if(launch!=null && launch.Contains(pad.Id)){
                    var ground=grid.Local(pad.Lat,pad.Lon);
                    grid.Clearances.Add(new Grid.Clearance(ground-Vector2.up*23,ground+Vector2.up*23,46));
                }
            }
        }
        internal void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,float precision=1){
            if(!active || !earth || !material){
                if(showing.Count!=0)Dispose();
                return;
            }
            float now=Time.realtimeSinceStartup;
            if(now>=refresh || wasLite!=lite || Math.Abs(lastLat-lat)>.004 || Math.Abs(lastLon-lon)>.007){
                lastLat=lat;lastLon=lon;wasLite=lite;refresh=now+.4f;
                double scale=111195*Math.Cos(lat*Grid.Rad);
                bool built=false;
                foreach(var pad in RocketPad.All){
                    if(pad.Family==PadFamily.Starship)continue;
                    showing.TryGetValue(pad,out var previous);
                    double east=scale*Runway.Delta(lon-pad.MountLon),north=111195*(lat-pad.MountLat);
                    double dist=east*east+north*north;
                    double outer=(lite?6000:13500)+(previous!=null?650:0);
                    if(dist>outer*outer){
                        if(previous!=null){previous.Release();showing.Remove(pad);}
                        continue;
                    }
                    double inner=((lite?610:1600)+(previous!=null && previous.Close?180:0))*(.15+.85*precision);
                    bool close=dist<inner*inner;
                    if((previous!=null && previous.Close==close) || built)continue;
                    double ground=previous!=null?previous.Ground:earth.TerrainAltitude(pad.MountLat,pad.MountLon,true);
                    if(!(ground>=0 && ground<8500))continue;
                    var site=new Site{Close=close,Ground=ground};
                    try{
                        site.Mesh=PadArt.Build(pad.Family,pad.Id,!close).Upload(pad.Name);
                        site.Root=new GameObject("ReCivil "+pad.Id,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                        site.Root.GetComponent<MeshFilter>().sharedMesh=site.Mesh;
                        var renderer=site.Root.GetComponent<MeshRenderer>();
                        renderer.sharedMaterial=material;
                        renderer.shadowCastingMode=close?ShadowCastingMode.On:ShadowCastingMode.Off;
                        showing[pad]=site;
                        previous?.Release();built=true;
                    }catch{site.Release();throw;}
                }
            }
            foreach(var pair in showing){
                var pad=pair.Key;
                var up=earth.GetSurfaceNVector(pad.MountLat,pad.MountLon);
                var north=earth.GetSurfaceNVector(pad.MountLat+.001,pad.MountLon)-up;
                pair.Value.Root.transform.SetPositionAndRotation(
                    (Vector3)earth.GetWorldSurfacePosition(pad.MountLat,pad.MountLon,pair.Value.Ground+.12),
                    Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
            }
        }
        public void Dispose(){
            foreach(var site in showing.Values)site.Release();
            showing.Clear();refresh=0;
        }
    }
}
