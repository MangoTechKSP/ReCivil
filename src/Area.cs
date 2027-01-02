using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil
{
    internal sealed partial class Area:IDisposable
    {
        public readonly Grid G;
        public readonly GameObject Root;
        public readonly Canopy Canopy;
        public readonly Traffic Flow;
        public readonly Walkers Walkers;
        public bool TrafficActive,WalkingActive;
        public readonly float Highest=float.NegativeInfinity,Lowest=float.PositiveInfinity;
        int weaponFrame=-1;
        float weaponTime;
        Matrix4x4 weaponLocal;
        public Matrix4x4 WeaponFrame(int frame,float now){
            if(frame!=weaponFrame || weaponTime!=now){
                weaponFrame=frame;weaponTime=now;weaponLocal=Root.transform.worldToLocalMatrix;
            }
            return weaponLocal;
        }
        public readonly Housing Housing;
        public readonly int Inferred,Lamps,StreamedBuildings;
        public readonly Canopy Backdrop;
        public readonly List<Driver> ParkedCars;
        public readonly HashSet<int> Destroyed=new HashSet<int>();
        public readonly Dictionary<int,GameObject> Rubble=new Dictionary<int,GameObject>();
        public void RemoveRubble(int stamp){
            if(!Rubble.TryGetValue(stamp,out var shape))return;
            Rubble.Remove(stamp);
            var mesh=shape.GetComponent<MeshFilter>().sharedMesh;
            Fragments.Remove(mesh);
            shape.SetActive(false);
            Object.Destroy(mesh);
            Object.Destroy(shape);
        }
        public readonly List<Mesh> Fragments=new List<Mesh>();
        GameObject ruins,landmarkRuins;
        sealed class StructureRenderers {
            public MeshRenderer Near,Far,Glass;
            public List<MeshRenderer> Extra;
            public bool Damaged,Close,KeepGlass;
            public LandmarkShell Pierced;
        }
        Dictionary<int,StructureRenderers> structures;
        Texture2D missing;
        byte[] hidden;
        internal byte[] MissingLots=>hidden;
        // Individual landmarks disable their renderers directly. They do
        // not occupy the per-pixel damage mask used by ordinary lots.
        internal bool FixtureAttached(int id){
            return structures==null || !structures.TryGetValue(id,out var owner) || !owner.Damaged;
        }
        internal readonly Dictionary<int,District.MountGroup> Mounts;
        public readonly int Buildings,Routes,Landmarks,Estimated,Survey,Laser;
        public readonly byte[] Flags;
        public readonly List<Gardens.Sprig> Understory;
        internal HashSet<Vector2> CutRoots;
        internal TreeContacts.Clearings Cleared;
        internal sealed class Burn {
            internal Scorch Pattern;
            internal int Seed;
            internal Mesh Mesh;
            internal float Born;
        }
        internal List<Burn> Burns;
        internal void RemoveBurns(int? seed=null){
            if(Burns==null)return;
            for(int i=Burns.Count-1;i>=0;i--){
                var b=Burns[i];
                if(seed.HasValue && b.Seed!=seed.Value)continue;
                Object.Destroy(b.Mesh);Burns.RemoveAt(i);
            }
            if(Burns.Count==0)Burns=null;
        }
        internal float CharAt(Vector2 p,float now){
            float heat=0;
            foreach(var b in Burns)heat=Mathf.Max(heat,b.Pattern.Burn(p)*Mathf.Clamp01((now-b.Born)*.52f));
            return heat;
        }
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly MeshRenderer roads,boxes,detail,marks,farMarks,windows;
        bool closeUp,mapHidden;
        internal readonly bool HasPlatform;
        // This list is a scratch buffer on the Unity main thread. A map switch
        // affects renderers only, so no platform or building loses its collider.
        static readonly List<Renderer> visibility=new List<Renderer>();
        readonly Material mat;
        static readonly Grid Apron=new Grid(8192,8192);
        readonly string facilityKey;
        internal bool IsFacility=>facilityKey!=null;
        readonly MeshRenderer[] facilityParts;
        readonly MeshFilter[] facilityFilters;
        readonly Bounds facilityEnvelope;
        int facilityMaskRevision;
        internal bool Solid=true;
        string damageKey;
        internal string DamageKey=>facilityKey??(damageKey??(damageKey=G.Id));
        internal Area(string key,GameObject root,Housing housing,MeshRenderer[] parts=null){
            facilityParts=parts;
            Root=root;G=Apron;Housing=housing;facilityKey="facility/"+key;
            boxes=root.GetComponent<MeshRenderer>();
            // Terminal page zero lives on the root. Child pages are rigid for
            // the lifetime of this registration. Moving arms register separately.
            facilityFilters=new MeshFilter[1+(parts?.Length??0)];
            bool first=true;
            var fromWorld=root.transform.worldToLocalMatrix;
            var envelope=new Bounds();
            for(int i=0;i<facilityFilters.Length;i++){
                var r=i==0?boxes:parts[i-1];
                if(!r)continue;
                var filter=facilityFilters[i]=r.GetComponent<MeshFilter>();
                if(!filter || !filter.sharedMesh)continue;
                var bounds=filter.sharedMesh.bounds;
                if(i!=0)bounds=StreetProbe.MapBounds(bounds,fromWorld*r.localToWorldMatrix);
                if(first){first=false;envelope=bounds;}else envelope.Encapsulate(bounds);
            }
            facilityEnvelope=envelope;
            foreach(var lot in Housing.All){
                Highest=Mathf.Max(Highest,lot.Top);Lowest=Mathf.Min(Lowest,lot.Floor);
            }
        }
        public Area(District d,Material shared,Material glass,CelestialBody body,SiteUpload upload=null) {
            G=d.G;Buildings=d.Count;Routes=d.Routes;Landmarks=d.Special;Canopy=d.Canopy;Flow=d.Flow;Walkers=d.Walkers;Estimated=d.Estimated;Survey=d.Measured;
            Flags=d.Mask;Understory=d.Understory;Backdrop=d.Backdrop;ParkedCars=d.ParkedCars;mat=shared;Laser=d.Laser;
            Housing=d.Housing;Inferred=d.Inferred;Mounts=d.Mounts;
            RoadIndex=d.RoadIndex;
            if(RoadIndex!=null){
                Flow.RoadGap=RoadIndex.Gap;
                if(Walkers!=null)Walkers.RoadGap=RoadIndex.Gap;
            }
            Flow.Walls=Housing;Flow.Destroyed=Destroyed;
            if(Walkers!=null)Walkers.Destroyed=Destroyed;
            foreach(var lot in Housing.All){
                Highest=Mathf.Max(Highest,lot.ContactTop);Lowest=Mathf.Min(Lowest,lot.ContactFloor);
            }
            Lamps=d.Lamps;StreamedBuildings=d.StreamedBuildings;
            if(d.SiteError!=null)Debug.LogWarning("[ReCivil] "+d.SiteError);
            Root=new GameObject("ReCivil "+G.Id);
            Root.layer=15;
            Rebase(body);
            try {
                if(d.Pads.Triangles>0){
                    HasPlatform=true;
                    var pad=Create(d.Pads,"Site surface");
                    pad.shadowCastingMode=ShadowCastingMode.Off;
                    pad.gameObject.AddComponent<MeshCollider>().sharedMesh=pad.GetComponent<MeshFilter>().sharedMesh;
                }
                if(!G.Distant || d.FarIcons.Triangles==0)marks=Create(d.Icons,"Landmarks");
                roads=Create(d.Roads,"Roads");
                farMarks=Create(d.FarIcons,"Distant landmarks");
                windows=Create(d.Glazing,"Glazing");
                if(windows){windows.sharedMaterial=glass;windows.shadowCastingMode=ShadowCastingMode.Off;}
                if(d.Structures.Count>0){
                    structures=new Dictionary<int,StructureRenderers>();
                    foreach(var part in d.Structures){
                        // Imported models may have no far mesh. Keep their original
                        // geometry instead of dropping the site at the LOD boundary.
                        bool farOnly=G.Distant && part.Far.Triangles!=0;
                        var renderer=new StructureRenderers{Far=Create(part.Far,"Distant landmark"),KeepGlass=part.KeepGlass};
                        if(!farOnly){
                            renderer.Near=CreateSite(part.Near,"Landmark",renderer,upload,null);
                        }
                        if(!farOnly || part.KeepGlass)
                            renderer.Glass=CreateSite(part.Glass,"Landmark glazing",renderer,upload,glass);
                        structures.Add(part.LotId,renderer);
                    }
                }
                boxes=Create(d.Buildings,"City");detail=Create(d.Details,"Roofs");
            } catch {Dispose();throw;}
        }
        MeshRenderer CreateSite(Batch batch,string label,StructureRenderers owner,SiteUpload upload,Material glazing){
            if(batch.V.Count==0)return null;
            var pages=upload?.Take(batch);
            if(pages!=null)meshes.AddRange(pages);
            MeshRenderer first=null;
            int count=pages==null?1:pages.Length;
            for(int index=0;index<count;index++){
                var r=pages==null?Create(batch,label):Attach(pages[index],label);
                if(glazing){r.sharedMaterial=glazing;r.shadowCastingMode=ShadowCastingMode.Off;}
                if(index==0)first=r;
                else{
                    if(owner.Extra==null)owner.Extra=new List<MeshRenderer>(count-1);
                    owner.Extra.Add(r);
                }
            }
            return first;
        }
        MeshRenderer Create(Batch b,string label) {
            if(b.V.Count==0)return null;
            var mesh=b.Upload("ReCivil "+label,label=="Site surface");meshes.Add(mesh);
            return Attach(mesh,label);
        }
        MeshRenderer Attach(Mesh mesh,string label){
            var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
            go.transform.SetParent(Root.transform,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.GetComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.receiveShadows=true;
            r.shadowCastingMode=G.Distant || label=="Roads"?ShadowCastingMode.Off:ShadowCastingMode.On;
            r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return r;
        }
        internal int GatherFacility(List<StreetProbe.FacilityPage> pages,Matrix4x4 frame,Vector3 eye,int stamp){
            if(facilityFilters==null || !Root || !Root.activeInHierarchy)return stamp;
            var rootFrame=frame*Root.transform.localToWorldMatrix;
            if(!StreetProbe.InRange(StreetProbe.MapBounds(facilityEnvelope,rootFrame),eye))return stamp;
            for(int i=0;i<facilityFilters.Length;i++){
                var r=i==0?boxes:facilityParts[i-1];
                var filter=facilityFilters[i];
                if(!r || !r.enabled || r.forceRenderingOff || !r.gameObject.activeInHierarchy || !filter)continue;
                var mesh=filter.sharedMesh;
                if(!mesh)continue;
                var matrix=i==0?rootFrame:frame*r.localToWorldMatrix;
                var bounds=StreetProbe.MapBounds(mesh.bounds,matrix);
                if(!StreetProbe.InRange(bounds,eye))continue;
                pages.Add(new StreetProbe.FacilityPage{Mesh=mesh,Frame=matrix,Bounds=bounds,Missing=missing});
                // Hash only nearby, visible pages. Ignore floating-origin noise.
                unchecked{
                    stamp=stamp*31+mesh.GetInstanceID();
                    stamp=stamp*31+facilityMaskRevision;
                    var c=bounds.center;
                    stamp=stamp*31+Mathf.RoundToInt(c.x*.25f);
                    stamp=stamp*31+Mathf.RoundToInt(c.y*.25f);
                    stamp=stamp*31+Mathf.RoundToInt(c.z*.25f);
                    for(int row=0;row<3;row++)for(int col=0;col<3;col++)
                        stamp=stamp*31+Mathf.RoundToInt(matrix[row,col]*32);
                }
            }
            // Collapsed sections have independent meshes without an intact
            // section mask. Do not hide them twice in the reflection pass.
            foreach(var item in Rubble.Values){
                if(!item || !item.activeInHierarchy)continue;
                var mesh=item.GetComponent<MeshFilter>().sharedMesh;
                if(!mesh)continue;
                var m=frame*item.transform.localToWorldMatrix;
                var b=StreetProbe.MapBounds(mesh.bounds,m);
                if(!StreetProbe.InRange(b,eye))continue;
                pages.Add(new StreetProbe.FacilityPage{Mesh=mesh,Frame=m,Bounds=b});
                stamp=unchecked(stamp*31+mesh.GetInstanceID());
            }
            return stamp;
        }
        public void Reflect(StreetProbe probe,Vector3 offset){
            if(facilityFilters!=null)return; // GatherFacility handles all pages.
            if(boxes && boxes.enabled)probe.Add(boxes.GetComponent<MeshFilter>().sharedMesh,offset,missing,facilityKey!=null);
            foreach(var item in Rubble.Values)
                if(item && item.activeInHierarchy)probe.Add(item.GetComponent<MeshFilter>().sharedMesh,offset);
            if(farMarks)probe.Add(farMarks.GetComponent<MeshFilter>().sharedMesh,offset);
            if(structures!=null)foreach(var part in structures.Values)
                if(!part.Damaged && part.Far)probe.Add(part.Far.GetComponent<MeshFilter>().sharedMesh,offset);
        }
        GameObject DamageRoot(ref GameObject parent){
            if(!parent){
                parent=new GameObject("ReCivil local damage"){layer=15};
                parent.transform.SetParent(Root.transform,false);
            }
            return parent;
        }
        static void PaneProperties(StructureRenderers part,MaterialPropertyBlock props){
            if(!part.Glass)return;
            part.Glass.SetPropertyBlock(props);
            if(part.Extra!=null)foreach(var page in part.Extra)
                if(page && page.sharedMaterial==part.Glass.sharedMaterial)page.SetPropertyBlock(props);
        }
        internal GameObject BreakGlass(Lot lot,GlassBreaks breaks){
            if(structures==null || !structures.TryGetValue(lot.Id,out var part) ||
               part.Damaged || !part.Glass || lot.Shell==null || !lot.Shell.HasWindows)return null;
            var props=new MaterialPropertyBlock();
            props.SetVectorArray("_PaneHoles",breaks.Holes);
            props.SetFloat("_PaneCount",breaks.Count);
            PaneProperties(part,props);
            part.Pierced=lot.Shell;
            lot.Shell.Broken=breaks;
            if(part.Near){
                part.Close=true;part.Near.enabled=true;
                if(part.Far)part.Far.enabled=false;
            }
            part.Glass.enabled=true;
            return DamageRoot(ref landmarkRuins);
        }
        public GameObject Mark(int id,bool defer=false){
            if(structures!=null && structures.TryGetValue(id,out var part)){
                if(part.Pierced!=null)part.Pierced.Broken=null;
                part.Damaged=true;
                if(part.Near)part.Near.enabled=false;
                if(part.Far)part.Far.enabled=false;
                if(part.Glass)part.Glass.enabled=false;
                if(part.Extra!=null)foreach(var page in part.Extra)page.enabled=false;
                return DamageRoot(ref landmarkRuins);
            }
            if(!missing){
                missing=new Texture2D(256,256,TextureFormat.R8,false,true){filterMode=FilterMode.Point};
                hidden=new byte[65536];
                var props=new MaterialPropertyBlock();props.SetFloat("_HasDamage",facilityKey==null?1:2);props.SetTexture("_Missing",missing);
                if(boxes)boxes.SetPropertyBlock(props);if(detail)detail.SetPropertyBlock(props);
                if(facilityParts!=null)foreach(var page in facilityParts)if(page)page.SetPropertyBlock(props);
            }
            if(facilityFilters!=null)facilityMaskRevision++;
            hidden[id]=255;if(!defer)PublishDamage();
            return DamageRoot(ref ruins);
        }
        internal void PublishDamage(){
            if(!missing)return;
            missing.LoadRawTextureData(hidden);missing.Apply(false,false);
        }
        public void Repair(){
            RepairRoads();
            if(facilityFilters!=null && missing)facilityMaskRevision++;
            if(boxes)boxes.SetPropertyBlock(null);if(detail)detail.SetPropertyBlock(null);
            if(facilityParts!=null)foreach(var page in facilityParts)if(page)page.SetPropertyBlock(null);
            ClearDamage(ref ruins);
            ClearDamage(ref landmarkRuins);
            if(structures!=null)foreach(var part in structures.Values){
                part.Damaged=false;
                if(part.Pierced!=null){
                    part.Pierced.Broken=null;part.Pierced=null;
                    PaneProperties(part,null);
                }
                if(part.Near)part.Near.enabled=part.Close || !part.Far;
                if(part.Far)part.Far.enabled=!part.Close;
                if(part.Glass)part.Glass.enabled=part.KeepGlass || part.Close || !part.Far;
                if(part.Extra!=null)foreach(var page in part.Extra)page.enabled=true;
            }
            if(missing)Object.Destroy(missing);missing=null;hidden=null;
            foreach(var m in Fragments)if(m)Object.Destroy(m);
            Fragments.Clear();Destroyed.Clear();Rubble.Clear();
        }
        static void ClearDamage(ref GameObject parent){
            if(parent){parent.SetActive(false);Object.Destroy(parent);}
            parent=null;
        }
        public void Rebase(CelestialBody b) {
            weaponFrame=-1;
            Vector3d up=b.GetSurfaceNVector(G.Lat,G.Lon);
            Vector3d north=b.GetSurfaceNVector(G.Lat+.001,G.Lon)-up;
            Root.transform.SetPositionAndRotation((Vector3)b.GetWorldSurfacePosition(G.Lat,G.Lon,0),
                Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
        }
        float DetailScale=>G.Complexity==0?0:G.Complexity==1?.44f:1;
        // Keep contact surfaces active in the map. Only traverse the hierarchy
        // when entering or leaving it, or after installing a new root.
        internal static void ShowSurface(GameObject root,bool show,ref bool hidden){
            if(!root || hidden!=show)return;
            hidden=!show;
            root.GetComponentsInChildren<Renderer>(true,visibility);
            foreach(var r in visibility)r.forceRenderingOff=hidden;
            visibility.Clear();
        }
        public void Visible(bool show,bool showRoads,bool showBlocks,ViewCone view,bool lite,float precision=1) {
            ShowSurface(Root,show,ref mapHidden);
            if(!show)return;
            if(ruins && ruins.activeSelf!=showBlocks)ruins.SetActive(showBlocks);
            float dist=(view.Focus-Root.transform.position).magnitude;
            if(roads && roads.enabled!=showRoads)roads.enabled=showRoads;
            if(boxes) {
                if(boxes.enabled!=showBlocks)boxes.enabled=showBlocks;
                var cast=!G.Distant && (!lite || dist<1200)?ShadowCastingMode.On:ShadowCastingMode.Off;
                if(boxes.shadowCastingMode!=cast)boxes.shadowCastingMode=cast;
                if(facilityParts!=null)foreach(var page in facilityParts)if(page){
                    if(page.enabled!=showBlocks)page.enabled=showBlocks;
                    if(page.shadowCastingMode!=cast)page.shadowCastingMode=cast;
                }
            }
            if(marks) {
                float limit=(closeUp?2280f:2150f)*view.Zoom*DetailScale*precision;
                bool near=closeUp=!farMarks || marks.bounds.SqrDistance(view.Origin)<limit*limit;
                if(marks.enabled!=near)marks.enabled=near;
                if(farMarks && farMarks.enabled==near)farMarks.enabled=!near;
                if(windows && windows.enabled!=near)windows.enabled=near;
            }
            if(structures!=null)foreach(var part in structures.Values){
                if(part.Damaged || (!part.Near && (!part.Glass || part.KeepGlass)))continue;
                float limit=(part.Close?2280f:2150f)*view.Zoom*DetailScale*precision;
                var bounds=part.Near?part.Near.bounds:part.Glass.bounds;
                bool near=!part.Far || part.Pierced!=null && part.Near || bounds.SqrDistance(view.Origin)<limit*limit;
                if(part.Glass && part.Glass.enabled!=(near || part.KeepGlass))part.Glass.enabled=near || part.KeepGlass;
                if(part.Near && part.Near.enabled!=near)part.Near.enabled=near;
                if(part.Far && part.Far.enabled==near)part.Far.enabled=!near;
                part.Close=near;
            }
            if(detail)detail.enabled=showBlocks && precision>.01f && detail.bounds.SqrDistance(view.Origin)<Mathf.Pow((lite?900:1900)*precision,2);
        }
        public void Dispose() {
            RemoveBurns();Repair();
            if(Root){Root.SetActive(false);Object.Destroy(Root);}
            foreach(var mesh in meshes)Object.Destroy(mesh);
        }
    }
    // Share the unlit hardware across all visible districts. The light
    // itself stays in the existing building mesh at every detail level.
    internal sealed class RoofLightsPool:IDisposable {
        readonly Matrix4x4[] draws=new Matrix4x4[256];
        Mesh model;
        void Flush(Material mat,int count){
            if(!model){
                var b=new Batch();
                b.RoofFixture();
                model=b.Upload("ReCivil roof light");
            }
            Graphics.DrawMeshInstanced(model,0,mat,draws,count,null,ShadowCastingMode.Off,true,15,null,LightProbeUsage.Off,null);
        }
        internal void Draw(List<Area> areas,Material mat,ViewCone view,bool lite,float precision){
            if(precision<=.01f || !SystemInfo.supportsInstancing)return;
            float range=(lite?85:160)*Mathf.Clamp(view.Zoom,1,4)*precision;
            int count=0;
            foreach(var area in areas){
                var mounts=area.Mounts;
                if(mounts==null)continue;
                var tr=area.Root.transform;
                var eye=tr.InverseTransformPoint(view.Origin);
                var world=tr.localToWorldMatrix;
                foreach(var group in mounts.Values){
                    if(!group.Near(eye,range))continue;
                    foreach(var seat in group.Seats){
                        if(!District.MountGroup.Visible(seat,eye,range*range,area.MissingLots))continue;
                        var p=world.MultiplyPoint3x4(new Vector3(seat.x,seat.y,seat.z));
                        if(!view.Contains(p,.85f) || !area.FixtureAttached((int)seat.w))continue;
                        var m=world;
                        m.m03=p.x;m.m13=p.y;m.m23=p.z;
                        draws[count++]=m;
                        if(count==draws.Length){Flush(mat,count);count=0;}
                    }
                }
            }
            if(count>0)Flush(mat,count);
        }
        public void Dispose(){if(model)Object.Destroy(model);}
    }
    internal sealed class Grove:IDisposable
    {
        readonly Material mat;
        const int ModelCount=Foliage.Backdrop+1;
        readonly Mesh[] models=new Mesh[ModelCount];
        readonly Matrix4x4[][] draws=new Matrix4x4[ModelCount][];
        readonly int[] counts=new int[ModelCount];
        readonly int[] triangles=new int[ModelCount];
        const int CloseLimit=3;
        readonly Matrix4x4[] crowns=new Matrix4x4[CloseLimit];
        readonly int[] types=new int[CloseLimit];
        readonly sbyte[] specimenTones=new sbyte[CloseLimit];
        readonly List<float>[] tones=new List<float>[ModelCount];
        readonly MaterialPropertyBlock leaves=new MaterialPropertyBlock();
        static readonly int LeafTone=Shader.PropertyToID("_LeafTone");
        static readonly int LeafFall=Shader.PropertyToID("_LeafFall");
        readonly bool seasonal;
        readonly float[] distances=new float[CloseLimit];
        readonly Matrix4x4[][] shade={new Matrix4x4[60],new Matrix4x4[60],new Matrix4x4[60]};
        readonly int[] shaded=new int[3];
        int selected;
        public int Specimens=>selected;
        public int ShadowTrees{get;private set;}
        const int Limit=1023;
        public int Trees,Grass,Near,GroupsSkipped,DrawCalls,Faces;
        public Grove(Material material) {
            mat=material;
            seasonal=material.HasProperty(LeafFall);
            for(int i=0;i<models.Length;i++){
                var b=i<10 || i>=14?new Batch():Timber.Model(i-10);
                if(i>=Pollinators.Bloom && i<=Pollinators.ButterflyWing)new Pollinators(b).Model(i);
                else if(i<10 || i>=14)new Foliage(b).Model(i);
                triangles[i]=b.Triangles;
                models[i]=b.Upload("ReCivil plant "+i);draws[i]=new Matrix4x4[Limit];
            }
        }
        void Flush(int i) {
            if(counts[i]==0)return;
            DrawCalls++;Faces+=counts[i]*triangles[i];
            var batch=tones[i];
            if(batch!=null){
                leaves.Clear();
                leaves.SetFloatArray(LeafTone,batch);
                batch.Clear();
            }
            Graphics.DrawMeshInstanced(models[i],0,mat,draws[i],counts[i],batch==null?null:leaves,
                (i<3 || i>=8 && i<14 || i>=15 && i<18 ||
                 Foliage.NearRegional(i))?ShadowCastingMode.On:ShadowCastingMode.Off,true,15,null,LightProbeUsage.Off,null);
            counts[i]=0;
        }
        void Put(int i,Vector3 p,float yaw,float scale,Matrix4x4 world) {
            draws[i][counts[i]++]=world*Matrix4x4.TRS(p,Quaternion.AngleAxis(yaw,Vector3.up),Vector3.one*scale);
            if(counts[i]==Limit)Flush(i);
        }
        // An active tile and its neighbours occupy distinct parity slots.
        // Retain just the sampled elevations, never the Area, mask or world frame.
        sealed class Ground {
            internal int X=-1,Y;
            internal long Revision;
            internal readonly float[] H=new float[(Grid.Steps+1)*(Grid.Steps+1)];
        }
        readonly Ground[] ground={new Ground(),new Ground(),new Ground(),new Ground()};
        long revision;
        long Surface(Grid grid){
            var page=ground[(grid.X&1)|((grid.Y&1)<<1)];
            var h=grid.Heights;
            if(page.X==grid.X && page.Y==grid.Y){
                int i=0;
                while(i<h.Length && h[i]==page.H[i])i++;
                if(i==h.Length)return page.Revision;
            }
            Array.Copy(h,page.H,h.Length);
            page.X=grid.X;page.Y=grid.Y;
            return page.Revision=++revision;
        }
        struct GrassCell {
            internal long Source;
            internal Vector2 Point;
            internal float Height,Scale,Breeze;
            internal Matrix4x4 Local;
        }
        // One rolling window for each placement pattern. Collisions only evict
        // work, with a full source and coordinate check before every reuse.
        // The 25.9 m infill disk spans at most 49 staggered rows, allowing a
        // spare row on either side when neighbouring tiles round their seams.
        const int Primary=39*39,Rows=51,Infill=Rows*Rows;
        internal const float ColumnStep=1.25f,RowStep=1.09f;
        readonly GrassCell[] meadow=new GrassCell[Primary+Infill];
        ref GrassCell Sample(Grid grid,ref long source,int x,int z,Vector2 p,bool fill){
            if(source==0)source=Surface(grid);
            int index=fill?(x*Rows+z)%Infill:(x*39+z)%Primary;
            if(index<0)index+=fill?Infill:Primary;
            ref var cell=ref meadow[fill?Primary+index:index];
            if(cell.Source!=source || cell.Point.x!=p.x || cell.Point.y!=p.y){
                cell.Source=source;cell.Point=p;
                cell.Height=grid.H(p);cell.Scale=0;
            }
            return ref cell;
        }
        // One exactly representable float per instance. Two seven-bit signed
        // components undo the model yaw, then eight bits locate the gust.
        // Integer cycles per map tile preserve phase at both kinds of seam.
        static float Gust(Vector2 p,float size,Matrix4x4 local,float scale){
            float cycles=(72*p.x+24*p.y)/size;
            int phase=(int)(cycles*256+32768.5f)&255;
            float gain=63f/scale;
            int x=(int)(63.5f+gain*(.9486833f*local.m00+.3162278f*local.m20));
            int z=(int)(63.5f+gain*(.9486833f*local.m02+.3162278f*local.m22));
            return ((z*128+x)*256)+phase;
        }
        internal static bool GrassRoom(byte[] flags,int i,int j,int span){
            const int blocked=District.Block|District.Water|District.Verge;
            for(int y=j-span;y<=j+span;y++){
                int k=y*1024+i;
                if(span==1){
                    if(((flags[k-1]|flags[k]|flags[k+1])&blocked)!=0)return false;
                }else if(span==2){
                    if(((flags[k-2]|flags[k-1]|flags[k]|flags[k+1]|flags[k+2])&blocked)!=0)return false;
                }else{
                    for(int x=k-span;x<=k+span;x++)if((flags[x]&blocked)!=0)return false;
                }
            }
            return true;
        }
        // Match the bilinear terrain under wide fans. Restrict extra samples
        // to visible grass. Shearing the base keeps the blades upright.
        void Meadow(ref GrassCell cell,Grid grid,byte[] flags,int i,int j,Vector2 p,Vector3 point,float height,
                    float yaw,float scale,Matrix4x4 world,bool lite,bool fit){
            if(scale<=0)return;
            float footprint=1.90f*scale;
            float pixels=footprint*1024/grid.Size;
            int span=Mathf.CeilToInt(pixels);
            // A complete fan must stay inside the tile and off pavement.
            if(i<span || j<span || i+span>=1024 || j+span>=1024)return;
            if(!GrassRoom(flags,i,j,span)){
                // A fading tuft already fits here. Stop its growth at one
                // clear pixel instead of losing the whole fan on approach.
                if(!fit || span!=2 || !GrassRoom(flags,i,j,1))return;
                scale=grid.Size*(.9999f/(1024*1.90f));
                footprint=1.90f*scale;
            }
            // Catch the sub-pixel edge of a rotated strip even when its
            // rasterised mask rounds back towards the centre of the strip.
            if(grid.Clearances!=null)foreach(var zone in grid.Clearances)
                if(zone.Contains(p,footprint))return;
            // Flags and all camera-dependent decisions are evaluated live.
            // Reuse only an exact scale match, including the distance fade.
            if(cell.Scale==scale){
                PlantBatch(lite?Foliage.LightGrass:3,world*cell.Local,cell.Breeze);
                Grass++;return;
            }
            // Inside a terrain cell the bilinear surface gives both slopes from
            // its four corners. Reserve extra height probes for the cell seams.
            float gx=(p.x/grid.Size+.5f)*Grid.Steps,gz=(p.y/grid.Size+.5f)*Grid.Steps;
            int ix=(int)gx,iz=(int)gz;
            float u=gx-ix,v=gz-iz,inv=Grid.Steps/grid.Size;
            float edge=Mathf.Max(1,footprint)*inv;
            bool crossX=u<edge || u>1-edge,crossZ=v<edge || v>1-edge;
            float east,north;
            if(crossX || crossZ){
                east=grid.H(p+Vector2.right)-height;north=grid.H(p+Vector2.up)-height;
                if(east*east+north*north>.86f)return;
                // Match the chord on each crossing. Lower the anchor at a crest
                // but never lift grass over a valley.
                float diameter=Mathf.Max(.001f,2*footprint);
                if(crossX){
                    var dx=Vector2.right*footprint;
                    float a=grid.H(p-dx),b=grid.H(p+dx);
                    point.y+=Mathf.Min(0,(a+b)*.5f-height);
                    east=(b-a)/diameter;
                }
                if(crossZ){
                    var dz=Vector2.up*footprint;
                    float a=grid.H(p-dz),b=grid.H(p+dz);
                    point.y+=Mathf.Min(0,(a+b)*.5f-height);
                    north=(b-a)/diameter;
                }
            }else{
                int row=iz*(Grid.Steps+1)+ix,next=row+Grid.Steps+1;
                var h=grid.Heights;
                east=Mathf.Lerp(h[row+1]-h[row],h[next+1]-h[next],v)*inv;
                north=Mathf.Lerp(h[next]-h[row],h[next+1]-h[row+1],u)*inv;
                // Retain the original comparison at borderline grades.
                if(east*east+north*north>.85f){
                    east=grid.H(p+Vector2.right)-height;north=grid.H(p+Vector2.up)-height;
                }
            }
            if(east*east+north*north>.86f)return;
            var local=Matrix4x4.TRS(point,Quaternion.AngleAxis(yaw,Vector3.up),Vector3.one*scale);
            local.m10=local.m00*east+local.m20*north;
            local.m12=local.m02*east+local.m22*north;
            cell.Local=local;cell.Scale=scale;
            cell.Breeze=Gust(p,grid.Size,local,scale);
            PlantBatch(lite?Foliage.LightGrass:3,world*local,cell.Breeze);
            Grass++;
        }
        internal static int PrimaryModel(Grid g,int f,float h,uint n,int x,int z,bool lite){
            int id=n%41==0?4:3;
            if(Wilderness.Arid(g.Climate)){
                bool desert=g.Climate==4 || g.Climate==5;
                if(n%(desert?7:3)!=0)return -1;
                id=n%11==0 && !lite?Foliage.Thorn:desert && n%3!=0?Foliage.Scree:Foliage.Tussock;
            }else if(g.Climate==29){
                if(n%4!=0)return -1;
                id=n%3==0?Foliage.Scree:24;
            }else if(!lite && id==3){
                uint patch=Mix(unchecked((uint)((x>>2)*53197+(z>>2)*7907+g.Y)));
                id=Foliage.GroundCover(f,h,n,patch);
            }
            return id;
        }
        internal static uint Mix(uint x) { unchecked {x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);} }
        void Queue(int id,Matrix4x4 model){
            draws[id][counts[id]++]=model;
            if(counts[id]==Limit)Flush(id);
        }
        // A mesh ID carries either tree colour or grass wind. Append each
        // value before Queue can flush a full batch of matching matrices.
        void Tree(int id,Matrix4x4 model,sbyte tone)=>PlantBatch(id,model,tone*(1f/127));
        void PlantBatch(int id,Matrix4x4 model,float value){
            var batch=tones[id]??(tones[id]=new List<float>(Limit));
            batch.Add(value);
            Queue(id,model);
        }
        void Nearest(int id,Matrix4x4 model,float d,int max,sbyte tone){
            if(selected<max){
                types[selected]=id;specimenTones[selected]=tone;crowns[selected]=model;distances[selected++]=d;return;
            }
            int worst=0;
            for(int i=1;i<max;i++)if(distances[i]>distances[worst])worst=i;
            if(d>=distances[worst]){Tree(id,model,tone);return;}
            Tree(types[worst],crowns[worst],specimenTones[worst]);
            specimenTones[worst]=tone;types[worst]=id;crowns[worst]=model;distances[worst]=d;
        }
        // At reduced detail the cluster or tile can leave range before
        // individual trees do. Stagger that last strip by stable range bits.
        static int CanopyTrim(float d2,float cutoff,float margin,float band){
            float inside=cutoff-band;
            if(d2<=inside*inside && margin>=band)return 0;
            float depth=Mathf.Min(margin,cutoff-(float)Math.Sqrt(d2));
            return 128-(int)(depth*(128f/band));
        }
        static bool TrimTree(int trim,float range,bool placed)=>!placed && ((int)(range*16)&127)<trim;
        int insectsDrawn;
        void Visit(int id,Vector3 point,uint seed,float scale,Matrix4x4 world){
            bool bee=((seed>>19)&3)!=0;
            float time=Time.time*(bee?.49f:.29f)+((seed>>6)&63);
            int turn=Mathf.FloorToInt(time),count=id==Pollinators.Bloom?9:7;
            int first=(int)(seed%((uint)count))+turn*2;
            var a=Pollinators.Destination(id,first%count);
            var b=Pollinators.Destination(id,(first+2)%count);
            float travel=Mathf.SmoothStep(0,1,Mathf.Clamp01((time-turn-.25f)/.75f));
            float air=Mathf.Sin(travel*Mathf.PI);
            var direction=b-a;
            direction.y=0;
            var path=Vector3.Lerp(a,b,travel)+air*(Vector3.up*(bee?.19f:.32f)
                +new Vector3(-direction.z,0,direction.x)*(.28f+.12f*Mathf.Sin(time*7)));
            var yaw=Quaternion.AngleAxis(seed%360,Vector3.up);
            var body=world*Matrix4x4.TRS(point+yaw*(path*scale)+Vector3.up*(.007f+.017f*scale),
                yaw*Quaternion.LookRotation(direction,Vector3.up),Vector3.one);
            Queue(bee?Pollinators.Bee:Pollinators.Butterfly,body);
            float flap=bee?12+air*36*Mathf.Sin(time*191):58+air*(40*Mathf.Sin(time*32)-28);
            for(int side=-1;side<=1;side+=2){
                var pose=Matrix4x4.TRS(new Vector3(0,bee?.0032f:.001f,bee?.003f:0),
                    Quaternion.AngleAxis(side*flap,Vector3.forward),new Vector3(side,1,1));
                Queue(bee?Pollinators.BeeWing:Pollinators.ButterflyWing,body*pose);
            }
            insectsDrawn++;
        }
        void DrawBackdrop(List<Area> areas,ViewCone view,bool lite,float precision,VegetationBridge.Site site,CelestialBody earth,GeologyScene geology){
            float end=lite?6300:11500;
            int budget=lite?1700:4100;
            foreach(var area in areas){
                if(area.Backdrop==null)continue;
                var r=area.Root.transform;
                var cam=r.InverseTransformPoint(view.Focus);
                float half=area.G.Size*.5f;
                if(Mathf.Max(Mathf.Abs(cam.x),Mathf.Abs(cam.z))>half+end)continue;
                var world=r.localToWorldMatrix;
                float start=area.G.Distant?0:(lite?820:1450)*(.45f+.55f*precision);
                var exclusions=new SurfaceExclusions(area.G,geology);
                var ksc=site.Enabled?r.InverseTransformPoint(site.Centre(earth)):Vector3.zero;
                bool checkKsc=site.Enabled && Mathf.Max(Mathf.Abs(ksc.x),Mathf.Abs(ksc.z))<half+site.Radius+40;
                foreach(var group in area.Backdrop.Groups){
                    float range=end+group.Radius;
                    if((group.Centre-cam).sqrMagnitude>range*range ||
                       !view.Contains(world.MultiplyPoint3x4(group.Centre),group.Radius))continue;
                    foreach(var stand in group.Items){
                        float d=(stand.Centre-cam).sqrMagnitude;
                        float lower=start*(.83f+.29f*(stand.Range-1150)/479);
                        if(d<lower*lower || d>end*end || exclusions.Hides(stand.Centre) ||
                           checkKsc && site.Excludes(ksc,stand.Centre,12) ||
                           area.Cleared!=null && area.Cleared.Contains(stand.Centre))continue;
                        Tree(Foliage.Backdrop,world*stand.Local,stand.Tone);
                        Trees++;
                        if(--budget==0)return;
                    }
                }
            }
        }
        public void Draw(List<Area> areas,ViewCone view,bool lite,Vector3 sun,VegetationBridge.Site site,CelestialBody earth,
                         bool placedOnly=false,float precision=1,bool insects=true,GeologyScene geology=null) {
            insectsDrawn=0;
            Trees=Grass=Near=GroupsSkipped=DrawCalls=Faces=0;
            selected=ShadowTrees=0;
            int shadowBudget=lite?12:60;
            float specimen=(lite?15:30)*view.Zoom*precision;
            float shadowRange=lite?78:205;
            if(!SystemInfo.supportsInstancing || !view.Near(view.Focus,5300))return;
            // One continuous seasonal value for all nearby tiles and their
            // shadows. Reading UT directly also handles reverse time jumps.
            if(seasonal)mat.SetFloat(LeafFall,Foliage.LeafFall(earth.GetLatitude(view.Focus),
                Planetarium.GetUniversalTime()/(MigrationRoute.Day*MigrationRoute.Days)));
            float limit=(lite?920:1640)*(.45f+.55f*precision),tuft=(lite?32:55)*precision;
            int reach=lite?12:19;
            if(!placedOnly)DrawBackdrop(areas,view,lite,precision,site,earth,geology);
            foreach(var a in areas) {
                if(a.G.Distant)continue;
                var root=a.Root.transform;
                Vector3 cam=root.InverseTransformPoint(view.Focus);
                var g=a.G;float half=g.Size*.5f;
                float margin=half+limit+20-Mathf.Max(Mathf.Abs(cam.x),Mathf.Abs(cam.z));
                if(margin<0)continue;
                var world=root.localToWorldMatrix;
                var exclusions=new SurfaceExclusions(g,geology);
                var light=root.InverseTransformDirection(sun);
                bool edgeLight=light.y>.045f;
                var slope=new Vector3(-light.x,0,-light.z)/Mathf.Max(.15f,light.y);
                var ksc=site.Enabled?root.InverseTransformPoint(site.Centre(earth)):Vector3.zero;
                bool nearKsc=site.Enabled && Mathf.Abs(ksc.y)<12000 && Mathf.Max(Mathf.Abs(ksc.x),Mathf.Abs(ksc.z))<=half+site.Radius+40;
                float band=precision<1 && g.Climate!=0 && g.Clearances==null && !nearKsc && !placedOnly
                    ? Mathf.Min(20,(1-precision)*100):0;
                foreach(var cluster in a.Canopy.Groups) {
                    float cutoff=limit+cluster.Radius;
                    float d2=(cluster.Centre-cam).sqrMagnitude;
                    if(d2>cutoff*cutoff){GroupsSkipped++;continue;}
                    bool cast=edgeLight && ShadowTrees<shadowBudget && d2<(shadowRange+cluster.Radius)*(shadowRange+cluster.Radius);
                    if(!view.Contains(world.MultiplyPoint3x4(cluster.Centre),cluster.Radius+(cast?78:0))){GroupsSkipped++;continue;}
                    int trim=band>0?CanopyTrim(d2,cutoff,margin,band):0;
                    foreach(var tree in cluster.Items){
                        if(!tree.Placed && (placedOnly || exclusions.Hides(tree.Centre)))continue;
                        if(nearKsc && site.Excludes(ksc,tree.Centre,tree.Local.m11*(tree.Type==0?10:6)))continue;
                        if(cluster.Broken!=null && cluster.Broken.TryGetValue(tree.Centre,out var snap)){
                            float radius=TreeContacts.Range(lite);
                            Vector3 pos=world.MultiplyPoint3x4(tree.Centre);
                            if((view.Origin-pos).sqrMagnitude<=radius*radius && view.Contains(pos,18*tree.Local.m11)){
                                Queue(13,world*tree.Local);
                                Tree(10+tree.Type,world*snap.Pose(tree.Local,Time.time),tree.Tone);
                                Trees++;Near++;
                            }
                            continue;
                        }
                        if(trim!=0 && TrimTree(trim,tree.Range,tree.Placed))continue;
                        if(lite && (tree.Centre-cam).sqrMagnitude>tree.Range*tree.Range*.31f)continue;
                        int id=Canopy.Lod(tree,world,cam,view);
                        if(id<0){
                            if(!cast || ShadowTrees>=shadowBudget || (tree.Centre-cam).sqrMagnitude>shadowRange*shadowRange)continue;
                            float centerHeight=tree.Local.m11*6;
                            // A shadow may reach into the frame even when the crown is outside.
                            var foot=tree.Centre+centerHeight*(slope-Vector3.up);
                            if(!view.Contains(world.MultiplyPoint3x4(foot),8+centerHeight*.5f*slope.magnitude))continue;
                            shade[tree.Type][shaded[tree.Type]++]=world*tree.Local;ShadowTrees++;
                            continue;
                        }
                        if(id<3 && lite && !view.Near(world.MultiplyPoint3x4(tree.Centre),63))id+=5;
                        if(id<3)Near++;
                        Trees++;
                        var model=world*tree.Local;
                        if(tree.Variety>0){Tree(Foliage.TreeModel(tree.Variety,id<3),model,tree.Tone);continue;}
                        if(id<2 && (tree.Centre-cam).sqrMagnitude<55*55){
                            float d=(world.MultiplyPoint3x4(tree.Centre)-view.Origin).sqrMagnitude;
                            if(d<specimen*specimen){Nearest(id,model,d,lite?1:CloseLimit,tree.Tone);continue;}
                        }
                        Tree(id,model,tree.Tone);
                    }
                }
                if(!placedOnly && a.Understory!=null){
                    float radius=(lite?52:115)*(.4f+.6f*precision);
                    foreach(var item in a.Understory){
                        var point=item.Position;
                        float sq=(cam-point).sqrMagnitude;
                        if(sq>=radius*radius || nearKsc && site.Excludes(ksc,point,3) || exclusions.Hides(point))continue;
                        if(!view.Contains(world.MultiplyPoint3x4(point),2))continue;
                        if(a.CutRoots!=null && a.CutRoots.Contains(new Vector2(point.x,point.z)))continue;
                        if(a.Cleared!=null && a.Cleared.Contains(point))continue;
                        if(a.Burns!=null && a.CharAt(new Vector2(point.x,point.z),Time.time)>.35f)continue;
                        float scale=item.Scale*Mathf.Clamp01((radius-Mathf.Sqrt(sq))*.08f);
                        int id=item.Model;
                        // Garden fans share the meadow's instance buffer. Keep one
                        // wind value per transform even when the batch fills here.
                        if(id==3 || id==Foliage.LightGrass){
                            if(scale<=0)continue;
                            var local=Matrix4x4.TRS(point,Quaternion.AngleAxis(item.Yaw,Vector3.up),Vector3.one*scale);
                            PlantBatch(id,world*local,Gust(new Vector2(point.x,point.z),g.Size,local,scale));
                        }else Put(id,point,item.Yaw,scale,world);
                        Grass++;
                        if(insects && edgeLight && !lite && sq<225*precision*precision && insectsDrawn<10 && (id==22 || id==23))
                            Visit(id,point,item.Seed,scale,world);
                    }
                }
                if(placedOnly || Mathf.Max(Mathf.Abs(cam.x),Mathf.Abs(cam.z))>half+57 || Mathf.Abs(cam.y-g.H(new Vector2(cam.x,cam.z)))>57 ||
                    (view.Focus-view.Origin).sqrMagnitude>1 && !view.Near(view.Focus,82))continue;
                float now=Time.time;
                long source=0;
                int u=(int)(cam.x/3),v=(int)(cam.z/3);
                // Align adjacent half-windows to their shared tile edge.
                // Only cache indices move. Planting remains in local metres.
                int edge=(int)(half/3+.5f);
                int dx0=u+19>=edge?edge:u-19<=-edge?-edge:0;
                int dz0=v+19>=edge?edge:v-19<=-edge?-edge:0;
                // Keep facility clearances unchanged. Only fit where a fully
                // grown fan never needs a third pixel of clearance.
                bool fitGrass=!nearKsc && g.Clearances==null && g.Size>=1024*1.90f*1.40f*.5f;
                // Clip the candidate grid to this tile and the draw radius.
                // Jitter adds up to 2.295 m, so expand only the lower bounds
                // by a full offset. Round outwards before the exact tests.
                float grassRadius=tuft+.02f;
                int x0=Math.Max(u-reach,Mathf.CeilToInt((Mathf.Max(-half,cam.x-grassRadius)-2.30f)/3));
                int x1=Math.Min(u+reach,Mathf.FloorToInt(Mathf.Min(half+.01f,cam.x+grassRadius)/3));
                int z0=Math.Max(v-reach,Mathf.CeilToInt((Mathf.Max(-half,cam.z-grassRadius)-2.30f)/3));
                int z1=Math.Min(v+reach,Mathf.FloorToInt(Mathf.Min(half+.01f,cam.z+grassRadius)/3));
                for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++) {
                    uint n=Mix(unchecked((uint)(x*731523+z*374761393+g.X)));
                    Vector2 p=new Vector2(x*3+(n&255)*.009f,z*3+((n>>8)&255)*.009f);
                    float dx=cam.x-p.x,dz=cam.z-p.y;
                    if(dx*dx+dz*dz>tuft*tuft)continue;
                    int i=(int)((p.x/g.Size+.5f)*1024),j=(int)((p.y/g.Size+.5f)*1024);
                    if(i<1||i>1022||j<1||j>1022)continue;
                    int f=a.Flags[j*1024+i];
                    if((f&145)!=0 || (f&6)==0)continue;
                    if(a.CutRoots!=null && a.CutRoots.Contains(p))continue;
                    ref var cell=ref Sample(g,ref source,x-dx0,z-dz0,p,false);
                    float h=cell.Height;
                    if(h<=0)continue;
                    var point=Batch.P(p,h-.055f);
                    if(a.Cleared!=null && a.Cleared.Contains(point))continue;
                    if(nearKsc && site.Excludes(ksc,point,3))continue;
                    float d=(cam-point).sqrMagnitude;if(d>tuft*tuft || exclusions.Hides(point) || !view.Contains(world.MultiplyPoint3x4(point),3))continue;
                    float fade=Mathf.Clamp01((tuft-Mathf.Sqrt(d))/14);
                    int id=PrimaryModel(g,f,h,n,x,z,lite);
                    if(id<0)continue;
                    if((id==3 || id==Pollinators.Bloom || id>=21 && id<=23 || id==Foliage.Tussock || id==Foliage.Thorn || id==Foliage.Sapling) && a.Burns!=null){
                        float burn=a.CharAt(p,now);
                        if(burn>.25f+.26f*((n>>16)&255)/255f)id=14;
                    }
                    float scale=fade*(.7f+((n>>16)&255)*.0035f);
                    if(id==3){
                        if(!lite)scale=fade*(.97f+((n>>16)&255)*.00112f);
                        Meadow(ref cell,g,a.Flags,i,j,p,point,h,n%360,Mathf.Min(1.40f,scale),world,lite,fitGrass);
                        continue;
                    }
                    Grass++;
                    Put(id,point,n%360,scale,world);
                    if(insects && edgeLight && !lite && d<225*precision*precision && insectsDrawn<10 &&
                        scale>.6f && (id==Pollinators.Bloom || id==22 || id==23))
                        Visit(id,point,n,scale,world);
                }
                // Offset alternate rows by half a spacing, then scatter within
                // each cell. Stable range ranks thin the outer band gradually.
                float infill=(lite?13.35f:25.90f)*precision;
                if(infill>0 && !Wilderness.Arid(g.Climate) && g.Climate!=29 &&
                    Mathf.Max(Mathf.Abs(cam.x),Mathf.Abs(cam.z))<=half+infill){
                    int west=Mathf.FloorToInt(Mathf.Max(-half,cam.x-infill)/ColumnStep);
                    int east=Mathf.FloorToInt(Mathf.Min(half,cam.x+infill)/ColumnStep);
                    int south=Mathf.FloorToInt(Mathf.Max(-half,cam.z-infill)/RowStep);
                    int north=Mathf.FloorToInt(Mathf.Min(half,cam.z+infill)/RowStep);
                    int originX=dx0==0?0:(int)(Math.Sign(dx0)*half/ColumnStep);
                    int originZ=dz0==0?0:(int)(Math.Sign(dz0)*half/RowStep);
                    for(int x=west;x<=east;x++)for(int z=south;z<=north;z++){
                        uint n=Mix(unchecked((uint)(x*731523+z*374761393+g.X+g.Y*53087)^0x843b9741u));
                        var p=new Vector2(x*ColumnStep+((z&1)==0?.3125f:.9375f)+((n&255)-127.5f)*.00234f,
                                          z*RowStep+.545f+(((n>>8)&255)-127.5f)*.0025f);
                        float dx=cam.x-p.x,dz=cam.z-p.y;
                        float range=infill*(.52f+(n>>24)*(.48f/255));
                        if(dx*dx+dz*dz>=range*range)continue;
                        int i=(int)((p.x/g.Size+.5f)*1024),j=(int)((p.y/g.Size+.5f)*1024);
                        if(i<1 || i>1022 || j<1 || j>1022)continue;
                        int f=a.Flags[j*1024+i];
                        if((f&District.Meadow)==0 ||
                           (f&(District.Block|District.Water|District.Verge|District.Forest|District.Urban))!=0)continue;
                        if(a.CutRoots!=null && a.CutRoots.Contains(p))continue;
                        ref var cell=ref Sample(g,ref source,x-originX,z-originZ,p,true);
                        float h=cell.Height;
                        if(h<=0 || h>1850)continue;
                        var point=Batch.P(p,h-.055f);
                        if(a.Cleared!=null && a.Cleared.Contains(point))continue;
                        // A low pass sees more of the lawn than an eye at
                        // ground level. Keep the vertical cutoff within the
                        // primary 55/32 m range, including at reduced detail.
                        float dy=cam.y-point.y;
                        float d=dx*dx+dz*dz+.235f*dy*dy;
                        if(d>=range*range || nearKsc && site.Excludes(ksc,point,3) || exclusions.Hides(point) ||
                           !view.Contains(world.MultiplyPoint3x4(point),3))continue;
                        if(a.Burns!=null && a.CharAt(p,now)>.25f)continue;
                        float scale=Mathf.Clamp01((range-Mathf.Sqrt(d))*(lite?.40f:.24f))*(.99f+((n>>16)&255)*.00097f);
                        // Only short-range patches carry the extra seed heads.
                        // The same roots and species survive every camera move.
                        Meadow(ref cell,g,a.Flags,i,j,p,point,h,n%360,scale,world,lite || (n>>24)>83,fitGrass);
                    }
                }
            }
            for(int i=0;i<selected;i++)Tree(types[i]+8,crowns[i],specimenTones[i]);
            for(int i=0;i<3;i++)if(shaded[i]>0){
                DrawCalls++;Faces+=shaded[i]*triangles[i];
                Graphics.DrawMeshInstanced(models[i],0,mat,shade[i],shaded[i],null,ShadowCastingMode.ShadowsOnly,false,15,null,LightProbeUsage.Off,null);
                shaded[i]=0;
            }
            for(int i=0;i<models.Length;i++)Flush(i);
        }
        public void Dispose(){foreach(var m in models)Object.Destroy(m);}
    }
}
