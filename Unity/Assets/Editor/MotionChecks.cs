using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReCivil;
using Grid=ReCivil.Grid;
using Object=UnityEngine.Object;

public static class MotionChecks {
    static void Check(bool ok,string label){if(!ok)throw new Exception("Motion check: "+label);}
    public static void Test(District d,string folder){
        var report=new List<string>();
        var models=new List<int>();
        for(int i=0;i<8;i++){
            var b=new Batch();new Foliage(b).Model(i);models.Add(b.Triangles);
            Check(b.Triangles>0 && b.Triangles<=(i<3?650:i<5?18:32),"foliage budget");
        }
        report.Add("broadleaf, pine, palm, grass, stone, distant broadleaf, pine, palm: "+string.Join(", ",models));
        var vehicles=Enumerable.Range(0,MotorPool.Models).Select(i=>MotorPool.Make(i).Triangles).ToArray();
        report.Add("4 car bodies, bicycle and rider, car wheel, cycle wheel, distant car, limb, crank, shoe, hatch, estate, pickup, minivan, delivery, taxi, distant van: "+string.Join(", ",vehicles));
        report.Add("car total: "+(vehicles[0]+4*vehicles[5])+" bicycle with rider: "+(vehicles[4]+2*vehicles[6]+4*vehicles[8]+2*vehicles[9]+2*vehicles[10]));
        Check(vehicles.All(t=>t>0),"vehicle mesh");
        var focus=new Vector3(0,2,0);
        int last=-1;
        foreach(float fov in new float[]{60f,.58f}){
            var cone=new ViewCone();
            cone.Set(focus-Vector3.forward*5000,Quaternion.identity,focus,fov,1.7778f,60/fov);
            Check(cone.Contains(focus,1) && !cone.Contains(focus-Vector3.forward*6000,1),"optics");
            int skipped=0,near=0,total=0,triangles=0;
            foreach(var group in d.Canopy.Groups){
                if(!Canopy.Visible(group,Matrix4x4.identity,focus,cone)){skipped++;continue;}
                foreach(var item in group.Items){
                    int i=Canopy.Lod(item,Matrix4x4.identity,focus,cone);
                    if(i<0)continue;
                    triangles+=models[i];total++;if(i<3)near++;
                }
            }
            report.Add("5000 m test, FOV "+fov+": "+total+" / "+d.Canopy.Count+" submitted, near "+near+", skipped groups "+skipped+" / "+d.Canopy.Groups.Count+", triangles "+triangles);
            if(last>=0)Check(total<last && skipped>0,"telephoto cull");
            last=total;
        }
        var road=d.Flow;
        int cars=0,bikes=0;float steer=0,roll=0,carDist=0,bikeDist=0;
        var colors=new HashSet<int>();var types=new HashSet<int>();
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<720;i++){
            road.Step(1f/30,focus);
            int car=0,bike=0;
            foreach(var driver in road.Drivers){
                bool cyclist=driver.Kind==4;
                if(cyclist){bike++;bikeDist=Mathf.Max(bikeDist,driver.Travel);}
                else{car++;carDist=Mathf.Max(carDist,driver.Travel);colors.Add(driver.Paint);types.Add(driver.Kind);}
                Check(driver.Position.sqrMagnitude<3000000 && driver.Speed>=0 && driver.Speed<34 &&
                    Mathf.Abs(driver.Steer)<=34.1f && Mathf.Abs(driver.Lean)<=20.1f,"pose");
                steer=Mathf.Max(steer,Mathf.Abs(driver.Steer));roll=Mathf.Max(roll,Mathf.Abs(driver.Lean));
            }
            cars=Math.Max(cars,car);bikes=Math.Max(bikes,bike);
        }
        timer.Stop();
        Check(colors.Count>7 && types.Count>6,"vehicle variety");
        report.Add("Observed styles "+types.Count+" / 10, paints "+colors.Count+" / "+VehicleArt.Paints.Length);
        Check(cars>0 && bikes>0 && cars<=48 && bikes<=12 && carDist>18 && bikeDist>10 && steer>.1f && roll>.1f,"traffic movement");
        var snap=road.Drivers.Select(x=>x.Position).ToArray();
        road.Step(0,Vector3.zero);Check(snap.SequenceEqual(road.Drivers.Select(x=>x.Position)),"pause");
        report.Add("tile "+d.G.Id+" 720 steps at 30 Hz, cars "+cars+" bikes "+bikes+" maximum path length in metres "+carDist+" / "+bikeDist+", steering "+steer+", lean "+roll+", pause passed, total editor test ms "+timer.ElapsedMilliseconds);
        File.WriteAllLines(Path.Combine(folder,"motion.txt"),report.ToArray());
        Debug.Log("ReCivil motion passed: "+string.Join(" | ",report));
    }
    static GameObject Make(Transform parent,Mesh mesh,Material mat){
        var obj=new GameObject("Test",typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(parent,false);
        obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        obj.GetComponent<Renderer>().sharedMaterial=mat;
        return obj;
    }
    // A short one-way test street with the in-game road graph, rig and material.
    public static void Film(Material mat,Material tree,Material sky,Material fleet,string folder){
        Directory.CreateDirectory(folder);
        var grid=new Grid(13721,6694);
        var road=new Feature{Layer="transportation",Class="primary",Oneway=1};
        road.Paths.Add(new List<Vector2>{new Vector2(0,-460),new Vector2(0,460)});
        var input=new List<Feature>{road};
        for(int i=-19;i<=19;i++){
            float z=24*i;
            var f=new Feature{Layer="building",H=12+3*((i+20)%4)};
            f.Paths.Add(new List<Vector2>{new Vector2(-31,z+11),new Vector2(-17,z+11),new Vector2(-17,z-11),new Vector2(-31,z-11)});
            input.Add(f);
        }
        var d=new District(grid);d.Build(input);
        var flow=d.Flow;
        for(int i=0;i<90;i++)flow.Step(1f/30,Vector3.zero);
        var rider=flow.Drivers.Where(x=>x.Kind==4).OrderBy(x=>Mathf.Abs(x.Position.z)).First();
        Check(rider.Position.z<400,"one-way road");
        var scene=new GameObject("Test");
        var pivot=scene.transform;
        mat.SetFloat("_Night",0);tree.SetFloat("_Night",0);
        var sk=new Batch();
        for(int k=-21;k<=21;k++) {
            float z=20*k;
            new Foliage(sk,new Vector3(-10,0,z),1).Model(0);
        }
        Make(pivot,d.Roads.Upload("Road"),mat);
        var houses=d.Buildings.Upload("Background",true);
        Make(pivot,houses,mat);
        var plane=new Batch();
        plane.Face(new Vector3(-55,.24f,500),new Vector3(55,.24f,500),new Vector3(55,.24f,-500),new Vector3(-55,.24f,-500),0xb9b1a6,6);
        Make(pivot,plane.Upload("Sidewalk"),mat);Make(pivot,sk.Upload("Trees"),tree);
        var sun=new GameObject("Sun",typeof(Light)).GetComponent<Light>();
        sun.transform.parent=pivot;sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(39,251,0);
        sun.shadows=LightShadows.Soft;sun.shadowBias=.02f;sun.shadowNormalBias=.12f;
        sun.color=new Color(1,.94f,.82f);sun.intensity=1.07f;
        QualitySettings.shadowDistance=58;
        var cam=new GameObject("Shot",typeof(Camera)).GetComponent<Camera>();
        cam.transform.parent=pivot;cam.fieldOfView=37;cam.farClipPlane=350;cam.nearClipPlane=.12f;
        RenderSettings.ambientLight=new Color(.54f,.61f,.68f);
        RenderSettings.fogColor=new Color(.69f,.77f,.85f);RenderSettings.fogDensity=.004f;
        RenderSettings.skybox=sky;cam.clearFlags=CameraClearFlags.Skybox;
        var rt=RenderTexture.GetTemporary(960,540,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        var image=new Texture2D(960,540,TextureFormat.RGB24,false);
        cam.targetTexture=rt;
        var objects=new List<Transform>[MotorPool.Models];
        for(int i=0;i<objects.Length;i++)objects[i]=new List<Transform>();
        var models=new MotorPool(fleet);
        var paint=new MaterialPropertyBlock();
        float initial=rider.Travel;
        for(int frame=0;frame<120;frame++){
            flow.Step(1f/30,Vector3.zero);
            var target=rider.Position+new Vector3(-.55f,.9f,.2f);
            cam.transform.position=rider.Position+new Vector3(5.15f,1.44f,4.9f-.057f*frame);
            cam.transform.LookAt(target);
            models.Clear();
            foreach(var driver in flow.Drivers){
                Check(Vector3.Dot(driver.Rotation*Vector3.forward,Vector3.forward)>.999f,"one-way direction");
                if(Mathf.Abs(driver.Position.z-target.z)<54)models.Pose(driver,Matrix4x4.identity,true);
            }
            for(int i=0;i<objects.Length;i++){
                var list=objects[i];int n=models.Count(i);
                while(list.Count<n)list.Add(Make(pivot,models.Shared(i),fleet).transform);
                for(int j=0;j<list.Count;j++){
                    var t=list[j];t.gameObject.SetActive(j<n);
                    if(j>=n)continue;
                    var m=models.Part(i,j);
                    paint.SetVector("_Auto",models.Paint(i,j));t.GetComponent<MeshRenderer>().SetPropertyBlock(paint);
                    t.SetPositionAndRotation(m.GetColumn(3),m.rotation);t.localScale=m.lossyScale;
                }
            }
            cam.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(folder,"drive"+frame.ToString("D3")+".jpg"),image.EncodeToJPG(94));
            RenderTexture.active=null;
        }
        Check(rider.Travel>initial+7,"cycling");
        // Building 24 is on the right in the final traffic frame. Its atlas
        // wraps every eight bays. A tiny rounding error on a constant lot ID
        // must not change UV derivatives or replace windows with mip speckles.
        var ray=cam.ViewportPointToRay(new Vector3(.9f,.81f,0));
        var lot=d.Housing.First(ray.origin,ray.GetPoint(100),null,out float fraction);
        Check(lot!=null && lot.Style==1 && lot.Id%8==0,"traffic atlas boundary in view");
        var reference=image.GetPixels32();
        var ids=new List<Vector2>();houses.GetUVs(1,ids);
        for(int j=0;j<ids.Count;j++)ids[j]+=Vector2.up*.0001f;
        houses.SetUVs(1,ids);
        cam.Render();RenderTexture.active=rt;
        image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();
        var perturbed=image.GetPixels32();int changed=0;
        for(int y=305;y<540;y++)for(int x=660;x<960;x++){
            int k=y*960+x;
            if(Math.Abs(reference[k].g-perturbed[k].g)>8)changed++;
        }
        RenderTexture.active=null;
        Debug.Log("ReCivil traffic facade lot "+lot.Id+" unstable pixels "+changed);
        Check(changed<50,"traffic facade atlas stability");
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(image);Object.DestroyImmediate(scene);models.Dispose();
        Debug.Log("ReCivil rolling, one-way traffic and pedal checks passed");
    }
}
