using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Optional companion to the Mirage night-emission shader patch. Never
    // replace a terrain material or change its texture/lighting settings.
    internal sealed class MirageLights:IDisposable {
        static readonly int Centre=Shader.PropertyToID("_ReCivilCentre");
        static readonly int East=Shader.PropertyToID("_ReCivilEast");
        static readonly int North=Shader.PropertyToID("_ReCivilNorth");
        static readonly int Mask=Shader.PropertyToID("_ReCivilCoverage");

        struct DistrictData {
            public Grid Grid;
            public Housing Houses;
            public HashSet<int> Ruins;
            public bool Matches(Area area){
                if(Houses!=area.Housing)return false;
                if(Ruins==null)return area.Destroyed.Count==0;
                if(Ruins.Count!=area.Destroyed.Count)return false;
                // Both are integer sets. Keep the enumerator unboxed on the flight thread.
                foreach(int id in Ruins)if(!area.Destroyed.Contains(id))return false;
                return true;
            }
        }
        sealed class Snapshot {
            // A 25 km view plus the outer tile and its projecting structures.
            const double FocusDegrees=.27;
            readonly DistrictData[] data;
            readonly bool blocks;
            readonly double lat,lon,metres;
            readonly int size;
            readonly int tileX,tileY;
            readonly bool split;
            public static Snapshot Capture(List<Area> areas,bool blocks,double focusLat,double focusLon) {
                // Forest, road-only and out-of-focus areas may be the entire scene.
                // Allocate snapshot storage only after finding a contributing district.
                List<DistrictData> list=null;
                bool split=false;
                // Unwrap longitude about the camera, including long lenses whose
                // focus can be many kilometres from the vessel.
                double south=90,north=-90,west=180,east=-180;
                foreach(var a in areas) {
                    var g=a.G;
                    if(a.Housing.All.Count==0 || (!blocks && a.Landmarks==0))continue;
                    double d=g.Lon-focusLon;
                    d-=360*Math.Round(d/360);
                    if(Math.Abs(g.Lat-focusLat)>FocusDegrees || Math.Abs(d*g.Cos)>FocusDegrees){
                        // Never dilute street-scale coverage to span an ocean.
                        split=true;continue;
                    }
                    south=Math.Min(south,g.Lat);north=Math.Max(north,g.Lat);
                    west=Math.Min(west,d);east=Math.Max(east,d);
                    if(list==null)list=new List<DistrictData>(areas.Count);
                    list.Add(new DistrictData{Grid=g,Houses=a.Housing,
                        Ruins=a.Destroyed.Count==0?null:new HashSet<int>(a.Destroyed)});
                }
                if(list==null)return null;
                return new Snapshot(list.ToArray(),blocks,split,focusLat,focusLon,.5*(north+south),focusLon+.5*(east+west));
            }
            Snapshot(DistrictData[] districts,bool ordinary,bool partial,double focusLat,double focusLon,double latitude,double longitude){
                data=districts;blocks=ordinary;split=partial;lat=latitude;lon=longitude;
                tileX=(int)Grid.TileX(focusLon);tileY=(int)Grid.TileY(focusLat);
                // Project the entire tile including protruding landmark bounds.
                // At high latitudes the northern and southern limits bow, so a
                // centre-to-centre distance plus half a tile can miss a corner.
                double reach=0,phi=lat*Grid.Rad;
                foreach(var area in data){
                    var g=area.Grid;
                    double span=area.Houses.Reach/g.Size;
                    double low=Grid.Latitude(g.Y+.5+span)*Grid.Rad;
                    double high=Grid.Latitude(g.Y+.5-span)*Grid.Rad;
                    double maxCos=Math.Cos(Math.Max(0,Math.Max(low,-high)));
                    double d=(g.Lon-lon)*Grid.Rad;
                    double angle=Math.Abs(Math.IEEERemainder(d,2*Math.PI))+span*2*Math.PI/Grid.N;
                    double x=maxCos*Math.Sin(angle);
                    double y=Math.Max(Math.Abs(low-phi),Math.Abs(high-phi))+
                        Math.Abs(Math.Sin(phi))*maxCos*(1-Math.Cos(angle));
                    reach=Math.Max(reach,Grid.R*Math.Max(x,y));
                }
                // Two clear texels beyond the 530 m falloff keep bilinear samples
                // at the shader's outer clamp from creating a hard seam.
                double side=2*(reach+LightFootprint.Outer);
                metres=Math.Ceiling(side*512/508/256)*256;
                size=metres<=4200?512:metres<=7200?768:metres<=14300?1024:
                    metres<=22500?1536:metres<=30720?2048:metres<=46080?3072:4096;
            }
            public bool Current(List<Area> areas,bool ordinary,double focusLat,double focusLon,out bool complete,bool allowMore=false,bool checkFocus=false) {
                complete=true;
                if(ordinary!=blocks || (split && (tileX!=(int)Grid.TileX(focusLon)||tileY!=(int)Grid.TileY(focusLat))))return false;
                int k=0;
                foreach(var a in areas){
                    if(a.Housing.All.Count==0 || (!blocks && a.Landmarks==0))continue;
                    if(split || checkFocus){
                        double d=a.G.Lon-focusLon;
                        d-=360*Math.Round(d/360);
                        if(Math.Abs(a.G.Lat-focusLat)>FocusDegrees || Math.Abs(d*a.G.Cos)>FocusDegrees){
                            // A normal check skips remote districts only for an already split snapshot.
                            if(!split)complete=false;
                            continue;
                        }
                    }
                    if(k<data.Length && data[k].Matches(a))k++;
                    else if(!allowMore)return false;
                }
                return k==data.Length;
            }
            public byte[] Raster(LightFootprint.Buffers storage){
                var pixels=new LightFootprint(size,lat,lon,metres,storage);
                foreach(var d in data)pixels.Draw(d.Grid,d.Houses,d.Ruins,blocks);
                return pixels.Finish();
            }
            public void Apply(ref Texture2D tex,byte[] pixels){
                if(!tex || tex.width!=size) {
                    Release(tex);
                    tex=new Texture2D(size,size,TextureFormat.R8,false,true){
                        name="ReCivil built-up streets",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,
                        hideFlags=HideFlags.HideAndDontSave
                    };
                }
                tex.LoadRawTextureData(pixels);tex.Apply(false,false);
                Bind(tex);
            }
            public void Bind(Texture2D tex){
                double phi=lat*Grid.Rad,lambda=lon*Grid.Rad;
                double c=Math.Cos(phi),s=Math.Sin(phi),u=Math.Cos(lambda),v=Math.Sin(lambda);
                float scale=(float)(Grid.R/metres);
                Shader.SetGlobalTexture(Mask,tex);
                Shader.SetGlobalVector(East,new Vector4((float)-v,0,(float)u,0)*scale);
                Shader.SetGlobalVector(North,new Vector4((float)(-s*u),(float)c,(float)(-s*v),0)*scale);
                Shader.SetGlobalVector(Centre,new Vector4((float)(c*u),(float)s,(float)(c*v),1));
            }
        }

        static void Release(Texture2D tex){
            if(!tex)return;
            if(Application.isPlaying)Object.Destroy(tex);
            else Object.DestroyImmediate(tex);
        }

        LightFootprint.Buffers reuse;
        Snapshot active,queued;
        Task<byte[]> worker;
        Texture2D texture;
        float next;
        bool suspended,disposed;
        // Map view only hides the shader inputs. A worker can finish there,
        // but only the main thread can validate and publish its result.
        public void Suspend(){
            if(disposed || suspended)return;
            Shader.SetGlobalVector(Centre,Vector4.zero);
            Shader.SetGlobalTexture(Mask,null);
            Shader.SetGlobalVector(East,Vector4.zero);
            Shader.SetGlobalVector(North,Vector4.zero);
            suspended=true;
        }
        // Capture the worker arguments only when a raster is actually scheduled.
        static Task<byte[]> StartRaster(Snapshot work,LightFootprint.Buffers storage)=>Task.Run(()=>work.Raster(storage));
        public void Tick(List<Area> areas,bool visible,bool blocks,double lat,double lon) {
            if(disposed)return;
            if(!visible || areas.Count==0){
                if(!suspended || areas.Count==0)Clear();
                return;
            }
            try {
                if(suspended){
                    suspended=false;
                    // Recheck focus even if all districts were in range before
                    // the switch. The vessel may have travelled while hidden.
                    if(active!=null && texture && active.Current(areas,blocks,lat,lon,out bool complete,checkFocus:true)){
                        active.Bind(texture);
                        // The focus check already matched the entire scene. A pending
                        // worker must still be validated and drained on this frame.
                        if(complete && worker==null)return;
                    }else {active=null;next=0;}
                    if(queued!=null && !queued.Current(areas,blocks,lat,lon,out _,checkFocus:true))queued=null;
                }
                if(worker!=null) {
                    if(!worker.IsCompleted)return;
                    var done=worker;
                    worker=null;
                    if(queued!=null && queued.Current(areas,blocks,lat,lon,out _,true)){
                        queued.Apply(ref texture,done.GetAwaiter().GetResult());
                        active=queued;
                    }else _=done.Exception;
                    queued=null;
                }
                if(active!=null && active.Current(areas,blocks,lat,lon,out _))return;
                float now=Time.realtimeSinceStartup;
                if(now<next)return;
                next=now+(areas.Count>80?.85f:areas.Count>35?.45f:.22f);
                queued=Snapshot.Capture(areas,blocks,lat,lon);
                if(queued==null){Clear();return;}
                var storage=reuse??(reuse=new LightFootprint.Buffers());
                worker=StartRaster(queued,storage);
            } catch(Exception e){
                Dispose();
                Debug.LogWarning("[ReCivil] Mirage coverage disabled: "+e);
            }
        }
        public void Clear(){
            if(active!=null)Suspend();
            suspended=false;active=queued=null;reuse=null;next=0;
            // Keep a running job as the single-worker gate until it drains.
            if(worker!=null && worker.IsCompleted){_=worker.Exception;worker=null;}
        }
        public void Dispose(){
            if(disposed)return;
            Suspend();
            disposed=true;
            Clear();
            if(worker!=null){
                worker.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                worker=null;
            }
            Release(texture);
            texture=null;
        }
    }
}
