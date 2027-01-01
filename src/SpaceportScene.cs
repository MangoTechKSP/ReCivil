using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Physical starts are independent of this scenery. All accessory buildings
    // get their own anchor, grade and lifetime, even where several pads share one.
    internal sealed partial class SpaceportScene : IDisposable {
        internal Destruction Damage;
        sealed class Plot {
            internal string Id;
            internal double Lat,Lon;
            internal PadGrade.Slab[] Slabs;
            internal Func<bool,Batch> Build;
            internal RocketPad Pad;
            internal bool Plane,Cape;
            internal int Arm;
            internal Vector3 Pivot;
            internal float Stowed;
            internal Plot(string id,double lat,double lon,float east,float north,Func<bool,Batch> make){
                Id=id;Lat=lat;Lon=lon;Build=make;
                Slabs=new[]{new PadGrade.Slab(-east,east,-north,north)};
            }
            internal Plot(RocketPad pad){
                Pad=pad;Id=pad.Id;Lat=pad.MountLat;Lon=pad.MountLon;
                Slabs=PadGrade.Layout(pad.Id,pad.Family);
                Cape=Id=="KSC39A" || Id=="KSC39B" || Id=="CCS40" || Id=="CCS41";
                if(PadArt.CrewHinge(Id,out Pivot,out Stowed))Arm=Id=="KSC39A"?1:Id=="CCS40"?2:3;
                Build=far=>PadArt.Build(pad.Family,pad.Id,far,true);
            }
            internal bool Conflicts(VegetationBridge.Site ksc){
                if(!ksc.Enabled)return false;
                double east=Runway.Delta(Lon-ksc.Longitude)*111195*Math.Cos(ksc.Latitude*Grid.Rad);
                double north=(Lat-ksc.Latitude)*111195;
                if(east*east+north*north>(ksc.Radius+750)*(ksc.Radius+750))return false;
                if(!ksc.Measured)return east*east+north*north<350*350;
                var centre=new Vector2((float)east,(float)north);
                foreach(var slab in Slabs){
                    var lo=centre+new Vector2(slab.West,slab.South);
                    var hi=centre+new Vector2(slab.East,slab.North);
                    if(ksc.Pad.Overlaps(lo,hi) || ksc.Runway.Overlaps(lo,hi))return true;
                }
                return false;
            }
        }
        static readonly List<Plot> plots=Catalogue();
        static List<Plot> Catalogue(){
            var result=new List<Plot>();
            foreach(var pad in RocketPad.All)
                if(pad.Family!=PadFamily.Starship)result.Add(new Plot(pad));
            // Off-pad campuses must be registered once, outside the pad loop.
            foreach(var s in CapeWorks.Sites)
                result.Add(new Plot(s.Id,s.Lat,s.Lon,s.HalfEast,s.HalfNorth,far=>CapeWorks.Build(s.Id,far)));
            foreach(var s in VandenbergWorks.Sites)
                result.Add(new Plot(s.Id,s.Lat,s.Lon,s.HalfEast,s.HalfNorth,far=>VandenbergWorks.Build(s.Id,far)){Plane=s.Parent=="KVBG"});
            return result;
        }
        sealed class Site {
            internal readonly FacilitySurface Contact=new FacilitySurface();
            internal readonly FacilitySurface ArmContact=new FacilitySurface();
            internal Mesh Mesh,ArmMesh;
            internal GameObject Arm;
            internal float? Rails;
            internal GameObject Root;
            internal PadGrade Grade;
            internal bool Close,Requested,Checked,MapHidden,MapMasked;
            internal double Ground,Low,Distance;
            internal float Retry;
            internal void Release(){
                MapHidden=MapMasked=false;
                ArmContact.Dispose();Contact.Dispose();
                if(ArmMesh)Object.Destroy(ArmMesh);
                Arm=null;ArmMesh=null;
                if(Root){Root.SetActive(false);Object.Destroy(Root);}
                if(Mesh)Object.Destroy(Mesh);
                Root=null;Mesh=null;
            }
        }
        readonly Dictionary<Plot,Site> showing=new Dictionary<Plot,Site>();
        readonly RaycastHit[] terrainHits=new RaycastHit[16];
        float refresh;
        double lastLat,lastLon;
        bool wasLite,airports,parked,following;
        internal void Park(CelestialBody body=null){
            if(parked && !body && !following)return;
            parked=true;following=body;
            foreach(var pair in showing){
                var site=pair.Value;
                if(!site.Root || !site.Root.activeSelf && !site.MapHidden)continue;
                // Solid building contacts are children of the site root.
                // Preserve their frame only while low-speed contacts are enabled.
                if(body){
                    Position(body,pair.Key,site);
                    Area.ShowSurface(site.Root,false,ref site.MapMasked);
                    if(site.MapHidden){site.MapHidden=false;site.Root.SetActive(true);}
                }else if(!site.MapHidden){
                    site.MapHidden=true;
                    site.Root.SetActive(false);
                }
            }
        }
        VegetationBridge.Site previous;
        internal static void ProtectTraffic(Grid grid){
            if(grid.Distant)return;
            foreach(var plot in plots){
                if(Math.Abs(grid.Lat-plot.Lat)>.05 || Math.Abs(Runway.Delta(grid.Lon-plot.Lon))>.09)continue;
                var centre=grid.Local(plot.Lat,plot.Lon);
                // Include the whole yard, including gaps between pad slabs.
                float west=0,east=0,south=0,north=0;
                foreach(var slab in plot.Slabs){
                    west=Mathf.Min(west,slab.West);east=Mathf.Max(east,slab.East);
                    south=Mathf.Min(south,slab.South);north=Mathf.Max(north,slab.North);
                }
                float x=(east+west)*.5f;
                float margin=plot.Pad==null?25:70;
                grid.ExcludeTraffic(new Grid.Clearance(centre+new Vector2(x,south-margin),
                    centre+new Vector2(x,north+margin),east-west+margin*2));
                if(plot.Pad!=null){
                    var p=grid.Local(plot.Pad.Lat,plot.Pad.Lon);
                    grid.ExcludeTraffic(new Grid.Clearance(p-Vector2.up*105,p+Vector2.up*105,210));
                }
            }
        }
        internal static void Protect(Grid grid,HashSet<string> launch,bool airVisible){
            var bound=Vector2.one*(grid.Size*.5f+55);
            void Reserve(Grid.Clearance rectangle){
                if(!rectangle.Overlaps(-bound,bound))return;
                if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
                if(grid.RouteExclusions==null)grid.RouteExclusions=new List<Grid.Clearance>();
                grid.Clearances.Add(rectangle);grid.RouteExclusions.Add(rectangle);
            }
            foreach(var plot in plots){
                if(Math.Abs(grid.Lat-plot.Lat)>.04 || Math.Abs(Runway.Delta(grid.Lon-plot.Lon))>.07)continue;
                if(plot.Plane && !airVisible)continue;
                var centre=grid.Local(plot.Lat,plot.Lon);
                if(plot.Id=="VAFB4E"){
                    var last=VandenbergWorks.RailCentre(0);
                    for(int i=1;i<=12;i++){
                        var pt=VandenbergWorks.RailCentre(i/12f);
                        Reserve(new Grid.Clearance(centre+new Vector2(last.x,last.z),centre+new Vector2(pt.x,pt.z),25));
                        last=pt;
                    }
                }
                foreach(var slab in plot.Slabs)Reserve(slab.Reserve(centre,9,plot.Pad==null && plot.Id!="VAFB4Landing"));
                var pad=plot.Pad;
                if(pad==null)continue;
                if(pad.Family==PadFamily.Artemis || pad.Family==PadFamily.Falcon || pad.Family==PadFamily.Atlas){
                    float span=pad.Family==PadFamily.Artemis?74:46;
                    Reserve(new Grid.Clearance(centre-Vector2.up*span,centre+Vector2.up*span,span*2));
                }
                if(launch!=null && launch.Contains(pad.Id)){
                    var ground=grid.Local(pad.Lat,pad.Lon);
                    Reserve(new Grid.Clearance(ground-Vector2.up*23,ground+Vector2.up*23,46));
                }
            }
        }
        double Sample(CelestialBody earth,Plot plot,Vector2 offset,bool collider){
            double lat=plot.Lat+offset.y/111195;
            double lon=Runway.Delta(plot.Lon+offset.x/(111195*Math.Cos(plot.Lat*Grid.Rad)));
            double y=earth.TerrainAltitude(lat,lon,true);
            if(!collider || !(y>=-50 && y<9000))return y;
            var up=(Vector3)earth.GetSurfaceNVector(lat,lon);
            double top=y+160;
            Vector3 start=earth.GetWorldSurfacePosition(lat,lon,top);
            int n=Physics.RaycastNonAlloc(start,-up,terrainHits,320,1<<15,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++){
                var hit=terrainHits[i];
                // Only a live terrain quad can supplement the height query.
                // The first ray hit may be a runway or a player's vehicle.
                if(hit.collider && hit.collider.GetComponentInParent<PQ>())
                    y=Math.Max(y,top-hit.distance);
            }
            return y;
        }

        static void Position(CelestialBody earth,Plot plot,Site site){
            var up=earth.GetSurfaceNVector(plot.Lat,plot.Lon);
            var north=earth.GetSurfaceNVector(plot.Lat+.001,plot.Lon)-up;
            site.Root.transform.SetPositionAndRotation(
                (Vector3)earth.GetWorldSurfacePosition(plot.Lat,plot.Lon,site.Ground),
                Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
        }
        static void RefreshGrade(Site site,Plot plot,bool live){
            // Cape apertures and embankments are already part of the
            // authored terrain. Do not turn a remote pipe yard or a track
            // hundreds of metres away into a second concrete platform.
            site.Grade=new PadGrade(plot.Cape?new[]{plot.Slabs[0]}:plot.Slabs,plot.Id=="XSLC2");
            site.Checked=live;
        }
        void Scan(double lat,double lon,bool lite,VegetationBridge.Site ksc,float precision){
            double scale=111195*Math.Cos(lat*Grid.Rad);
            foreach(var plot in plots){
                showing.TryGetValue(plot,out var site);
                double east=scale*Runway.Delta(lon-plot.Lon),north=111195*(lat-plot.Lat);
                double distance=east*east+north*north;
                double outer=(lite?6000:13500)+(site!=null?650:0);
                if(distance>outer*outer || (plot.Plane && !airports) || plot.Conflicts(ksc)){
                    if(site!=null){site.Release();showing.Remove(plot);}
                    continue;
                }
                if(site==null)showing[plot]=site=new Site();
                double inner=((lite?610:1600)+(site.Close?180:0))*(.15+.85*precision);
                site.Distance=distance;
                site.Requested=distance<inner*inner;
                // Coarse terrain at the horizon may not yet have a collider.
                // Repeat the survey once on arrival, retaining the old mesh
                // until the new survey completes.
                bool live=distance<2000*2000;
                if(site.Grade==null || (live && !site.Checked))RefreshGrade(site,plot,live);
                if(distance>2600*2600)site.Checked=false;
            }
        }
        static readonly Plot hangar=plots.Find(p=>p.Id=="VAFB4HIF");
        static readonly Plot factory=plots.Find(p=>p.Id=="KSC39AFactory");
        float? TrackOffset(Plot plot,Site site){
            var end=plot.Id=="VAFB4E"?hangar:plot.Id=="KSC39A"?factory:null;
            if(end==null || !showing.TryGetValue(end,out var hall) || !hall.Root)return null;
            // At 39A the hall's apron is 0.19 m above its datum and
            // the track bed is 0.078 m above the mount datum.
            return (float)(hall.Ground-site.Grade.Level)+(plot.Id=="KSC39A"?.19f-.078f:0);
        }
        sealed class Prepared {
            internal Plot Plot;
            internal Site Site;
            internal PadGrade Grade;
            internal bool Close;
            internal float? Rails;
            internal Task Work;
            internal FacilitySections Sections,Arm;
        }
        Prepared pending;
        void Begin(Plot plot,Site site){
            var job=new Prepared{Plot=plot,Site=site,Grade=site.Grade,Close=site.Requested,Rails=TrackOffset(plot,site)};
            // Only CPU-side geometry and the spatial index run here. The
            // worker receives a completed survey. No live terrain queries,
            // renderer, KSP vessel or Unity object is used by the worker.
            job.Work=Task.Run(()=>{
                bool far=!job.Close;
                float depth=(float)(job.Grade.Level-job.Grade.Lowest)+1;
                var batch=plot.Cape
                    ?PadArt.Build(plot.Pad.Family,plot.Id,far,true,-depth,job.Rails??0)
                    :plot.Build(far);
                if(!plot.Cape)job.Grade.Foundation(batch,far);
                // Include the launch rail hardware but retain the terrain skirt.
                if(plot.Id=="VAFB4E" && job.Rails.HasValue)VandenbergWorks.Rails(batch,far,job.Rails.Value,depth);
                job.Sections=new FacilitySections(batch,plot.Id,64);
                if(plot.Arm!=0)
                    job.Arm=new FacilitySections(PadArt.BuildCrewArm(plot.Id,far),plot.Id+"/access",64,floor:-plot.Pivot.y);
            });
            pending=job;
        }
        void Publish(CelestialBody earth,Material material,float now){
            var job=pending;
            if(job==null || !job.Work.IsCompleted)return;
            pending=null;
            var plot=job.Plot;
            var fault=job.Work.Exception;
            if(!showing.TryGetValue(plot,out var site) || site!=job.Site ||
               site.Grade!=job.Grade || site.Requested!=job.Close || site.Contact.Busy || site.ArmContact.Busy)return;
            try{
                if(fault!=null)throw fault.GetBaseException();
                var mesh=job.Sections.Model.Upload(plot.Id);
                site.Release();site.Mesh=mesh;
                site.Close=job.Close;site.Ground=site.Grade.Level;site.Low=site.Grade.Lowest;site.Rails=job.Rails;
                site.Root=Model(plot.Id,mesh,material,site.Close);
                Position(earth,plot,site);
                site.Contact.Bind(Damage,plot.Id,site.Root,job.Sections);
                if(job.Arm!=null){
                    site.ArmMesh=job.Arm.Model.Upload(plot.Id+" access arm");
                    site.Arm=Model(plot.Id+" access arm",site.ArmMesh,material,site.Close);
                    var tf=site.Arm.transform;
                    tf.SetParent(site.Root.transform,false);tf.localPosition=plot.Pivot;
                    site.ArmContact.Bind(Damage,plot.Id+"/access",site.Arm,job.Arm);
                    AnimateArm(plot,site);
                }
            }catch(Exception ex){
                if(fault==null)site.Release();
                site.Retry=now+30;
                Debug.LogWarning("[ReCivil] Unable to publish "+plot.Id+": "+ex.Message);
            }
        }
        static GameObject Model(string id,Mesh mesh,Material material,bool shadows){
            var model=new GameObject("ReCivil "+id,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
            model.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=model.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
            return model;
        }
        bool AdvanceGrade(CelestialBody earth,Plot job,Site site,ref int budget){
            return site.Grade.Advance(ref budget,p=>Sample(earth,job,p,site.Checked));
        }
        internal void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,
                           VegetationBridge.Site ksc,bool airVisible,float precision=1){
            if(!active || !earth || !material){
                if(parked || showing.Count!=0 || pending!=null)Dispose();
                return;
            }
            float now=Time.realtimeSinceStartup;
            if(parked || now>=refresh || wasLite!=lite || airports!=airVisible || !previous.Same(ksc) ||
               Math.Abs(lastLat-lat)>.004 || Math.Abs(lastLon-lon)>.007){
                lastLat=lat;lastLon=lon;wasLite=lite;refresh=now+.4f;previous=ksc;
                airports=airVisible;Scan(lat,lon,lite,ksc,precision);
            }
            // Scan before unpausing. A changed craft or KSC can evict a
            // hidden plot, and Publish can replace it with a finished mesh.
            parked=following=false;
            Publish(earth,material,now);
            Plot job=null;Site candidate=null;
            foreach(var pair in showing){
                var site=pair.Value;
                if(site.Root){
                    Position(earth,pair.Key,site);
                    if(site.MapMasked)Area.ShowSurface(site.Root,true,ref site.MapMasked);
                    if(site.MapHidden){
                        site.MapHidden=false;
                        site.Root.SetActive(true);
                    }
                    if(site.Arm)AnimateArm(pair.Key,site);
                    if(site.Contact.Busy || site.ArmContact.Busy)continue;
                    if(site.Grade.Ready && site.Requested==site.Close && Math.Abs(site.Ground-site.Grade.Level)<.025 &&
                        Math.Abs(site.Low-site.Grade.Lowest)<.025 && site.Rails==TrackOffset(pair.Key,site))continue;
                }
                if(pending!=null && (site.Grade.Ready || pending.Site==site))continue;
                if(now<site.Retry || (candidate!=null && site.Distance>=candidate.Distance))continue;
                job=pair.Key;candidate=site;
            }
            if(job==null)return;
            try{
                var site=candidate;
                int budget=lite?4:7;
                if(!AdvanceGrade(earth,job,site,ref budget)){
                    if(budget>0)site.Retry=now+2;
                    return;
                }
                if(pending==null)Begin(job,site);
            }catch(Exception ex){
                candidate.Retry=now+30;
                Debug.LogWarning("[ReCivil] Deferred "+job.Id+" survey or model build: "+ex.Message);
            }
        }
        public void Dispose(){
            foreach(var site in showing.Values)site.Release();
            showing.Clear();refresh=0;pending=null;parked=following=false;
        }
    }
}
