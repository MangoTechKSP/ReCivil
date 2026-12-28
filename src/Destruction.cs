using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Damage lives for one flight. Never adds colliders or forces to player vessels.
    internal sealed class Destruction:IDisposable {
        sealed class Hit {
            public int Stamp;
            public Vector3 Point,Velocity;
            public StructureHealth Health;
            public StructureHealth.Impact Contact;
            public Area Pending;
            public Lot Building;
            public float NextMesh;
            public int Quality;
            public float NextHit;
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
        readonly Dictionary<string,List<Hit>> changed=new Dictionary<string,List<Hit>>();
        readonly Material city;
        readonly Shader dust;
        readonly FireWeather fireWeather=new FireWeather();
        public int Quality {get;set;}=2;
        public bool Ordinary {get;set;}=true;
        public int Total{get;private set;}
        public int Active=>moving.Count;
        public Action<Vector3,bool> Disturbance;
        public readonly BurnSites Burns;
        public Destruction(Shader shader,Material shared,CelestialBody earth,List<Area> areas){
            Burns=new BurnSites(earth,areas,shader);
            dust=shader;city=new Material(shared){hideFlags=HideFlags.HideAndDontSave};
            city.SetFloat("_Night",0);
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
            if(a.Destroyed.Contains(l.Stamp))return;
            h.Health.Commit();
            var sim=new Collapse(a.G,l,h.Point,h.Velocity,h.Health.Spent,h.Quality,h.Contact);
            if(sim.Total)a.Destroyed.Add(l.Stamp);
            if(play && Disturbance!=null)Disturbance(a.Root.transform.TransformPoint(h.Point),sim.Total);
            var parent=a.Mark(l.Id);
            var anim=new Animation{Area=a,Stamp=l.Stamp,Sim=sim};
            if(!play || moving.Count>=(lite?6:12)){
                // Revisited tiles only need the resting pose.
                sim.Settle();
                a.Rubble[l.Stamp]=Shape(a,parent,"Remains",sim.MeshData.Upload("Remains"),city);
                return;
            }
            anim.Moving=sim.MeshData.Upload("Fracture",true);
            anim.Shape=a.Rubble[l.Stamp]=Shape(a,parent,"Structure",anim.Moving,city);
            anim.Smoke=sim.Dust(a.Housing,a.Destroyed).Upload("Dust",true);
            var bounds=anim.Smoke.bounds;bounds.Expand(680);anim.Smoke.bounds=bounds;
            anim.Dust=new Material(dust){hideFlags=HideFlags.HideAndDontSave};
            float delay=Mathf.Clamp(Mathf.Sqrt(Mathf.Max(0,h.Point.y-l.Base)*.2f),.25f,4);
            anim.Dust.SetFloat("_Delay",delay);
            float spread=sim.Total?Mathf.Clamp(8+Mathf.Sqrt(l.Area)*.35f,10,24):5;
            Burns.Ignite(a,sim.Ignition,spread,sim.Total?delay:0);
            anim.Puffs=Shape(a,parent,"Dust",anim.Smoke,anim.Dust);
            anim.Puffs.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            moving.Add(anim);
        }
        public void Attach(Area a){
            Burns.Attach(a);
            if(!changed.TryGetValue(a.G.Id,out var hits))return;
            foreach(var l in a.Housing.All)foreach(var hit in hits)
                if(l.Stamp==hit.Stamp && (hit.Health.Drawn>0 || hit.Health.NeedsMesh(StructureHealth.Capacity(l))))Generate(a,l,hit,false,hit.Quality==0);
        }
        public void Detach(Area a){
            Burns.Detach(a);
            for(int i=pending.Count-1;i>=0;i--)if(pending[i].Pending==a)Dequeue(i);
            for(int i=moving.Count-1;i>=0;i--)if(moving[i].Area==a){
                moving[i].ClearDust();moving.RemoveAt(i);
            }
        }
        public void Reset(List<Area> areas){
            Burns.Clear();pending.Clear();changed.Clear();Total=0;Maximum=Remaining=0;Target=null;
            foreach(var a in areas){Detach(a);a.Repair();}
        }
        public void Animate(float dt,float night){
            if(dt<=0)return;
            for(int i=moving.Count-1;i>=0;i--){
                var a=moving[i];
                var sim=a.Sim;
                if(a.Dust)sim.SetWind(fireWeather.Apply(a.Dust,a.Area.Root.transform));
                if(sim.Moving>0){sim.Advance(dt);sim.Sync(a.Moving);}
                if(a.Dust){
                    sim.SyncSmoke(a.Smoke);
                    a.Age=sim.Moving>0?sim.Age:Mathf.Max(sim.Age,a.Age+Mathf.Min(dt,.16f));
                    a.Dust.SetFloat("_Age",a.Age);a.Dust.SetFloat("_Night",night);
                    if(a.Age>sim.SmokeEnd && sim.Moving==0)a.ClearDust();
                }
                if(sim.Moving==0 && !a.Dust){a.Moving.UploadMeshData(true);moving.RemoveAt(i);}
            }
        }
        bool Probe(Area area,Matrix4x4 local,Vector3 centre,Vector3 delta,Vector3 speed,float energy,bool lite){
            var a=local.MultiplyPoint3x4(centre);
            float edge=area.Housing.Reach+delta.magnitude;
            if(Mathf.Abs(a.x)>edge || Mathf.Abs(a.z)>edge)return false;
            var b=a+local.MultiplyVector(delta);
            var lot=area.Housing.First(a,b,area.Destroyed,out float f,Ordinary);
            if(lot==null)return false;
            return Strike(area,lot,Vector3.Lerp(a,b,f),local.MultiplyVector(speed),energy,lite);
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
            int budget=lite?1:3;
            for(int phase=0;phase<2 && budget>0;phase++){
                for(int i=0;i<pending.Count && budget>0;){
                    var hit=pending[i];var area=hit.Pending;var lot=hit.Building;
                    float hp=StructureHealth.Capacity(lot);
                    if(hit.Health.Spent<hp && (phase==0 || Time.time<hit.NextMesh)){i++;continue;}
                    Dequeue(i);
                    if(area.Destroyed.Contains(lot.Stamp) || !hit.Health.NeedsMesh(hp))continue;
                    Rebuild(area,lot,hit,lite);budget--;
                }
            }
        }
        public bool Strike(Area area,Lot lot,Vector3 point,Vector3 velocity,float energy,bool lite,bool weapon=false){
            if(!(energy>0 && energy<float.PositiveInfinity) || area.Destroyed.Contains(lot.Stamp))return false;
            var response=default(StructureHealth.Impact);
            if(!weapon){
                response=StructureHealth.Resolve(lot,point,velocity,energy);
                if(!response.Valid || !(response.Damage>0))return false;
                energy=response.Damage;
            }
            changed.TryGetValue(area.G.Id,out var list);
            Hit hit=null;
            if(list!=null)foreach(var entry in list)if(entry.Stamp==lot.Stamp){hit=entry;break;}
            if(hit==null){
                if(Total>=512)return false;
                if(list==null)changed[area.G.Id]=list=new List<Hit>();
                hit=new Hit{Stamp=lot.Stamp};list.Add(hit);Total++;
            }else if(!weapon && Time.time<hit.NextHit)return false;
            float hp=StructureHealth.Capacity(lot);
            if(!hit.Health.Apply(energy,hp))return false;
            hit.Point=point;hit.Velocity=velocity;hit.Quality=Quality;hit.Contact=response;
            if(weapon){
                Maximum=hp;Remaining=Mathf.Max(0,hp-hit.Health.Spent);Target=lot.Shell?.Name;
                if(hit.Pending==null && hit.Health.NeedsMesh(hp)){
                    hit.Pending=area;hit.Building=lot;pending.Add(hit);
                }
            }else{
                hit.NextHit=Time.time+1.5f;
                if(!hit.Health.NeedsMesh(hp))return true;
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
                    v.heightFromTerrain>1100 || v.srfSpeed<7 || v.srfSpeed>4000 || v.isEVA)continue;
                Vector3 speed=(Vector3)v.srf_velocity;
                float mass=(float)v.GetTotalMass();
                float energy=.5f*mass*speed.sqrMagnitude;
                if(!(energy>24))continue;
                if(++checkedCraft>18)return;
                Vector3 centre=(Vector3)v.CoM;
                Vector3 span=speed*Math.Min(.1f,Time.fixedDeltaTime);
                foreach(var area in areas){
                    if(area.Housing.All.Count==0)continue;
                    var local=area.Root.transform.worldToLocalMatrix;
                    var p=local.MultiplyPoint3x4(centre);
                    float edge=area.Housing.Reach+span.magnitude+100;
                    if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>edge)continue;
                    bool found=Probe(area,local,centre-span*.3f,span*1.4f,speed,energy,lite);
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
                            found=Probe(area,local,point-step*.35f,step*1.4f,velocity,work,lite);
                    }
                    if(found && ++impacts>=2)return;
                }
            }
        }
        public void Dispose(){
            foreach(var a in moving)a.ClearDust();
            Burns.Dispose();moving.Clear();Object.Destroy(city);
        }
    }
}
