using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using ReCivil;
using Grid=ReCivil.Grid;
using Object=UnityEngine.Object;

public static class CityBuild
{
    static string root=>Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
    static string data=>Path.Combine(root,"GameData/ReCivil/PluginData");
    static string output=>Path.Combine(root,"Checks");
    static void Require(bool ok,string why){if(!ok)throw new Exception(why);}
    static byte[] Tile(Grid g){g.ReadLidar(data);return File.ReadAllBytes(Path.Combine(data,"Atlas",g.Id+".rcz"));}
    static void Filter(ComputeShader filter) {
        int k=filter.FindKernel("Exclude");
        var src=new ComputeBuffer(4,32,ComputeBufferType.Append);
        var dst=new ComputeBuffer(4,32,ComputeBufferType.Append);
        var count=new ComputeBuffer(1,4,ComputeBufferType.Raw);
        var mask=new Texture2D(1024,1024,TextureFormat.R8,false,true);
        var a=new byte[1024*1024];a[512*1024+512]=1;a[512*1024+513]=4;
        mask.LoadRawTextureData(a);mask.Apply();
        float[] input=new float[32];input[8]=1;input[16]=2;input[24]=1025;
        src.SetData(input);src.SetCounterValue(4);
        filter.SetBuffer(k,"Candidates",src);filter.SetBuffer(k,"Kept",dst);
        filter.SetBuffer(k,"Counter",count);filter.SetTexture(k,"Mask",mask);
        filter.SetInt("GroupsX",1);filter.SetInt("Capacity",4);
        filter.SetMatrix("QuadToTile",Matrix4x4.identity);filter.SetFloat("InverseWidth",1f/1024);
        for(int i=0;i<3;i++){
            dst.SetCounterValue(0);ComputeBuffer.CopyCount(src,count,0);
            filter.SetInt("Replace",i);filter.Dispatch(k,1,1,1);
            ComputeBuffer.CopyCount(dst,count,0);int[] result=new int[1];count.GetData(result);
            Debug.Log("ReCivil filter mode "+i+" kept "+result[0]);
            Require(result[0]==3-i,"GPU test failed");
        }
        src.Dispose();dst.Dispose();count.Dispose();Object.DestroyImmediate(mask);
    }
    // Reuse identical payloads so an inspection reading a packed model can
    // coexist with validation. Retry a transient file lock for changed models.
    static void WriteModel(string path,byte[] payload) {
        for(int attempt=0;;attempt++){
            try {
                if(!File.Exists(path)||!File.ReadAllBytes(path).SequenceEqual(payload))
                    File.WriteAllBytes(path,payload);
                return;
            } catch(IOException) {
                if(attempt>=5)throw;
                System.Threading.Thread.Sleep(50<<attempt);
            }
        }
    }
    static void ValidateLandmarks() {
        var folder=Path.Combine(data,"Models");
        Directory.CreateDirectory(folder);
        Require(Landmark.All.Length>=1420,"Landmark inventory");
        var inventory=new string[Landmark.All.Length+1];
        inventory[0]="id,name,latitude,longitude,height,near,transparent,far";
        var stadiums=new[]{"BeijingNest","Wembley","Allianz","Bernabeu","Maracana"};
        var bowls=new int[stadiums.Length];
        // Each check owns its grid, damage simulation, meshes and file.
        // Index the report by catalog position for reproducible output.
        Require(Landmark.All.Select(l=>l.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count()==Landmark.All.Length,"Duplicate landmark ID");
        System.Threading.Tasks.Parallel.For(0,Landmark.All.Length,new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=4},index=>{
            var l=Landmark.All[index];
            var normal=new Grid(4823,6160);
            var b=new Batch();var pane=new Batch();var far=new Batch();
            new Landmark(b,Vector3.zero,l,false,pane).Build();
            new Landmark(far,Vector3.zero,l,true).Build();
            var payload=Batch.EncodeModel(l,b,pane);
            WriteModel(Path.Combine(folder,Batch.ModelName(l)),payload);
            var part=new District.Structure();
            Require(Batch.LoadModel(folder,l,Vector3.zero,part),"Model load "+l.Id);
            Require(Batch.EncodeModel(l,part.Near,part.Glass).SequenceEqual(payload),"Model round trip "+l.Id);
            var offset=new Vector3(13.25f,7,-84);
            Require(Batch.DecodeModel(payload,l,offset,part) && part.Near.V[0]==b.V[0]+offset,"Model origin "+l.Id);
            var before=part.Near;
            payload[payload.Length/2]^=1;
            Require(!Batch.DecodeModel(payload,l,offset,part) && part.Near==before,"Corrupt model "+l.Id);
            float h=b.V.Concat(pane.V).Max(v=>v.y);
            var shell=new LandmarkShell(l.Id,b,far,pane);
            var lots=new Housing(2500);
            var record=lots.All;
            int slot=lots.AddLandmark(shell,0);
            var lot=record[slot-1];
            DamageChecks.Contact(l.Id,lots,lot,b.Triangles>0?b:pane);
            if(l.Id=="ChinaZun")DamageChecks.Tower(normal,lots,lot);
            if(far.Triangles>0){
                var other=new Housing(2500);
                other.AddLandmark(new LandmarkShell(l.Id,far,far,new Batch()),0);
                DamageChecks.Contact(l.Id+" far",other,other.All[0],far);
                if(l.Id=="ChinaZun")DamageChecks.Tower(normal,other,other.All[0]);
            }
            var contact=shell.Extent.center;
            var sim=new Collapse(normal,lot,contact,Vector3.right*10,1e9f,2);
            Require(sim.MeshData.Triangles>0 && sim.Pieces>0 && sim.Total,"No fracture mesh "+l.Id);
            sim.Advance(.1f);
            sim.Settle();
            Require(sim.MeshData.V.All(p=>p.sqrMagnitude<3e7f),"Invalid debris "+l.Id);
            if(Landmark.HasDistanceVariant(l)) {
                Require(far.Triangles>0 && far.Triangles<=b.Triangles+pane.Triangles,"Distant mesh check "+l.Id+" "+far.Triangles);
                Require(Math.Abs(far.V.Max(v=>v.y)-l.Height)<1f,"Far height mismatch "+l.Id);
            }
            int stadium=Array.IndexOf(stadiums,l.Id);
            if(stadium>=0)bowls[stadium]=b.Triangles+pane.Triangles;
            inventory[index+1]=string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0},\"{1}\",{2},{3},{4},{5},{6},{7}",l.Id,l.Name.Replace("\"","\"\""),l.Lat,l.Lon,l.Height,
                b.Triangles+pane.Triangles,pane.Triangles,far.Triangles);
            Require(Math.Abs(h-l.Height)<1f,"Height mismatch: "+l.Id+" "+h);
        });
        Require(bowls.All(n=>n>0) && bowls.Distinct().Count()==stadiums.Length,"Repeated venue geometry");
        File.WriteAllLines(Path.Combine(output,"landmarks.csv"),inventory,System.Text.Encoding.UTF8);
        Debug.Log("ReCivil verified "+Landmark.All.Length+" packed models");
    }
    static void Validate() {
        ValidateLandmarks();
        ValidateDistricts();
    }
    static void ValidateDistricts() {
        // Run a complete build on the same kind of worker used during flight.
        var sample=new Grid(13721,6694);
        byte[] raw=Tile(sample);
        var worker=System.Threading.Tasks.Task.Run(()=>{
            sample.Rules=new[]{new Grid.PlantRule{Lat=sample.Lat,Lon=sample.Lon,Radius=1600,Flag=64},
                new Grid.PlantRule{Lat=sample.Lat,Lon=sample.Lon,Radius=60,Flag=0}};
            var test=new District(sample);test.Build(Map.Read(raw,sample));return test;
        }).GetAwaiter().GetResult();
        Require(worker.Plants.Count>0 && worker.Plants.All(p=>p.Kind==1 && p.Position.magnitude>57),"Rule priority");
        Require((worker.Zone(Vector2.zero)&(District.Block|District.Water))!=0,"Clear zone");
        MotionChecks.Test(worker,output);
        var hole=new District(new Grid(1,1));
        var footprint=new Feature{Layer="building",H=12};
        footprint.Paths.Add(new List<Vector2>{new Vector2(-50,50),new Vector2(50,50),new Vector2(50,-50),new Vector2(-50,-50)});
        footprint.Paths.Add(new List<Vector2>{new Vector2(-20,-20),new Vector2(20,-20),new Vector2(20,20),new Vector2(-20,20)});
        hole.Build(new List<Feature>{footprint});
        Require(hole.Zone(Vector2.zero)==0 && hole.Zone(new Vector2(30,0))==District.Block,"Courtyard");
        Debug.Log("ReCivil worker, local rules and courtyard tests passed");
        BeijingChecks();
        int escapes=0,balconies=0,solar=0,streetPeak=0;
        int count=0,buildings=0,roads=0,landmarks=0,plants=0,measured=0,estimates=0,max=0;
        int lidar=0,pins=0,registered=0,covered=0,imageCount=0,ortho=0,extras=0;
        var csv=new List<string>{"tile,buildings,nyc_heights,estimated,roads,landmarks,trees,triangles,lidar,tree_inventory,registered_drawable,imagery"};
        var files=Directory.GetFiles(Path.Combine(data,"Atlas"),"*.rcz");
        Array.Sort(files,StringComparer.Ordinal);
        var tileStats=new string[files.Length];
        var dataFolder=data; // Application.dataPath is a main-thread Unity API.
        System.Threading.Tasks.Parallel.For(0,files.Length,new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=4},index=>{
            var p=files[index];
            var xy=Path.GetFileNameWithoutExtension(p).Split('-');
            var g=new Grid(int.Parse(xy[0]),int.Parse(xy[1]));
            g.ModelDirectory=Path.Combine(dataFolder,"Models");
            var d=new District(g);
            g.ReadLidar(dataFolder);
            var bytes=File.ReadAllBytes(p);
            bool hasOrtho=g.Ortho!=null,hasVision=g.Vision!=null,hasCover=g.Cover!=null;
            int points=g.TreePoints==null?0:g.TreePoints.Length/6;
            d.Build(Map.Read(bytes,g));
            Require(d.LoadedModels==d.Special,"Missing packaged model "+g.Id);
            foreach(var plant in d.Plants)Require((d.Zone(new Vector2(plant.Position.x,plant.Position.z))&17)==0,"Tree in exclusion");
            foreach(var batch in new[]{d.Buildings,d.Details,d.Icons,d.Roads})
                foreach(var v in batch.V)Require(v.sqrMagnitude<30000000,"Bad vertex "+p);
            int tris=d.Buildings.Triangles+d.Roads.Triangles+d.Icons.Triangles+d.Details.Triangles+d.Glazing.Triangles+d.Structures.Sum(t=>t.Near.Triangles+t.Glass.Triangles);
            tileStats[index]=string.Join(",",g.Id,d.Count,d.Measured,d.Estimated,d.Routes,d.Special,d.Plants.Count,tris,d.Laser,points,d.Registered,d.Inferred);
            lock(tileStats){
                escapes+=d.FireEscapes;balconies+=d.BalconyStacks;solar+=d.SolarArrays;
                streetPeak=Math.Max(streetPeak,d.StreetTriangles);
                if(hasOrtho)ortho++;
                if(hasVision)extras++;
                if(hasCover)covered++;
                pins+=points;registered+=d.Registered;imageCount+=d.Inferred;lidar+=d.Laser;
                max=Math.Max(max,tris);count++;buildings+=d.Count;roads+=d.Routes;measured+=d.Measured;estimates+=d.Estimated;
                landmarks+=d.Special;plants+=d.Plants.Count;
                if(count%50==0)Debug.Log("ReCivil checked "+count+" tiles");
            }
        });
        csv.AddRange(tileStats);
        var normal=new Grid(4823,6160);
        Require(!normal.Historic,"Classic skyline should default to off");
        foreach(bool retro in new[]{false,true}){
            var grid=new Grid(4823,6160){Historic=retro};
            var zone=new District(grid);zone.Build(Map.Read(Tile(grid),grid));
            int expected=Landmark.All.Count(l=>(!retro || !l.ModernPlaza) && (int)Grid.TileX(l.Lon)==grid.X && (int)Grid.TileY(l.Lat)==grid.Y)+(retro?2:0);
            Require(zone.Special==expected,"WTC visibility "+retro);
            var historic=zone.Structures.Where(part=>zone.Housing.All[part.LotId-1].Shell.Name.StartsWith("OldN") ||
                zone.Housing.All[part.LotId-1].Shell.Name.StartsWith("OldS")).ToArray();
            Require(historic.Length==(retro?2:0),"Historical tower damage targets");
            var destroyed=new HashSet<int>();
            foreach(var tower in historic){
                var lot=zone.Housing.All[tower.LotId-1];
                var centre=Batch.P(lot.Centre,lot.Base+200);
                var start=centre-Vector3.right*65;
                Require(zone.Housing.First(start,centre, destroyed,out var fraction)==lot,
                    "Historical tower collision missed");
                var collapse=new Collapse(grid,lot,Vector3.Lerp(start,centre,fraction),Vector3.right*20,100000,true);
                Require(collapse.Total && collapse.Progressive && collapse.CoreSegments>0 && collapse.Decks>0 && collapse.Pieces>0,"Historical tower collapse mesh");
                Require(collapse.ReleaseDelay(lot.Top)<collapse.ReleaseDelay(centre.y) &&
                    collapse.ReleaseDelay(centre.y)<collapse.ReleaseDelay(lot.Base),"High-rise release order");
                destroyed.Add(lot.Stamp);
                Require(zone.Housing.First(start,centre,destroyed,out _)!=lot,"Destroyed tower still hittable");
            }
            Require(historic.Length==destroyed.Count,"Historical towers must have distinct damage records");
            Debug.Log("ReCivil WTC historical="+retro+" marks "+zone.Special);
        }
        int independent=0;
        foreach(var group in Landmark.All.GroupBy(l=>new { X=(int)Grid.TileX(l.Lon), Y=(int)Grid.TileY(l.Lat) })){
            var g=new Grid(group.Key.X,group.Key.Y){ModelDirectory=Path.Combine(data,"Models")};
            if(File.Exists(Path.Combine(data,"Atlas",g.Id+".rcz")))continue;
            Require(Landmark.HasModel(g,g.ModelDirectory),"No installed site "+g.Id);
            var d=new District(g);d.Build(new List<Feature>());
            Require(d.LoadedModels==group.Count() && d.LoadedModels==d.Special,"Standalone model tile "+g.Id);
            independent++;landmarks+=d.Special;
        }
        Debug.Log("ReCivil verified "+independent+" additional model tiles");
        Require(landmarks==Landmark.All.Length,"Missing landmark tile "+landmarks);
        Require(lidar>1000,"Missing London raster heights");
        Require(buildings>25000 && roads>10000 && plants>1000,"Missing street geometry");
        File.WriteAllLines(Path.Combine(output,"tiles.csv"),csv.ToArray());
        string summary="tiles="+count+" buildings="+buildings+" survey="+measured+" estimated="+estimates+" roads="+roads+" landmarks="+landmarks+" trees="+plants+" maxTriangles="+max;
        Require(covered==count && registered>10000,"Tree data");
        summary+=" lidar="+lidar+" worldCover="+covered+" treeInventory="+pins+" registeredDrawn="+registered;
        summary+=" imageryTiles="+extras+" inferredBuildings="+imageCount+" orthophotos="+ortho;
        Require(imageCount>1200 && count>=535,"Missing extended region data");
        summary+=" fireEscapes="+escapes+" balconyStacks="+balconies+" solarArrays="+solar+" peakStreetTriangles="+streetPeak;
        File.WriteAllText(Path.Combine(output,"summary.txt"),summary);
        Debug.Log("ReCivil "+summary);
    }
    static void Draw(Batch b,Material mat,Transform parent,Vector3 offset) {
        if(b.V.Count==0)return;
        var obj=new GameObject("District",typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.parent=parent;obj.transform.localPosition=offset;
        obj.GetComponent<MeshFilter>().sharedMesh=b.Upload("Preview");obj.GetComponent<MeshRenderer>().sharedMaterial=mat;
    }
    static Material glass,sky,leaf;
    static Shader probeShader;
    static void Preview(Material mat,string id,Vector3 eye,Vector3 focus,string suffix="",float near=1,Vector3? sunlight=null,Mark target=null) {
        var mark=target ?? (id=="WTCClassic"?Classic.Towers[0]:Landmark.All.First(l=>l.Id==id));
        var pivot=new GameObject("Test");
        var g=new Grid((int)Grid.TileX(mark.Lon),(int)Grid.TileY(mark.Lat));
        for(int x=g.X-1;x<=g.X+1;x++)for(int y=g.Y-1;y<=g.Y+1;y++) {
            var t=new Grid(x,y){Historic=id=="WTCClassic"};
            string path=Path.Combine(data,"Atlas",t.Id+".rcz");if(!File.Exists(path))continue;
            var d=new District(t);d.Build(Map.Read(Tile(t),t));
            Vector3 offset=-Batch.P(t.Local(mark.Lat,mark.Lon),0);
            Draw(d.Buildings,mat,pivot.transform,offset);Draw(d.Icons,mat,pivot.transform,offset);
            Draw(d.Glazing,glass,pivot.transform,offset);
            foreach(var structure in d.Structures){
                Draw(structure.Near,mat,pivot.transform,offset);
                Draw(structure.Glass,glass,pivot.transform,offset);
            }
            Draw(d.Roads,mat,pivot.transform,offset);Draw(d.Details,mat,pivot.transform,offset);
            var baseObj=new GameObject("Ground",typeof(MeshFilter),typeof(MeshRenderer));
            baseObj.transform.parent=pivot.transform;baseObj.transform.position=offset;
            float w=t.Size*.5f+.6f;
            var plane=new Mesh{vertices=new[]{new Vector3(-w,0,-w),new Vector3(-w,0,w),new Vector3(w,0,w),new Vector3(w,0,-w)},
                uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},triangles=new[]{0,1,2,0,2,3}};
            plane.RecalculateNormals();baseObj.GetComponent<MeshFilter>().sharedMesh=plane;
            var tex=new Texture2D(1024,1024,TextureFormat.RGBA32,true);
            var col=new Color32[d.Mask.Length];
            for(int j=0;j<col.Length;j++)col[j]=new Color32((byte)((d.Mask[j]&1)*255),(byte)((d.Mask[j]&6)!=0?255:0),(byte)((d.Mask[j]&16)!=0?255:0),255);
            tex.SetPixels32(col);tex.Apply();
            var ground=new Material(Shader.Find("ReCivil/PreviewGround"));ground.mainTexture=tex;
            ground.SetTexture("_Grass",mat.GetTexture("_Lawn"));ground.SetTexture("_Concrete",mat.GetTexture("_Roof"));ground.SetFloat("_Sand",(id=="Khufu" || id=="Burj" || id=="Kingdom" || id=="Bahrain" || id=="ElJem" || id=="Khazneh" || id=="Djenne")?1:0);
            baseObj.GetComponent<Renderer>().sharedMaterial=ground;
            var trees=new Batch();
            if((suffix=="-leaves" || suffix=="-oak" || suffix=="-shade" || suffix=="-frost") && x==g.X && y==g.Y){
                var oak=new Batch();new Foliage(oak).Model(8);
                var pine=new Batch();new Foliage(pine).Model(9);
                Debug.Log("ReCivil leaf LOD oak "+oak.Triangles+" pine "+pine.Triangles);
                Require(oak.Triangles>7000 && pine.Triangles>0,"Specimen tree geometry");
                Draw(oak,leaf,pivot.transform,new Vector3(34,0,55));
                Draw(pine,leaf,pivot.transform,new Vector3(34,0,43));
            }
            foreach(var p in d.Plants){
                if((p.Position+offset-eye).sqrMagnitude>1600*1600)continue;
                if((suffix=="-leaves" || suffix=="-oak" || suffix=="-shade" || suffix=="-frost") && (p.Position+offset-new Vector3(40,0,56)).sqrMagnitude<22*22)continue;
                var f=new Foliage(trees,p.Position,p.Size,p.Yaw);
                float rtDist=(p.Position+offset-eye-Vector3.down*6).sqrMagnitude;
                f.Model(p.Variety>0?Foliage.TreeModel(p.Variety,rtDist<109*109):
                    rtDist<30*30 && p.Kind<2?p.Kind+8:rtDist<109*109?p.Kind:p.Kind+5);
                if(trees.V.Count>210000){Draw(trees,leaf,pivot.transform,offset);trees=new Batch();}
            }
            Draw(trees,leaf,pivot.transform,offset);
        }
        var cam=new GameObject("Camera",typeof(Camera)).GetComponent<Camera>();
        cam.transform.position=eye;cam.transform.LookAt(focus);cam.fieldOfView=47;
        // Tight street views can exclude foreground blocks in the preview.
        // Runtime flight camera settings are never modified.
        cam.nearClipPlane=near;cam.farClipPlane=8200;cam.clearFlags=CameraClearFlags.SolidColor;
        var sun=new GameObject("Sun",typeof(Light)).GetComponent<Light>();
        sun.type=LightType.Directional;sun.transform.rotation=sunlight.HasValue?Quaternion.Euler(sunlight.Value):id=="White"?Quaternion.Euler(39,215,0):Quaternion.Euler(34,-48,0);sun.shadows=LightShadows.Soft;
        sun.color=new Color(1,.941f,.851f);sun.shadowBias=.03f;sun.shadowNormalBias=.2f;
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=id=="White"?210:1900;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.shadowCascades=4;
        var rt=RenderTexture.GetTemporary(1440,900,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);cam.targetTexture=rt;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.fog=true;
        var probe=new StreetProbe(probeShader,mat,glass);
        bool snowy=suffix=="-snow" || suffix=="-frost";
        Texture2D weather=null;
        for(int i=0;i<2;i++){
            Vector3 anchor=focus;anchor.y=Mathf.Clamp(focus.y,34,240);
            for(int face=0;face<6;face++){
                Require(probe.Begin(anchor,i,i*4,true),"Reflection unavailable");
                foreach(var mf in pivot.GetComponentsInChildren<MeshFilter>()){
                    if(mf.GetComponent<MeshRenderer>().sharedMaterial==mat)
                        probe.Add(mf.sharedMesh,mf.transform.position);
                }
                Require(probe.End(i*4)==(face==5),"Incomplete cube");
            }
            mat.SetFloat("_Night",i);glass.SetFloat("_Night",i);leaf.SetFloat("_Night",i);
            RenderSettings.skybox=sky;cam.clearFlags=i==0?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;
            RenderSettings.ambientLight=i==0?new Color(.55f,.61f,.66f):new Color(.09f,.12f,.17f);
            cam.backgroundColor=RenderSettings.fogColor=i==0?new Color(.68f,.78f,.86f):new Color(.022f,.045f,.095f);
            RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.00049f;
            sun.intensity=i==0?.94f:.08f;
            if(i==0 && snowy){
                bool remote=suffix=="-frost";
                weather=new Texture2D(8,8,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Clamp};
                var maps=new SnowMaps{Eye=remote?eye+Vector3.back*42000:eye,
                    RadiusKm=new Vector3(0,6371,0),Rotation=Matrix4x4.Rotate(Quaternion.AngleAxis(-90,Vector3.forward)),
                    East=new Vector4(1f/96,0,0,.3125f),North=new Vector4(0,0,1f/96,.6875f),
                    Chart=weather,Sheet=weather};
                // Opposite channels are dry. The far camera must switch from the
                // chart to the global atlas, and the near one must use blue.
                Func<float,Color32[]> sample=amount=>{
                    // The dry centre catches an incorrect projection. Only the
                    // requested chart cell or rotated atlas edge contains snow.
                    var pixels=new Color[64];
                    for(int j=0;j<64;j++)pixels[j]=Color.green;
                    if(remote)pixels[31]=pixels[39]=new Color(amount,1,0,0);
                    else pixels[42]=new Color(0,1,amount,0);
                    weather.SetPixels(pixels);weather.Apply();
                    SnowMaps state=amount<0?new SnowMaps():maps;
                    state.Apply(mat);state.Apply(leaf);
                    cam.Render();RenderTexture.active=rt;
                    var snap=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                    snap.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);snap.Apply();
                    var result=snap.GetPixels32();Object.DestroyImmediate(snap);return result;
                };
                var clear=sample(-1);var bare=sample(0);var thin=sample(.210f);
                sample(.355f);var thaw=sample(-1);var deep=sample(.355f);
                int light=0,full=0,rest=0;
                for(int j=0;j<deep.Length;j++){
                    if(thin[j].b-clear[j].b>16)light++;
                    if(deep[j].b-clear[j].b>16)full++;
                    if(Math.Abs(thaw[j].b-clear[j].b)>5 || Math.Abs(bare[j].b-clear[j].b)>5)rest++;
                }
                Debug.Log("ReCivil snow "+suffix+" pixels "+light+" / "+full+" residual "+rest);
                Require(full>1000 && light>100 && full>light && rest<200,"Snow depth or melt check "+suffix);
                // Keep the deep chart bound for the saved day and night frames.
                // Editor ground is a stand-in for ReAtmo's own terrain pass.
                foreach(var r in pivot.GetComponentsInChildren<MeshRenderer>())
                    if(r.name=="Ground")r.sharedMaterial.SetFloat("_Winter",1);
            }
            cam.Render();RenderTexture.active=rt;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(output,id+suffix+(i==0?"-day":"-night")+".png"),image.EncodeToPNG());
            if((suffix=="-oak" || suffix=="-shade") && i==0){
                var lit=image.GetPixels32();
                sun.shadows=LightShadows.None;cam.Render();RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();
                var flat=image.GetPixels32();int shade=0;
                for(int x=0;x<flat.Length;x++)if(flat[x].g-lit[x].g>12)shade++;
                Debug.Log("ReCivil shadow comparison "+shade+" shaded pixels");
                Require(shade>1000,"Shadow pass missing");
                sun.shadows=LightShadows.Soft;
            }
            Object.DestroyImmediate(image);RenderTexture.active=null;
        }
        if(weather){
            new SnowMaps().Apply(mat);new SnowMaps().Apply(leaf);
            Object.DestroyImmediate(weather);
        }
        probe.Dispose();
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(sun.gameObject);
        Object.DestroyImmediate(pivot);EditorUtility.UnloadUnusedAssetsImmediate();
    }
    static Material Materials(AssetBundle ab,out Shader skyHistoryShader,out Material fleet) {
        skyHistoryShader=ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/SkyHistory");
        probeShader=ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/Probe");
        var filter=ab.LoadAllAssets<ComputeShader>()[0];
        var shader=ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/City");
        Require(shader.isSupported && SystemInfo.supportsComputeShaders,"GPU unsupported");
        Filter(filter);
        KscVegetationTest.Run(filter);
        var mat=new Material(shader){enableInstancing=true,hideFlags=HideFlags.HideAndDontSave};
        fleet=new Material(ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/Transport")){enableInstancing=true,hideFlags=HideFlags.HideAndDontSave};
        Require(mat.GetTag("ReCivilShader",false)=="City" && fleet.GetTag("ReCivilShader",false)=="Fleet" && fleet.shader.isSupported,"Unexpected shader fallback");
        glass=new Material(ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/Glass")){hideFlags=HideFlags.HideAndDontSave};
        leaf=new Material(ab.LoadAllAssets<Shader>().First(s=>s.name=="ReCivil/Foliage")){enableInstancing=true,hideFlags=HideFlags.HideAndDontSave};
        Require(leaf.shader.isSupported && glass.shader.isSupported && SystemInfo.supportsInstancing,"Rendering features");
        sky=new Material(Shader.Find("ReCivil/PreviewSky")){hideFlags=HideFlags.HideAndDontSave};
        foreach(var tex in ab.LoadAllAssets<Texture2D>()){
            if(mat.HasProperty("_"+tex.name))mat.SetTexture("_"+tex.name,tex);
            if(leaf.HasProperty("_"+tex.name))leaf.SetTexture("_"+tex.name,tex);
            if(tex.name=="Skyline"){glass.SetTexture("_Skyline",tex);sky.SetTexture("_Skyline",tex);fleet.SetTexture("_Skyline",tex);}
        }
        Require(mat.GetTexture("_Tree") && mat.GetTexture("_Curtain") && mat.GetTexture("_Skyline"),"Missing materials");
        Require(leaf.GetTag("ReCivilShader",false)=="Canopy" && leaf.HasProperty("_LeafTone"),"Missing canopy");
        var meadow=leaf.GetTexture("_Meadow");
        Require(meadow && meadow.name=="Meadow" && meadow.width==1024 && meadow.height==1024,"Missing meadow atlas");
        return mat;
    }
    static void BeijingChecks() {
        var list=Landmark.All.Where(t=>t.Lat>39.86 && t.Lat<40.03 && t.Lon>116.3 && t.Lon<116.55).ToArray();
        Require(list.Length==24,"Beijing inventory");
        for(int y=6202;y<=6209;y++)for(int x=13488;x<=13490;x++){
            var g=new Grid(x,y);g.ReadLidar(data);
            Require(g.Cover!=null && g.Vision!=null && File.Exists(Path.Combine(data,"Atlas",g.Id+".rcz")),"Missing Beijing layer "+g.Id);
        }
        foreach(bool distant in new[]{false,true}){
            var g=new Grid(13489,6207){Distant=distant};
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=i/(Grid.Steps+1)*.11f;
            var zone=new District(g);
            var parcel=new Feature{Layer="building",H=30};
            var centre=g.Local(39.915833,116.390830);
            void Square(Vector2 p) => parcel.Paths.Add(new List<Vector2>{p+new Vector2(-5,4),p+new Vector2(5,4),
                    p+new Vector2(5,-4),p+new Vector2(-5,-4)});
            Square(centre);Square(centre+Vector2.right*234);
            zone.Build(new List<Feature>{parcel});
            Require(zone.Count==1 && zone.Special>=3,"Palace overlaps or cleared side courtyard");
            if(!distant)Require((zone.Zone(centre)&District.Block)!=0,"Palace scatter mask");
            var plaza=new Grid(13489,6208){Distant=distant};
            var open=new District(plaza);
            var plot=new Feature{Layer="building",H=10};
            var pos=plaza.Local(39.903192,116.391428)+new Vector2(-85,-123);
            plot.Paths.Add(new List<Vector2>{pos+new Vector2(-3,3),pos+new Vector2(3,3),
                pos+new Vector2(3,-3),pos+new Vector2(-3,-3)});
            open.Build(new List<Feature>{plot});
            Require(open.Count==0,"Unexpected building in the square");
            var roofs=new Grid(13489,6206){Distant=distant};
            var tiles=new District(roofs);tiles.Build(Map.Read(Tile(roofs),roofs));
            Require(tiles.Inferred>500,"Missing Beijing infill");
            var disabled=new Grid(13489,6206){Distant=distant,Imagery=false};
            disabled.ReadLidar(data);Require(disabled.Vision==null,"Disabled Beijing infill loaded");
            Debug.Log("ReCivil Beijing distant="+distant+" infill="+tiles.Inferred+" triangle count="+tiles.Buildings.Triangles);
        }
    }
    // A fixed WGS84 camera rig lets changes in the scenery be compared without
    // moving the camera when a landmark is re-surveyed.
    public static void Beijing() {
        Directory.CreateDirectory(output);
        var ab=AssetBundle.LoadFromFile(Path.Combine(data,"recivil.bundle"));
        var mat=Materials(ab,out _,out _);
        BeijingChecks();
        foreach(var item in Landmark.All.Where(t=>t.Lat>39.86 && t.Lat<40.03 && t.Lon>116.3 && t.Lon<116.55)){
            var a=new Batch();var b=new Batch();var c=new Batch();
            new Landmark(a,Vector3.zero,item,false,c).Build();
            new Landmark(b,Vector3.zero,item,true).Build();
            Debug.Log("ReCivil Beijing "+item.Id+" mesh "+(a.Triangles+c.Triangles)+"/"+b.Triangles+
                " heights "+a.V.Concat(c.V).Max(v=>v.y)+"/"+b.V.Max(v=>v.y)+" target "+item.Height);
        }
        void View(string name,double lat,double lon,Vector3 eye,Vector3 focus) {
            Preview(mat,"Beijing-"+name,eye,focus,target:new Mark(name,name,lat,lon,1,1));
        }
        View("Axis",39.907338,116.391266,new Vector3(121,208,-404),Vector3.up*6);
        View("Palace",39.915833,116.390830,new Vector3(222,684,-772),Vector3.up*9);
        View("Guomao",39.9115,116.460236,new Vector3(-724,416,-872),new Vector3(-225,161,82));
        View("Olympic",39.99158,116.38417,new Vector3(-240,198,-314),new Vector3(90,14,0));
        View("Towers",39.93935,116.389745,new Vector3(65,83,-119),new Vector3(0,20,24));
        View("Square",39.903192,116.391428,new Vector3(354,423,-572),new Vector3(-24,0,92));
        View("Hutong",39.931,116.403,new Vector3(177,172,-258),Vector3.zero);
        Preview(mat,"Gate",new Vector3(60,38,-112),Vector3.up*12);
        Preview(mat,"ForbiddenCity",new Vector3(-88,70,-114),Vector3.up*14);
        Preview(mat,"WaterCube",new Vector3(142,73,-171),Vector3.up*14);
        Preview(mat,"GuomaoA",new Vector3(-242,167,-356),Vector3.up*161);
        Preview(mat,"ChinaZun",new Vector3(-342,376,-567),Vector3.up*263);
        Preview(mat,"CCTV",new Vector3(-276,130,-274),Vector3.up*114);
        Preview(mat,"BeijingNest",new Vector3(310,198,-304),new Vector3(0,18,0));
        ab.Unload(true);
        Debug.Log("ReCivil Beijing previews complete");
    }
    public static void Run() {Build(false);}
    public static void RecheckCanopy(){Build(true);}
    public static void ReleaseChecks(){Build(false,true);}
    static void CivilChecks(){
        Geology.Check();
        PhotoDistrict.Check();Pollinators.Check();
        StructureHealth.CheckImpacts();DamageChecks.Basic();
        GreatWall.Validate(Path.Combine(data,"great-wall.tsv"));
        Flyway.Check();
        Foliage.CheckRegionalModels();
        var climate=new ClimateMap(Path.Combine(data,"climate.rcc"));
        Require(climate.Zone(5460,8328)==1 && climate.Zone(8780,7096)==4 && climate.Zone(3160,5916)==27 &&
            climate.Zone(908,8192)==0 && climate.Zone(5460+Grid.N,8328)==1,"Climate raster orientation");
        Require(Wilderness.Density(0,348)==Wilderness.Density(Grid.N*256,348),"Habitat dateline");
        for(int id=Foliage.Tussock;id<=Foliage.Scree;id++){
            var model=new Batch();new Foliage(model).Model(id);
            Require(model.Triangles>0 && model.V.All(v=>v.sqrMagnitude<9),"Dry habitat model "+id);
        }
        int Habitat(byte code,bool lite,float terrain){
            var tile=new Grid(5460,8328){Climate=code,SparseHabitat=lite};
            for(int i=0;i<tile.Heights.Length;i++)tile.Heights[i]=terrain;
            tile.Clearances=new List<Grid.Clearance>{new Grid.Clearance(new Vector2(0,-1200),new Vector2(0,1200),100)};
            var scene=new District(tile);scene.Build(new List<Feature>());
            foreach(var plant in scene.Plants){
                Require(Math.Abs(plant.Position.x)>47 || Math.Abs(plant.Position.z)>1199,"Offline runway incursion");
                Require((scene.Zone(new Vector2(plant.Position.x,plant.Position.z))&17)==0,"Offline tree exclusion");
            }
            return scene.Plants.Count;
        }
        int dense=Habitat(1,false,42),sparse=Habitat(1,true,42);
        Require(dense>3000 && dense<=196*196+195*195 && sparse>0 && sparse<dense && sparse<=92*92,"Offline canopy budget");
        Require(dense==Habitat(1,false,42) && Habitat(1,false,0)==0 && Habitat(4,false,90)==0 &&
            Habitat(29,false,700)==0 && Habitat(27,false,4200)==0,"Habitat determinism and limits");
        Debug.Log("ReCivil wilderness checks passed. Rainforest trees "+dense+" low budget "+sparse);
        var pose=new Matrix4x4[10];
        for(int kind=0;kind<WildlifeArt.SpeciesCount;kind++){
            float maxRadius2=0,highest=0,lowest=0;
            var animal=new WildlifeArt.PoseState{Kind=kind,Size=1,Forward=Vector3.forward};
            for(int i=0;i<10;i++){
                var part=WildlifeArt.Sculpt.Build(WildlifeArt.Segment(kind,i));
                Require(part.Triangles>0,"Wildlife triangles "+kind+" "+part.Triangles);
                for(int phase=0;phase<12;phase++){
                    animal.Stride=phase*Mathf.PI/6;animal.Alert=phase<4?1:0;animal.Rest=phase>9?1:0;
                    WildlifeArt.Articulate(animal,Matrix4x4.identity,pose);
                    foreach(var v in part.V){
                        var p=pose[i].MultiplyPoint3x4(v);
                        Require(!float.IsNaN(p.sqrMagnitude),"Non-finite animal pose");
                        maxRadius2=Mathf.Max(maxRadius2,p.sqrMagnitude);
                        lowest=Mathf.Min(lowest,p.y);
                        highest=Mathf.Max(highest,p.y);
                    }
                }
            }
            // The raised trunk projects forward from the adult elephant's head.
            // Check its ground contact and shoulder height independently of reach.
            string bounds="kind="+kind+" radius="+Mathf.Sqrt(maxRadius2)+" height="+lowest+".."+highest;
            if(kind==WildlifeArt.Elephant){
                Debug.Log("ReCivil elephant pose "+bounds);
                Require(maxRadius2<4.75f*4.75f && highest>2.9f && highest<3.3f && lowest>-.01f,"Elephant pose "+bounds);
            }else Require(maxRadius2<16,"Animal pose "+bounds);
        }
        var jet=new Batch();new ApronJet(jet,0,1).Build();
        Require(jet.Triangles>400 && jet.V.All(v=>v.y>=-.01f && v.y<=13 &&
            v.x>165 && v.x<212 && Mathf.Abs(v.z)<19),"Apron jet geometry "+jet.Triangles);
        for(int j=0;j<5;j++){
            float slope=Mathf.Tan((2.4f+.3f*j)*Mathf.Deg2Rad);
            Require(Enumerable.Range(0,4).Count(i=>slope>AirfieldArt.Cutoff(i))==j,"Approach light transition");
        }
        District Frontage(bool nyc,bool industry,int quality,bool distant=false){
            var grid=nyc?new Grid(4825,6158):new Grid(8200,8200);
            grid.Complexity=quality;grid.Distant=distant;
            var lot=new Feature{Layer="building",Class=industry?"industrial":"apartments",H=industry?14:22};
            lot.Paths.Add(new List<Vector2>{new Vector2(-12,-15),new Vector2(-12,15),
                new Vector2(12,15),new Vector2(12,-15),new Vector2(-12,-15)});
            var district=new District(grid);district.Build(new List<Feature>{lot});return district;
        }
        var manhattan=Frontage(true,false,2);var residential=Frontage(false,false,2);var factory=Frontage(false,true,2);
        Require(manhattan.FireEscapes==1 && residential.BalconyStacks==1 && factory.SolarArrays==1 &&
            factory.BalconyStacks==0 && Frontage(false,false,1).StreetTriangles==0 &&
            Frontage(true,false,2,true).StreetTriangles==0,"Street detail selection");
        Debug.Log("ReCivil facade checks passed, escape "+manhattan.StreetTriangles+", balconies "+residential.StreetTriangles+
            ", solar "+factory.StreetTriangles+", aircraft "+jet.Triangles);
        var strip=new Grid.Clearance(new Vector2(-700,-700),new Vector2(700,700),60);
        Require(strip.Overlaps(new Vector2(100,120),new Vector2(150,140)),"Runway crossing");
        Require(!strip.Overlaps(new Vector2(-400,400),new Vector2(-380,420)),"Off-runway building");
        var displaced=new Batch();
        AirfieldArt.Build(displaced,3600,45,"13R","31L",true,false,true,"KJFK",620,990,true);
        foreach(float z in new[]{-1180f,810f}){
            Require(displaced.V.Any(v=>Mathf.Abs(v.z-z)<1.1f && Mathf.Abs(v.y-.055f)<.001f),"Displaced bar");
            Require(displaced.V.Any(v=>Mathf.Abs(v.z-(z-Mathf.Sign(z)*328))<1 && v.y>.9f),"Displaced approach array");
        }
        Require(displaced.V.All(v=>Mathf.Abs(v.z)<=1800.1f),"Pavement extent");
        Debug.Log("ReCivil displaced thresholds and concrete joints passed, triangles "+displaced.Triangles);
        int peak=0;
        foreach(string code in new[]{"LEMD","OTHH","VTBS","KIAD","KJFK","KDEN","ZBAD","ZBAA","WSSS","RJTT","LFPG","YSSY","EGLL","OMDB","FAOR","ZSPD","VHHH","KLAX","EDDF","RKSI","LTFM"}){
            var near=new Batch();var far=new Batch();
            AirfieldArt.Build(near,4500,60,"09L","27R",true,true,true,code,340,280,true);
            AirfieldArt.Build(far,4500,60,"09L","27R",true,true,false,code);
            Require(near.Triangles>far.Triangles && far.Triangles>10,"Runway LOD "+code);
            Require(near.V.All(v=>v.sqrMagnitude<5000*5000),"Invalid airfield vertex");
            peak=Math.Max(peak,near.Triangles);
        }
        for(int i=15;i<=24;i++){
            var b=new Batch();new Foliage(b).Model(i);
            Require(b.Triangles>0 && b.V.All(v=>v.sqrMagnitude<500*500),"Forest mesh "+i);
        }
        var g=new Grid(8200,8200){Complexity=2};
        var parcel=new Feature{Layer="building",Type=3,H=70};
        parcel.Paths.Add(new List<Vector2>{new Vector2(-12,-15),new Vector2(-12,15),
            new Vector2(12,15),new Vector2(12,-15),new Vector2(-12,-15)});
        var d=new District(g);
        d.Build(new List<Feature>{parcel});
        Debug.Log("ReCivil near parcel detail triangles "+d.Details.Triangles+" runway peak "+peak);
        Require(d.Details.Triangles>200,"Detailed facade and roof");
        var protectedGrid=new Grid(8200,8200){Complexity=2,Clearances=new List<Grid.Clearance>{strip}};
        var cleared=new District(protectedGrid);
        cleared.Build(new List<Feature>{parcel});
        Require(cleared.Count==0 && (cleared.Zone(Vector2.zero)&District.Block)!=0,"Runway surface clearance");
    }
    public static void Headless(){ Build(false,false,true); }
    // Refresh procedural vegetation and street furniture after a full run.
    // This does not generate landmark packs or replace the full validation.
    public static void RebuildStreetAssets(){
        Require(File.Exists(Path.Combine(output,"landmarks.csv")),"Run Headless before the street pass");
        CivilChecks();
        LightFootprintCheck.Run();
        foreach(bool broad in new[]{false,true})for(int i=0;i<3;i++){
            var fixture=StreetLights.Preview(broad,i);
            Require(fixture.Triangles>0 && fixture.Normals.All(n=>n.sqrMagnitude>.96f),"Street fixture geometry");
        }
        BuildBundles();
        // The headless worker uses the baked lamp path. Regenerate the
        // triangle inventory and recheck exclusions against the final meshes.
        ValidateDistricts();
        File.Copy("Build/recivil.bundle",Path.Combine(data,"recivil.bundle"),true);
        Debug.Log("ReCivil STREET ASSET CHECKS PASSED");
    }
    static void Build(bool canopyOnly,bool checksOnly=false,bool headless=false) {
        Directory.CreateDirectory("Build");Directory.CreateDirectory(output);
        CivilChecks();
        ContactCheck.Run();
        TerminalUploadCheck.Run();
        WalkerCheck.Run();
        VehicleImpactCheck.Run();
        ReCivil.QuietTrafficChecks.Run();
        Debug.Log("PASS traffic exclusions, road crossings, paused vehicles and polygon holes");
        if(checksOnly)VehicleImpactCheck.Render();
        StructureCheck.Run();
        LightFootprintCheck.Run();
        foreach(int id in new[]{3,Foliage.LightGrass}){
            var meadow=new Batch();
            new Foliage(meadow).Model(id);
            Require(meadow.Triangles==(id==3?40:20) && meadow.V.Count==2*meadow.Triangles,
                "Meadow geometry budget");
            foreach(var point in meadow.V)
                Require(point.sqrMagnitude<1.84f*1.84f,"Meadow clearance");
            for(int k=0;k<meadow.V.Count;k+=4){
                Require(Mathf.Max(meadow.V[k].y,meadow.V[k+1].y)*1.4f<.055f,"Meadow root above terrain");
                Require(Mathf.Min(meadow.V[k+2].y,meadow.V[k+3].y)>.22f,"Meadow fan collapsed");
            }
        }
        BuildBundles();
        if(headless){
            Validate();
            File.Copy("Build/recivil.bundle",Path.Combine(data,"recivil.bundle"),true);
            Debug.Log("ReCivil HEADLESS CHECKS PASSED");
            return;
        }
        RenderPreview(canopyOnly,checksOnly);
    }
    static void BuildBundles(){
        LeafBaker.Run();MeadowBaker.Run();
        string[] images=Directory.GetFiles("Assets/Materials","*.png").Select(p=>p.Replace('\\','/')).ToArray();
        foreach(var p in images){
            var imp=(TextureImporter)AssetImporter.GetAtPath(p);
            if(p.Contains("Meadow"))imp.filterMode=FilterMode.Trilinear;
            if(p.Contains("Twigs") || p.Contains("Meadow")){imp.sRGBTexture=false;imp.textureCompression=TextureImporterCompression.CompressedHQ;}
            if(new[]{"Curtain","Classic","Apartment","Roof"}.Contains(Path.GetFileNameWithoutExtension(p))){
                imp.filterMode=FilterMode.Trilinear;imp.mipMapBias=.35f;
            }
            imp.mipmapEnabled=true;imp.anisoLevel=4;imp.maxTextureSize=p.Contains("Skyline")?2048:1024;
            imp.wrapMode=p.Contains("Tree")?TextureWrapMode.Clamp:TextureWrapMode.Repeat;
            // Only longitude wraps. A broad reflection near either pole
            // must never pick up the opposite edge of the sky map.
            if(p.Contains("Skyline"))imp.wrapModeV=TextureWrapMode.Clamp;
            imp.alphaIsTransparency=p.Contains("Tree") || p.Contains("Twigs") || p.Contains("Meadow");imp.SaveAndReimport();
        }
        var config=new AssetBundleBuild{assetBundleName="recivil.bundle",assetNames=new[]{"Assets/City.shader","Assets/Probe.shader","Assets/SkyHistory.shader","Assets/Glass.shader","Assets/Foliage.shader","Assets/Transport.shader","Assets/Filter.compute","Assets/Dust.shader","Assets/Cascade.shader","Assets/Geology.shader"}.Concat(images).ToArray()};
        foreach(string p in config.assetNames.Where(s=>s.EndsWith(".shader"))){
            var source=AssetDatabase.LoadAssetAtPath<Shader>(p);
            foreach(var msg in ShaderUtil.GetShaderMessages(source)) Debug.Log("ReCivil diagnostic "+p+" "+msg.message);
            bool hasError=ShaderUtil.ShaderHasError(source);
            if(hasError)foreach(var msg in ShaderUtil.GetShaderMessages(source)) Debug.LogError(p+" "+msg.line+" "+msg.message);
            Require(!hasError,"Shader error "+p);
        }
        foreach(var platform in new[]{BuildTarget.StandaloneLinux64,BuildTarget.StandaloneOSX}){
            string id=platform==BuildTarget.StandaloneLinux64?"linux":"macos";
            Require(BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,platform),"Install Unity "+id+" build support");
            var other=config;
            other.assetBundleName="recivil-"+id+".bundle";
            string targetDir="Build/"+id;
            Directory.CreateDirectory(targetDir);
            Require(BuildPipeline.BuildAssetBundles(targetDir,new[]{other},BuildAssetBundleOptions.ForceRebuildAssetBundle|
                BuildAssetBundleOptions.ChunkBasedCompression|BuildAssetBundleOptions.StrictMode,platform)!=null,"Bundle build "+id);
            File.Copy(Path.Combine(targetDir,other.assetBundleName),Path.Combine(data,other.assetBundleName),true);
            Debug.Log("ReCivil built "+other.assetBundleName);
        }
        Require(BuildPipeline.BuildAssetBundles("Build",new[]{config},BuildAssetBundleOptions.ForceRebuildAssetBundle|BuildAssetBundleOptions.ChunkBasedCompression|BuildAssetBundleOptions.StrictMode,BuildTarget.StandaloneWindows64)!=null,"Bundle build");
    }
    static void RenderPreview(bool canopyOnly,bool checksOnly){
        var ab=AssetBundle.LoadFromFile(Path.GetFullPath("Build/recivil.bundle"));
        var mat=Materials(ab,out var skyHistoryShader,out var fleet);
        SkyCheck.Run(skyHistoryShader,mat,glass,sky);
        EffectsCheck.Run(ab,mat,sky,output);
        TimberCheck.Run(leaf,sky,output);
        if(!checksOnly){
        Preview(mat,"White",new Vector3(57,24,76),new Vector3(0,9,0));
        Preview(mat,"White",new Vector3(57,24,76),new Vector3(0,9,0),"-snow");
        Preview(mat,"White",new Vector3(51,2.8f,60),new Vector3(34,6.05f,55),"-frost");
        Preview(mat,"White",new Vector3(53,18,64),new Vector3(30,1.2f,50),"-shade");
        Preview(mat,"White",new Vector3(51,2.8f,60),new Vector3(34,6.05f,55),"-oak");
        Preview(mat,"White",new Vector3(42,4.45f,58),new Vector3(35,5.34f,55),"-leaves");
        if(canopyOnly){
            var g=new Grid(13721,6694);var district=new District(g);
            district.Build(Map.Read(Tile(g),g));
            MotionChecks.Test(district,output);
            MotionChecks.Film(mat,leaf,sky,fleet,Path.Combine(root,".work","frames"));
            Require(!ShaderUtil.ShaderHasError(leaf.shader) && mat.shader.passCount>1,"Canopy shader checks");
            File.Copy("Build/recivil.bundle",Path.Combine(data,"recivil.bundle"),true);
            Debug.Log("ReCivil CANOPY PASSED");
            return;
        }
        Preview(mat,"ESB",new Vector3(205,480,-512),new Vector3(0,218,0),"-east");
        Preview(mat,"ESB",new Vector3(53,404,-139),new Vector3(0,345,0),"-crown");
        Preview(mat,"Chrysler",new Vector3(136,250,-392),new Vector3(0,162,0),"",368);
        Preview(mat,"Chrysler",new Vector3(-35,261,-119),new Vector3(0,262,0),"-crown");
        Preview(mat,"Chrysler",new Vector3(39,125,-65),new Vector3(0,105,0),"-trim");
        Preview(mat,"StPatrickNY",new Vector3(-154.6f,55,115.1f),new Vector3(-46.4f,50,25.6f),"",111,new Vector3(78,119,0));
        Preview(mat,"WashingtonArch",new Vector3(23.1f,10,29.5f),Vector3.up*11,"",1,new Vector3(57,174,0));
        Preview(mat,"NYLibrary",new Vector3(135,48,-47.1f),new Vector3(21,15,-11.6f),"",71,new Vector3(67,-68,0));
        Preview(mat,"GuggenheimNY",new Vector3(-80.9f,17,14.9f),new Vector3(-9.8f,16,.8f),"",1,new Vector3(39,125,0));
        Preview(mat,"RadioCity",new Vector3(-220.7f,85,65.8f),new Vector3(-27.1f,58,15),"",144,new Vector3(75,131,0));
        Preview(mat,"RadioCity",new Vector3(-96,12,26.7f),new Vector3(-53.9f,12,18.3f),"-entry",14,new Vector3(68,154,0));
        Preview(mat,"Verre",new Vector3(134,258,463),Vector3.up*169,"",403,new Vector3(48,-129,0));
        Preview(mat,"Vessel",new Vector3(-61,44,61),Vector3.up*22,"",1,new Vector3(51,126,0));
        Preview(mat,"Shed",new Vector3(82,38,-37),Vector3.up*16,"",32,new Vector3(51,-58,0));
        Preview(mat,"NYTimes",new Vector3(396,238,-201),Vector3.up*157,"",371);
        Preview(mat,"WinterGarden",new Vector3(-90,25,16),Vector3.up*16,"",1,new Vector3(34,104,0));
        Preview(mat,"Vanderbilt",new Vector3(477,354,-461),new Vector3(-19,180,46));
        Preview(mat,"Liberty",new Vector3(98,57,-131),new Vector3(0,55,0));
        Preview(mat,"BrooklynBridge",new Vector3(147,101,343),new Vector3(-46,38,39));
        Preview(mat,"Oculus",new Vector3(-103,72,-106),new Vector3(0,17,0));
        Preview(mat,"CentralPark",new Vector3(316,318,762),new Vector3(0,218,0));
        Preview(mat,"WTC",new Vector3(-810,446,-230),new Vector3(0,229,-65));
        Preview(mat,"WTC",new Vector3(-120,110,-171),new Vector3(30,32,-84),"-plaza");
        Preview(mat,"WTCClassic",new Vector3(-120,110,-171),new Vector3(30,32,-84),"-plaza");
        Preview(mat,"Shanghai",new Vector3(79,659,-79),new Vector3(0,598,0),"-top");
        Preview(mat,"SWFC",new Vector3(113,514,-92),new Vector3(0,460,0),"-top");
        Preview(mat,"WTCClassic",new Vector3(-810,446,-230),new Vector3(0,229,-65));
        Preview(mat,"BeijingNest",new Vector3(310,198,-304),new Vector3(0,18,0));
        Preview(mat,"Wembley",new Vector3(261,203,-350),new Vector3(0,55,0));
        Preview(mat,"Maracana",new Vector3(250,239,292),new Vector3(0,16,0));
        Preview(mat,"Sail",new Vector3(-393,208,-213),new Vector3(0,143,0));
        Preview(mat,"Atomium",new Vector3(-90,80,-149),new Vector3(0,45,0));
        Preview(mat,"Apple",new Vector3(365,306,-522),new Vector3(0,10,0));
        Preview(mat,"Apple",new Vector3(105,13,-253),new Vector3(48,11,-229),"-glass");
        Preview(mat,"Shanghai",new Vector3(545,396,-939),new Vector3(-58,213,75));
        Preview(mat,"Eiffel",new Vector3(-472,180,-138),new Vector3(0,155,0));
        Preview(mat,"JinMao",new Vector3(-539,220,65),Vector3.up*208,"-front",1,new Vector3(29,129,0));
        Preview(mat,"JinMao",new Vector3(132,439,-48),Vector3.up*366,"-crown",1,new Vector3(43,-13,0));
        Preview(mat,"JinMao",new Vector3(70,386,-47),Vector3.up*388,"-spire",1,new Vector3(36,-112,0));
        Preview(mat,"JinMao",new Vector3(395,304,-471),new Vector3(0,209,0));
        Preview(mat,"Burj",new Vector3(721,485,-959),new Vector3(0,392,0));
        Preview(mat,"Kingdom",new Vector3(162,189,-426),new Vector3(0,145,0));
        Preview(mat,"Bahrain",new Vector3(-174,145,-336),new Vector3(0,116,0));
        Preview(mat,"Sagrada",new Vector3(210,127,-145),new Vector3(0,76,0));
        Preview(mat,"Pisa",new Vector3(53,38,-71),new Vector3(0,26,0));
        Preview(mat,"LotusTemple",new Vector3(81,43,-85),new Vector3(0,13,0));
        Preview(mat,"CCTV",new Vector3(249,211,257),new Vector3(0,103,0));
        Preview(mat,"ChinaZun",new Vector3(483,515,667),new Vector3(0,234,0));
        Preview(mat,"Kuwait",new Vector3(218,104,-193),new Vector3(0,87,0));
        Preview(mat,"USCapitol",new Vector3(-198,109,-194),new Vector3(0,29,0));
        Preview(mat,"Kukulkan",new Vector3(66,43,-71),new Vector3(0,12,0));
        Preview(mat,"Khufu",new Vector3(400,355,350),new Vector3(-160,35,-165));
        Preview(mat,"Shard",new Vector3(-250,145,420),new Vector3(0,138,0));
        Preview(mat,"ESB",new Vector3(-494,387,500),new Vector3(0,193,0));
        MotionChecks.Film(mat,leaf,sky,fleet,Path.Combine(root,".work","frames"));
        Preview(mat,"Colosseum",new Vector3(105,106,-171),Vector3.up*13);
        Preview(mat,"ElJem",new Vector3(111,91,-127),Vector3.up*13);
        Preview(mat,"Djenne",new Vector3(92,19,27),Vector3.up*6);
        Preview(mat,"Axum",new Vector3(11,14,-31),Vector3.up*11);
        Preview(mat,"Khazneh",new Vector3(55,23,41),Vector3.up*18);
        Preview(mat,"Stonehenge",new Vector3(34,17,23),Vector3.up*2);
        Preview(mat,"BlueMosque",new Vector3(-110,103,174),Vector3.up*20);
        Preview(mat,"AngkorWat",new Vector3(-283,147,-20),new Vector3(-9,20,0));
        Preview(mat,"Borobudur",new Vector3(42,145,-116),Vector3.up*13);
        Preview(mat,"Shwedagon",new Vector3(105,91,-152),Vector3.up*48);
        Preview(mat,"Himeji",new Vector3(-55,52,88),new Vector3(-6,22,5));
        Preview(mat,"Dayan",new Vector3(35,35,-88),Vector3.up*31);
        Preview(mat,"Boudha",new Vector3(42,38,-85),Vector3.up*15);
        Preview(mat,"MachuPicchu",new Vector3(-153,133,162),Vector3.up*9);
        Preview(mat,"Teotihuacan",new Vector3(-268,132,158),Vector3.up*23);
        Preview(mat,"Tikal",new Vector3(-68,37,21),Vector3.up*20);
        Preview(mat,"TikalII",new Vector3(59,23,17),Vector3.up*17);
        Preview(mat,"Tongariki",new Vector3(-48,12,60),Vector3.up*5);
        Preview(mat,"Exhibition",new Vector3(-88,45,-154),Vector3.up*24);
        Preview(mat,"Beehive",new Vector3(67,48,-101),Vector3.up*32);
        }
        Validate();
        Require(!ShaderUtil.ShaderHasError(mat.shader) && !ShaderUtil.ShaderHasError(leaf.shader) && !ShaderUtil.ShaderHasError(glass.shader),"Shader diagnostic");
        File.Copy("Build/recivil.bundle",Path.Combine(data,"recivil.bundle"),true);
        Debug.Log("ReCivil CHECKS PASSED");
    }
}
