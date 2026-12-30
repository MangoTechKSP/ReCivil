using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // Per-flight burn history in body coordinates. No part, collider, or PQS
    // references are retained by a scar. Unloaded districts cost no meshes.
    internal sealed class BurnSites:IDisposable {
        sealed class Fire {
            public double Lat,Lon;
            public float Radius,Born;
            public int Seed;
        }
        struct Pending { public Fire Fire; public Area Area; public Vector2 Centre; }
        const int Budget=64;
        readonly List<Fire> fires=new List<Fire>();
        readonly List<Pending> waiting=new List<Pending>();
        readonly List<Area> areas;
        readonly CelestialBody earth;
        readonly Material overlay;
        readonly MaterialPropertyBlock props=new MaterialPropertyBlock();
        int eventFrame=-1,serial;
        float magnitude,distance;
        public bool Enabled;
        public BurnSites(CelestialBody planet,List<Area> loaded,Shader shader){
            earth=planet;areas=loaded;
            overlay=new Material(shader){hideFlags=HideFlags.HideAndDontSave,renderQueue=3001};
            GameEvents.onPartExplode.Add(Explosion);
            GameEvents.onPartWillDie.Add(Death);
        }
        void Explosion(GameEvents.ExplosionReaction e){
            if(!Enabled || MapView.MapIsEnabled)return;
            eventFrame=Time.frameCount;magnitude=e.magnitude;distance=e.distance;
        }
        void Death(Part part){
            int frame=eventFrame;eventFrame=-1;
            if(!Enabled || frame!=Time.frameCount || MapView.MapIsEnabled || !part || !part.transform ||
                !part.vessel || part.vessel.mainBody!=earth || part.vessel.packed ||
                part.explosionPotential!=magnitude || !FlightGlobals.ready)return;
            var active=FlightGlobals.ActiveVessel;
            if(!active || !active.vesselTransform || active.mainBody!=earth)return;
            try{
                Vector3 p=part.transform.position;
                if(Math.Abs(Vector3.Distance(active.vesselTransform.position,p)-distance)>.15f)return;
                float r=Mathf.Clamp(4+Mathf.Sqrt(Mathf.Max(0,magnitude)*Mathf.Max(.1f,part.mass))*4,4,18);
                foreach(var area in areas){
                    if(area.Flags==null)continue;
                    var local=area.Root.transform.InverseTransformPoint(p);
                    if(Mathf.Max(Mathf.Abs(local.x),Mathf.Abs(local.z))>area.G.Size*.5f)continue;
                    Ignite(area,local,r,0);break;
                }
            }catch(Exception e){Debug.LogWarning("[ReCivil] Ground burn skipped: "+e.Message);}
        }
        public void Ignite(Area area,Vector3 p,float radius,float delay){
            if(!Enabled || area.Flags==null)return;
            var flat=new Vector2(p.x,p.z);
            float height=p.y-area.G.H(flat);
            if(!(height>=-3 && height<Mathf.Min(9,radius*.82f)))return;
            radius*=Mathf.Lerp(1,.48f,Mathf.Clamp01(height/radius));
            var g=area.G;
            float now=Time.time;
            // A breakup often emits dozens of events at effectively the same point.
            foreach(var f in fires){
                if(now-f.Born<=2 && f.Radius>=radius*.8f &&
                    (g.Local(f.Lat,f.Lon)-flat).sqrMagnitude<f.Radius*f.Radius*.47f)return;
            }
            var fire=new Fire{Lat=Grid.Latitude(g.Y+.5-p.z/g.Size),Lon=g.Lon+p.x/g.Size*360/Grid.N,
                Radius=radius,Born=now+delay,Seed=unchecked(++serial*173+g.X+g.Y*23)};
            if(fires.Count>=Budget){
                var oldest=fires[0];fires.RemoveAt(0);
                foreach(var a in areas)a.RemoveBurns(oldest.Seed);
                waiting.RemoveAll(q=>q.Fire==oldest);
            }
            fires.Add(fire);
            foreach(var a in areas)Queue(a,fire);
        }
        void Queue(Area a,Fire fire){
            if(a.Flags==null)return;
            var c=a.G.Local(fire.Lat,fire.Lon);
            if(Mathf.Max(Mathf.Abs(c.x),Mathf.Abs(c.y))>a.G.Size*.5f+fire.Radius*1.3f)return;
            waiting.Add(new Pending{Area=a,Fire=fire,Centre=c});
        }
        public void Attach(Area a){foreach(var f in fires)Queue(a,f);}
        public void Detach(Area a){
            for(int i=waiting.Count-1;i>=0;i--)if(waiting[i].Area==a)waiting.RemoveAt(i);
            a.RemoveBurns();
        }
        public void Clear(){
            eventFrame=-1;fires.Clear();waiting.Clear();
            foreach(var a in areas)a.RemoveBurns();
        }
        // Refresh a small height lattice against the visible terrain collider.
        // Shared samples keep neighbouring triangles welded, even at PQS seams.
        static void Fit(Area area,Vector2 centre,float radius,Batch mesh){
            var tr=area.Root.transform;
            if(tr.TransformPoint(Batch.P(centre,area.G.H(centre))).sqrMagnitude>2500*2500)return;
            const int n=8;
            var delta=new float[(n+1)*(n+1)];
            float half=radius*1.4f,step=half*2/n;
            for(int j=0;j<=n;j++)for(int i=0;i<=n;i++){
                Vector2 point=centre+new Vector2(i*step-half,j*step-half);
                var pos=tr.TransformPoint(Batch.P(point,area.G.H(point)+24));
                if(Physics.Raycast(pos,-tr.up,out var hit,48,1<<15,QueryTriggerInteraction.Ignore)
                    && !hit.collider.GetComponent<BuildingSurface>())
                    delta[j*(n+1)+i]=24-hit.distance;
            }
            for(int k=0;k<mesh.V.Count;k++){
                var p=mesh.V[k];float x=(p.x-centre.x+half)/step,y=(p.z-centre.y+half)/step;
                int i=Mathf.Clamp((int)x,0,n-1),j=Mathf.Clamp((int)y,0,n-1);
                int a=j*(n+1)+i,b=a+n+1;
                p.y+=Mathf.Lerp(Mathf.Lerp(delta[a],delta[a+1],x-i),Mathf.Lerp(delta[b],delta[b+1],x-i),y-j);
                mesh.V[k]=p;
            }
        }
        public void Draw(ViewCone view,float night){
            if(fires.Count==0)return;
            float now=Time.time;
            for(int i=0;i<waiting.Count;i++){
                var t=waiting[i];var f=t.Fire;
                if(now<f.Born)continue;
                waiting.RemoveAt(i);
                var a=t.Area;
                if(!a.Root)break;
                var scar=new Scorch(a.G,a.Flags,t.Centre,f.Radius,f.Seed);
                var batch=scar.Build();
                if(batch.Triangles>0){
                    Fit(a,t.Centre,f.Radius,batch);
                    if(a.Burns==null)a.Burns=new List<Area.Burn>();
                    a.Burns.Add(new Area.Burn{Pattern=scar,Mesh=batch.Upload("ReCivil charcoal"),Born=f.Born,Seed=f.Seed});
                }
                break;
            }
            props.SetFloat("_Night",night);
            foreach(var a in areas){
                if(a.Burns==null || !a.Root.activeInHierarchy)continue;
                var tr=a.Root.transform;
                foreach(var b in a.Burns){
                    var box=b.Mesh.bounds;
                    var world=tr.TransformPoint(box.center);
                    if(!view.Near(world,1600) || !view.Contains(world,box.extents.magnitude))continue;
                    props.SetFloat("_Age",now-b.Born);
                    Graphics.DrawMesh(b.Mesh,tr.localToWorldMatrix,overlay,15,null,0,props,ShadowCastingMode.Off,false,null,LightProbeUsage.Off,null);
                }
            }
        }
        public void Dispose(){
            GameEvents.onPartExplode.Remove(Explosion);
            GameEvents.onPartWillDie.Remove(Death);
            Clear();Object.Destroy(overlay);
        }
    }
}
