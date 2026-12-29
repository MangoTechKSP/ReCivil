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
        static readonly int TaipeiID=Shader.PropertyToID("_TaipeiGlow");
        Vector4 evening,lastEvening;
        float lastNight=-2,next;
        public bool Busy=>face!=0;
        int revision;
        internal bool Due(float now,float dark,float gain,int meshRevision){
            if(!probe)return false;
            // A previously lit cube overrides the night panorama in both
            // materials. Drop it before the cooldown and discard any partial
            // six-face capture from the old lighting or damage state.
            bool changed=revision!=meshRevision;
            revision=meshRevision;
            if(Busy && (changed || Math.Abs(dark-night)>=.12f || Math.Abs(gain-intensity)>=.01f)){
                face=0;next=0;cmd.Clear();
            }
            if(lastNight>=0 && (changed || Math.Abs(dark-lastNight)>=.12f || Math.Abs(gain-lastIntensity)>=.01f)){
                Bind(null);lastNight=-2;next=0;
            }
            return Busy || now>=next;
        }
        internal struct FacilityPage {
            internal Mesh Mesh;
            internal Matrix4x4 Frame;
            internal Bounds Bounds;
            internal Texture Missing;
        }
        static readonly int FrameID=Shader.PropertyToID("_DistrictWorldToLocal");
        public void SetFrame(Matrix4x4 frame){
            city.SetMatrix(FrameID,frame);glass.SetMatrix(FrameID,frame);
        }
        internal const float Range=1900f;
        internal static Bounds MapBounds(Bounds bounds,Matrix4x4 m){
            var e=bounds.extents;
            var extent=new Vector3(
                Math.Abs(m.m00)*e.x+Math.Abs(m.m01)*e.y+Math.Abs(m.m02)*e.z,
                Math.Abs(m.m10)*e.x+Math.Abs(m.m11)*e.y+Math.Abs(m.m12)*e.z,
                Math.Abs(m.m20)*e.x+Math.Abs(m.m21)*e.y+Math.Abs(m.m22)*e.z);
            return new Bounds(m.MultiplyPoint3x4(bounds.center),extent*2);
        }
        internal static bool InRange(Bounds bounds,Vector3 eye){
            return bounds.SqrDistance(eye)<=Range*Range;
        }
        internal static bool OnFace(Bounds bounds,Vector3 eye,int face){
            int z=face/2,x=(z+1)%3,y=(z+2)%3;
            var c=bounds.center-eye;var e=bounds.extents;
            float reach=(face%2==0?c[z]:-c[z])+e[z];
            // Conservative 90-degree frustum. Never reject a page crossing a seam.
            return reach>=38 && Math.Abs(c[x])-e[x]<=reach && Math.Abs(c[y])-e[y]<=reach;
        }

        public StreetProbe(Shader s,Material buildings,Material windows){
            city=buildings;glass=windows;SetFrame(Matrix4x4.identity);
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
                var tint=city.GetVector(TaipeiID);
                if(time<next || (!changed && visible && tint==lastEvening && visible.IsCreated() && Math.Abs(dark-lastNight)<.12f && Math.Abs(gain-lastIntensity)<.01f))return false;
                if(!work)work=Cube();
                if(!work.IsCreated())work.Create();
                night=dark;intensity=gain;evening=tint;eye=anchor;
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
            Draw(mesh,Matrix4x4.Translate(offset),hidden,bySection);
        }
        internal void AddFacility(FacilityPage page){
            if(!page.Mesh || !OnFace(page.Bounds,eye,face))return;
            var m=page.Frame;
            m.m03-=eye.x;m.m13-=eye.y;m.m23-=eye.z;
            Draw(page.Mesh,m,page.Missing,true);
        }
        void Draw(Mesh mesh,Matrix4x4 matrix,Texture hidden,bool bySection){
            props.Clear();props.SetVector(TaipeiID,evening);props.SetFloat("_Side",face);props.SetFloat("_Night",night);props.SetFloat("_Intensity",intensity);
            if(hidden){props.SetTexture("_Missing",hidden);props.SetFloat("_HasDamage",bySection?2:1);}
            cmd.DrawMesh(mesh,matrix,probe,0,0,props);
        }
        public bool End(float now){
            Graphics.ExecuteCommandBuffer(cmd);
            if(++face!=6)return false;
            work.GenerateMips();
            var old=visible;visible=work;work=old;face=0;
            lastNight=night;lastIntensity=intensity;lastEvening=evening;next=now+1.35f;
            Bind(visible);return true;
        }
        public void Stop(){
            if(visible || work)Bind(null);
            if(visible){visible.Release();Release(visible);visible=null;}
            if(work){work.Release();Release(work);work=null;}
            cmd.Clear();face=0;next=0;lastNight=-2;
        }
        static void Release(Object obj){
            if(Application.isPlaying)Object.Destroy(obj);else Object.DestroyImmediate(obj);
        }
        public void Dispose(){Stop();cmd.Dispose();if(probe)Release(probe);}
    }
}
