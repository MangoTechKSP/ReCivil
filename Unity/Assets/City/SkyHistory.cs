using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
namespace ReCivil {
    // ReAtmo composites atmosphere and volume clouds at BeforeForwardAlpha.
    // Reproject the sky from the finished frame into local east/up/north directions.
    // Colour stays on the GPU. No readback, persistent camera or extra cloud pass.
    public sealed class SkyHistory:IDisposable {
        const CameraEvent Point=CameraEvent.AfterForwardAlpha;
        readonly Material city,glass,project;
        readonly CommandBuffer blit=new CommandBuffer{name="ReCivil sky directions"};
        readonly Camera.CameraCallback after;
        Camera attached;
        RenderTexture history,write;
        int previousFrame;
        float next,last,light,captureLight;
        bool disabled;
        public bool Live{get;private set;}
        public SkyHistory(Shader shader,Material city,Material glass){
            this.city=city;this.glass=glass;after=After;
            if(shader && shader.isSupported)project=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
        }
        static RenderTexture Map(){
            var texture=new RenderTexture(512,256,0,RenderTextureFormat.ARGB32){
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
            texture.wrapModeU=TextureWrapMode.Repeat;
            if(!texture.Create()){Release(texture);throw new InvalidOperationException("Sky history unavailable");}
            return texture;
        }
        void Detach(){
            Camera.onPostRender-=after;
            if(attached)attached.RemoveCommandBuffer(Point,blit);
            attached=null;
        }
        void Bind(Texture sky){
            Live=sky;
            city.SetTexture("_SkySeen",sky?sky:Texture2D.blackTexture);
            glass.SetTexture("_SkySeen",sky?sky:Texture2D.blackTexture);
            city.SetFloat("_UseSky",Live?1:0);glass.SetFloat("_UseSky",Live?1:0);
        }
        void After(Camera c){
            if(!ReferenceEquals(attached,c))return;
            Detach();
            var old=history;history=write;write=old;
            light=captureLight;Bind(history);last=Time.unscaledTime;
        }
        void Stop(){
            Detach();blit.Clear();Bind(null);
            if(history){history.Release();Release(history);history=null;}
            if(write){write.Release();Release(write);write=null;}
        }
        public void Tick(Camera cam,Quaternion frame,bool active,float night){
            if(disabled || !project)return;
            try{
                if(!ReferenceEquals(attached,null) && (previousFrame!=Time.frameCount || Math.Abs(captureLight-night)>=.08f))Detach();
                if(!active || !cam || cam.orthographic || (cam.depthTextureMode & DepthTextureMode.Depth)==0){
                    if(attached || history || write)Stop();
                    return;
                }
                float time=Time.unscaledTime;
                // Unbind daylight before the throttle. A scheduled camera may
                // never render, so only After can certify a new sky exposure.
                if(Live && (!history || !history.IsCreated() || Math.Abs(light-night)>=.08f)){
                    Bind(null);next=0;
                }
                if(time<next || attached)return;
                next=time+.29f;
                if(!write)write=Map();
                if(!write.IsCreated())write.Create();
                bool valid=Live;
                project.SetFloat("_Keep",valid?Mathf.Exp(-Mathf.Max(0,time-last)/7f):0);
                project.SetTexture("_History",valid?(Texture)history:Texture2D.blackTexture);
                project.SetMatrix("_SkyClip",cam.projectionMatrix*cam.worldToCameraMatrix*Matrix4x4.Rotate(frame));
                captureLight=night;
                blit.Clear();
                blit.Blit(BuiltinRenderTextureType.CameraTarget,new RenderTargetIdentifier(write),project,0);
                blit.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
                previousFrame=Time.frameCount;attached=cam;
                cam.AddCommandBuffer(Point,blit);Camera.onPostRender+=after;
            }catch(Exception e){disabled=true;Stop();Debug.LogWarning("[ReCivil] Sky fallback: "+e.Message);}
        }
        static void Release(Object obj){
            if(Application.isPlaying)Object.Destroy(obj);else Object.DestroyImmediate(obj);
        }
        public void Dispose(){Stop();blit.Dispose();if(project)Release(project);}
    }
}
