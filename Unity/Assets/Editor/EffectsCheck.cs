using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using ReCivil;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using Grid=ReCivil.Grid;
public static class EffectsCheck {
    static GameObject Add(Mesh mesh,Material mat,Transform parent){
        var go=new GameObject("Shot",typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.parent=parent;
        go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<Renderer>().sharedMaterial=mat;
        return go;
    }
    static void Assert(bool ok){if(!ok)throw new Exception("Effect regression");}
    // Separate render-only scenery so the three-lot collision fixture and its IDs
    // stay unchanged. Coordinates are metres in the same frame as the rubble.
    sealed class StreetBackdrop:Form {
        public StreetBackdrop(Batch batch):base(batch,Vector3.zero){
            m.Seed=4;
            foreach(float z in new[]{-20f,21f,69f}){
                float half=7.5f;
                m.Face(V(-163,-.086f,z-half),V(-163,-.086f,z+half),V(163,-.086f,z+half),V(163,-.086f,z-half),
                    0x484b51,7,1,326);
                Box(325,.13f,-.085f,-.071f,0xe7b968,0,0,z);
                for(int s=-1;s<=1;s+=2){
                    Box(325,.25f,-.14f,.022f,0xabaaa3,0,0,z+s*half);
                    Box(325,3.8f,-.14f,.011f,0xada69b,15,0,z+s*(half+2.03f));
                }
            }
            for(int i=0;i<12;i++)Box(3.3f,.56f,-.084f,-.07f,0xd8d6ce,0,15,-24.3f+.79f*i);
            for(int i=-3;i<=3;i++){
                float x=i*25+2;
                if(i==0)continue;
                Box(.17f,.17f,0,5.4f,0x41474d,0,x,-11.67f);
                Beam(V(x,5.29f,-11.67f),V(x,5.91f,-13.29f),.075f,Steel);
                Box(.53f,1.31f,5.69f,5.94f,0x535d62,0,x,-13.73f);
            }
            int[] colors={0x956958,0x9a968d,0x7d8082,0xbcaa97,0xb39c8b};
            for(int j=0;j<3;j++)for(int k=-5;k<=5;k++){
                int seed=(k+7)*43+j*79;
                float z=43+j*46,x=26*k+(j%2)*12+6,w=19+seed%6;
                float h=10+seed%11*1.52f+j*8;
                m.Seed=seed;
                Box(w,22,-.25f,3.89f,0x6b7376,4,x,z);
                Box(w+.33f,22.36f,3.88f,4.21f,0x9a978d,0,x,z);
                Box(w,22,4.21f,h,colors[seed%5],seed%4==0?4:2,x,z);
                Box(w+.37f,22.37f,h,h+.51f,0x757572,0,x,z);
                Box(w-1,21,h+.51f,h+.58f,0x90908a,6,x,z);
                Box(5.8f,6,h+.57f,h+2.21f,0x81817f,26,x+2,z);
            }
        }
    }
    public static void Run(AssetBundle ab,Material city,Material sky,string folder){
        var shaders=ab.LoadAllAssets<Shader>();
        var water=shaders.First(s=>s.name=="ReCivil/Cascade");
        var spray=Cascades.MaterialFor(water,true);var main=Cascades.MaterialFor(water,false);
        var dust=new Material(shaders.First(s=>s.name=="ReCivil/Dust"));
        Assert(water.isSupported && dust.shader.isSupported);
        var cam=new GameObject("Preview",typeof(Camera)).GetComponent<Camera>();
        cam.fieldOfView=48;cam.nearClipPlane=.4f;cam.farClipPlane=4500;
        var sun=new GameObject("Sun",typeof(Light)).GetComponent<Light>();sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(38,-48,0);sun.intensity=.95f;
        RenderSettings.skybox=sky;cam.clearFlags=CameraClearFlags.Skybox;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.51f,.57f,.63f);
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=1100;
        var rt=RenderTexture.GetTemporary(1024,640,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        cam.targetTexture=rt;
        var pic=new Texture2D(1024,640,TextureFormat.RGB24,false);
        var path=Path.GetFullPath(Path.Combine(folder,"../.work/motion"));Directory.CreateDirectory(path);
        void capture(string name,string key,int i){
            cam.Render();RenderTexture.active=rt;
            pic.ReadPixels(new Rect(0,0,1024,640),0,0);pic.Apply();RenderTexture.active=null;
            if(name!=null)File.WriteAllBytes(Path.Combine(folder,name+".png"),pic.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(path,key+i.ToString("D3")+".jpg"),pic.EncodeToJPG(92));
        }
        var rows=new List<string>{"id,name,lat,lon,drop,width,near,far"};
        Assert(Cascades.Solar(Vector3.down,Vector3.up,true).w==0 &&
            Cascades.Solar(Vector3.up,Vector3.up,false).w==0);
        foreach(var f in Cascades.All){
            var m=Cascades.Build(f,false);var lo=Cascades.Build(f,true);
            int near=m.Solid.Triangles+m.Spray.Triangles,far=lo.Solid.Triangles+lo.Spray.Triangles;
            Assert(near>far && far>0 && m.Solid.V.All(p=>p.sqrMagnitude<1e8f));
            rows.Add(string.Join(",",f.Id,f.Name,f.Lat,f.Lon,f.Height,f.Width,near,far));
            if(f!=Cascades.All[0])continue;
            var group=new GameObject("Fall");
            Add(m.Solid.Upload("Water"),main,group.transform);
            Add(m.Spray.Upload("Spray"),spray,group.transform);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.transform.parent=group.transform;
            ground.transform.localScale=new Vector3(190,1,190);ground.transform.position=Vector3.down*.3f;
            ground.GetComponent<Renderer>().sharedMaterial=new Material(Shader.Find("Standard")){color=new Color(.22f,.42f,.44f)};
            // Aim the preview's sun so the 41-degree cone crosses the central
            // plume. The flight renderer always uses the actual solar direction.
            var originalSun=sun.transform.rotation;
            var focus=new Vector3(-32,27,29);
            cam.transform.position=new Vector3(-68,96,391);
            cam.transform.LookAt(focus);
            cam.fieldOfView=33;
            var eye=(cam.transform.position-focus).normalized;
            var horizontal=Vector3.ProjectOnPlane(eye,Vector3.up).normalized;
            float elevation=Mathf.Asin(eye.y)+41*Mathf.Deg2Rad;
            var solar=horizontal*Mathf.Cos(elevation)+Vector3.up*Mathf.Sin(elevation);
            sun.transform.rotation=Quaternion.LookRotation(-solar,Vector3.up);
            var beam=Cascades.Solar(solar,Vector3.up,true);
            Assert(beam.w>.95f && Math.Abs(Vector3.Angle(solar,eye)-41)<.1f);
            spray.SetVector("_Solar",beam);
            for(int i=0;i<90;i++){
                spray.SetFloat("_Clock",i/30f+1);main.SetFloat("_Clock",i/30f+1);
                Color32[] off=null;
                if(i==31){
                    spray.SetVector("_Solar",Cascades.Solar(solar,Vector3.up,false));
                    capture(f.Id,"unlit",i);off=pic.GetPixels32();
                    spray.SetVector("_Solar",beam);
                }
                capture(i==31?"Rainbow":null,"water",i);
                if(off!=null){
                    int different=0;var on=pic.GetPixels32();
                    for(int k=0;k<on.Length;k++){
                        int dr=on[k].r-off[k].r,dg=on[k].g-off[k].g,db=on[k].b-off[k].b;
                        if(Math.Abs(dr-dg)+Math.Abs(dg-db)>12)different++;
                    }
                    Debug.Log("ReCivil rainbow pixels: "+different);
                    Assert(different>80);
                }
            }
            sun.transform.rotation=originalSun;cam.fieldOfView=48;
            Object.DestroyImmediate(group);
        }
        File.WriteAllLines(Path.Combine(folder,"waterfalls.csv"),rows,System.Text.Encoding.UTF8);
        // Use an empty tile so landmark collision shells cannot overlap this three-house fixture.
        var g=new Grid(4900,6160);var d=new District(g);
        var inputs=new List<Feature>();
        for(int i=-1;i<2;i++){
            var f=new Feature{Layer="building",H=i==0?24:18};
            f.Paths.Add(new List<Vector2>{new Vector2(i*31-11,8),new Vector2(i*31+11,8),new Vector2(i*31+11,-8),new Vector2(i*31-11,-8)});
            inputs.Add(f);
        }
        d.Build(inputs);Assert(d.Housing.All.Count==3);
        Vector3 from=new Vector3(2,9,-66),to=new Vector3(2,8,42);
        var lot=d.Housing.First(from,to,null,out var t);
        Assert(lot!=null && lot.Id==2 && t>.5f && t<.56f);
        Assert(d.Housing.First(from,to,new HashSet<int>{lot.Stamp},out var ignored)==null);
        Assert(d.Housing.First(from+50*Vector3.up,to+50*Vector3.up,null,out ignored)==null);
        var sim=new Collapse(g,lot,Vector3.Lerp(from,to,t),new Vector3(-6,-3,66),14000,false);
        Assert(sim.Pieces>55 && sim.Total);
        Vector3 strike=Vector3.Lerp(from,to,t);
        var breach=new Collapse(g,lot,strike,new Vector3(-2,1,45),355,false);
        var reduced=new Collapse(g,lot,strike,new Vector3(-6,-3,66),14000,true);
        Debug.Log("ReCivil damage internal mesh "+sim.Decks+" slab bays "+sim.Frames+" supports "+sim.Partitions+
            " partitions, "+sim.MeshData.Triangles+" triangles vs lite "+reduced.MeshData.Triangles+
            ", partial "+breach.ReleasedFrames+"/"+breach.Frames+" released");
        Assert(sim.InternalVertices>300 && sim.Frames>8 && sim.Decks>8 && sim.Partitions>0 && sim.ReleasedFrames==sim.Frames);
        Assert(sim.SupportDelay>.47f && sim.InternalPieces<=110 && reduced.InternalPieces<=32);
        Assert(sim.MeshData.Triangles<8500 && reduced.MeshData.Triangles<sim.MeshData.Triangles &&
            !breach.Total && breach.ReleasedFrames>0 && breach.ReleasedFrames<breach.Frames);
        var paused=breach.MeshData.V.ToArray();breach.Advance(0);Assert(breach.MeshData.V.SequenceEqual(paused));
        var test=new GameObject("Impact");
        var backdrop=GameObject.CreatePrimitive(PrimitiveType.Plane);
        backdrop.transform.parent=test.transform;backdrop.transform.localScale=new Vector3(35,1,35);
        backdrop.transform.position=Vector3.down*.15f;
        backdrop.GetComponent<Renderer>().sharedMaterial=new Material(Shader.Find("Standard")){color=new Color(.39f,.39f,.38f)};
        var street=new Batch();new StreetBackdrop(street);
        Add(street.Upload("Background street"),city,test.transform);
        RenderSettings.ambientLight=new Color(.43f,.49f,.57f);
        QualitySettings.shadowDistance=165;
        sun.transform.rotation=Quaternion.Euler(46,-36,0);
        sun.color=new Color(1,.923f,.823f);sun.intensity=1.21f;
        sun.shadowStrength=.86f;sun.shadowBias=.026f;sun.shadowNormalBias=.25f;
        sun.shadowResolution=LightShadowResolution.High;
        var walls=new Material(city);
        Add(d.Buildings.Upload("Buildings"),walls,test.transform);Add(d.Details.Upload("Details"),walls,test.transform);
        var mask=new Texture2D(256,256,TextureFormat.R8,false,true){filterMode=FilterMode.Point};
        var bytes=new byte[65536];bytes[lot.Id]=255;mask.LoadRawTextureData(bytes);mask.Apply();
        walls.SetTexture("_Missing",mask);walls.SetFloat("_HasDamage",0);
        var mesh=sim.MeshData.Upload("Falling",true);var obj=Add(mesh,city,test.transform);
        var bill=sim.Dust().Upload("Dust",true);var bounds=bill.bounds;bounds.Expand(260);bill.bounds=bounds;
        var puff=Add(bill,dust,test.transform);puff.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        dust.SetFloat("_Delay",1.48f);
        cam.transform.position=new Vector3(-17,23,-53);cam.transform.LookAt(new Vector3(0,9,0));
        cam.fieldOfView=42;
        for(int i=0;i<150;i++){
            bool hit=i>=19;
            obj.SetActive(hit);puff.SetActive(hit);
            if(hit){walls.SetFloat("_HasDamage",1);sim.Advance(1f/30);sim.Sync(mesh);sim.SyncSmoke(bill);dust.SetFloat("_Age",sim.Age);}
            capture(i==72?"Impact":i==51?"Impact-frame":null,"impact",i);
        }
        Assert(sim.MeshData.V.All(p=>p.y>=-.01f && p.sqrMagnitude<1e6f));
        Assert(sim.ReleasePuffs>0 && sim.ImpactPuffs>0);
        Assert(sim.ReleasePuffs<=40 && sim.ImpactPuffs<=48);
        int emitted=sim.ReleasePuffs+sim.ImpactPuffs;
        sim.Settle();Assert(sim.Moving==0 && sim.ReleasePuffs+sim.ImpactPuffs==emitted);
        // A lower-energy hit should leave a readable cross section. Use the
        // same building and camera throughout, including the initial intact frame.
        Object.DestroyImmediate(obj);Object.DestroyImmediate(puff);
        var opening=breach.MeshData.Upload("Exposed frame",true);
        var cutaway=Add(opening,city,test.transform);
        var smoke=breach.Dust().Upload("Breach dust",true);
        var volume=smoke.bounds;volume.Expand(260);smoke.bounds=volume;
        var haze=Add(smoke,dust,test.transform);
        haze.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        cam.transform.position=new Vector3(6.7f,11.6f,-31);cam.transform.LookAt(new Vector3(1,8.7f,-6));
        cam.fieldOfView=37;
        for(int i=0;i<150;i++){
            bool hit=i>=14;
            cutaway.SetActive(hit);haze.SetActive(hit);
            walls.SetFloat("_HasDamage",hit?1:0);
            if(hit){
                breach.Advance(1f/30);breach.Sync(opening);breach.SyncSmoke(smoke);
                dust.SetFloat("_Age",breach.Age);
            }
            capture(i==144?"Breach":null,"breach",i);
        }
        Assert(breach.MeshData.V.All(p=>p.y>=-2.51f && p.sqrMagnitude<1e6f));
        QualitySettings.shadowDistance=1100;
        RenderSettings.ambientLight=new Color(.51f,.57f,.63f);
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(test);Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(sun.gameObject);Object.DestroyImmediate(pic);
        Debug.Log("ReCivil effects passed, falls "+(rows.Count-1)+", one house removed of three, fragments "+sim.Pieces);
    }
}
