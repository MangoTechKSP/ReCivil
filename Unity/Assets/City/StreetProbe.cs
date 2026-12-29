using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // The cube uses the same east/up/north frame as a district. Submit only
    // opaque urban geometry, without a second Unity camera, scene or shadows.
    public sealed class StreetProbe:IDisposable {
        readonly Material probe,city,glass;
        readonly MaterialPropertyBlock props=new MaterialPropertyBlock();
        readonly CommandBuffer cmd=new CommandBuffer{name="ReCivil street reflection"};
        RenderTexture visible,work;
        int face;
        float night,intensity,lastIntensity=-1;
        Vector3 eye;
        float lastNight=-2,next;
        public bool Busy=>face!=0;
        public StreetProbe(Shader s,Material buildings,Material windows){
            city=buildings;glass=windows;
            if(s && s.isSupported)probe=new Material(s){hideFlags=HideFlags.HideAndDontSave};
        }
        static RenderTexture Cube(){
            var rt=new RenderTexture(128,128,16,RenderTextureFormat.ARGB32){
                dimension=TextureDimension.Cube,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,
                useMipMap=true,autoGenerateMips=false,hideFlags=HideFlags.HideAndDontSave};
            if(!rt.Create()){Release(rt);throw new InvalidOperationException("Cubemap unavailable");}
            return rt;
        }
        void Bind(RenderTexture cube){
            city.SetFloat("_UseDistrict",cube?1:0);glass.SetFloat("_UseDistrict",cube?1:0);
            city.SetTexture("_District",cube);glass.SetTexture("_District",cube);
        }
        public bool Begin(Vector3 anchor,float dark,float time,bool changed){
            if(!probe)return false;
            if(face==0){
                float gain=city.GetFloat("_Intensity");
                if(time<next || (!changed && visible && visible.IsCreated() && Math.Abs(dark-lastNight)<.12f && Math.Abs(gain-lastIntensity)<.01f))return false;
                if(!work)work=Cube();
                if(!work.IsCreated())work.Create();
                night=dark;intensity=gain;eye=anchor;
            }
            cmd.Clear();cmd.SetRenderTarget(work,0,(CubemapFace)face);
            cmd.ClearRenderTarget(true,true,Color.clear);
            return true;
        }
        public void Add(Mesh mesh,Vector3 origin,Texture hidden=null,bool bySection=false){
            if(!mesh)return;
            Vector3 offset=origin-eye;
            var bounds=mesh.bounds;
            if(bounds.SqrDistance(-offset)>1900f*1900f)return;
            var d=bounds.center+offset;
            if((face%2==0?d[face/2]:-d[face/2])+bounds.extents[face/2]<38)return;
            props.Clear();props.SetFloat("_Side",face);props.SetFloat("_Night",night);props.SetFloat("_Intensity",intensity);
            if(hidden){props.SetTexture("_Missing",hidden);props.SetFloat("_HasDamage",bySection?2:1);}
            cmd.DrawMesh(mesh,Matrix4x4.Translate(offset),probe,0,0,props);
        }
        public bool End(float now){
            Graphics.ExecuteCommandBuffer(cmd);
            if(++face!=6)return false;
            work.GenerateMips();
            var old=visible;visible=work;work=old;face=0;
            lastNight=night;lastIntensity=intensity;next=now+1.35f;
            Bind(visible);return true;
        }
        public void Stop(){
            if(visible || work)Bind(null);
            if(visible){visible.Release();Release(visible);visible=null;}
            if(work){work.Release();Release(work);work=null;}
            cmd.Clear();face=0;next=0;
        }
        static void Release(Object obj){
            if(Application.isPlaying)Object.Destroy(obj);else Object.DestroyImmediate(obj);
        }
        public void Dispose(){Stop();cmd.Dispose();if(probe)Release(probe);}
    }
}
