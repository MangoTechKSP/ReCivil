using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReCivil
{
    // One pair of shared models per distance band, never one object or
    // real-time light per pole. Ground illumination stays in the road mesh.
    internal sealed class StreetLampPool : IDisposable
    {
        readonly Mesh[] meshes=new Mesh[6];
        readonly Matrix4x4[][] transforms=new Matrix4x4[6][];
        readonly int[] counts=new int[6];

        void Flush(Material mat,int key){
            int n=counts[key];
            if(n==0)return;
            counts[key]=0;
            if(!meshes[key]){
                var batch=StreetLights.Preview((key&1)!=0,key/2);
                meshes[key]=batch.Upload("ReCivil street lamp "+key);
            }
            var shadows=key>=4?ShadowCastingMode.On:ShadowCastingMode.Off;
            Graphics.DrawMeshInstanced(meshes[key],0,mat,transforms[key],n,null,shadows,true,15,null,LightProbeUsage.Off,null);
        }

        internal void Draw(List<Area> areas,Material mat,ViewCone view,bool lite,float precision){
            if(!mat || !mat.enableInstancing)return;
            float zoom=Mathf.Clamp(view.Zoom,1,4);
            float near=(lite?44:92)*precision*zoom;
            float medium=(lite?155:380)*precision*zoom;
            float end=(lite?900:1700)*zoom;
            foreach(var area in areas){
                var spans=area.RoadIndex;
                if(spans==null || spans.InstancedCount==0)continue;
                var tr=area.Root.transform;
                var eye=tr.InverseTransformPoint(view.Origin);
                if(Mathf.Max(Mathf.Abs(eye.x),Mathf.Abs(eye.z))>area.G.Size*.5f+end+6)continue;
                var world=tr.localToWorldMatrix;
                var up=world.MultiplyVector(Vector3.up);
                for(int i=0;i<spans.InstancedCount;i++){
                    if(!spans.LampPose(i,out var foot,out var arm,out bool broad))continue;
                    var delta=foot-eye;
                    delta.y+=4.5f;
                    float d=delta.sqrMagnitude;
                    if(d>end*end)continue;
                    var pos=world.MultiplyPoint3x4(foot);
                    if(!view.Contains(pos+up*4.5f,6.4f))continue;
                    int key=(d<near*near?4:d<medium*medium?2:0)+(broad?1:0);
                    var draws=transforms[key]??(transforms[key]=new Matrix4x4[key<2?512:128]);
                    var facing=arm.normalized;
                    var x=world.MultiplyVector(facing);
                    var z=world.MultiplyVector(new Vector3(-facing.z,0,facing.x));
                    var m=world;
                    m.m00=x.x;m.m10=x.y;m.m20=x.z;
                    m.m02=z.x;m.m12=z.y;m.m22=z.z;
                    m.m03=pos.x;m.m13=pos.y;m.m23=pos.z;
                    draws[counts[key]++]=m;
                    if(counts[key]==draws.Length)Flush(mat,key);
                }
            }
            for(int k=0;k<meshes.Length;k++)Flush(mat,k);
        }

        public void Dispose(){
            foreach(var mesh in meshes)if(mesh)UnityEngine.Object.Destroy(mesh);
        }
    }
}
