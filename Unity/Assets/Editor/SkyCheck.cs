using System;
using ReCivil;
using UnityEngine;
using Object=UnityEngine.Object;

public static class SkyCheck {
    public static void Test(){
        Run(Shader.Find("ReCivil/SkyHistory"),new Material(Shader.Find("ReCivil/City")),new Material(Shader.Find("ReCivil/Glass")),new Material(Shader.Find("ReCivil/PreviewSky")));
    }
    public static void Run(Shader shader,Material city,Material glass,Material sky){
        var cam=new GameObject("Sky test",typeof(Camera)).GetComponent<Camera>();
        var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var rt=RenderTexture.GetTemporary(480,320,24);
        var temp=new Texture2D(512,256,TextureFormat.RGBA32,false);
        var old=RenderTexture.active;
        var env=RenderSettings.skybox;
        using(var h=new SkyHistory(shader,city,glass)){
            try{
                cam.enabled=false;cam.targetTexture=rt;cam.fieldOfView=62;
                cam.nearClipPlane=.2f;cam.farClipPlane=270;
                cam.transform.rotation=Quaternion.Euler(-27,0,0);
                cam.depthTextureMode=DepthTextureMode.Depth;
                RenderSettings.skybox=sky;cam.clearFlags=CameraClearFlags.Skybox;
                blocker.transform.position=cam.transform.forward*15;
                blocker.transform.localScale=Vector3.one*4;
                h.Tick(cam,Quaternion.identity,true,0);
                cam.Render();
                if(!h.Live || glass.GetFloat("_UseSky")!=1)throw new Exception("Sky event");
                RenderTexture.active=city.GetTexture("_SkySeen") as RenderTexture;
                temp.ReadPixels(new Rect(0,0,512,256),0,0);temp.Apply();
                var sample=temp.GetPixels32();
                int changed=0;
                foreach(var c in sample)if(c.a>125)changed++;
                Debug.Log("ReCivil sky projection "+changed+" / "+sample.Length+" center "+sample[166*512+256].a);
                if(changed<1400 || changed>28000 || sample[166*512+256].a>1 || sample[166*512+2].a>1 || sample[190*512+255].a<200)
                    throw new Exception("Sky occlusion or orientation");
                RenderTexture.active=old;
                h.Tick(cam,Quaternion.identity,false,0);
                if(city.GetFloat("_UseSky")!=0)throw new Exception("Sky fallback");
            }finally{
                RenderSettings.skybox=env;RenderTexture.active=old;
                cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(cam.gameObject);
                Object.DestroyImmediate(blocker);Object.DestroyImmediate(temp);
            }
        }
    }
}
