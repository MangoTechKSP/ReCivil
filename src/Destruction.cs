using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Damage lives for one flight. Never adds colliders or forces to player vessels.
    internal sealed partial class Destruction:IDisposable {
        sealed class Hit {
            public int Stamp;
            public bool Secondary,Structural;
            public GlassBreaks Panes;
            public bool PaneChanged;
            public bool Needs(float hp)=>PaneChanged || Health.NeedsMesh(hp);
            public Vector3 Point,Velocity;
            public StructureHealth Health;
            public StructureHealth.Impact Contact;
            public Area Pending;
            public Lot Building;
            public float NextMesh;
            public int Quality;
            public float Capacity;
            public Dictionary<Guid,StructureHealth.ContactBurst> Contacts;
            public void Fit(float hp){
                Health.Rescale(Capacity,hp);Capacity=hp;
            }
        }
        sealed class Animation {
            public Area Area;
            public int Stamp;
            public Collapse Sim;
            public Mesh Moving,Smoke;
            public GameObject Shape,Puffs;
            public Material Dust;
            public float Age;
            public void ClearDust(){
                if(Puffs)Object.Destroy(Puffs);
                if(Smoke){Area.Fragments.Remove(Smoke);Object.Destroy(Smoke);}
                if(Dust)Object.Destroy(Dust);
                Dust=null;
            }
        }
        readonly List<Hit> pending=new List<Hit>();
        public float Remaining{get;private set;}
        public float Maximum{get;private set;}
        public string Target{get;private set;}
        readonly List<Animation> moving=new List<Animation>();
        // The usual single strike needs no per-area table. Build an index
        // only when a second building in that area takes damage.
        sealed class History {
            internal Hit First;
            internal Dictionary<int,Hit> Others;
        }
        readonly Dictionary<string,History> changed=new Dictionary<string,History>();
        readonly List<Area> facilities=new List<Area>();
        readonly List<Area> cities;
        internal int AreaRevision{get;private set;}
        internal int AreaCount=>cities.Count+facilities.Count;
        internal Area At(int index)=>index<cities.Count?cities[index]:facilities[index-cities.Count];
        internal int GatherFacilities(List<StreetProbe.FacilityPage> pages,Matrix4x4 frame,Vector3 eye){
            pages.Clear();
            int stamp=0;
            foreach(var a in facilities)stamp=a.GatherFacility(pages,frame,eye,stamp);
            return stamp;
        }
        internal bool Busy(Area area){
            foreach(var h in pending)if(h.Pending==area)return true;
            foreach(var a in moving)if(a.Area==area)return true;
            foreach(var f in falls)if(f.Area==area)return true;
            return false;
        }
        internal void Register(Area area){facilities.Add(area);Attach(area);}
        internal void Unregister(Area area){
            if(!facilities.Remove(area))return;
            Detach(area);area.Repair();
        }
        readonly Material city;
        readonly Shader dust;
        readonly FireWeather fireWeather;
        public int Quality {get;set;}=2;
        public bool Ordinary {get;set;}=true;
        public int Total{get;private set;}
        // Total counts distinct damaged lots. A second impact, a deferred
        // rebuild and the final resting pose can all change reflected geometry.
        internal int MeshRevision{get;private set;}
        public int Active=>moving.Count;
        public Action<Vector3,bool> Disturbance;
        public readonly BurnSites Burns;
        public Destruction(Shader shader,Material shared,CelestialBody earth,List<Area> areas){
            fireWeather=new FireWeather();
            cities=areas;Burns=new BurnSites(earth,areas,shader);
            // The flight owns this material. Damage masks are per renderer on
            // the intact tile. Sharing its material keeps the moving shell and
            // settled remains on the live sky, snow, exposure and night cycle.
            dust=shader;city=shared;
        }
        static GameObject Shape(Area a,GameObject parent,string name,Mesh mesh,Material mat){
            var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
            o.transform.SetParent(parent.transform,false);
            o.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=o.GetComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            a.Fragments.Add(mesh);return o;
        }
        void Generate(Area a,Lot l,Hit h,bool play,bool lite){
            // A terminal hit carried into a replacement still belongs to Flush.
            if(!play && h.Pending==a)return;
            if(a.Destroyed.Contains(l.Stamp))return;
            h.Health.Commit();
            h.PaneChanged=false;
            bool pane=h.Panes!=null && !h.Structural && h.Health.Spent<h.Capacity;
            GameObject paneRoot=null;
            if(pane){
                paneRoot=a.BreakGlass(l,h.Panes);
                // Retain the apertures in the flight record even if this tile
                // has temporarily streamed to an opaque distant model.
                if(!paneRoot || !play)return;
            }
            var sim=new Collapse(a.G,l,h.Point,h.Velocity,h.Health.Spent,h.Quality,h.Contact,pane?h.Panes.Latest:0);
            if(sim.Total)a.Destroyed.Add(l.Stamp);
            if(CollapseReach.Emits(play,sim.Total,h.Secondary))ScheduleFall(a,l,h.Velocity);
            if(play && Disturbance!=null)Disturbance(a.Root.transform.TransformPoint(h.Point),sim.Total);
            var parent=pane?paneRoot:a.Mark(l.Id,!play);
            MeshRevision=unchecked(MeshRevision+1);
            var anim=new Animation{Area=a,Stamp=l.Stamp,Sim=sim};
            if(!play || moving.Count>=(lite?6:12)){
                // Revisited tiles only need the resting pose.
                sim.Settle();
                a.Rubble[l.Stamp]=Shape(a,parent,"Remains",sim.MeshData.Upload("Remains"),city);
                return;
            }
            anim.Moving=sim.MeshData.Upload("Fracture",true);
            anim.Shape=a.Rubble[l.Stamp]=Shape(a,parent,"Structure",anim.Moving,city);
            if(pane){moving.Add(anim);return;}
            anim.Smoke=sim.Dust(a.Housing,a.Destroyed).Upload("Dust",true);
            var bounds=anim.Smoke.bounds;bounds.Expand(680+Mathf.Min(540,Mathf.Max(0,l.Top-l.Base)));anim.Smoke.bounds=bounds;
            anim.Dust=new Material(dust){hideFlags=HideFlags.HideAndDontSave};
            float delay=Mathf.Clamp(Mathf.Sqrt(Mathf.Max(0,h.Point.y-l.Base)*.2f),.25f,4);
            anim.Dust.SetFloat("_Delay",delay);
            anim.Dust.SetFloat("_Night",city.GetFloat("_Night"));
            float spread=sim.Total?Mathf.Clamp(8+Mathf.Sqrt(l.Area)*.35f,10,24):5;
            Burns.Ignite(a,sim.Ignition,spread,sim.Total?delay:0);
            anim.Puffs=Shape(a,parent,"Dust",anim.Smoke,anim.Dust);
            anim.Puffs.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            moving.Add(anim);
        }
        public void Attach(Area a){
            AreaRevision=unchecked(AreaRevision+1);
            RestoreRoads(a);
            Burns.Attach(a);
            if(!changed.TryGetValue(a.DamageKey,out var hits))return;
            // Preserve housing order even when several lots share a stamp.
            foreach(var l in a.Housing.All){
                var hit=hits.First;
                if(hit.Stamp!=l.Stamp && (hits.Others==null || !hits.Others.TryGetValue(l.Stamp,out hit)))continue;
                hit.Fit(StructureHealth.Capacity(l));
                if(hit.Health.Drawn>0 || hit.Needs(hit.Capacity))Generate(a,l,hit,false,hit.Quality==0);
            }
            // Each mask spans the entire tile. Publish once after restoring its lots.
            a.PublishDamage();
        }
        // A live district replacement is not an unload. Keep undelivered
        // impacts and the original due times without replaying any wave.
        internal void Handoff(Area old,Area next){
            if((pending.Count==0 && falls.Count==0) || old.DamageKey!=next.DamageKey)return;
            Dictionary<int,Lot> targets=null;
            void Watch(int stamp){
                if(targets==null)targets=new Dictionary<int,Lot>();
                targets[stamp]=null;
            }
            foreach(var h in pending)if(h.Pending==old && h.Health.Spent>=h.Capacity)Watch(h.Stamp);
            foreach(var wave in falls)if(wave.Area==old)Watch(wave.Source.Stamp);
            if(targets==null)return;
            foreach(var lot in next.Housing.All)
                if(targets.TryGetValue(lot.Stamp,out var found) && found==null)targets[lot.Stamp]=lot;
            foreach(var h in pending){
                if(h.Pending!=old || h.Health.Spent<h.Capacity)continue;
                var target=targets[h.Stamp];if(target==null)continue;
                h.Pending=next;h.Building=target;
            }
            for(int i=0;i<falls.Count;i++){
                var wave=falls[i];if(wave.Area!=old)continue;
                var target=targets[wave.Source.Stamp];if(target==null)continue;
                wave.Area=next;wave.Source=target;falls[i]=wave;
            }
        }
        public void Detach(Area a){
            AreaRevision=unchecked(AreaRevision+1);
            roadDirty.Remove(a);
            DropFalls(a);Burns.Detach(a);
            for(int i=pending.Count-1;i>=0;i--)if(pending[i].Pending==a)Dequeue(i);
            for(int i=moving.Count-1;i>=0;i--)if(moving[i].Area==a){
                moving[i].ClearDust();moving.RemoveAt(i);
            }
        }
        public void Reset(List<Area> areas){
            roadDirty.Clear();roadHistory.Clear();
            Burns.Clear();pending.Clear();changed.Clear();falls.Clear();Total=0;Maximum=Remaining=0;Target=null;regionTime.Clear();fireTime=0;
            foreach(var a in areas){Detach(a);a.Repair();}
            foreach(var a in facilities){Detach(a);a.Repair();}
            MeshRevision=unchecked(MeshRevision+1);
        }
        public void Animate(float dt,float night){
            for(int i=moving.Count-1;i>=0;i--){
                var a=moving[i];
                if(a.Dust)a.Dust.SetFloat("_Night",night);
                if(dt<=0)continue;
                var sim=a.Sim;
                if(a.Dust)sim.SetWind(fireWeather.Apply(a.Dust,a.Area.Root.transform));
                if(sim.Moving>0){
                    sim.Advance(dt);sim.Sync(a.Moving);
                    if(sim.Moving==0)MeshRevision=unchecked(MeshRevision+1);
                }
                if(a.Dust){
                    sim.SyncSmoke(a.Smoke);
                    a.Age=sim.Moving>0?sim.Age:Mathf.Max(sim.Age,a.Age+Mathf.Min(dt,.16f));
                    a.Dust.SetFloat("_Age",a.Age);
                    if(a.Age>sim.SmokeEnd && sim.Moving==0)a.ClearDust();
                }
                if(sim.Moving==0 && !a.Dust){a.Moving.UploadMeshData(true);moving.RemoveAt(i);}
            }
        }
        bool Probe(Area area,Matrix4x4 local,Vector3 centre,Vector3 delta,Vector3 speed,float energy,bool lite,Guid craft){
            var a=local.MultiplyPoint3x4(centre);
            float edge=area.Housing.Reach+delta.magnitude;
            if(area.Housing.All.Count==0 || Mathf.Abs(a.x)>edge || Mathf.Abs(a.z)>edge)
                return RoadImpact(area,local,centre,delta,speed,energy);
            var b=a+local.MultiplyVector(delta);
            var lot=area.Housing.First(a,b,area.Destroyed,out float f,Ordinary);
            if(lot==null)return RoadImpact(area,local,centre,delta,speed,energy);
            return Strike(area,lot,Vector3.Lerp(a,b,f),local.MultiplyVector(speed),energy,lite,false,craft);
        }
        void Dequeue(int i){
            var hit=pending[i];hit.Pending=null;hit.Building=null;pending.RemoveAt(i);
        }
        void Rebuild(Area area,Lot lot,Hit hit,bool lite){
            for(int i=moving.Count-1;i>=0;i--){
                var old=moving[i];
                if(old.Area!=area || old.Stamp!=lot.Stamp)continue;
                old.ClearDust();moving.RemoveAt(i);
            }
            area.RemoveRubble(lot.Stamp);
            hit.NextMesh=Time.time+.8f;
            Generate(area,lot,hit,true,lite);
        }
        // Accrue every hit immediately. Replacing meshes is expensive, so merge
        // bursts and service terminal hits first, within a per-render-frame cap.
        public void Flush(bool lite){
            FlushRoads();
            AdvanceFalls(lite);
            int budget=lite?1:3;
            for(int phase=0;phase<2 && budget>0;phase++){
                for(int i=0;i<pending.Count && budget>0;){
                    var hit=pending[i];var area=hit.Pending;var lot=hit.Building;
                    float hp=StructureHealth.Capacity(lot);
                    if(hit.Health.Spent<hp && (phase==0 || Time.time<hit.NextMesh)){i++;continue;}
                    Dequeue(i);
                    if(area.Destroyed.Contains(lot.Stamp) || !hit.Needs(hp))continue;
                    Rebuild(area,lot,hit,lite);budget--;
                }
            }
        }
        Hit Record(Area area,Lot lot){
            if(!changed.TryGetValue(area.DamageKey,out var hits)){
                hits=new History{First=new Hit{Stamp=lot.Stamp}};
                changed.Add(area.DamageKey,hits);Total++;
                return hits.First;
            }
            if(hits.First.Stamp==lot.Stamp)return hits.First;
            if(hits.Others==null)hits.Others=new Dictionary<int,Hit>();
            if(!hits.Others.TryGetValue(lot.Stamp,out var hit)){
                hit=new Hit{Stamp=lot.Stamp};
                hits.Others.Add(lot.Stamp,hit);Total++;
            }
            return hit;
        }
        public bool Strike(Area area,Lot lot,Vector3 point,Vector3 velocity,float energy,bool lite,bool directDamage=false,Guid craft=default(Guid),bool secondary=false){
            if(!(energy>0 && energy<float.PositiveInfinity) || area.Destroyed.Contains(lot.Stamp))return false;
            if(!directDamage && RoutineDeckPass(area,lot,velocity))return false;
            var response=default(StructureHealth.Impact);
            if(!directDamage){
                response=StructureHealth.Resolve(lot,point,velocity,energy);
                if(!response.Valid || !(response.Damage>0))return false;
                energy=response.Damage;
            }
            float hp=StructureHealth.Capacity(lot);
            energy=ContactOptions.StructuralWork(energy,hp);
            if(!(energy>0))return false;
            var hit=Record(area,lot);
            hit.Fit(hp);
            if(!directDamage){
                if(hit.Contacts==null)hit.Contacts=new Dictionary<Guid,StructureHealth.ContactBurst>();
                hit.Contacts.TryGetValue(craft,out var burst);
                energy=burst.Increment(Time.fixedTime,energy);
                hit.Contacts[craft]=burst;
            }
            if(!hit.Health.Apply(energy,hp))return false;
            // Only an actual window triangle qualifies. A close hit on a
            // mullion, opaque office texture or structural slab still uses
            // the ordinary load-bearing damage model.
            bool paneOnly=false;
            if(!hit.Structural && !directDamage && hit.Health.Spent<hp*.24f &&
               lot.Shell!=null && lot.Shell.GlassAt(point,out var panePoint)){
                if(hit.Panes==null)hit.Panes=new GlassBreaks();
                if(hit.Panes.Add(panePoint,energy,response.Alignment)){
                    point=panePoint;hit.PaneChanged=true;paneOnly=true;
                    // Rebuilding moving shards can wait. Update the visible
                    // aperture immediately when physics sees this same mask.
                    if(Time.time<hit.NextMesh)area.BreakGlass(lot,hit.Panes);
                }
                // An exhausted aperture budget does not imply structural
                // failure. The energy still contributes to the next breach.
            }else if(hit.Health.NeedsMesh(hp) || hit.Panes!=null && hit.Health.Spent>=hp*.24f){
                hit.Structural=true;
                if(hit.Panes!=null){
                    hit.Panes=null;hit.PaneChanged=true;
                }
            }
            if(paneOnly || hit.Panes==null && (hit.PaneChanged || hit.Health.Drawn==0 || hit.Health.NeedsMesh(hp))){
                hit.Point=point;hit.Velocity=velocity;hit.Quality=Quality;hit.Contact=response;
                hit.Secondary=secondary;
            }
            if(!secondary){
                Maximum=hp;Remaining=Mathf.Max(0,hp-hit.Health.Spent);Target=lot.Shell?.Name;
            }
            if(hit.Health.Spent>=hp)hit.Contacts=null;
            if(directDamage || (hit.Health.Spent<hp && Time.time<hit.NextMesh)){
                if(hit.Pending==null && hit.Needs(hp)){
                    hit.Pending=area;hit.Building=lot;pending.Add(hit);
                }
            }else{
                if(!hit.Needs(hp))return true;
                if(hit.Pending!=null)Dequeue(pending.IndexOf(hit));
                Rebuild(area,lot,hit,lite);
            }
            return true;
        }
        public void Sweep(List<Area> areas,CelestialBody earth,bool lite){
            int impacts=0,checkedCraft=0;
            var vessels=FlightGlobals.VesselsLoaded;
            if(vessels==null)return;
            for(int vi=-1;vi<vessels.Count;vi++){
                var v=vi<0?FlightGlobals.ActiveVessel:vessels[vi];
                if(!v || (vi>=0 && v==FlightGlobals.ActiveVessel) || v.mainBody!=earth || v.packed || !v.loaded ||
                    v.heightFromTerrain>1100 || v.isEVA)continue;
                if(v.vesselType==VesselType.Plane && v.situation==Vessel.Situations.FLYING && !v.LandedOrSplashed){
                    RegionPass(v,lite);
                    foreach(var area in areas){
                        var site=area.Housing.ProximitySite;
                        if(site==null || area.Destroyed.Contains(site.Stamp))continue;
                        var localPoint=area.Root.transform.InverseTransformPoint((Vector3)v.CoM);
                        if(area.Housing.AircraftNearby(localPoint,true,out var contact))
                            Strike(area,site,contact,Vector3.zero,StructureHealth.Capacity(site),lite,true,secondary:true);
                    }
                }
                if(v.srfSpeed<7 || v.srfSpeed>4000)continue;
                Vector3 speed=(Vector3)v.srf_velocity;
                float mass=(float)v.GetTotalMass();
                float energy=.5f*mass*speed.sqrMagnitude;
                if(!(energy>24))continue;
                if(++checkedCraft>18)return;
                Vector3 centre=(Vector3)v.CoM;
                Vector3 span=speed*Math.Min(.1f,Time.fixedDeltaTime);
                for(int ai=0;ai<AreaCount;ai++){
                    var area=At(ai);
                    if(!area.Root || !area.Root.activeInHierarchy || area.Housing.All.Count==0 && (!RoadsEnabled || area.RoadIndex==null))continue;
                    var local=area.Root.transform.worldToLocalMatrix;
                    var p=local.MultiplyPoint3x4(centre);
                    float edge=Mathf.Max(area.Housing.Reach,RoadsEnabled && area.RoadIndex!=null?area.G.Size*.5f+18:0)+span.magnitude+100;
                    if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>edge)continue;
                    bool found=Probe(area,local,centre-span*.3f,span*1.4f,speed,energy,lite,v.id);
                    // Probe separate part centres so a wing or detached component can initiate a strike.
                    int inc=Math.Max(1,(v.parts.Count+15)/16);
                    for(int k=0;!found && k<v.parts.Count;k+=inc){
                        var part=v.parts[k];if(!part || !part.transform)continue;
                        // A separated panel or spinning wingtip should contact at
                        // its own speed. Difference the two world velocities first
                        // to cancel KSP's current floating-frame translation.
                        var point=part.transform.position;
                        var velocity=speed;
                        var rigid=part.rb;
                        var core=v.rootPart?v.rootPart.rb:null;
                        if(rigid && core)velocity+=rigid.GetPointVelocity(point)-core.GetPointVelocity(centre);
                        var step=velocity*Math.Min(.1f,Time.fixedDeltaTime);
                        float share=Mathf.Clamp01(.095f+Mathf.Max(0,part.mass)/Mathf.Max(.001f,mass));
                        float work=.5f*mass*share*velocity.sqrMagnitude;
                        if(work>24 && work<float.PositiveInfinity)
                            found=Probe(area,local,point-step*.35f,step*1.4f,velocity,work,lite,v.id);
                    }
                    if(found && ++impacts>=2)return;
                }
            }
        }
        public void Dispose(){
            foreach(var a in moving)a.ClearDust();
            while(facilities.Count>0)Unregister(facilities[facilities.Count-1]);
            falls.Clear();Burns.Dispose();moving.Clear();
        }
    }
}
