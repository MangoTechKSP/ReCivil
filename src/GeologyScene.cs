using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using Site=ReCivil.Geology.Site;
using Eruption=ReCivil.Geology.Eruption;

namespace ReCivil {
    internal sealed class GeologyScene:IDisposable {
        public bool Parks=true,Ash=true,Preview;
        readonly Material rock,cloud;
        readonly Patch[] patches=new Patch[Geology.Parks.Length+1];
        bool failed;
        float nextScan;
        bool previousParks,previousAsh;
        Site previousVent;
        public GeologyScene(Shader shader){
            if(!shader || !shader.isSupported){
                Debug.LogWarning("[ReCivil] Missing geology shader");failed=true;return;
            }
            rock=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
            cloud=new Material(shader){hideFlags=HideFlags.HideAndDontSave,renderQueue=3004};
            cloud.SetFloat("_Src",5);cloud.SetFloat("_Dst",10);cloud.SetFloat("_Depth",0);
        }
        public bool Masks(int index)=>!failed && Parks && (uint)index<(uint)Geology.Parks.Length &&
            patches[index]!=null && patches[index].Loaded;
        public Eruption Forecast(double ut){
            if(!Preview)return Geology.CurrentOrNext(ut);
            var e=Geology.Event(0,0);
            e.Vent=Geology.Vents[1];e.Start=-2000;
            e.Duration=1e15;
            return e;
        }
        public void Draw(CelestialBody body,ViewCone view,bool enabled,bool lite,float night){
            if(failed)return;
            try{
                if(!enabled || !body || !body.pqsController){Clear();nextScan=0;return;}
                double ut=Planetarium.GetUniversalTime();
                var e=Forecast(ut);
                cloud.SetFloat("_Fallout",Mathf.Clamp01((float)Math.Min((ut-e.Start)/1700,(e.End-ut)/5400)));
                rock.SetFloat("_Night",night);cloud.SetFloat("_Night",night);
                rock.SetFloat("_Clock",(float)(ut%4096));cloud.SetFloat("_Clock",(float)(ut%4096));
                // Mirage uses a coarser point-query level during on-rails
                // warp. Never mix those results into a terrain grid sampled
                // across several frames. Existing finished meshes can draw.
                bool sampled=TimeWarp.CurrentRate>1f && TimeWarp.WarpMode==TimeWarp.Modes.HIGH;
                Site vent=Ash && ut>=e.Start && ut<e.End?e.Vent:null;
                bool scan=Time.unscaledTime>=nextScan || previousParks!=Parks || previousAsh!=Ash || previousVent!=vent;
                if(scan){
                    nextScan=Time.unscaledTime+.32f;
                    previousParks=Parks;previousAsh=Ash;previousVent=vent;
                }
                for(int i=0;i<patches.Length;i++){
                    bool eruption=i==patches.Length-1;
                    Site s=eruption?e.Vent:Geology.Parks[i];
                    Patch p=patches[i];
                    bool active=eruption?(Ash && ut>=e.Start && ut<e.End):Parks;
                    if(!scan && p==null)continue;
                    if(active && scan){
                        Vector3 at=(Vector3)body.GetWorldSurfacePosition(s.Lat,s.Lon,0);
                        float range=eruption?22500:s.Kind==Geology.SummitKind?18000:s.Kind<2?9900:3200;
                        Vector3 v=view.Focus-at;
                        float y=Vector3.Dot(v,(Vector3)body.GetSurfaceNVector(s.Lat,s.Lon));
                        active=v.sqrMagnitude-y*y<range*range;
                    }
                    if(p!=null && (!active || p.Site!=s || (eruption && p.Start!=e.Start))){
                        p.Dispose();patches[i]=p=null;
                    }
                    if(!active)continue;
                    if(p==null)patches[i]=p=new Patch(s,e);
                    if(!p.Ready){
                        if(!sampled){p.Sample(body);sampled=true;}
                        continue;
                    }
                    p.Draw(body,view,lite,ut,rock,cloud);
                }
            }catch(Exception err){
                Clear();failed=true;Debug.LogWarning("[ReCivil] Geology unavailable: "+err.GetBaseException().Message);
            }
        }
        void Clear(){
            for(int i=0;i<patches.Length;i++){patches[i]?.Dispose();patches[i]=null;}
        }
        public void Dispose(){Clear();if(rock)Object.Destroy(rock);if(cloud)Object.Destroy(cloud);}

        sealed class Patch:IDisposable {
            public readonly Site Site;
            public readonly double Start;

            readonly Eruption e;
            readonly int n;
            readonly float[] heights;
            readonly float step;
            readonly double degX,degZ;
            int index,quality=-1;
            public bool Ready=>index==heights.Length;
            public bool Loaded=>solid!=null;
            Mesh solid,air;
            Batch parcels;
            Task<Batch> build;
            bool pendingLite;
            double lastUT=double.NaN;
            Vector3 origin;
            Quaternion rotation;
            public Patch(Site s,Eruption eruption){
                Site=s;e=eruption;Start=e.Start;
                n=s.Kind==Geology.SummitKind?Geology.SummitSamples:s.Kind<2?45:s.Kind==4?31:15;
                heights=new float[n*n];step=2*s.Radius/(n-1);
                degZ=1/(Grid.Rad*Grid.R);degX=degZ/Math.Cos(s.Lat*Grid.Rad);
            }
            public void Sample(CelestialBody body){
                long end=System.Diagnostics.Stopwatch.GetTimestamp()+System.Diagnostics.Stopwatch.Frequency/2000;
                for(int i=0;i<23 && !Ready;i++){
                    float x=index%n*step-Site.Radius,z=index/n*step-Site.Radius;
                    double lat=Site.Lat+z*degZ,lon=Site.Lon+x*degX;
                    double y=body.TerrainAltitude(lat,lon,true);
                    if(double.IsNaN(y) || Math.Abs(y)>25000)throw new InvalidOperationException("Invalid terrain height");
                    if(Site.Kind!=4){
                        // A nearby collision surface can differ from the analytic
                        // PQS height. Accept only terrain colliders owned by this
                        // body, never a building, vessel, runway or scatter rock.
                        var top=(Vector3)body.GetWorldSurfacePosition(lat,lon,y+45);
                        var down=-(Vector3)body.GetSurfaceNVector(lat,lon);
                        if(top.sqrMagnitude<2500*2500 && Physics.Raycast(top,down,out var hit,90,1<<15,QueryTriggerInteraction.Ignore)
                           && hit.collider && hit.collider.transform.IsChildOf(body.pqsController.transform))
                            y+=45-hit.distance;
                    }
                    heights[index++]=(float)(Math.Max(0,y)-(x*x+z*z)/(2*Grid.R));
                    if(System.Diagnostics.Stopwatch.GetTimestamp()>=end)return;
                }
            }
            float H(float x,float z){
                float u=Mathf.Clamp((x+Site.Radius)/step,0,n-1),v=Mathf.Clamp((z+Site.Radius)/step,0,n-1);
                int i=Math.Min((int)u,n-2),j=Math.Min((int)v,n-2),a=i+j*n;
                return Mathf.Lerp(Mathf.Lerp(heights[a],heights[a+1],u-i),Mathf.Lerp(heights[a+n],heights[a+n+1],u-i),v-j);
            }
            void UpdateClouds(double ut,bool far,Vector3 camera){
                int volume=Geology.Budget(Site.Kind,far);
                int count=volume+(Site.Kind==4 && !far?236:0);
                if(count==0)return;
                if(air && Math.Abs(ut-lastUT)<(far?.15:.052))return;
                lastUT=ut;
                if(!air){
                    parcels=new Batch();
                    for(int i=0;i<count;i++){
                        parcels.Seed=i*.0331f;
                        var p=i<volume?Geology.Particle(Site.Kind,e,ut,i):Geology.Flake(e,ut,camera,i);
                        parcels.Face(Vector3.zero,Vector3.right,Vector3.one,Vector3.up,p.Color,p.Style,1,1);
                    }
                    air=parcels.Upload("ReCivil airborne geology",true);
                    air.bounds=new Bounds(Vector3.up*H(0,0),Vector3.one*(Site.Kind==4?26000:220));
                }
                Vector3 floor=Vector3.up*H(0,0);
                for(int i=0;i<count;i++){
                    var p=i<volume?Geology.Particle(Site.Kind,e,ut,i):Geology.Flake(e,ut,camera,i);
                    Vector3 payload=new Vector3(p.Opacity>0?p.Size:0,p.Opacity,0);
                    for(int j=4*i;j<4*i+4;j++){
                        parcels.V[j]=floor+p.Center;parcels.Normals[j]=payload;
                    }
                }
                air.SetVertices(parcels.V);air.SetNormals(parcels.Normals);
                air.bounds=new Bounds(floor,Vector3.one*(Site.Kind==4?26000:220));
            }
            void Render(Mesh mesh,Material m){
                Graphics.DrawMesh(mesh,Matrix4x4.TRS(origin,rotation,Vector3.one),m,15,null,0,null,
                    ShadowCastingMode.Off,false,null,LightProbeUsage.Off,null);
            }
            public void Draw(CelestialBody body,ViewCone view,bool lite,double ut,Material rock,Material cloud){
                origin=(Vector3)body.GetWorldSurfacePosition(Site.Lat,Site.Lon,0);
                var up=(Vector3)body.GetSurfaceNVector(Site.Lat,Site.Lon);
                var center=origin+up*H(0,0);
                if(!view.Contains(center,Site.Kind==4?12500:Site.Radius*2+80))return;
                var north=(Vector3)(body.GetSurfaceNVector(Site.Lat+.001,Site.Lon)-body.GetSurfaceNVector(Site.Lat,Site.Lon));
                rotation=Quaternion.LookRotation(north,up);
                bool far=lite || !view.Near(center,(Site.Kind==4?8200:Site.Kind==Geology.SummitKind?7200:Site.Kind<2?4100:980)*(quality==0?1.2f:1));
                if(build!=null && build.IsCompleted){
                    if(solid)Object.Destroy(solid);
                    if(air)Object.Destroy(air);
                    air=null;parcels=null;
                    solid=build.Result.Upload("ReCivil "+Site.Name);
                    build=null;quality=pendingLite?1:0;
                }
                if(build==null && quality!=(far?1:0)){
                    pendingLite=far;
                    build=Task.Run(()=>Geology.Build(Site,far,H,e));
                }
                if(!solid)return;
                Render(solid,Site.Kind==4?cloud:rock);
                UpdateClouds(ut,quality==1,Quaternion.Inverse(rotation)*(view.Origin-center));
                if(air)Render(air,cloud);
            }
            public void Dispose(){if(solid)Object.Destroy(solid);if(air)Object.Destroy(air);}
        }
    }
}
