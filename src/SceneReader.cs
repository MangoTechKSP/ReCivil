using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil
{
    // One transient camera command every 0.85 s. Frames stay in memory and never
    // leave this object. Only geographic hints are shared with the tile scheduler.
    public sealed class SceneReader:IDisposable {
        const int W=64,H=36;
        const CameraEvent Point=CameraEvent.AfterForwardAlpha;
        readonly Color32[] pixels=new Color32[W*H];
        readonly Action<AsyncGPUReadbackRequest> callback;
        readonly Camera.CameraCallback rendered;
        RenderTexture small;
        CommandBuffer capture;
        Camera armed,source;
        float next,expiry,captured;
        float fov;
        Quaternion pose,selectedPose;
        float selectedFov;
        Vector3 eye;
        int frame,errors;
        bool reading,ready,drop,disabled,disposed;
        Vector2 chosen;
        float strength;
        int x=-1,y=-1,newX=-1,newY=-1;
        string status="status.frameWait";
        public bool Valid{get;private set;}
        public double Lat{get;private set;}
        public double Lon{get;private set;}
        public string Status=>status=="status.priority"?Texts.T(status,x,y,Mathf.RoundToInt(strength*100)):Texts.T(status);
        public SceneReader(){
            callback=Complete;rendered=AfterCamera;
            if(!SystemInfo.supportsAsyncGPUReadback || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32)){
                status="status.gpu";disabled=true;
            }
        }
        void Detach(){
            Camera.onPostRender-=rendered;
            if(armed && capture!=null)armed.RemoveCommandBuffer(Point,capture);
            armed=null;
        }
        void Release(){
            if(capture!=null){capture.Release();capture=null;}
            if(small){small.Release();Object.Destroy(small);small=null;}
        }
        void Fault(Exception ex){
            Detach();Valid=ready=false;status="status.frameFail";
            if(++errors<3){next=Time.unscaledTime+3;return;}
            disabled=true;
            if(!reading)Release();
            Debug.LogWarning("[ReCivil] Camera detail analysis suspended: "+ex.Message);
        }
        void Arm(Camera cam){
            if(!small){
                small=new RenderTexture(W,H,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){
                    name="ReCivil detail input",hideFlags=HideFlags.HideAndDontSave,
                    useMipMap=false,autoGenerateMips=false,antiAliasing=1
                };
                if(!small.Create()){Release();throw new InvalidOperationException("Thumbnail target unavailable");}
                capture=new CommandBuffer{name="ReCivil detail sample"};
                capture.Blit(BuiltinRenderTextureType.CameraTarget,new RenderTargetIdentifier(small));
                capture.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
            }
            if(!small.IsCreated() && !small.Create())throw new InvalidOperationException("Thumbnail target lost");
            frame=Time.frameCount;armed=cam;
            cam.AddCommandBuffer(Point,capture);
            Camera.onPostRender+=rendered;
        }
        void AfterCamera(Camera cam){
            if(cam!=armed || disposed)return;
            try{
                Detach();
                source=cam;
                pose=cam.transform.rotation;eye=cam.transform.position;
                fov=cam.fieldOfView;captured=Time.unscaledTime;
                reading=true;drop=false;
                AsyncGPUReadback.Request(small,0,TextureFormat.RGBA32,callback);
            }catch(Exception ex){
                reading=false;Fault(ex);
            }
        }
        static int Sky(Color32 c)=>c.b>c.r+20 && c.g>c.r+8 && c.b>c.g && c.g>90?1:0;
        void Complete(AsyncGPUReadbackRequest request){
            reading=false;
            if(disposed || disabled){Release();return;}
            if(drop)return;
            try{
                if(request.hasError)throw new InvalidOperationException("GPU readback failed");
                var data=request.GetData<Color32>();
                if(data.Length!=pixels.Length)throw new InvalidOperationException("Unexpected thumbnail layout");
                // Mixed graphics backends can flip camera targets during a blit.
                // Invert only with clear daylight sky evidence along the lower edge.
                int bias=0;
                for(int i=0;i<W*5;i++)bias+=Sky(data[i])-Sky(data[pixels.Length-1-i]);
                bool flip=bias>W*2;
                for(int row=0;row<H;row++){
                    int start=(flip?H-1-row:row)*W;
                    for(int u=0;u<W;u++)pixels[row*W+u]=data[start+u];
                }
                ready=SceneAnalysis.Find(pixels,W,H,out chosen,out strength);
                errors=0;
                if(!ready && !Valid)status="status.noBlock";
            }catch(Exception ex){Fault(ex);}
        }
        static bool Locate(CelestialBody body,Ray ray,out double lat,out double lon){
            lat=lon=0;
            Vector3d o=ray.origin,d=ray.direction;
            const double maxDistance=50000;
            Vector3d target;
            if(Physics.Raycast(ray,out var touch,(float)maxDistance,1<<15,QueryTriggerInteraction.Ignore)){
                if(touch.distance<8)return false;
                target=touch.point;
            }else{
                // Distant PQS meshes may not have colliders. Re-intersect the planet
                // using the terrain elevation at the latest candidate (at most six samples).
                Vector3d radial=o-body.position;
                double toward=-Vector3d.Dot(radial,d);
                if(toward<=0)return false;
                double height=body.TerrainAltitude(body.GetLatitude(o),body.GetLongitude(o),true);
                if(double.IsNaN(height) || Math.Abs(height)>26000)return false;
                target=o;
                bool converged=false;
                for(int n=0;n<6;n++){
                    double radius=body.Radius+Math.Max(0,height);
                    double delta=radial.sqrMagnitude-radius*radius;
                    double disc=toward*toward-delta;
                    if(disc<=0 || delta<=0)return false;
                    double t=delta/(toward+Math.Sqrt(disc));
                    if(t>maxDistance || t<8)return false;
                    target=o+d*t;
                    double h=body.TerrainAltitude(body.GetLatitude(target),body.GetLongitude(target),true);
                    if(double.IsNaN(h) || Math.Abs(h)>26000)return false;
                    if(Math.Abs(h-height)<4){converged=h>=-1;break;}
                    height=h;
                }
                if(!converged)return false;
            }
            lat=body.GetLatitude(target);lon=(body.GetLongitude(target)%360+540)%360-180;
            return Math.Abs(lat)<84.9 && Math.Abs(lon)<=180;
        }
        void Inspect(CelestialBody body,Camera cam,float now) {
            ready=false;
            // A changed vessel, floating-origin shift, fast pan or zoom invalidates
            // the delayed frame. Do not derive a distant point from stale pixels.
            if(cam!=source || now-captured>.66f || (cam.transform.position-eye).sqrMagnitude>2500 ||
                Quaternion.Angle(cam.transform.rotation,pose)>Math.Max(.09f,fov*.075f) ||
                Mathf.Abs(cam.fieldOfView-fov)>Math.Max(.04f,fov*.08f))return;
            var ray=cam.ViewportPointToRay(new Vector3(chosen.x,chosen.y,0));
            double lat,lon;
            if(!Locate(body,ray,out lat,out lon))return;
            int tx=(int)Grid.TileX(lon),ty=(int)Grid.TileY(lat);
            if(Valid && (tx!=x || ty!=y) && (tx!=newX || ty!=newY)){
                newX=tx;newY=ty;return;
            }
            newX=newY=-1;
            x=tx;y=ty;
            selectedPose=pose;selectedFov=fov;
            Valid=true;Lat=lat;Lon=lon;expiry=now+2.3f;
            status="status.priority";
        }
        public void Tick(CelestialBody earth,ViewCone view,Camera cam,bool allow) {
            if(disposed || disabled)return;
            try{
                float now=Time.unscaledTime;
                if(!ReferenceEquals(armed,null) && Time.frameCount!=frame)Detach();
                if(!allow || !earth || !earth.pqsController || !cam || !cam.isActiveAndEnabled ||
                    cam.orthographic || cam.pixelWidth<W || cam.pixelHeight<H || view==null){
                    if(armed)Detach();
                    drop=true;ready=Valid=false;newX=newY=-1;status="status.normal";return;
                }
                if(Valid && (now>=expiry || Mathf.Abs(cam.fieldOfView-selectedFov)>selectedFov*.35f ||
                    Quaternion.Angle(cam.transform.rotation,selectedPose)>Math.Max(.065f,selectedFov*.4f))){
                    Valid=false;newX=newY=-1;status="status.blockWait";
                }
                if(ready)Inspect(earth,cam,now);
                if(now<next || reading || armed)return;
                next=now+.85f;
                // An unrelated camera (map, replay texture, split view) must not
                // redirect the live simulation. ReCam already updates the game camera.
                var tr=cam.transform;
                if((view.Origin-tr.position).sqrMagnitude>100 || !view.Contains(tr.position+tr.forward*800,5)){
                    Valid=false;status="status.cameraWait";return;
                }
                Arm(cam);
            }catch(Exception ex){Fault(ex);}
        }
        public void Dispose(){
            if(disposed)return;
            disposed=true;Valid=ready=false;drop=true;Detach();source=null;
            if(!reading)Release();
        }
    }
}
