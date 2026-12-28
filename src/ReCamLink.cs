using System;
using System.Reflection;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil
{
    // Optional, read-only binding. ReCam owns projection, input, replay and camera lifetimes.
    internal sealed class ReCamLink
    {
        readonly Func<bool> live;
        readonly Func<Vector3> position;
        readonly Func<Quaternion> rotation;
        readonly Func<float> horizontal,vertical,focal,density;
        readonly Type legacy;
        readonly PropertyInfo lens,engaged;
        readonly FieldInfo primary,running;
        MonoBehaviour scene;
        Camera current;
        float next,find;
        bool disabled;
        public Mark[] Targets=Landmark.All;
        public bool Installed=>(live!=null || legacy!=null) && !disabled;
        public bool Aiming{get;private set;}
        public double Lat,Lon,Altitude;
        public float Range,Millimetres;
        static Func<T> Bind<T>(Type type,string property){
            var getter=type.GetProperty(property,BindingFlags.Public|BindingFlags.Static)?.GetGetMethod();
            if(getter==null || getter.ReturnType!=typeof(T))throw new MissingMemberException(property);
            return (Func<T>)Delegate.CreateDelegate(typeof(Func<T>),getter);
        }
        public ReCamLink(){
            try {
                foreach(var entry in AssemblyLoader.loadedAssemblies){
                    if(entry.name!="ReCam")continue;
                    var api=entry.assembly.GetType("ReCam.CameraApi");
                    if(api!=null){
                        if(Bind<int>(api,"ApiVersion")()!=1)return;
                        position=Bind<Vector3>(api,"Position");rotation=Bind<Quaternion>(api,"Rotation");
                        vertical=Bind<float>(api,"VerticalFovDegrees");horizontal=Bind<float>(api,"HorizontalFovDegrees");
                        focal=Bind<float>(api,"FocalLengthMm");density=Bind<float>(api,"PixelsPerRadian");
                        live=Bind<bool>(api,"IsActive");
                        Debug.Log("[ReCivil] ReCam CameraApi v1 available");return;
                    }
                    // Only 0.1.x predates the public interface.
                    var ver=entry.assembly.GetName().Version;
                    if(ver.Major!=0 || ver.Minor!=1)return;
                    legacy=entry.assembly.GetType("ReCam.ReCamScene");
                    if(legacy==null)return;
                    const BindingFlags fields=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
                    lens=legacy.GetProperty("LensActive",fields);engaged=legacy.GetProperty("Engaged",fields);
                    primary=legacy.GetField("primary",fields);running=legacy.GetField("running",fields);
                    disabled=lens==null || engaged==null || primary==null || running==null;
                    return;
                }
            }catch(Exception ex){Disable(ex);}
        }
        void Disable(Exception ex){
            disabled=true;current=null;Aiming=false;
            Debug.LogWarning("[ReCivil] Camera link falling back to local view: "+ex.GetBaseException().Message);
        }
        public void Read(CelestialBody body,ViewCone view,bool allow,Transform fallback){
            float now=Time.unscaledTime;
            if(allow && Installed)try{
                if(live!=null){
                    if(live()){
                        var eye=position();var q=rotation();
                        float fov=vertical(),slope=Mathf.Tan(.5f*fov*Mathf.Deg2Rad);
                        float ratio=Mathf.Tan(.5f*horizontal()*Mathf.Deg2Rad)/slope;
                        if(now>=next){next=now+.16f;Aiming=Aim(body,new Ray(eye,q*Vector3.forward));}
                        if(Aiming && ratio>.1f && fov>.01f){
                            Millimetres=focal();
                            float zoom=Mathf.Clamp(density()/960f,1,140);
                            view.Set(eye,q,(Vector3)body.GetWorldSurfacePosition(Lat,Lon,Altitude),fov,ratio,zoom);
                            return;
                        }
                    }else next=0;
                }else{
                    if(now>=next){
                        next=now+.2f;
                        if(!scene && now>=find){
                            scene=Object.FindObjectOfType(legacy) as MonoBehaviour;
                            find=now+2;
                        }
                        current=scene && scene.isActiveAndEnabled && (bool)running.GetValue(scene) &&
                            (bool)lens.GetValue(scene,null) && (bool)engaged.GetValue(scene,null)
                            ?primary.GetValue(scene) as Camera:null;
                        Aiming=current && current.isActiveAndEnabled && !current.orthographic &&
                            (current.name=="Camera 00" || current.name=="Camera 01") &&
                            Aim(body,current.ViewportPointToRay(new Vector3(.5f,.5f,0)));
                    }
                    if(Aiming && current && current.isActiveAndEnabled){
                        float slope=Mathf.Tan(.5f*current.fieldOfView*Mathf.Deg2Rad);
                        Millimetres=18/(slope*current.aspect);
                        view.Set(current.transform.position,current.transform.rotation,(Vector3)body.GetWorldSurfacePosition(Lat,Lon,Altitude),
                            current.fieldOfView,current.aspect,Mathf.Clamp(.52f/slope,1,140));
                        return;
                    }
                }
            }catch(Exception ex){Disable(ex);}
            Aiming=false;
            var cam=FlightCamera.fetch.mainCamera;
            var tr=cam?cam.transform:fallback;
            view.Set(tr.position,tr.rotation,tr.position,cam?cam.fieldOfView:65,cam?cam.aspect:Screen.width/(float)Math.Max(1,Screen.height),1);
        }
        static double Height(CelestialBody body,Vector3d p){
            double h=body.TerrainAltitude(body.GetLatitude(p),body.GetLongitude(p),true);
            return double.IsNaN(h)?0:Math.Max(0,h);
        }
        // Cast against PQS first. Outside the loaded collision meshes, sample the body's
        // curved surface in double precision. Never increase KSP's draw distance.
        bool Aim(CelestialBody body,Ray ray){
            Vector3d o=ray.origin,d=ray.direction;
            double range=50000,hit=double.PositiveInfinity;
            if(Physics.Raycast(ray,out var h,(float)range,1<<15,QueryTriggerInteraction.Ignore))hit=h.distance;
            else {
                Vector3d r=o-body.position;
                double height=r.magnitude-body.Radius;
                double down=-Vector3d.Dot(d,r.normalized);
                if(height<range+10000 && (down>-.2 || height<2000)){
                    double prev=0,t=0,above=height-Height(body,o);
                    // Adaptive near steps also handle shallow, grazing angles.
                    for(int i=0;i<24 && t<range;i++){
                        t=Math.Min(range,t+Math.Max(35,Math.Min(4800,Math.Max(above,15)/Math.Max(.05,down+.055))));
                        var p=o+t*d;
                        above=(p-body.position).magnitude-body.Radius-Height(body,p);
                        if(above<=0){
                            for(int j=0;j<9;j++){
                                double m=(prev+t)*.5;var q=o+d*m;
                                if((q-body.position).magnitude-body.Radius>Height(body,q))prev=m;else t=m;
                            }
                            hit=t;break;
                        }
                        prev=t;
                    }
                }
            }
            // A telephoto ray through the upper floors may entirely miss the ground.
            // Intersect vertical landmark bounds, not just a plane at sea level.
            Mark best=null;
            double observerLat=body.GetLatitude(o),observerLon=body.GetLongitude(o);
            double lonWindow=.48/Math.Max(.001,Math.Cos((Math.Abs(observerLat)+.5)*Grid.Rad));
            foreach(var l in Targets){
                if(Math.Abs(observerLat-l.Lat)>.48 || Math.Abs(Runway.Delta(observerLon-l.Lon))>lonWindow)continue;
                Vector3d basePoint=body.GetWorldSurfacePosition(l.Lat,l.Lon,0);
                if((basePoint-o).sqrMagnitude>51000d*51000d)continue;
                Vector3d up=body.GetSurfaceNVector(l.Lat,l.Lon);
                Vector3d v=basePoint-o;
                Vector3d flat=d-Vector3d.Dot(d,up)*up;
                double t=Vector3d.Dot(v,flat)/Math.Max(1e-9,flat.sqrMagnitude);
                if(t<0 || t>range || t>=hit)continue;
                var delta=t*d-v;
                double y=Vector3d.Dot(delta,up);
                if((delta-up*y).sqrMagnitude>l.Radius*l.Radius)continue;
                double ground=Height(body,basePoint);
                if(y<ground-5 || y>ground+l.Height+6)continue;
                hit=t;best=l;
            }
            if(double.IsInfinity(hit))return false;
            Vector3d target=o+d*hit;
            Lat=best==null?body.GetLatitude(target):best.Lat;
            Lon=best==null?body.GetLongitude(target):best.Lon;Lon=(Lon%360+540)%360-180;
            if(!(Math.Abs(Lat)<84.9))return false;
            Altitude=Height(body,body.GetWorldSurfacePosition(Lat,Lon,0));
            Range=(float)hit;
            return true;
        }
    }
}
