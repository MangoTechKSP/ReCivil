using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Object=UnityEngine.Object;
using Entry=ReCivil.TerminalAtlas.Entry;

namespace ReCivil {
    // The runway strip owns the wheel surface. A separate tangent frame lets
    // a multi-terminal hub stay put when a runway or departure side changes.
    internal sealed class TerminalScene : IDisposable {
        internal Destruction Damage;
        sealed class Instance {
            internal readonly FacilitySurface Contact=new FacilitySurface();
            internal Entry Field;
            internal GameObject Root;
            internal TerminalGrade Levels;
            internal Mesh[] Meshes;
            internal bool Detail,Requested,MapHidden;
            internal double Alt,Distance;
            internal void Rebase(CelestialBody body){
                if(!Root)return;
                Vector3 up=body.GetSurfaceNVector(Field.Lat,Field.Lon);
                Vector3 east=body.GetSurfaceNVector(0,Field.Lon+90);
                Root.transform.SetPositionAndRotation(body.GetWorldSurfacePosition(Field.Lat,Field.Lon,Alt),
                    Quaternion.LookRotation(Vector3.Cross(east,up).normalized,up));
            }
            internal void Release(){
                Contact.Dispose();
                if(Root){Root.SetActive(false);Object.Destroy(Root);}
                if(Meshes!=null)foreach(var mesh in Meshes)if(mesh)Object.Destroy(mesh);
                Meshes=null;Root=null;
            }
            internal void Install(Mesh[] group,bool detail,Material material,Destruction damage,FacilitySections sections){
                Release();
                Meshes=group;Detail=detail;MapHidden=false;
                Alt=Levels.Altitude;
                Root=new GameObject("ReCivil "+Field.Code+" terminals",typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                Root.GetComponent<MeshFilter>().sharedMesh=group[0];
                Root.GetComponent<MeshRenderer>().sharedMaterial=material;
                MeshRenderer[] parts=null;
                if(group.Length>1){
                    parts=new MeshRenderer[group.Length-1];
                    for(int i=1;i<group.Length;i++){
                        var child=new GameObject("Terminal section "+i,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                        child.transform.SetParent(Root.transform,false);
                        child.GetComponent<MeshFilter>().sharedMesh=group[i];
                        parts[i-1]=child.GetComponent<MeshRenderer>();
                        parts[i-1].sharedMaterial=material;
                    }
                }
                Contact.Bind(damage,Field.Code,Root,sections,true,parts);
            }
        }
        sealed class Job {
            internal Instance Owner;
            internal bool Detail,Preview;
            internal Task<TerminalGrade> Read;
            internal Task<FacilitySections> Work;
            internal Batch.Transfer.Prepared Prepared;
        }
        readonly TerminalAtlas atlas;
        readonly List<Instance> visible=new List<Instance>();
        readonly HashSet<string> failed=new HashSet<string>();
        readonly List<Runway> candidates=new List<Runway>();
        Job pending;
        readonly Batch.Transfer transfer=new Batch.Transfer();
        bool usePages=true;
        void CancelJob(){
            transfer.Cancel();
            if(pending==null)return;
            Observe(pending.Read);Observe(pending.Work);pending=null;
        }
        Mesh[] Upload(Batch model,Batch.Transfer.Prepared plan,string code){
            if(plan!=null){
                try{
                    if(!transfer.Active){
                        transfer.Begin(plan,code+" terminal complex");
                        return null;
                    }
                    return transfer.Step();
                }catch(Exception error){
                    // Some drivers or older runtimes may decline the explicit
                    // layout. Keep every face and retry using Unity's list API.
                    transfer.Cancel();
                    usePages=false;
                    Debug.LogWarning("[ReCivil] Terminal upload fallback at "+code+": "+error.GetBaseException().Message);
                }
            }
            return new[]{model.Upload(code+" terminal complex")};
        }

        internal TerminalScene(string folder){atlas=new TerminalAtlas(folder);}
        internal bool TryEnvelope(string code,out Entry entry)=>atlas.Fields.TryGetValue(code,out entry);
        internal bool Mapped(string code)=>atlas.Fields.ContainsKey(code) && !failed.Contains(code);
        // Terminal canopies and elevated connectors span live traffic. Reserve
        // their volumes for the building pass only. Transport never reads
        // these masks, so the surveyed decks and service roads stay open.
        static void ExtraPlots(Grid grid,Vector2 origin,Vector2 corner,float[] data){
            for(int i=0;i<data.Length;i+=5){
                var centre=origin+new Vector2(data[i],data[i+1]);
                float yaw=data[i+4]*Mathf.Deg2Rad;
                var axis=new Vector2(Mathf.Sin(yaw),Mathf.Cos(yaw))*(data[i+3]*.5f);
                var box=new Grid.Clearance(centre-axis,centre+axis,data[i+2],true);
                if(!box.Overlaps(-corner,corner))continue;
                if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
                grid.Clearances.Add(box);
            }
        }
        // Pure geometry, independent of the displayed terminal and of survey
        // rendering failures. Include airside service and boarding corridors.
        internal void ProtectTraffic(Grid grid,string code){
            if(!atlas.Fields.TryGetValue(code,out var entry))return;
            var anchor=grid.Local(entry.Lat,entry.Lon);
            foreach(var distant in entry.Outlying){
                var p=anchor+distant.Centre;
                grid.ExcludeTraffic(new Grid.Clearance(p-Vector2.up*80,p+Vector2.up*80,160));
            }
            foreach(var z in entry.Zones){
                var origin=grid.Local(z.Lat,z.Lon);
                var axis=(z.B-z.A).normalized;
                if(axis.sqrMagnitude<.5f)axis=Vector2.up;
                grid.ExcludeTraffic(new Grid.Clearance(origin+z.A-axis*85,origin+z.B+axis*85,z.Width+170));
            }
        }
        internal void Protect(Grid grid,RunwayIndex index){
            // A terminal can sit kilometres from the first runway. Search by
            // the primary midpoint once, followed by each rotated envelope.
            index.Query(grid.Lat,grid.Lon,grid.Size*.72+10500,candidates);
            var corner=Vector2.one*(grid.Size*.5f);
            foreach(var r in candidates){
                if(!r.Primary || failed.Contains(r.Code) || !atlas.Fields.TryGetValue(r.Code,out var e))continue;
                Vector2 origin=grid.Local(e.Lat,e.Lon);
                if(e.Code=="OTHH")ExtraPlots(grid,origin,corner,TerminalOTHH.ExtraMasks);
                if(e.Code=="VIDP")ExtraPlots(grid,origin,corner,TerminalVIDP.ExtraMasks);
                if(e.Code=="HECA")ExtraPlots(grid,origin,corner,TerminalHECA.ExtraMasks);
                if(e.Code=="FACT")ExtraPlots(grid,origin,corner,TerminalFACT.ExtraMasks);
                if(e.Code=="NZAA")ExtraPlots(grid,origin,corner,TerminalNZAA.ExtraMasks);
                if(e.Code=="VABB")ExtraPlots(grid,origin,corner,TerminalVABB.ExtraMasks);
                if(e.Code=="VTBS")ExtraPlots(grid,origin,corner,TerminalVTBS.ExtraMasks);
                if(e.Code=="KATL")ExtraPlots(grid,origin,corner,TerminalKATL.ExtraMasks);
                if(e.Code=="RCTP")ExtraPlots(grid,origin,corner,TerminalRCTP.ExtraMasks);
                float radius=grid.Size*.72f+950;
                var covers=TerminalMesh.Plot(e.Code);
                if(covers!=null && e.Distance2(grid.Lat,grid.Lon)<=radius*radius){
                    if(grid.TerminalPlots==null)grid.TerminalPlots=new List<Func<Vector2,bool>>();
                    grid.TerminalPlots.Add(p=>covers(p.x-origin.x,p.y-origin.y));
                    // An entrance ramp may continue onto an adjacent tile that
                    // has no terminal building. Clip its surveyed deck there too.
                    var bridge=TerminalMesh.BridgeDeck(e.Code);
                    if(bridge!=null){
                        if(grid.BridgeSources==null)grid.BridgeSources=new List<Func<RoadFloor>>();
                        if(grid.DeckDatums==null)grid.DeckDatums=new List<Grid.DeckDatum>();
                        grid.DeckDatums.Add(new Grid.DeckDatum(origin,e.Lat,e.Lon));
                        grid.BridgeSources.Add(()=>bridge(origin));
                        if(e.Code=="SCEL")grid.BridgeSources.Add(()=>TerminalSCEL.UpperFloor(origin));
                    }
                }
                bool overlaps=false;
                foreach(var z in e.Zones){
                    var p=grid.Local(z.Lat,z.Lon);
                    var n=(z.B-z.A).normalized;
                    var mask=new Grid.Clearance(p+z.A-n*5,p+z.B+n*5,z.Width+10);
                    if(!mask.Overlaps(-corner,corner))continue;
                    if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
                    grid.Clearances.Add(mask);
                    overlaps=true;
                }
                if(!overlaps)continue;
                if(grid.FloorSources==null)grid.FloorSources=new List<Action<List<RoadFloor>>>();
                var field=e;
                var source=atlas;
                grid.FloorSources.Add(floors=>source.Floors(field,origin,corner,floors));
            }
        }
        internal void Hide(){
            foreach(var item in visible)Area.ShowSurface(item.Root,false,ref item.MapHidden);
        }
        internal void Scan(RunwayIndex index,double lat,double lon,bool lite,float precision,VegetationBridge.Site stock){
            double radius=lite?6300:12600;
            index.Query(lat,lon,radius+10500,candidates);
            foreach(var active in visible)active.Distance=double.MaxValue;
            foreach(var r in candidates){
                if(!r.Primary || failed.Contains(r.Code) || !atlas.Fields.TryGetValue(r.Code,out var e))continue;
                double distance=e.Distance2(lat,lon);
                if(distance>radius*radius)continue;
                if(stock.Measured){
                    bool occupied=false;
                    foreach(var z in e.Zones)
                        if(Airfields.Intersects(stock,z.Lat,z.Lon,z.A,z.B,z.Width*.5f)){
                            occupied=true;break;
                        }
                    if(occupied)continue;
                }
                Instance item=null;
                foreach(var old in visible)if(old.Field==e){item=old;break;}
                if(item==null){item=new Instance{Field=e};visible.Add(item);}
                item.Distance=distance;
                double reach=((lite?1600:3650)+(item.Detail?520:0))*(.12+.88*precision);
                item.Requested=distance<reach*reach;
            }
            visible.Sort((a,b)=>a.Distance.CompareTo(b.Distance));
            for(int i=visible.Count-1;i>=0;i--){
                if(i<(lite?3:7) && visible[i].Distance!=double.MaxValue)break;
                visible[i].Release();visible.RemoveAt(i);
            }
        }

        void Drop(Instance item,Exception error){
            failed.Add(item.Field.Code);
            visible.Remove(item);item.Release();
            Debug.LogWarning("[ReCivil] Reverting to the runway apron for "+item.Field.Code+". "+error.GetBaseException().Message);
        }
        static void Observe(Task task){
            if(task==null)return;
            if(task.IsCompleted){
                if(task.IsFaulted)task.Exception.Handle(ex=>true);
            }else task.ContinueWith(t=>t.Exception.Handle(ex=>true),TaskContinuationOptions.OnlyOnFaulted);
        }
        // Create the terrain and reader callbacks only when their jobs are due.
        static bool AdvanceGrade(TerminalGrade levels,CelestialBody body){
            return levels.Advance(3,body.Radius,(lat,lon)=>body.TerrainAltitude(lat,lon,true));
        }
        Task<TerminalGrade> ReadGrade(Entry field)=>Task.Run(()=>new TerminalGrade(atlas.Read(field)));
        // Decode on a worker. On the main thread spend at most three height
        // queries per frame and never upload alongside a runway. Then build
        // on a worker again. Do not retain a stale root during fast travel.
        internal void Tick(CelestialBody body,Material material,bool stripBuilt,bool render){
            bool warp=TimeWarp.CurrentRate>1 && TimeWarp.WarpMode==TimeWarp.Modes.HIGH;
            if(pending!=null && !visible.Contains(pending.Owner))CancelJob();
            if(render && pending!=null && !stripBuilt && !warp){
                var job=pending;
                var item=job.Owner;
                try {
                    if(job.Read!=null && job.Read.IsCompleted){
                        item.Levels=job.Read.GetAwaiter().GetResult();
                        job.Read=null;
                    }
                    if(job.Work==null && item.Levels!=null){
                        var levels=item.Levels;
                        if(AdvanceGrade(levels,body)){
                            // Give a cold arrival a complete distant mesh first.
                            // Keep it visible until the final close-up page is ready.
                            job.Preview=item.Meshes==null && item.Requested && TerminalMesh.Plot(item.Field.Code)!=null;
                            job.Detail=item.Requested && !job.Preview;
                            var paged=usePages;
                            job.Work=Task.Run(()=>{
                                var model=TerminalMesh.Build(levels.Data,job.Detail,levels);
                                var sections=new FacilitySections(model,item.Field.Code);
                                if(paged && model.V.Count>Batch.Transfer.PageSize*2)
                                    job.Prepared=new Batch.Transfer.Prepared(model);
                                return sections;
                            });
                        }
                    }else if(job.Work!=null && job.Work.IsCompleted){
                        if((!job.Preview && item.Requested!=job.Detail) || item.Contact.Busy){
                            CancelJob();
                        }else{
                            var sections=job.Work.GetAwaiter().GetResult();
                            var next=Upload(sections.Model,job.Prepared,item.Field.Code);
                            if(next!=null){
                                pending=null;
                                item.Install(next,job.Detail,material,Damage,sections);
                            }
                        }
                    }
                }catch(Exception error){
                    CancelJob();Drop(item,error);
                }
            }
            foreach(var item in visible){
                Area.ShowSurface(item.Root,render,ref item.MapHidden);
                item.Rebase(body);
                if(!render || pending!=null || warp || item.Contact.Busy || item.Meshes!=null && item.Detail==item.Requested)continue;
                pending=new Job{Owner=item};
                if(item.Levels==null)pending.Read=ReadGrade(item.Field);
            }
        }
        public void Dispose(){
            foreach(var item in visible)item.Release();
            visible.Clear();
            CancelJob();
            transfer.Dispose();
        }
    }
}
