using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // No assembly reference to Parallax. Refuse to patch unknown layouts. Never modify its terrain, PQS or configuration.
    internal sealed class VegetationBridge : IDisposable
    {
        const string Owner="mangotech.recivil.localvegetation";
        static VegetationBridge active;
        readonly Harmony harmony=new Harmony(Owner);
        readonly ComputeShader filter;
        readonly List<Area> tiles;
        readonly Queue<object> queue=new Queue<object>();
        readonly HashSet<object> pending=new HashSet<object>();
        readonly HashSet<string> managed=new HashSet<string>{
            "Earth-EarthGrass","Earth-EarthGrassTall","Earth-EarthDryGrass","Earth-EarthFern",
            "Earth-Daisy","Earth-Roses","Earth-EarthShrub","Earth-OakTree","Earth-PineTree",
            "Earth-PalmTree","Earth-BaobabTreeTrunk","Earth-SmallRocks","Earth-DesertRocksSmall"
        };
        FieldInfo parent,quad,scatters,scatter,name,buffer,dict;
        MethodInfo compute,cleanup,determine,reinitialize;
        ComputeBuffer count;
        int kernel,siteKernel;
        public int Mode=1,Passes;
        public bool Ready {get;private set;}
        readonly bool standalone;
        public bool CanPlant=>Ready || standalone;
        public int Waiting=>queue.Count;
        static FieldInfo Field(Type t,string n)=>AccessTools.Field(t,n)??throw new MissingFieldException(t.Name,n);
        static MethodInfo Method(Type t,string n)=>AccessTools.Method(t,n,Type.EmptyTypes)??throw new MissingMethodException(t.Name,n);
        public VegetationBridge(ComputeShader cs,List<Area> areas) {
            filter=cs;tiles=areas;
            try {
                var data=AccessTools.TypeByName("Parallax.ScatterData");
                standalone=data==null;
                if(data==null || !cs || !SystemInfo.supportsComputeShaders)return;
                var type=AccessTools.TypeByName("Parallax.ScatterSystemQuadData");
                var component=AccessTools.TypeByName("Parallax.ScatterComponent");
                parent=Field(data,"parent");quad=Field(type,"quad");
                scatters=Field(type,"quadScatters");scatter=Field(data,"scatter");name=Field(scatter.FieldType,"scatterName");
                buffer=Field(data,"outputScatterDataBuffer");dict=Field(component,"scatterQuadData");
                cleanup=Method(data,"Cleanup");determine=Method(type,"DetermineScatters");reinitialize=Method(type,"Reinitialize");
                compute=Method(data,"ComputeDispatchArgs");
                var size=Method(AccessTools.TypeByName("Parallax.PositionData"),"Size");
                if((int)size.Invoke(null,null)!=32 || buffer.FieldType!=typeof(ComputeBuffer))return;
                siteKernel=cs.FindKernel("ExcludeKsc");kernel=cs.FindKernel("Exclude");count=new ComputeBuffer(1,4,ComputeBufferType.Raw);
                active?.Dispose();
                harmony.Patch(compute,prefix:new HarmonyMethod(typeof(VegetationBridge),nameof(BeforeDispatch)));
                Ready=true;active=this;
                Debug.Log("[ReCivil] Parallax local GPU filter ready");
            } catch(Exception ex) {Debug.LogWarning("[ReCivil] Vegetation integration unavailable: "+ex.Message);}
        }
        // A fresh appended buffer leaves the native position format and count semantics untouched.
        static void BeforeDispatch(object __instance) {
            var self=active;
            if(self==null || !self.Ready || (!self.Ksc.Enabled && self.tiles.Count==0))return;
            try {self.Apply(__instance);}
            catch(Exception ex) {self.Failed(ex);}
        }
        void Failed(Exception ex) {
            Ready=false;
            Debug.LogWarning("[ReCivil] Filter disabled: "+ex.GetBaseException());
        }
        static bool Touch(PQ q,Area a) {
            if(!q || !q.meshRenderer || !a.Root)return false;
            Bounds b=q.meshRenderer.bounds;
            float radius=b.extents.magnitude;
            Vector3 local=a.Root.transform.InverseTransformPoint(b.center);
            float extent=a.G.Size*.5f+radius+5;
            return Mathf.Abs(local.x)<extent && Mathf.Abs(local.z)<extent && Mathf.Abs(local.y)<radius+12000;
        }
        internal struct Site {
            public double Latitude,Longitude;
            public float Radius;
            public bool Enabled=>Radius>0;
            public Vector3 Centre(CelestialBody body)=>(Vector3)body.GetWorldSurfacePosition(Latitude,Longitude,0);
            public bool Excludes(Vector3 local,Vector3 tree,float crown){
                if(!Enabled || Mathf.Abs(local.y-tree.y)>12000)return false;
                float dx=tree.x-local.x,dz=tree.z-local.z,r=Radius+crown;
                return dx*dx+dz*dz<=r*r;
            }
            public bool Touch(PQ q,CelestialBody body){
                if(!Enabled || !q || !q.meshRenderer || !body)return false;
                var bounds=q.meshRenderer.bounds;
                var offset=bounds.center-Centre(body);
                var up=(Vector3)body.GetSurfaceNVector(Latitude,Longitude);
                float extent=bounds.extents.magnitude;
                if(Mathf.Abs(Vector3.Dot(offset,up))>extent+12000)return false;
                float r=Radius+extent+100;
                return Vector3.ProjectOnPlane(offset,up).sqrMagnitude<r*r;
            }
        }
        internal Site Ksc {get;private set;}
        CelestialBody earth;
        float nextSite;
        static Site CurrentSite(CelestialBody body){
            var sc=SpaceCenter.Instance;
            if(sc && sc.cb && sc.cb!=body)return default;
            double lat=double.NaN,lon=double.NaN;
            if(sc && sc.SpaceCenterTransform && sc.SpaceCenterTransform.gameObject.activeInHierarchy){
                Vector3d pos=sc.SpaceCenterTransform.position;
                if(Math.Abs((pos-body.position).magnitude-body.Radius)<12000){
                    lat=body.GetLatitude(pos);lon=body.GetLongitude(pos);
                }
            }
            if(double.IsNaN(lat) && !Switcher(out lat,out lon)){
                if(!sc || !sc.cb)return default;
                lat=sc.Latitude;lon=sc.Longitude;
            }
            if(!(Math.Abs(lat)<=90 && Math.Abs(lon)<=360))return default;
            float radius=sc?(float)sc.AreaRadius:1500;
            if(!(radius>0 && radius<20000))radius=1500;
            var trigger=sc?sc.spaceCenterAreaTrigger as SphereCollider:null;
            if(trigger && trigger.enabled){
                float extent=trigger.radius*Mathf.Abs(trigger.transform.lossyScale.x);
                if(extent>radius && extent<20000)radius=extent;
            }
            return new Site{Latitude=lat,Longitude=lon,Radius=radius};
        }
        // The map decal can intentionally be parked at a pole. Only the
        // active PQSCity node is a valid fallback for a hidden facility.
        static readonly Type loader=AccessTools.TypeByName("regexKSP.KSCLoader");
        static bool Switcher(out double lat,out double lon){
            lat=lon=double.NaN;
            if(loader==null)return false;
            try{
                object root=loader.GetField("instance")?.GetValue(null);
                if(root==null)return false;
                var sites=loader.GetField("Sites")?.GetValue(root);
                if(sites==null)return false;
                var t=sites.GetType();
                var id=t.GetField("lastSite")?.GetValue(sites) as string;
                // Mirrors KSCSwitcher.Start. Never consult the original site after a selection.
                if(string.IsNullOrEmpty(id))id=t.GetField("defaultSite")?.GetValue(sites) as string;
                if(string.IsNullOrEmpty(id))return false;
                var node=t.GetMethod("GetSiteByName",new[]{typeof(string)})?.Invoke(sites,new object[]{id}) as ConfigNode;
                var city=node?.GetNode("PQSCity");
                var inv=System.Globalization.CultureInfo.InvariantCulture;
                const System.Globalization.NumberStyles style=System.Globalization.NumberStyles.Float;
                return city!=null && double.TryParse(city.GetValue("latitude"),style,inv,out lat) &&
                    double.TryParse(city.GetValue("longitude"),style,inv,out lon);
            }catch(Exception){return false;}
        }
        void RefreshSite(CelestialBody body,bool enabled){
            earth=body;
            if(enabled && Time.unscaledTime<nextSite)return;
            if(!enabled && !Ksc.Enabled){nextSite=0;return;}
            var next=enabled?CurrentSite(body):default;
            nextSite=enabled?Time.unscaledTime+.5f:0;
            var old=Ksc;
            if(next.Radius==old.Radius && (!next.Enabled ||
                (next.Centre(body)-old.Centre(body)).sqrMagnitude<4))return;
            Ksc=next;
            if(next.Enabled)Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] KSC tree exclusion {0:F6}, {1:F6}, radius {2:F0} m",next.Latitude,next.Longitude,next.Radius));
            if(!Ready)return;
            var all=(IDictionary)dict.GetValue(null);
            if(all==null)return;
            foreach(DictionaryEntry kv in all){
                var q=kv.Key as PQ;
                if(q && q.sphereRoot && q.sphereRoot.name=="Earth" &&
                    (old.Touch(q,body) || next.Touch(q,body)) && pending.Add(kv.Value))queue.Enqueue(kv.Value);
            }
        }
        static float TreeRadius(string kind){
            switch(kind){
                case "Earth-PineTree": case "Earth-PineTreeTop":return 5;
                case "Earth-PalmTree": case "Earth-PalmTreeTop":return 6;
                case "Earth-OakTree": case "Earth-OakTreeTop":return 9;
                case "Earth-BaobabTreeTrunk": case "Earth-BaobabTreeTop":return 12;
                default:return 0;
            }
        }
        void Apply(object child) {
            object s=scatter.GetValue(child);
            string kind=(string)name.GetValue(s);
            if(kind==null || !kind.StartsWith("Earth-",StringComparison.Ordinal))return;
            var q=(PQ)quad.GetValue(parent.GetValue(child));
            if(!q || !q.meshRenderer)return;
            var src=(ComputeBuffer)buffer.GetValue(child);
            if(src==null || !src.IsValid() || src.stride!=32)return;
            float crown=TreeRadius(kind);
            if(crown>0 && Ksc.Touch(q,earth)){
                filter.SetMatrix("QuadToWorld",q.meshRenderer.localToWorldMatrix);
                var c=Ksc.Centre(earth);
                filter.SetVector("Site",new Vector4(c.x,c.y,c.z,Ksc.Radius));
                filter.SetVector("SiteUp",(Vector3)earth.GetSurfaceNVector(Ksc.Latitude,Ksc.Longitude));
                filter.SetFloat("Crown",crown);
                src=Dispatch(child,src,siteKernel);
            }
            int policy=managed.Contains(kind)?Mode:0;
            foreach(var a in tiles) {
                if(!a.Mask || !Touch(q,a))continue;
                filter.SetTexture(kernel,"Mask",a.Mask);
                filter.SetMatrix("QuadToTile",a.Root.transform.worldToLocalMatrix*q.meshRenderer.localToWorldMatrix);
                filter.SetFloat("InverseWidth",1/a.G.Size);
                filter.SetInt("Replace",policy);
                src=Dispatch(child,src,kernel);
            }
        }
        ComputeBuffer Dispatch(object child,ComputeBuffer src,int pass){
            var next=new ComputeBuffer(src.count,32,ComputeBufferType.Append);
            try {
                next.SetCounterValue(0);
                ComputeBuffer.CopyCount(src,count,0);
                filter.SetBuffer(pass,"Candidates",src);filter.SetBuffer(pass,"Kept",next);
                filter.SetBuffer(pass,"Counter",count);filter.SetInt("Capacity",src.count);
                int groups=(src.count+63)/64,x=Math.Min(groups,65535);
                filter.SetInt("GroupsX",x);
                filter.Dispatch(pass,x,(groups+x-1)/x,1);
                buffer.SetValue(child,next);
            } catch {next.Dispose();throw;}
            src.Dispose();Passes++;return next;
        }
        // Refresh a few old quads per frame when new map data arrives. Cleanup queues collider removal.
        public void Changed(Area a) {
            if(!Ready || a.G.Distant)return;
            try {
                var all=(IDictionary)dict.GetValue(null);
                if(all==null)return;
                foreach(DictionaryEntry kv in all) {
                    var q=kv.Key as PQ;
                    if(q && q.sphereRoot && q.sphereRoot.name=="Earth" && Touch(q,a) && pending.Add(kv.Value))queue.Enqueue(kv.Value);
                }
            } catch(Exception ex){Failed(ex);}
        }
        public void Tick(CelestialBody body,bool enabled) {
            if(!CanPlant)return;
            try {
                RefreshSite(body,enabled);
                if(!Ready)return;
                if(queue.Count==0)return;
                var all=(IDictionary)dict.GetValue(null);
                for(int i=0;i<3 && queue.Count>0;i++) {
                    object item=queue.Dequeue();pending.Remove(item);
                    var q=(PQ)quad.GetValue(item);
                    if(!q || !q.meshRenderer || all==null || !ReferenceEquals(all[q],item))continue;
                    var list=(IList)scatters.GetValue(item);
                    reinitialize.Invoke(item,null);
                    foreach(object child in list)cleanup.Invoke(child,null);
                    list.Clear();determine.Invoke(item,null);
                }
            }catch(Exception ex){Failed(ex);}
        }
        public void Dispose() {
            if(active==this){
                active=null;
                if(compute!=null)harmony.Unpatch(compute,HarmonyPatchType.Prefix,Owner);
            }
            Ready=false;count?.Dispose();count=null;queue.Clear();pending.Clear();
        }
    }
}
