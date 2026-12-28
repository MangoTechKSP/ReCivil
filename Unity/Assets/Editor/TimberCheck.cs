using System;
using System.IO;
using ReCivil;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public static class TimberCheck {
    static void Check(bool ok){if(!ok)throw new Exception("ReCivil near tree contact regression");}
    public static void Run(Material mat,Material sky,string output){
        for(int i=0;i<3;i++){
            var tree=new Canopy.Tree{Type=i,Local=Matrix4x4.identity,Centre=Vector3.up*6};
            Check(Timber.Contact(tree,new Vector3(.32f,1,0),new Vector3(.32f,1,0),Vector3.zero));
            Check(Timber.Contact(tree,new Vector3(-15,1,0),new Vector3(15,1,0),Vector3.zero));
            Check(!Timber.Contact(tree,new Vector3(-15,19,0),new Vector3(15,19,0),Vector3.one));
            Check(!Timber.Contact(tree,new Vector3(-15,1,4),new Vector3(15,1,4),Vector3.zero));
            var snap=Timber.Snap(tree,0,Vector3.right,0);
            var end=snap.Pose(tree.Local,2).MultiplyPoint3x4(Vector3.up*8);
            Check(end.x>6 && end.y<4 && end.y>0);
            Check((snap.Pose(tree.Local,4).MultiplyPoint3x4(Vector3.up*8)-end).sqrMagnitude<.0001f);
            Check(Timber.Model(i).Triangles<700);
        }
        Debug.Log("ReCivil tree graze, high-speed sweep, overflight, snag and resting pose passed");
        var scene=new GameObject("Timber preview");
        var cam=new GameObject("Tree camera",typeof(Camera)).GetComponent<Camera>();
        cam.transform.position=new Vector3(10,6,23);cam.transform.LookAt(new Vector3(3.8f,5.2f,0));cam.fieldOfView=38;
        cam.transform.parent=scene.transform;
        var sun=new GameObject("Light",typeof(Light)).GetComponent<Light>();
        sun.transform.parent=scene.transform;sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(40,223,0);sun.intensity=1;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.52f,.59f,.64f);
        RenderSettings.skybox=sky;cam.clearFlags=CameraClearFlags.Skybox;
        var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.transform.parent=scene.transform;
        ground.transform.localScale=new Vector3(23,1,23);ground.GetComponent<MeshRenderer>().sharedMaterial=
            new Material(Shader.Find("Standard")){color=new Color(.39f,.48f,.25f)};
        GameObject add(Batch b,Vector3 position){
            var go=new GameObject("Timber",typeof(MeshRenderer),typeof(MeshFilter));
            go.GetComponent<MeshRenderer>().sharedMaterial=mat;
            go.GetComponent<MeshFilter>().sharedMesh=b.Upload("Timber");go.transform.SetParent(scene.transform);
            go.transform.position=position;return go;
        }
        var backdrop=new Batch();
        for(int j=0;j<65;j++)new Foliage(backdrop,new Vector3(j%22*4-45,0,-17-(j/22)*6),.69f+.28f*Mathf.Sin(j*15)).Model(j%2);
        add(backdrop,Vector3.zero);
        var near=new Batch();new Foliage(near).Model(8);
        var treeObj=add(near,Vector3.zero);var stump=add(Timber.Model(3),Vector3.zero);
        var fallen=add(Timber.Model(0),Vector3.zero);
        var example=new Canopy.Tree{Type=0,Local=Matrix4x4.identity,Centre=Vector3.up*6};
        var motion=Timber.Snap(example,.55f,Vector3.right,0);
        var pic=new Texture2D(976,610,TextureFormat.RGB24,false);
        var rt=RenderTexture.GetTemporary(976,610,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        cam.targetTexture=rt;
        string path=Path.GetFullPath(Path.Combine(output,"../.work/motion"));Directory.CreateDirectory(path);
        mat.SetFloat("_Night",0);
        for(int i=0;i<90;i++){
            float time=i/30f;bool hit=time>=.55f;
            treeObj.SetActive(!hit);stump.SetActive(hit);fallen.SetActive(hit);
            var pose=motion.Pose(example.Local,time);
            fallen.transform.SetPositionAndRotation(pose.GetColumn(3),pose.rotation);
            cam.Render();RenderTexture.active=rt;
            pic.ReadPixels(new Rect(0,0,976,610),0,0);pic.Apply();RenderTexture.active=null;
            File.WriteAllBytes(Path.Combine(path,"tree"+i.ToString("D3")+".jpg"),pic.EncodeToJPG(93));
        }
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(pic);Object.DestroyImmediate(scene);
        UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate();
    }
}
