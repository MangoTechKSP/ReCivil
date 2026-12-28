using System;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil
{
    // Standalone scenery. No network access or tile data required. The public ReAtmo
    // properties are read on the main thread, including while the effect is hidden.
    internal sealed class AtmoFalls:IDisposable {
        readonly Func<bool> usable,switched;
        readonly Material solid,spray;
        FallSite site;
        Chart chart;
        Task<Cascades> job;
        bool jobFar,failed,far;
        int level=-1;
        GameObject parent;
        Mesh solidMesh,sprayMesh;
        float check,seconds;
        public bool Ready{get;private set;}
        public bool Visible=>parent && parent.activeSelf;
        public string Status {
            get {
                if(failed)return Texts.T("status.fallFail");
                if(switched==null)return Texts.T("status.atmoNeed");
                if(!Ready)return Texts.T("status.atmoOff");
                if(Visible)return Texts.Name(site.Id,site.Name);
                return chart!=null || job!=null?Texts.T("status.fallBuild"):Texts.T("status.atmoOn");
            }
        }
        static Func<bool> Getter(Assembly asm,string name,string member){
            Type t=asm.GetType(name);
            var getter=t?.GetProperty(member,BindingFlags.Public|BindingFlags.Static)?.GetGetMethod();
            if(getter==null || getter.ReturnType!=typeof(bool))return null;
            return (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),getter);
        }
        public AtmoFalls(Shader shader) {
            try{
                if(!shader || !shader.isSupported)throw new InvalidOperationException("Missing ReCivil/Cascade");
                foreach(var item in AssemblyLoader.loadedAssemblies){
                    if(item.name!="ReAtmo")continue;
                    usable=Getter(item.assembly,"ReAtmo.ReAtmoLoader","Ready");
                    switched=Getter(item.assembly,"ReAtmo.ReAtmoScene","Active");
                    break;
                }
                if(usable==null || switched==null)return;
                solid=Cascades.MaterialFor(shader,false);
                spray=Cascades.MaterialFor(shader,true);
                Ready=usable() && switched();
                Debug.Log("[ReCivil] ReAtmo public waterfall link ready");
            }catch(Exception e){Fail(e);}
        }
        void Fail(Exception e) {
            failed=true;Ready=false;Clear();
            Debug.LogWarning("[ReCivil] Waterfall rendering disabled: "+e.GetBaseException().Message);
        }
        static FallSite Nearest(CelestialBody body,Vector3 focus){
            FallSite hit=null;
            float best=0;
            foreach(var s in Cascades.All){
                float limit=7600+s.BoundsRadius;
                var origin=(Vector3)body.GetWorldSurfacePosition(s.Lat,s.Lon,0);
                var up=(Vector3)body.GetSurfaceNVector(s.Lat,s.Lon);
                Vector3 v=focus-origin;
                float y=Vector3.Dot(v,up);
                if(Mathf.Abs(y)>11500)continue;
                float ds=(v-y*up).sqrMagnitude;
                if(ds<limit*limit && (hit==null || ds<best)){hit=s;best=ds;}
            }
            return hit;
        }
        void Clear(){
            if(parent){parent.SetActive(false);Object.Destroy(parent);}
            if(solidMesh)Object.Destroy(solidMesh);
            if(sprayMesh)Object.Destroy(sprayMesh);
            parent=null;solidMesh=null;sprayMesh=null;level=-1;
            site=null;chart=null;job=null;
        }
        void Bind(string name,Mesh mesh,Material mat) {
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
            obj.transform.SetParent(parent.transform,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        void Replace(Cascades data){
            if(parent){parent.SetActive(false);Object.Destroy(parent);}
            if(solidMesh)Object.Destroy(solidMesh);
            if(sprayMesh)Object.Destroy(sprayMesh);
            parent=new GameObject("ReCivil waterfall "+site.Id){layer=15};
            solidMesh=data.Solid.Upload("ReCivil waterfall cliff and water");
            sprayMesh=data.Spray.Upload("ReCivil waterfall mist");
            Bind("Overfall",solidMesh,solid);
            Bind("Mist",sprayMesh,spray);
            level=jobFar?1:0;
        }
        public void Draw(CelestialBody body,ViewCone view,bool enabled,bool lite,float night){
            if(failed || usable==null || switched==null)return;
            try{
                Ready=usable() && switched();
                if(!Ready || !enabled || !body || !body.pqsController) {
                    if(site!=null)Clear();
                    check=0;return;
                }
                if(Time.unscaledTime>=check){
                    check=Time.unscaledTime+.31f;
                    var hit=Nearest(body,view.Focus);
                    if(site!=hit){
                        Clear();
                        if(hit!=null){
                            site=hit;chart=new Chart(site);
                            far=true;
                        }
                    }
                }
                if(site==null)return;
                if(!chart.Complete){chart.Sample(body);return;}
                var origin=(Vector3)body.GetWorldSurfacePosition(site.Lat,site.Lon,0);
                var up=(Vector3)body.GetSurfaceNVector(site.Lat,site.Lon);
                var north=(Vector3)(body.GetSurfaceNVector(site.Lat+.001,site.Lon)-body.GetSurfaceNVector(site.Lat,site.Lon));
                var center=origin+up*(chart.H(Vector2.zero)+site.Height*.45f);
                bool visible=view.Contains(center,site.BoundsRadius+site.Height);
                if(parent && parent.activeSelf!=visible)parent.SetActive(visible);
                if(!visible)return;
                float cutoff=(lite?925:2050)+site.Width*.28f;
                far=!view.Near(center,cutoff*(far?1:1.19f));
                if(job!=null && job.IsCompleted){
                    if(job.IsFaulted)throw job.Exception;
                    Replace(job.Result);job=null;
                }
                if(job==null && level!=(far?1:0)){
                    var c=chart;var s=site;bool low=jobFar=far;
                    job=Task.Run(()=>Cascades.Build(s,low,c.H));
                }
                if(!parent)return;
                parent.transform.SetPositionAndRotation(origin,Quaternion.LookRotation(north,up));
                if(!FlightDriver.Pause)seconds+=Mathf.Min(.12f,Time.deltaTime);
                solid.SetFloat("_Clock",seconds);spray.SetFloat("_Clock",seconds);
                solid.SetFloat("_Night",night);spray.SetFloat("_Night",night);
                // Use the astronomical direction. KSP may bind a different main
                // light on each of its two flight cameras.
                var sun=Planetarium.fetch!=null?Planetarium.fetch.Sun:null;
                var direction=sun?(Vector3)(sun.position-body.position).normalized:Vector3.zero;
                spray.SetVector("_Solar",Cascades.Solar(direction,up,Ready));
            }catch(Exception ex){Fail(ex);}
        }
        public void Dispose(){
            Clear();if(solid)Object.Destroy(solid);if(spray)Object.Destroy(spray);
        }

        // The chart is a local, immutable terrain snapshot once complete. The worker
        // generating the streams uses it without touching KSP or Unity objects.
        sealed class Chart {
            readonly FallSite site;
            readonly int width,depth;
            readonly float[] h;
            readonly Vector2 low,cell;
            readonly double degX,degZ;
            int index;
            public bool Complete=>index==h.Length;
            public Chart(FallSite s){
                site=s;
                var lo=s.Point(0);var hi=lo;
                for(int i=0;i<=40;i++) {
                    float u=i/40f;
                    var edge=s.Point(u);var dir=s.Direction(u);
                    var bed=edge+dir*(Cascades.Reach(s)*1.25f+49);
                    var back=edge-dir*Cascades.Back(s);
                    lo=Vector2.Min(lo,Vector2.Min(bed,back));hi=Vector2.Max(hi,Vector2.Max(bed,back));
                }
                float margin=Mathf.Clamp(s.Height*1.71f,19,177);
                low=lo-Vector2.one*margin;
                var size=hi-lo+Vector2.one*margin*2;
                width=Mathf.Clamp(Mathf.CeilToInt(size.x/34),7,32);
                depth=Mathf.Clamp(Mathf.CeilToInt(size.y/34),7,32);
                cell=new Vector2(size.x/(width-1),size.y/(depth-1));
                h=new float[width*depth];
                degZ=1/(Grid.R*Grid.Rad);degX=degZ/Math.Cos(s.Lat*Grid.Rad);
            }
            public void Sample(CelestialBody body){
                long start=System.Diagnostics.Stopwatch.GetTimestamp();
                long budget=System.Diagnostics.Stopwatch.Frequency/2000;
                for(int i=0;i<22 && index<h.Length;i++){
                    Vector2 p=low+new Vector2((index%width)*cell.x,(index/width)*cell.y);
                    double lat=site.Lat+p.y*degZ,lon=site.Lon+p.x*degX;
                    double y=body.TerrainAltitude(lat,lon,true);
                    if(double.IsNaN(y) || Math.Abs(y)>25000)throw new InvalidOperationException("PQS height");
                    var at=(Vector3)body.GetWorldSurfacePosition(lat,lon,y+80);
                    var down=-(Vector3)body.GetSurfaceNVector(lat,lon);
                    if(at.sqrMagnitude<2900*2900 && Physics.Raycast(at,down,out var hit,158,1<<15,QueryTriggerInteraction.Ignore))
                        y+=80-hit.distance;
                    h[index++]=(float)(Math.Max(0,y)-p.sqrMagnitude/(2*Grid.R));
                    if(System.Diagnostics.Stopwatch.GetTimestamp()-start>=budget)return;
                }
            }
            public float H(Vector2 p){
                var f=p-low;
                float x=Mathf.Clamp(f.x/cell.x,0,width-1),z=Mathf.Clamp(f.y/cell.y,0,depth-1);
                int u=Math.Min(width-2,(int)x),v=Math.Min(depth-2,(int)z);
                int a=v*width+u,b=a+width;
                return Mathf.Lerp(Mathf.Lerp(h[a],h[a+1],x-u),Mathf.Lerp(h[b],h[b+1],x-u),z-v);
            }
        }
    }
}
