using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // A visual reconstruction of the original orbital tower. The origin is the mount.
    // Deliberately isolated from vessel dynamics, collisions and launch-site registration.
    internal sealed class Starbase : IDisposable {
        public const double Lat=25.997,Lon=-97.156;
        const float Park=86, Open=32;
        readonly List<Mesh> meshes=new List<Mesh>(5);
        GameObject root,detail;
        Transform lift,left,right;
        double altitude;
        bool tracking=true;
        float height=Park,angle=Open,targetHeight=Park,targetAngle=Open;

        public void Panel(){
            GUILayout.Label(Texts.T("star.title"));
            if(!root || !root.activeSelf){GUILayout.Label(Texts.T("star.offline"));return;}
            tracking=GUILayout.Toggle(tracking,Texts.T("star.auto"));
            GUILayout.Label(Texts.T("star.height")+"   "+height.ToString("F1")+" m");
            var enabled=GUI.enabled;
            GUI.enabled=enabled && !tracking;
            targetHeight=GUILayout.HorizontalSlider(targetHeight,24,132);
            GUILayout.Label(Texts.T("star.gap")+"   "+angle.ToString("F1")+"°");
            targetAngle=GUILayout.HorizontalSlider(targetAngle,0,Open);
            GUI.enabled=enabled;
            if(GUILayout.Button(Texts.T("star.stow"))){
                tracking=false;targetHeight=Park;targetAngle=Open;
            }
            GUILayout.Label(Texts.T("star.safety"));
        }

        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite){
            double x=(lon-Lon)*100120,z=(lat-Lat)*111195;
            double d2=x*x+z*z;
            if(!active || !earth || !material || !(d2<25000000)){
                if(root){
                    if(d2>36000000)Dispose();
                    else if(root.activeSelf)root.SetActive(false);
                }
                return;
            }
            if(!root){
                altitude=earth.TerrainAltitude(Lat,Lon,true);
                if(!(Math.Abs(altitude)<20000))return;
                altitude=Math.Max(0,altitude);
                try{
                    root=new GameObject("ReCivil Starbase"){layer=15};
                    var model=new Steelwork();
                    Part("Launch mount and mast",root.transform,model.Tower(),material);
                    lift=Part("Hoist",root.transform,new Steelwork().Carriage(),material);
                    var truss=new Steelwork().Arm();
                    left=Part("West arm",lift,truss,material);
                    right=Part("East arm",lift,truss,material);
                    left.localPosition=new Vector3(-6,0,0);right.localPosition=new Vector3(6,0,0);
                }catch{Dispose();throw;}
            }
            var up=earth.GetSurfaceNVector(Lat,Lon);
            var north=earth.GetSurfaceNVector(Lat+.001,Lon)-up;
            root.transform.SetPositionAndRotation((Vector3)earth.GetWorldSurfacePosition(Lat,Lon,altitude),
                Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
            if(!root.activeSelf)root.SetActive(true);
            bool close=!lite && d2<(detail && detail.activeSelf?1800*1800:1500*1500);
            if(close && !detail)detail=Part("Tower services",root.transform,new Steelwork().Equipment(),material).gameObject;
            if(detail && detail.activeSelf!=close)detail.SetActive(close);
            var v=FlightGlobals.ActiveVessel;
            if(tracking){
                targetHeight=Park;targetAngle=Open;
                if(v && v.mainBody==earth && !v.packed){
                    Vector3 p=root.transform.InverseTransformPoint(v.transform.position);
                    float radius=Mathf.Sqrt(p.x*p.x+p.z*p.z);
                    if(radius<90 && p.y>0 && p.y<165){
                        targetHeight=Mathf.Clamp(p.y,24,132);
                        // A fast fly-by or a badly aligned approach leaves the arms spread.
                        if(radius<12 && v.srfSpeed<12 && Mathf.Abs(height-p.y)<6){
                            targetAngle=Open*Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,12,radius));
                        }
                    }
                }
            }
            if(!FlightDriver.Pause && TimeWarp.CurrentRate<=4){
                float dt=Mathf.Min(Time.deltaTime,.1f);
                // Open before large vertical moves, close only after the carriage catches up.
                bool moving=Mathf.Abs(targetHeight-height)>3;
                angle=Mathf.MoveTowards(angle,moving?Open:targetAngle,dt*8);
                if(!moving || angle>25)height=Mathf.MoveTowards(height,targetHeight,dt*3.8f);
            }
            lift.localPosition=new Vector3(0,height,-21);
            left.localRotation=Quaternion.Euler(0,-angle,0);
            right.localRotation=Quaternion.Euler(0,angle,0);
        }

        Transform Part(string name,Transform parent,Batch data,Material material){
            var mesh=data.Upload("ReCivil "+name);
            meshes.Add(mesh);
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
            go.transform.SetParent(parent,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.lightProbeUsage=LightProbeUsage.Off;renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return go.transform;
        }
        public void Dispose(){
            if(root){root.SetActive(false);Object.Destroy(root);}
            root=detail=null;lift=left=right=null;
            foreach(var mesh in meshes)if(mesh)Object.Destroy(mesh);
            meshes.Clear();
        }

        sealed class Steelwork:Form {
            const int Iron=0x373b40,Frame=0x585c5d,Ochre=0xd5a145,Concrete=0x99988e;
            public Steelwork():base(new Batch(),Vector3.zero){}
            public Batch Tower(){
                Box(22,22,-4,3,Concrete,0,0,-31);
                Box(40,39,-3,.24f,Concrete);
                for(int i=0;i<4;i++){
                    var p=V(i<2?-8:8,0,i==0 || i==3?-39:-23);
                    var q=V(i==0 || i==3?-8:8,0,i<2?-23:-39);
                    // Advance clockwise round the four legs.


                    Box(1.9f,1.9f,2,144,Iron,0,p.x,p.z);
                    for(int bay=0;bay<9;bay++){
                        var lo=Vector3.up*(3+bay*15.5f);var hi=lo+Vector3.up*15.5f;
                        Beam(p+hi,q+hi,.57f,Frame,0,4);
                        Beam(p+lo,q+hi,.37f,Frame,0,4);
                        Beam(q+lo,p+hi,.37f,Frame,0,4);
                    }
                }
                Box(18.5f,18.5f,142,144,Frame,0,0,-31);
                Box(9,11,144,146,Iron,0,0,-31);
                Beam(V(7,144,-38),V(7,151,-38),.15f,Steel);
                // Six splayed support legs. Individual annular segments leave the exhaust bore open.
                for(int i=0;i<6;i++){
                    float a=i*Mathf.PI/3;
                    Beam(Polar(10,0,a),Polar(7.9f,12,a),1.58f,Concrete,0,8);
                }
                for(int i=0;i<24;i++){
                    float a=i*Mathf.PI/12;
                    Box(4.6f,2.52f,11,14.5f,Frame,0,7.2f*Mathf.Cos(a),7.2f*Mathf.Sin(a),a);
                    Box(1.22f,1.14f,14.5f,15.4f,Iron,0,5.6f*Mathf.Cos(a),5.6f*Mathf.Sin(a),a);
                }
                return m;
            }
            public Batch Equipment(){
                for(int i=0;i<9;i++){
                    float y=4+i*15.5f;
                    Box(14,14,y,y+.31f,Steel,0,0,-31);
                    Box(13,.085f,y+1.3f,y+1.39f,Ochre,0,0,-24);
                    for(int j=-6;j<=6;j+=2)Box(.067f,.067f,y,y+1.36f,Ochre,0,j,-24);
                    for(int j=0;j<4;j++){
                        int sign=(j&1)==0?1:-1;
                        Beam(V(-5,y+j*3.875f,-32+3*sign),V(-5,y+(j+1)*3.875f,-32-3*sign),.8f,Steel,0,4);
                    }
                }
                for(int i=0;i<6;i++){
                    float r=i%2==0?.49f:.23f;
                    Beam(V(9.3f,1,-37+2*i),V(9.3f,135,-37+2*i),r,Steel,0,8);
                }
                for(int side=-1;side<=1;side+=2)
                    Box(.56f,.72f,2,141,Steel,0,side*8,-21.9f);
                return m;
            }
            public Batch Carriage(){
                Box(18,2.1f,-4,4,Frame);
                for(int s=-1;s<=1;s+=2){
                    Box(2.1f,2.2f,-5,5,Iron,0,s*8);
                    Drum(12,1.3f,1.3f,-2.6f,2.6f,Ochre,0,s*6);
                }
                return m;
            }
            public Batch Arm(){
                for(int s=-1;s<=1;s+=2){
                    float x=s*.92f;
                    Box(.41f,35,1.7f,2.2f,Frame,0,x,17.5f);
                    Box(.41f,35,-2,-1.61f,Frame,0,x,17.5f);
                    for(int j=0;j<10;j++){
                        float y=(j%2==0?-1:1)*1.76f;
                        Beam(V(x,y,j*3.5f),V(x,-y,(j+1)*3.5f),.19f,Steel,0,4);
                        if(s>0)Beam(V(-x,1.8f,j*3.5f),V(x,1.8f,j*3.5f),.15f,Frame,0,4);
                    }
                }
                Box(2.2f,32,2.2f,2.48f,Iron,0,0,18);
                Box(1.75f,16,2.48f,2.78f,Ochre,0,0,21);
                Box(2.3f,.39f,-2,2.38f,White,0,0,35);
                return m;
            }
        }
    }
}
