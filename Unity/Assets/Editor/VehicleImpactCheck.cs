using System;
using System.Collections.Generic;
using System.IO;
using ReCivil;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class VehicleImpactCheck
{
    static void Check(bool value,string label){
        if(!value)throw new InvalidOperationException("VehicleImpactCheck "+label);
    }
    static Traffic Street(int kind,out Driver d){
        var road=new Feature{Layer="transportation",Class="primary",Oneway=1};
        road.Paths.Add(new List<Vector2>{new Vector2(0,-460),new Vector2(0,460)});
        var flow=new Traffic(new ReCivil.Grid(13721,6694),new List<Feature>{road});
        flow.Step(.02f,Vector3.zero);
        d=flow.Drivers.Find(item=>(item.Kind==4)==(kind==4));
        Check(d!=null,"spawn "+kind);
        flow.Drivers.Clear();flow.Drivers.Add(d);
        d.Kind=kind;
        return flow;
    }
    static void Exercise(int kind,int direction){
        var flow=Street(kind,out Driver d);
        Vector3 eye=d.Position,axis=Vector3.right*direction;
        Vector3 a=eye+Vector3.up*.8f-axis*10,b=a+axis*20,v=axis*120;
        Check(flow.Sweep(a+Vector3.up*4,b+Vector3.up*4,.4f,v)==0,"overflight");
        Check(flow.Sweep(a,b,float.NaN,v)==0,"invalid radius");
        Check(flow.Sweep(a,b,.2f,v)==1 && d.Fallen,"crossing "+kind);
        Check(flow.Sweep(a,b,.2f,v)==0,"repeat contact");
        float travel=d.Travel;
        flow.Step(0,eye);
        Check(d.Position==eye,"paused");
        for(int i=0;i<6;i++)flow.Step(.05f,eye);
        Check(Vector3.Dot(d.Position-eye,axis)>2 && d.Position.y>eye.y+.4f,"launch");
        for(int i=0;i<60;i++)flow.Step(.1f,eye);
        Check(d.Fallen && d.Speed==0 && d.Travel==travel,"stopped route and pedals");
        Check(Mathf.Abs((d.Rotation*Vector3.up).y)<.02f,"rest on side");
        Vector3 rest=d.Position;
        Check(rest.y>.25f && rest.y<1.3f,"floor contact");
        for(int i=0;i<8;i++)flow.Step(.1f,eye);
        Check(d.Position==rest,"no lane snap");
        if(kind==4){
            int count=flow.Drivers.Count;
            flow.ResetImpacts();
            Check(flow.Drivers.Count==count-1 && !flow.Drivers.Contains(d),"selective reset");
        }else{
            for(int i=0;i<100;i++)flow.Step(.1f,eye);
            Check(!d.Fallen,"timed recycle");
        }
    }
    public static void Run(){
        Exercise(0,1);Exercise(4,-1);Exercise(15,-1);
        var traffic=Street(0,out Driver car);
        var centre=car.Position;
        var min=new Vector2(centre.x+6,centre.z-120);var max=min+new Vector2(3,240);
        traffic.Walls=new Housing(2048);
        traffic.Walls.Add(new List<List<Vector2>>{new List<Vector2>{min,new Vector2(max.x,min.y),max,new Vector2(min.x,max.y)}},
            min,max,centre.y-10,centre.y+100,centre.y-10,720,0,0,1);
        var p=centre+Vector3.up*.8f;
        Check(traffic.Sweep(p-Vector3.right*10,p+Vector3.right*10,.2f,Vector3.right*120)==1,"wall hit");
        for(int i=0;i<50;i++){
            traffic.Step(.05f,centre);
            Check(car.Position.x<min.x,"wall stop");
        }
        Debug.Log("VehicleImpactCheck OK");
    }

    // Optional GPU comparison. Rebuild the actual instanced poses as renderers
    // so three separate Camera.Render calls cannot share queued draws.
    public static void Render(){
        const int w=640,h=440;
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../.work/impacts"));
        Directory.CreateDirectory(folder);
        var fleet=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Transport.shader")){enableInstancing=true};
        fleet.SetTexture("_Skyline",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Materials/Skyline.png"));
        var road=new Material(Shader.Find("Standard")){color=new Color(.34f,.36f,.39f)};
        road.SetFloat("_Glossiness",.1f);
        var image=new Texture2D(w*3,h*3,TextureFormat.RGB24,false);
        var old=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        var root=new GameObject("Vehicle impact comparison");
        var cam=new GameObject("Camera",typeof(Camera)).GetComponent<Camera>();
        cam.transform.parent=root.transform;cam.targetTexture=rt;
        cam.cullingMask=1<<26;cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.72f,.81f,.89f);
        cam.orthographic=true;cam.nearClipPlane=.1f;cam.farClipPlane=80;
        var sun=new GameObject("Sun",typeof(Light)).GetComponent<Light>();
        sun.transform.parent=root.transform;sun.type=LightType.Directional;sun.cullingMask=1<<26;
        sun.transform.rotation=Quaternion.Euler(47,208,0);sun.intensity=1.12f;
        sun.shadows=LightShadows.Soft;sun.shadowBias=.013f;sun.shadowNormalBias=.09f;
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.parent=root.transform;floor.layer=26;
        floor.transform.localScale=new Vector3(50,.1f,50);
        floor.transform.position=Vector3.down*.05f;
        floor.GetComponent<MeshRenderer>().sharedMaterial=road;
        var paint=new MaterialPropertyBlock();
        var vertices=new List<Vector3>[MotorPool.Models];
        for(int i=0;i<vertices.Length;i++)vertices[i]=MotorPool.Make(i).V;
        try{
            using(var models=new MotorPool(fleet)){
                for(int row=0;row<2;row++){
                    bool bike=row==1;
                    var flow=Street(bike?4:0,out Driver d);
                    var eye=d.Position;float travel=d.Travel;
                    d.Paint=2;
                    for(int frame=0;frame<3;frame++){
                        if(frame==1){
                            var point=eye+Vector3.up*.8f;
                            Check(flow.Sweep(point-Vector3.right*10,point+Vector3.right*10,.2f,Vector3.right*120)==1,"preview hit");
                            for(int step=0;step<15;step++)flow.Step(1f/60,eye);
                        }
                        if(frame==2)for(int step=0;step<60;step++)flow.Step(.1f,eye);
                        Check(d.Travel==travel,"cranks remain still");
                        float ground=Mathf.Abs(d.Position.x)<7?eye.y-.012f:0;
                        var centre=d.Position+d.Rotation*Vector3.up*(bike?.86f:.74f);
                        var shift=new Vector3(-centre.x,-ground,-centre.z);
                        var subject=new GameObject("Pose");
                        subject.transform.parent=root.transform;
                        models.Clear();models.Pose(d,Matrix4x4.Translate(shift),true);
                        float min=float.PositiveInfinity;
                        for(int i=0;i<MotorPool.Models;i++)for(int j=0;j<models.Count(i);j++){
                            var m=models.Part(i,j);
                            foreach(var vertex in vertices[i])min=Mathf.Min(min,m.MultiplyPoint3x4(vertex).y);
                            var part=new GameObject("Part",typeof(MeshFilter),typeof(MeshRenderer));
                            part.layer=26;part.transform.parent=subject.transform;
                            part.transform.SetPositionAndRotation(m.GetColumn(3),m.rotation);part.transform.localScale=m.lossyScale;
                            part.GetComponent<MeshFilter>().sharedMesh=models.Shared(i);
                            var renderer=part.GetComponent<MeshRenderer>();renderer.sharedMaterial=fleet;
                            paint.SetVector("_Auto",models.Paint(i,j));renderer.SetPropertyBlock(paint);
                        }
                        Debug.Log("VehicleImpactCheck kind "+d.Kind+" pose "+frame+" clearance "+min);
                        Check(min>=-.002f && (frame==1 || min<.06f),"mesh clearance "+min);
                        var focus=Vector3.up*Mathf.Max(.55f,centre.y-ground);
                        cam.orthographicSize=bike?(frame==1?1.72f:1.27f):2.46f;
                        cam.transform.position=focus+new Vector3(9,4.9f,5.8f);
                        cam.transform.LookAt(focus);cam.Render();RenderTexture.active=rt;
                        image.ReadPixels(new Rect(0,0,w,h),frame*w,(2-row)*h);
                        Object.DestroyImmediate(subject);
                    }
                }
            }
            using(var models=new WalkerPool(fleet)){
                var city=new District(new ReCivil.Grid(ReCivil.Grid.N/2,ReCivil.Grid.N/2));
                var roadData=new Feature{Layer="transportation",Class="minor"};
                roadData.Paths.Add(new List<Vector2>{new Vector2(-34,0),new Vector2(34,0)});
                var walkers=new Walkers(city,new List<Feature>{roadData});
                for(int i=0;i<15;i++)walkers.Step(.1f,Vector3.zero);
                var person=walkers.People[0];
                for(int frame=0;frame<3;frame++){
                    if(frame==1){
                        var v=Vector3.right;
                        Check(walkers.Sweep(person.Position-v,person.Position+v,.15f,v*30)>0,"pedestrian strike");
                        for(int i=0;i<13;i++)walkers.Step(1f/60,Vector3.zero);
                    }
                    if(frame==2)for(int i=0;i<40;i++)walkers.Step(.1f,Vector3.zero);
                    var subject=new GameObject("Pedestrian");subject.transform.parent=root.transform;
                    var p=person.Position;
                    models.Clear();models.Pose(person,Matrix4x4.Translate(new Vector3(-p.x,0,-p.z)));
                    float min=float.PositiveInfinity;
                    for(int i=0;i<8;i++)for(int j=0;j<models.InstanceCount(i);j++){
                        var m=models.Part(i,j);
                        foreach(var vertex in models.Shared(i).vertices)min=Mathf.Min(min,m.MultiplyPoint3x4(vertex).y);
                        var part=new GameObject("Limb",typeof(MeshFilter),typeof(MeshRenderer));
                        part.layer=26;part.transform.parent=subject.transform;
                        part.transform.SetPositionAndRotation(m.GetColumn(3),m.rotation);part.transform.localScale=m.lossyScale;
                        part.GetComponent<MeshFilter>().sharedMesh=models.Shared(i);
                        part.GetComponent<MeshRenderer>().sharedMaterial=fleet;
                    }
                    Debug.Log("Pedestrian pose "+frame+" clearance "+min);
                    Check(min>=-.002f && (frame==1 || min<.045f),"pedestrian clearance "+min);
                    var focus=Vector3.up*Mathf.Max(.53f,p.y);
                    cam.orthographicSize=frame==1?1.65f:1.21f;
                    cam.transform.position=focus+new Vector3(5,4,9);
                    cam.transform.LookAt(focus);cam.Render();RenderTexture.active=rt;
                    image.ReadPixels(new Rect(0,0,w,h),frame*w,0);Object.DestroyImmediate(subject);
                }
            }
            image.Apply();File.WriteAllBytes(Path.Combine(folder,"vehicles.png"),image.EncodeToPNG());
            Debug.Log("VehicleImpactCheck.Render OK");
        }finally{
            cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(root);Object.DestroyImmediate(image);
            Object.DestroyImmediate(fleet);Object.DestroyImmediate(road);
        }
    }
}
