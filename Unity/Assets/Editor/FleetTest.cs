using System;
using System.IO;
using System.Linq;
using ReCivil;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public static class FleetTest {
    // Exercise the installed shaders with a single instanced draw spanning a
    // weather boundary. Tilt the entire test, as on a different Earth longitude.
    static void TestSnow(string root,AssetBundle bundle,Camera cam,Light sun,RenderTexture rt,Texture2D image){
        var shaders=bundle.LoadAllAssets<Shader>();
        var city=new Material(shaders.First(s=>s.name=="ReCivil/City")){enableInstancing=true};
        var leaves=new Material(shaders.First(s=>s.name=="ReCivil/Foliage")){enableInstancing=true};
        foreach(var texture in bundle.LoadAllAssets<Texture2D>()){
            if(leaves.HasProperty("_"+texture.name))leaves.SetTexture("_"+texture.name,texture);
            if(city.HasProperty("_"+texture.name))city.SetTexture("_"+texture.name,texture);
        }
        var origin=new Vector3(2357,723,-937);
        var tilt=Quaternion.Euler(41,16,-53);
        cam.transform.position=origin+tilt*new Vector3(0,20,35);
        cam.transform.rotation=tilt*Quaternion.LookRotation(new Vector3(0,-14,-35),Vector3.up);
        cam.orthographicSize=12;
        sun.transform.rotation=tilt*Quaternion.Euler(48,198,0);sun.shadows=LightShadows.None;
        var weather=new Texture2D(32,8,TextureFormat.RGBA32,false,true);
        for(int y=0;y<8;y++)for(int x=0;x<32;x++)weather.SetPixel(x,y,x<16?Color.blue:Color.red);
        weather.Apply();
        Vector3 e=tilt*Vector3.right*12;
        var state=new SnowMaps{Eye=origin,Chart=weather,
            East=new Vector4(e.x,e.y,e.z,.5f),North=new Vector4(0,0,0,.5f)};
        state.Apply(city);state.Apply(leaves);
        var b=new Batch();new Foliage(b).Model(8);var tree=b.Upload("Two tree instances");
        var house=new Batch();
        house.Face(new Vector3(-10,0,4),new Vector3(-2,0,4),new Vector3(-2,7,4),new Vector3(-10,7,4),0x765645);
        house.Face(new Vector3(-10,7,4),new Vector3(-2,7,4),new Vector3(-2,7,-4),new Vector3(-10,7,-4),0x383d42,6);
        var home=house.Upload("Two houses");
        var poses=new Matrix4x4[2];var blocks=new Matrix4x4[2];
        for(int i=0;i<2;i++){
            Vector3 p=origin+tilt*new Vector3(-12+24*i,0,0);
            poses[i]=Matrix4x4.TRS(p+tilt*new Vector3(4,0,0),tilt,Vector3.one);
            blocks[i]=Matrix4x4.TRS(p,tilt,Vector3.one);
        }
        Graphics.DrawMeshInstanced(tree,0,leaves,poses,2,null,ShadowCastingMode.Off,true,15,cam,LightProbeUsage.Off,null);
        Graphics.DrawMeshInstanced(home,0,city,blocks,2,null,ShadowCastingMode.Off,true,15,cam,LightProbeUsage.Off,null);
        cam.Render();RenderTexture.active=rt;
        image.ReadPixels(new Rect(0,0,image.width,image.height),0,0);image.Apply();
        File.WriteAllBytes(Path.Combine(root,"Checks/SnowBoundary.png"),image.EncodeToPNG());
        var px=image.GetPixels32();int branches=0,roof=0,wall=0;
        int mid=image.width/2;
        for(int y=0;y<image.height;y++)for(int x=0;x<mid;x++){
            int j=y*image.width+x;
            // Looking down -Z, world +X is screen left.
            int delta=px[j+mid].b-px[j].b;
            int local=mid-1-x;
            if(local>mid/2 && delta>20)branches++;
            if(local>94 && local<329 && y>432 && delta>20)roof++;
            if(local>94 && local<329 && y>250 && y<380 && Math.Abs(delta)>6)wall++;
        }
        Debug.Log("ReCivil snow boundary tree "+branches+" roof "+roof+" wall "+wall);
        if(branches<20000 || roof<19000 || wall>120)throw new Exception("Per-instance snow projection or exposed face mismatch");
        Object.DestroyImmediate(tree);Object.DestroyImmediate(home);Object.DestroyImmediate(weather);
        Object.DestroyImmediate(city);Object.DestroyImmediate(leaves);
    }
    public static void Run(){
        var args=Environment.GetCommandLineArgs();
        string root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        string ksp=args[Array.IndexOf(args,"-recivilKsp")+1];
        var bundle=AssetBundle.LoadFromFile(Path.Combine(ksp,"GameData/ReCivil/PluginData/recivil.bundle"));
        var mat=new Material(bundle.LoadAllAssets<Shader>().First(x=>x.name=="ReCivil/Transport")){enableInstancing=true};
        mat.SetTexture("_Skyline",bundle.LoadAllAssets<Texture2D>().First(x=>x.name=="Skyline"));
        var cam=new GameObject("Test camera",typeof(Camera)).GetComponent<Camera>();
        cam.transform.position=new Vector3(0,15,21);cam.transform.LookAt(new Vector3(0,.65f,0));
        cam.orthographic=true;cam.orthographicSize=5.8f;cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.23f,.27f,.31f);
        cam.farClipPlane=90;cam.nearClipPlane=.15f;
        var rt=RenderTexture.GetTemporary(1728,864,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        cam.targetTexture=rt;
        var sun=new GameObject("Sun",typeof(Light)).GetComponent<Light>();
        sun.transform.rotation=Quaternion.Euler(51,213,0);sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;sun.intensity=.93f;sun.shadowBias=.04f;sun.shadowNormalBias=.05f;
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.shadowDistance=45;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.5f,.55f,.62f);
        var tarmac=GameObject.CreatePrimitive(PrimitiveType.Plane);
        tarmac.transform.localScale=new Vector3(4,1,4);
        var bg=new Material(Shader.Find("Standard"));bg.color=new Color(.38f,.405f,.435f);bg.SetFloat("_Glossiness",.09f);
        tarmac.GetComponent<MeshRenderer>().sharedMaterial=bg;
        var pool=new MotorPool(mat);
        int[] ids={0,0,1,2,3,11,12,13,14,15,16,0};
        int[] colors={17,9,23,15,4,18,5,10,13,0,20,21};
        var slots=new Vector3[ids.Length];
        for(int i=0;i<ids.Length;i++){
            slots[i]=new Vector3((2.5f-i%6)*3.69f,.005f,i<6?-3.56f:3.56f);
            pool.Pose(new Driver{Kind=ids[i],Paint=colors[i],Position=slots[i],Rotation=Quaternion.Euler(0,21,0)},Matrix4x4.identity,true);
        }
        if(pool.Count(0)!=3)throw new Exception("color batching");
        pool.Finish();
        cam.Render();RenderTexture.active=rt;
        var img=new Texture2D(1728,864,TextureFormat.RGB24,false);
        img.ReadPixels(new Rect(0,0,img.width,img.height),0,0);img.Apply();
        File.WriteAllBytes(Path.Combine(root,"Checks/Fleet.png"),img.EncodeToPNG());
        for(int i=0;i<2;i++){
            var p=cam.WorldToScreenPoint(slots[i]+Vector3.up*1.47f+Quaternion.Euler(0,21,0)*Vector3.back*.4f);
            var c=img.GetPixel(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.y));
            Debug.Log("ReCivil instance color "+i+" "+c+" at "+p);
            if(i==0 ? c.r-c.b<.08f : c.b-c.r<.08f)throw new Exception("Per-instance paint mismatch");
        }
        Debug.Log("ReCivil INSTANCES PASSED: "+pool.Cars+" cars in "+pool.Calls+" submissions, "+pool.Triangles+" triangles");
        // Only render layer 15, which carries ReCivil geometry in flight.
        cam.cullingMask=1<<15;sun.cullingMask=1<<15;
        TestSnow(root,bundle,cam,sun,rt,img);
        RenderTexture.active=null;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
        pool.Dispose();Object.DestroyImmediate(mat);Object.DestroyImmediate(img);bundle.Unload(true);
    }
}
