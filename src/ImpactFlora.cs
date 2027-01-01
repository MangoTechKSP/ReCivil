using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        bool FloraVisible=>bridge!=null && SystemInfo.supportsInstancing &&
            (mode>0 || savedSites.Count>0 || previewSite!=null);

        // Query and commit run synchronously in the shared nearest-hit dispatcher.
        // A losing candidate cannot break a plant or create a persistent entry.
        bool TryFloraTrace(Vector3 start,Vector3 end,float before,out float fraction){
            fraction=before;
            return FloraVisible && treeContacts.Trace(areas,earth,bridge.Ksc,mode==0,geology,
                start,end,lite,ref fraction);
        }
        void CommitFloraTrace(Vector3 velocity,float hp){
            treeContacts.Commit(velocity,hp);
        }
        void FloraBlast(Vector3 centre,float radius,float hp){
            if(FloraVisible && radius>0 && hp>0)
                treeContacts.Blast(areas,earth,bridge.Ksc,mode==0,geology,centre,radius,hp,lite);
        }
        void UpdateTreeSolids(){
            var v=FlightGlobals.ActiveVessel;
            if(!ContactOptions.SolidTrees || !show || !active || transfer.Busy || mapSleeping || MapView.MapIsEnabled ||
                TimeWarp.CurrentRate>4 || !FloraVisible || !v || !v.loaded || v.packed ||
                v.mainBody!=earth || v.heightFromTerrain>75 || v.srfSpeed>50){
                treeContacts.ClearSolids();
                return;
            }
            if(FlightDriver.Pause)return;
            treeContacts.Solids(areas,earth,bridge.Ksc,mode==0,geology,v,lite);
        }
    }

    internal sealed partial class TreeContacts {
        // A large event can cover millions of potential grass samples. Keep
        // its sphere in tile space and test only roots actually visited by
        // rendering or contact queries. Heights matter on steep terrain.
        internal sealed class Clearings {
            struct Sphere {
                internal Vector3 Centre;
                internal float Radius;
            }
            readonly List<Sphere> cuts=new List<Sphere>();
            internal void Add(Vector3 centre,float radius){
                for(int i=cuts.Count-1;i>=0;i--){
                    var old=cuts[i];
                    float gap=(centre-old.Centre).magnitude;
                    if(gap+radius<=old.Radius)return;
                    if(gap+old.Radius<=radius)cuts.RemoveAt(i);
                }
                cuts.Add(new Sphere{Centre=centre,Radius=radius});
            }
            internal bool Contains(Vector3 root){
                for(int i=cuts.Count-1;i>=0;i--){
                    var s=cuts[i];
                    if((root-s.Centre).sqrMagnitude<=s.Radius*s.Radius)return true;
                }
                return false;
            }
        }
        // Detached tiles retain coordinates and value types only. Key by XY in the
        // local horizontal frame, never by a transient cache index or world height.
        sealed class Page {
            public HashSet<Vector2> Cut;
            public Clearings Cleared;
            public readonly Dictionary<Vector2,Timber> Wild=new Dictionary<Vector2,Timber>();
            public readonly Dictionary<Vector2,Timber> Placed=new Dictionary<Vector2,Timber>();
        }
        readonly Dictionary<int,Page> pages=new Dictionary<int,Page>();
        static int Key(Grid grid)=>grid.X+Grid.N*grid.Y;
        static Vector2 Ground(Vector3 p)=>new Vector2(p.x,p.z);
        public void Detach(Area a){
            if(candidate.Area==a)candidate=default;
            for(int i=live.Count-1;i>=0;i--)if(live[i].Area==a)Release(i);
            if(a.G.Distant || a.Canopy==null)return;
            int key=Key(a.G);
            pages.TryGetValue(key,out var page);
            if(a.CutRoots!=null || a.Cleared!=null){
                if(page==null)pages[key]=page=new Page();
                page.Cut=a.CutRoots;
                page.Cleared=a.Cleared;
            }
            foreach(var group in a.Canopy.Groups){
                if(group.Broken==null)continue;
                if(page==null)pages[key]=page=new Page();
                foreach(var tree in group.Items)if(group.Broken.TryGetValue(tree.Centre,out var timber))
                    (tree.Placed?page.Placed:page.Wild)[Ground(tree.Centre)]=timber;
            }
        }
        public void Restore(Area a){
            if(a.G.Distant || a.Canopy==null || !pages.TryGetValue(Key(a.G),out var page))return;
            a.CutRoots=page.Cut;
            a.Cleared=page.Cleared;
            if(page.Placed.Count+page.Wild.Count==0)return;
            foreach(var group in a.Canopy.Groups)foreach(var t in group.Items){
                if(!(t.Placed?page.Placed:page.Wild).TryGetValue(Ground(t.Centre),out var snap))continue;
                if(group.Broken==null)group.Broken=new Dictionary<Vector3,Timber>();
                group.Broken[t.Centre]=snap;
            }
        }
        public void Repair(List<Area> areas){
            pages.Clear();candidate=default;ClearSolids();
            foreach(var a in areas){a.CutRoots=null;a.Cleared=null;}
            Reset(areas);
        }

        struct Filter {
            internal bool PlacedOnly,NearKsc;
            readonly SurfaceExclusions denied;
            readonly VegetationBridge.Site ksc;
            readonly Vector3 origin;
            public Filter(Area a,CelestialBody body,VegetationBridge.Site site,bool manual,GeologyScene geology){
                PlacedOnly=manual;
                denied=new SurfaceExclusions(a.G,geology);
                ksc=site;origin=site.Enabled?a.Root.transform.InverseTransformPoint(site.Centre(body)):default;
                NearKsc=site.Enabled && Mathf.Abs(origin.y)<12000 &&
                    Mathf.Max(Mathf.Abs(origin.x),Mathf.Abs(origin.z))<=a.G.Size*.5f+site.Radius+40;
            }
            public bool Low(Vector3 p)=>!PlacedOnly && !denied.Hides(p) && !ksc.Excludes(origin,p,3);
            public bool Allows(Canopy.Group cell,Canopy.Tree t)=>
                (t.Placed || !PlacedOnly && !denied.Hides(t.Centre)) &&
                !ksc.Excludes(origin,t.Centre,t.Local.m11*(t.Type==0?10:6)) &&
                (cell.Broken==null || !cell.Broken.ContainsKey(t.Centre));
        }

        // The solids are trunks only. Wind, crowns and ground cover do not move
        // vessels. Hold the nearest few trunks, avoid birthing one inside a Part.
        struct Trunk {
            internal Area Area;
            internal Canopy.Tree Tree;
            internal Canopy.Group Group;
            internal CapsuleCollider Shape;
            internal float Distance;
        }
        internal int SolidCount=>live.Count;
        readonly List<Trunk> nearby=new List<Trunk>(64),live=new List<Trunk>(32);
        readonly Collider[] overlap=new Collider[32];
        float nextSolid;
        Vector3 solidEye;
        bool solidsFaulted;
        static readonly Comparison<Trunk> trunkOrder=ByRange;
        static int ByRange(Trunk a,Trunk b)=>a.Distance.CompareTo(b.Distance);
        void Release(int i){
            var shape=live[i].Shape;
            if(shape){shape.enabled=false;UnityEngine.Object.Destroy(shape.gameObject);}
            live.RemoveAt(i);
        }
        void Drop(Area a,Vector3 centre){
            for(int i=live.Count-1;i>=0;i--)
                if(live[i].Area==a && live[i].Tree.Centre.Equals(centre))Release(i);
        }
        public void ClearSolids(){
            for(int i=live.Count-1;i>=0;i--)Release(i);
            nearby.Clear();nextSolid=0;
        }
        bool Occupied(Vector3 foot,Vector3 up,float height,float radius){
            int n=Physics.OverlapCapsuleNonAlloc(foot+up*radius,foot+up*(height-radius),radius+.3f,
                overlap,~0,QueryTriggerInteraction.Ignore);
            bool busy=n==overlap.Length;
            for(int i=0;i<n;i++){
                if(overlap[i] && overlap[i].GetComponentInParent<Part>())busy=true;
                overlap[i]=null;
            }
            return busy;
        }
        public void Solids(List<Area> areas,CelestialBody earth,VegetationBridge.Site site,bool placedOnly,GeologyScene geology,Vessel v,bool lite){
            if(solidsFaulted)return;
            try{
                var eye=(Vector3)v.CoM;
                for(int i=live.Count-1;i>=0;i--){
                    var it=live[i];
                    if(!it.Shape || !it.Area.Root || !it.Area.Root.activeInHierarchy ||
                        it.Group.Broken!=null && it.Group.Broken.ContainsKey(it.Tree.Centre))Release(i);
                }
                if(nextSolid>Time.fixedTime && nextSolid-Time.fixedTime<.2f && (eye-solidEye).sqrMagnitude<25)return;
                nextSolid=Time.fixedTime+.125f;solidEye=eye;
                float limit=lite?35:64;
                nearby.Clear();
                foreach(var a in areas){
                    if(!Ready(a))continue;
                    var here=a.Root.transform.InverseTransformPoint(eye);
                    if(Mathf.Max(Mathf.Abs(here.x),Mathf.Abs(here.z))>a.G.Size*.5f+limit)continue;
                    var filter=new Filter(a,earth,site,placedOnly,geology);
                    foreach(var cell in a.Canopy.Groups){
                        if(cell.Bounds.SqrDistance(here)>(limit+30)*(limit+30))continue;
                        foreach(var tree in cell.Items){
                            float d=(tree.Centre-here).sqrMagnitude;
                            if(d>limit*limit || !filter.Allows(cell,tree))continue;
                            nearby.Add(new Trunk{Area=a,Tree=tree,Group=cell,Distance=d});
                        }
                    }
                }
                nearby.Sort(trunkOrder);
                int cap=Math.Min(lite?12:28,nearby.Count);
                for(int i=live.Count-1;i>=0;i--){
                    var active=live[i];bool keep=false;
                    for(int j=0;j<cap;j++){
                        var match=nearby[j];
                        if(active.Area!=match.Area || !active.Tree.Centre.Equals(match.Tree.Centre))continue;
                        match.Shape=active.Shape;nearby[j]=match;keep=true;break;
                    }
                    if(!keep)Release(i);
                }
                for(int i=0;i<cap;i++){
                    var item=nearby[i];
                    if(item.Shape)continue;
                    var tree=item.Tree;
                    var local=tree.Local.MultiplyPoint3x4(Vector3.zero);
                    var root=item.Area.Root.transform;
                    float radius=tree.Local.m11*(tree.Variety==1?.17f:tree.Type==1?.22f:.27f);
                    float height=tree.Local.m11*(tree.Type==1?9:tree.Type==2?7.7f:6.1f);
                    if(Occupied(root.TransformPoint(local),root.up,height,radius))continue;
                    var obj=new GameObject("ReCivil trunk"){layer=15};
                    obj.SetActive(false);
                    obj.transform.SetParent(root,false);
                    obj.transform.localPosition=local;
                    var shape=obj.AddComponent<CapsuleCollider>();
                    shape.direction=1;shape.radius=radius;shape.height=height;shape.center=Vector3.up*(height*.5f);
                    item.Shape=shape;live.Add(item);
                    obj.SetActive(true);
                }
                nearby.Clear();
            }catch(Exception e){
                solidsFaulted=true;ClearSolids();
                Debug.LogWarning("[ReCivil] Tree solids disabled: "+e.Message);
            }
        }

        static bool Ready(Area a)=>a!=null && a.Root && a.Root.activeInHierarchy &&
            !a.G.Distant && a.Canopy!=null && a.Flags!=null;
        struct Hit {
            public Area Area;
            public Canopy.Group Group;
            public Canopy.Tree Tree;
            public Vector2 Root;
            public float Fraction;
        }
        Hit candidate;
        void BreakTree(Area area,Canopy.Group cell,Canopy.Tree tree,Vector3 push){
            if(cell.Broken!=null && cell.Broken.ContainsKey(tree.Centre))return;
            var point=Ground(tree.Centre);
            var direction=Ground(push);
            if(direction.sqrMagnitude<.00001f)direction=Ground(tree.Local.MultiplyVector(Vector3.forward));
            float length=Mathf.Max(1,tree.Local.m11*8);
            float slope=Mathf.Atan2(area.G.H(point+direction.normalized*length)-area.G.H(point),length)*Mathf.Rad2Deg;
            if(cell.Broken==null)cell.Broken=new Dictionary<Vector3,Timber>();
            cell.Broken.Add(tree.Centre,Timber.Snap(tree,Time.time,push,slope));
            Drop(area,tree.Centre);
        }
        static void Cut(Area a,Vector2 p){
            if(a.CutRoots==null)a.CutRoots=new HashSet<Vector2>();
            a.CutRoots.Add(p);
        }
        public void Commit(Vector3 velocity,float hp){
            var hit=candidate;candidate=default;
            if(!Ready(hit.Area) || !(hp>0))return;
            if(hit.Group==null)Cut(hit.Area,hit.Root);
            else if(!ContactOptions.StrongTrees || hp>=25)
                BreakTree(hit.Area,hit.Group,hit.Tree,hit.Area.Root.transform.InverseTransformDirection(velocity));
        }

        static bool Axis(float start,float delta,float centre,float half,ref float lo,ref float hi){
            float x=centre-start;
            if(Mathf.Abs(delta)<1e-6f)return Mathf.Abs(x)<=half;
            float a=(x-half)/delta,b=(x+half)/delta;
            lo=Mathf.Max(lo,Mathf.Min(a,b));hi=Mathf.Min(hi,Mathf.Max(a,b));return hi>=lo;
        }
        static bool Box(Path p,Vector3 centre,Vector3 pad,out float entry){
            entry=0;float end=1;
            var d=p.B-p.A;
            var h=pad+p.Half;
            return Axis(p.A.x,d.x,centre.x,h.x,ref entry,ref end) &&
                Axis(p.A.z,d.z,centre.z,h.z,ref entry,ref end) &&
                Axis(p.A.y,d.y,centre.y,h.y,ref entry,ref end);
        }
        static bool Within(Path path,float half){
            return Mathf.Min(path.A.x,path.B.x)-path.Half.x<=half && Mathf.Max(path.A.x,path.B.x)+path.Half.x>=-half &&
                Mathf.Min(path.A.z,path.B.z)-path.Half.z<=half && Mathf.Max(path.A.z,path.B.z)+path.Half.z>=-half;
        }
        public bool Trace(List<Area> areas,CelestialBody body,VegetationBridge.Site site,bool placed,GeologyScene geology,
                          Vector3 start,Vector3 end,bool lite,ref float before){
            candidate=new Hit{Fraction=before};
            foreach(var a in areas){
                if(!Ready(a))continue;
                var local=a.WeaponFrame(Time.frameCount,Time.fixedTime);
                var path=new Path{A=local.MultiplyPoint3x4(start),B=local.MultiplyPoint3x4(end)};
                if(!Within(path,a.G.Size*.5f+32))continue;
                var filter=new Filter(a,body,site,placed,geology);
                foreach(var cell in a.Canopy.Groups){
                    if(!Box(path,cell.Centre,Vector3.one*cell.Radius,out var first) || first>=candidate.Fraction)continue;
                    foreach(var t in cell.Items){
                        if(!Box(path,t.Centre,Vector3.one*(10*t.Local.m11),out float firstTree) || firstTree>=candidate.Fraction ||
                            !filter.Allows(cell,t) || !Timber.Contact(t,path.A,path.B,Vector3.zero))continue;
                        // Reuse the trunk/crown test to locate first contact. A
                        // shorter segment remains intersecting after this point.
                        float lo=0,hi=1;
                        if(Timber.Contact(t,path.A,path.A,Vector3.zero))hi=0;
                        else for(int k=0;k<19;k++){
                            float u=(lo+hi)*.5f;
                            if(Timber.Contact(t,path.A,Vector3.Lerp(path.A,path.B,u),Vector3.zero))hi=u;
                            else lo=u;
                        }
                        if(hi<candidate.Fraction)candidate=new Hit{Area=a,Group=cell,Tree=t,Fraction=hi};
                    }
                }
                if(!placed)GroundSweep(a,path,filter,lite,true,0);
            }
            if(candidate.Area==null)return false;
            before=candidate.Fraction;return true;
        }
        public void Blast(List<Area> areas,CelestialBody body,VegetationBridge.Site site,bool placed,GeologyScene geology,
                          Vector3 centre,float radius,float hp,bool lite){
            foreach(var a in areas){
                if(!Ready(a))continue;
                var local=a.WeaponFrame(Time.frameCount,Time.fixedTime);
                var p=local.MultiplyPoint3x4(centre);
                var path=new Path{A=p,B=p,Half=Vector3.one*radius};
                if(!Within(path,a.G.Size*.5f+32))continue;
                var filter=new Filter(a,body,site,placed,geology);
                foreach(var cell in a.Canopy.Groups){
                    if(cell.Bounds.SqrDistance(p)>(radius+40)*(radius+40))continue;
                    foreach(var tree in cell.Items){
                        if(!filter.Allows(cell,tree))continue;
                        var axis=tree.Centre-p;
                        float h=tree.Local.m11;
                        float dy=Mathf.Max(0,Mathf.Abs(axis.y)-6*h);
                        float distance=Mathf.Sqrt(axis.x*axis.x+axis.z*axis.z+dy*dy);
                        float reach=radius+.3f*h;
                        if(distance>reach || ContactOptions.StrongTrees && hp*(1-distance/reach)<25)continue;
                        BreakTree(a,cell,tree,axis);
                    }
                }
                if(placed)continue;
                if(radius<100)GroundSweep(a,path,filter,lite,false,radius);
                else{
                    if(a.Cleared==null)a.Cleared=new Clearings();
                    a.Cleared.Add(p,radius);
                }
            }
        }
        void TryRoot(Area a,Path path,Filter filter,Vector3 p,int id,float scale,bool query,float radius){
            if(Mathf.Min(path.A.x,path.B.x)-path.Half.x>p.x+scale ||
                Mathf.Max(path.A.x,path.B.x)+path.Half.x<p.x-scale ||
                Mathf.Min(path.A.z,path.B.z)-path.Half.z>p.z+scale ||
                Mathf.Max(path.A.z,path.B.z)+path.Half.z<p.z-scale || !filter.Low(p))return;
            var key=Ground(p);
            if(a.CutRoots!=null && a.CutRoots.Contains(key) || a.Cleared!=null && a.Cleared.Contains(p))return;
            bool grass=id==3 || id==Foliage.LightGrass;
            float width=scale*(grass?.87f:id==Foliage.Sapling?.53f:.45f);
            float y=scale*(grass?.33f:id==Foliage.Sapling?1.03f:.48f);
            var box=p+Vector3.up*y;
            if(radius>0){
                var d=box-path.A;
                float dy=Mathf.Max(0,Mathf.Abs(d.y)-y);
                if(d.x*d.x+d.z*d.z+dy*dy>(radius+width)*(radius+width))return;
                Cut(a,key);return;
            }
            if(!Box(path,box,new Vector3(width,y+.06f,width),out float f))return;
            if(!query){Cut(a,key);return;}
            if(f<candidate.Fraction && (a.Burns==null || a.CharAt(key,Time.time)<.35f))
                candidate=new Hit{Area=a,Root=key,Fraction=f};
        }
        // Regenerate only candidate roots in the swept strip. Nothing records
        // the current camera, instancing buffer slots, or the displayed mesh ID.
        void GroundSweep(Area a,Path path,Filter filter,bool lite,bool query,float radius){
            if(filter.PlacedOnly || a.Flags==null)return;
            if(a.Understory!=null)foreach(var plant in a.Understory)
                TryRoot(a,path,filter,plant.Position,plant.Model,plant.Scale,query,radius);
            var grid=a.G;float half=grid.Size*.5f;
            var delta=path.B-path.A;
            float padX=path.Half.x+1.5f,padZ=path.Half.z+1.5f;
            int layers=Wilderness.Arid(grid.Climate) || grid.Climate==29?1:2;
            for(int layer=0;layer<layers;layer++){
                bool fill=layer==1;
                float sx=fill?Grove.ColumnStep:3,sz=fill?Grove.RowStep:3;
                int west=Mathf.FloorToInt(Mathf.Max(-half,Mathf.Min(path.A.x,path.B.x)-padX)/sx);
                int east=Mathf.FloorToInt(Mathf.Min(half,Mathf.Max(path.A.x,path.B.x)+padX)/sx);
                for(int x=west;x<=east;x++){
                    float lo=0,hi=query?Mathf.Min(1,candidate.Fraction):1;
                    if(!Axis(path.A.x,delta.x,(x+.5f)*sx,padX+sx*.5f,ref lo,ref hi))continue;
                    float za=path.A.z+lo*delta.z,zb=path.A.z+hi*delta.z;
                    int south=Mathf.FloorToInt(Mathf.Max(-half,Mathf.Min(za,zb)-padZ)/sz);
                    int north=Mathf.FloorToInt(Mathf.Min(half,Mathf.Max(za,zb)+padZ)/sz);
                    for(int z=south;z<=north;z++){
                        uint n=fill?Grove.Mix(unchecked((uint)(x*731523+z*374761393+grid.X+grid.Y*53087)^0x843b9741u)):
                            Grove.Mix(unchecked((uint)(x*731523+z*374761393+grid.X)));
                        var p=fill?new Vector2(x*sx+((z&1)==0?.3125f:.9375f)+((n&255)-127.5f)*.00234f,
                                                z*sz+.545f+(((n>>8)&255)-127.5f)*.0025f):
                                   new Vector2(x*3+(n&255)*.009f,z*3+((n>>8)&255)*.009f);
                        int i=(int)((p.x/grid.Size+.5f)*1024),j=(int)((p.y/grid.Size+.5f)*1024);
                        if(i<1 || i>1022 || j<1 || j>1022)continue;
                        int f=a.Flags[j*1024+i];
                        if((f&145)!=0 || (f&6)==0 || (fill && ((f&District.Meadow)==0 || (f&(District.Forest|District.Urban))!=0)))continue;
                        if(a.CutRoots!=null && a.CutRoots.Contains(p))continue;
                        float height=grid.H(p);
                        if(height<=0 || fill && height>1850)continue;
                        int id=fill?3:Grove.PrimaryModel(grid,f,height,n,x,z,lite);
                        if(id<0)continue;
                        float scale=fill?.99f+((n>>16)&255)*.00097f:.7f+((n>>16)&255)*.0035f;
                        if(id==3){
                            if(!fill && !lite)scale=.97f+((n>>16)&255)*.00112f;
                            float width=1.90f*Mathf.Min(1.4f,scale);
                            int span=Mathf.CeilToInt(width*1024/grid.Size);
                            if(i<span || j<span || i+span>=1024 || j+span>=1024)continue;
                            if(!Grove.GrassRoom(a.Flags,i,j,span)){
                                if(span!=2 || filter.NearKsc || grid.Clearances!=null || grid.Size<1024*1.90f*1.40f*.5f ||
                                    !Grove.GrassRoom(a.Flags,i,j,1))continue;
                                scale=grid.Size*(.9999f/(1024*1.90f));width=1.9f*scale;
                            }
                            if(grid.Clearances!=null){
                                bool blocked=false;
                                foreach(var zone in grid.Clearances)if(zone.Contains(p,width)){blocked=true;break;}
                                if(blocked)continue;
                            }
                            float ex=grid.H(p+Vector2.right)-height,ez=grid.H(p+Vector2.up)-height;
                            if(ex*ex+ez*ez>.86f)continue;
                        }
                        TryRoot(a,path,filter,Batch.P(p,height-.055f),id,scale,query,radius);
                    }
                }
            }
        }
    }
}
