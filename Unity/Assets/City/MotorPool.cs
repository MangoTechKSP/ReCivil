using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil
{
    // Local pose and rolling radii in metres. The same pose builder is used in editor tests.
    public sealed class MotorPool:Form,IDisposable
    {
        public const int Models=18;
        readonly Mesh[] models=new Mesh[Models];
        readonly Matrix4x4[][] draws=new Matrix4x4[Models][];
        readonly int[] counts=new int[Models];
        readonly Vector4[][] paints=new Vector4[Models][];
        readonly MaterialPropertyBlock properties;
        readonly int paintKey;
        readonly Material mat;
        public int Cars,Bikes,Calls,Triangles;
        readonly int[] faces=new int[Models];
        public MotorPool(Material shared):base(null,Vector3.zero){
            mat=shared;properties=new MaterialPropertyBlock();paintKey=Shader.PropertyToID("_Auto");
            for(int i=0;i<Models;i++){
                var batch=Make(i);faces[i]=batch.Triangles;
                models[i]=batch.Upload("ReCivil transport "+i);
                bool car=i<4 || i==7 || i>=11;
                int cap=car?128:512;
                draws[i]=new Matrix4x4[cap];
                if(car)paints[i]=new Vector4[cap];
            }
        }
        MotorPool(Batch b):base(b,Vector3.zero){}
        public static Batch Make(int i){
            if(i<8 || i>=11)return VehicleArt.Make(i);
            var b=new Batch();var f=new MotorPool(b);
            if(i==8)f.Drum(6,.079f,.052f,0,1,0x252c37);
            if(i==9)f.Drum(5,.016f,.012f,0,1,0x6c767a);
            if(i==10)f.Box(.106f,.225f,-.038f,.045f,0x232226,0,0,.032f);
            return b;
        }
        void Flush(int id) {
            if(counts[id]==0)return;
            bool color=paints[id]!=null;
            if(color)properties.SetVectorArray(paintKey,paints[id]);
            Graphics.DrawMeshInstanced(models[id],0,mat,draws[id],counts[id],color?properties:null,
                id==7 || id==17 ?ShadowCastingMode.Off:ShadowCastingMode.On,true,15,null,LightProbeUsage.Off,null);
            Calls++;Triangles+=faces[id]*counts[id];
            counts[id]=0;
        }
        void Push(int id,Matrix4x4 transform) {
            draws[id][counts[id]++]=transform;
            if(counts[id]==draws[id].Length)Flush(id);
        }
        void Link(Matrix4x4 body,int model,Vector3 a,Vector3 b) {
            Vector3 v=b-a;
            Push(model,body*Matrix4x4.TRS(a,Quaternion.FromToRotation(Vector3.up,v),V(1,v.magnitude,1)));
        }
        public int Count(int id)=>counts[id];
        public Matrix4x4 Part(int id,int index)=>draws[id][index];
        public Mesh Shared(int id)=>models[id];
        public Vector4 Paint(int id,int i)=>paints[id]==null?Vector4.one:paints[id][i];
        public void Clear(){Array.Clear(counts,0,counts.Length);Cars=Bikes=Calls=Triangles=0;}
        public void Pose(Driver d,Matrix4x4 world,bool detailed) {
            bool bike=d.Kind==4;
            Matrix4x4 body=world*Matrix4x4.TRS(d.Position,d.Rotation*Quaternion.AngleAxis(d.Lean,Vector3.forward),Vector3.one);
            int style=!bike && !detailed?(d.Kind==14 || d.Kind==15?17:7):d.Kind;
            if(!bike)paints[style][counts[style]]=(Color)Batch.Colour(VehicleArt.Paints[d.Paint]);
            Push(style,body);
            if(bike)Bikes++;else Cars++;
            if(!detailed && !bike)return;
            Quaternion spin=Quaternion.AngleAxis(d.Travel/(bike?.34f:.33f)*Mathf.Rad2Deg,Vector3.right);
            Quaternion front=Quaternion.AngleAxis(d.Steer,Vector3.up)*spin;
            for(int s=-1;s<=1;s+=2){
                if(!bike){
                    Push(5,body*Matrix4x4.TRS(V(s*.78f,.33f,1.33f),front,Vector3.one));
                    Push(5,body*Matrix4x4.TRS(V(s*.78f,.33f,-1.33f),spin,Vector3.one));
                    continue;
                }
                Push(6,body*Matrix4x4.TRS(V(0,.34f,s*.55f),s>0?front:spin,Vector3.one));
                // Opposed cranks and a two-link leg. Solve the knee in the bike's sagittal plane.
                float phase=d.Travel*1.46f;
                Vector3 hip=V(s*.108f,1.04f,-.13f),axis=V(s*.108f,.32f,.033f);
                Vector3 foot=axis+V(0,s*.164f*Mathf.Cos(phase),s*.164f*Mathf.Sin(phase));
                Vector3 ankle=foot+V(0,.057f,-.042f),v=ankle-hip;
                Vector3 bend=V(0,v.z,-v.y).normalized;
                Vector3 knee=.5f*(hip+ankle)+bend*Mathf.Sqrt(Mathf.Max(.001f,.447f*.447f-.25f*v.sqrMagnitude));
                Link(body,8,hip,knee);Link(body,8,knee,foot);Link(body,9,axis,foot);
                Push(10,body*Matrix4x4.Translate(foot));
            }
        }
        public void Submit(Traffic flow,float dt,Matrix4x4 world,Vector3 localFocus,ViewCone view) {
            flow.Step(dt,localFocus);
            foreach(var d in flow.Drivers){
                float dist=(localFocus-d.Position).sqrMagnitude;
                if(dist>(d.Kind==4?360*360:950*950))continue;
                Vector3 wp=world.MultiplyPoint3x4(d.Position);
                if(!view.Contains(wp,4))continue;
                Pose(d,world,dist<185*185 || (view.Zoom>1 && view.Near(wp,185)));
            }
        }
        public void Finish(){for(int i=0;i<Models;i++)Flush(i);}
        public void Dispose(){
            foreach(var m in models)if(m){
                if(Application.isPlaying)Object.Destroy(m);else Object.DestroyImmediate(m);
            }
        }
    }

    // Conservative angular culling works across KSP's split near and far cameras.
    public sealed class ViewCone {
        public Vector3 Origin,Focus;
        Vector3 forward,right,up;
        float x,y,mx,my;
        public float Zoom=1;
        public void Set(Vector3 origin,Quaternion rotation,Vector3 focus,float fov,float aspect,float zoom){
            Origin=origin;Focus=focus;Zoom=zoom;
            forward=rotation*Vector3.forward;up=rotation*Vector3.up;right=rotation*Vector3.right;
            y=Mathf.Tan(.5f*Mathf.Clamp(fov,.01f,170)*Mathf.Deg2Rad)*1.1f;x=y*aspect;
            mx=Mathf.Sqrt(1+x*x);my=Mathf.Sqrt(1+y*y);
        }
        public bool Near(Vector3 p,float metres)=>(p-Origin).sqrMagnitude<metres*metres*Zoom*Zoom;
        public bool Contains(Vector3 p,float radius){
            Vector3 v=p-Origin;float depth=Vector3.Dot(v,forward);
            return depth>=-radius && Mathf.Abs(Vector3.Dot(v,right))<depth*x+radius*mx &&
                Mathf.Abs(Vector3.Dot(v,up))<depth*y+radius*my;
        }
    }
}
