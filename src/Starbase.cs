using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil {
    // The origin is the mount. Optional rail support is evaluated in FixedUpdate.
    internal sealed partial class Starbase : IDisposable {
        public const double Lat=25.997,Lon=-97.156;
        const float Park=86, Open=32;
        readonly List<Mesh> meshes=new List<Mesh>(8);
        GameObject root;
        Transform mast,lift,left,right,cables,pulleys,disconnect,shoe;
        float extension;
        Vessel observed;
        const float Rail=2.8f;
        bool armed,service,serviceReady,telemetry;
        float swivel=90,alignedTime;
        double radius,vertical,eastError,northError,forecastError;
        float pinHeight;
        public const double EastPadLongitude=Lon+65/100120.0;
        public static double Forecast(double east,double north,double ve,double vn){
            double x=east+ve*2,z=north+vn*2;
            return Math.Sqrt(x*x+z*z);
        }
        public static bool InCorridor(double forecast,bool latched){
            return forecast>=0 && forecast<=(latched?3:1.8);
        }
        public static void Reserve(Grid grid,bool east){
            if(Math.Abs(grid.Lat-Lat)>.04 || Math.Abs(grid.Lon-Lon)>.05)return;
            ReserveFacilities(grid);
            var p=grid.Local(Lat,Lon);
            ClearWorks(grid,p,PadBearing,WorksExtent("Tower"));
            if(east){
                var pad=grid.Local(Lat,EastPadLongitude);
                ClearWorks(grid,pad,0,new[]{new PadGrade.Slab(-24,24,-24,24)});
            }
        }
        string state="star.park";
        double altitude;
        bool tracking=true;
        float height=Park,angle=Open,targetHeight=Park,targetAngle=Open;

        // Pure decision boundary, also callable from the standalone assembly probe.
        // All inputs use metres and seconds in the tangent frame of the mount.
        public static string Guidance(bool armed,bool previouslyAligned,double radius,double y,
                                      double verticalSpeed,double surfaceSpeed,double liftHeight){
            if(!(radius>=0 && radius<90 && y>0 && y<165 && surfaceSpeed>=0 &&
                surfaceSpeed<double.PositiveInfinity && Math.Abs(verticalSpeed)<=surfaceSpeed+.1 &&
                liftHeight>=24 && liftHeight<=132))return "star.park";
            if(radius<15 && verticalSpeed>1.5)return "star.launch";
            if(!armed)return "star.park";
            if(radius>=12 || y<24+Rail || y>132+Rail)return "star.approach";
            // Separate enter and exit limits avoid oscillation from small reference-point shifts.
            bool centered=radius<=(previouslyAligned?2.4:1.4);
            bool slow=surfaceSpeed<=(previouslyAligned?3.5:2) && Math.Abs(verticalSpeed)<=(previouslyAligned?2:1.2);
            bool level=Math.Abs(y-liftHeight-Rail)<=(previouslyAligned?2.5:1);
            return centered && slow && level?"star.hold":"star.align";
        }
        void ResetGuidance(){
            ReleaseSupport();
            service=armed=serviceReady=telemetry=false;
            alignedTime=0;pinHeight=0;state="star.park";observed=null;
        }

        bool panelOpen,panelTelemetry,panelSupporting;
        public void Panel(){
            if(Event.current.type==EventType.Layout){
                panelOpen=root && root.activeSelf && !Offline;
                panelTelemetry=telemetry;panelSupporting=Supporting;
            }
            GUILayout.Label(Texts.T("star.title"));
            if(!panelOpen){GUILayout.Label(Texts.T("star.offline"));return;}
            var enabled=GUI.enabled;
            GUILayout.Label(Texts.T(state));
            if(panelTelemetry)GUILayout.Label(Texts.T("star.offset")+"   "+radius.ToString("F1")+" m      "+
                Texts.T("star.rate")+"   "+vertical.ToString("+0.0;-0.0;0.0")+" m/s");
            if(panelTelemetry){
                GUILayout.Label("E "+eastError.ToString("+0.0;-0.0;0.0")+" m     N "+northError.ToString("+0.0;-0.0;0.0")+
                    " m     "+Texts.T("star.predict")+" "+forecastError.ToString("F1")+" m");
                GUILayout.Label(Texts.T("star.pin")+"    "+pinHeight.ToString("+0.0;-0.0;0.0")+" m");
                GUI.enabled=enabled && !armed && !service;
                pinHeight=Mathf.Round(GUILayout.HorizontalSlider(pinHeight,-50,80)*10)*.1f;
                if(GUILayout.Button(Texts.T("star.zero")))pinHeight=0;
                GUI.enabled=enabled;
            }
            if(panelSupporting){
                GUILayout.Label(Texts.T("star.loaded")+"    "+load.ToString("F1")+" m/s²");
                GUILayout.Label(Texts.T("star.height")+"   "+height.ToString("F1")+" → "+requestedLift.ToString("F1")+" m");
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("−1 m"))requestedLift=Mathf.Max(24,height-1);
                if(GUILayout.Button(Texts.T("star.stopLift")))requestedLift=height;
                if(GUILayout.Button("+1 m"))requestedLift=Mathf.Min(132,height+1);
                GUILayout.EndHorizontal();
                GUILayout.Label(Texts.T("star.caution"));
                if(GUILayout.Button(Texts.T("star.release")))ReleaseSupport();
                return;
            }
            tracking=GUILayout.Toggle(tracking,Texts.T("star.auto"));
            if(!tracking){armed=false;alignedTime=0;}
            GUI.enabled=enabled && tracking && telemetry && !service && state!="star.launch";
            armed=GUILayout.Toggle(armed,Texts.T("star.arm"));
            if(!armed)requestSupport=false;
            GUI.enabled=enabled && armed && TimeWarp.CurrentRate==1;
            requestSupport=GUILayout.Toggle(requestSupport,Texts.T("star.support"));
            GUI.enabled=enabled && serviceReady && !armed;
            service=GUILayout.Toggle(service,Texts.T("star.service"));
            GUI.enabled=enabled;
            GUILayout.Label(Texts.T("star.height")+"   "+height.ToString("F1")+" m");
            GUI.enabled=enabled && !tracking && !service && state!="star.launch";
            targetHeight=GUILayout.HorizontalSlider(targetHeight,24,132);
            GUILayout.Label(Texts.T("star.gap")+"   "+angle.ToString("F1")+"°");
            targetAngle=GUILayout.HorizontalSlider(targetAngle,0,Open);
            GUI.enabled=enabled;
            if(GUILayout.Button(Texts.T("star.stow"))){
                requestSupport=tracking=armed=service=false;targetHeight=Park;targetAngle=Open;
            }
            GUILayout.Label(Texts.T(requestSupport?"star.caution":"star.safety"));
        }

        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite){
            UpdateFacilities(earth,material,lat,lon,active,lite);
            // A map or remote camera must not silently remove the rail force.
            if(Supporting && earth && material){lat=Lat;lon=Lon;active=true;}
            double x=(lon-Lon)*100120,z=(lat-Lat)*111195;
            double d2=x*x+z*z;
            if(!active || !earth || !material || !(d2<25000000)){
                ResetGuidance();
                if(root){
                    if(d2>36000000)ReleaseTower();
                    else if(root.activeSelf)root.SetActive(false);
                }
                return;
            }
            if(!root){
                if(towerGrade==null)towerGrade=new PadGrade(WorksExtent("Tower"));
                if(!ReadGrade(towerGrade,earth,Lat,Lon,PadBearing,10))return;
                altitude=towerGrade.Level;
                try{
                    root=new GameObject("ReCivil Starbase"){layer=15};
                    Steel(material,!lite && d2<1500*1500);
                    lift=Mechanism("Hoist",mast,new Steelwork().Carriage(),material,hoistFace,-height);
                    lift.localPosition=new Vector3(0,height,-21);
                    cables=Part("Hoist ropes",mast,new Steelwork().Ropes(),material);
                    pulleys=Part("Crown sheaves",mast,new Steelwork().Wheels(),material);
                    pulleys.localPosition=new Vector3(0,145,-22);
                    disconnect=Mechanism("Disconnect",mast,new Steelwork().Umbilical(),material,serviceFace,-102);
                    disconnect.localPosition=new Vector3(11,102,-25);
                    disconnect.localRotation=Quaternion.Euler(0,swivel,0);
                    shoe=Mechanism("Plate",disconnect,new Steelwork().ServicePlate(),material,plateFace,-102);
                    left=Mechanism("Left arm",lift,new Steelwork().Arm(),material,portFace,-height);
                    right=Mechanism("Right arm",lift,new Steelwork().Arm(),material,starboardFace,-height);
                    left.localRotation=Quaternion.Euler(0,-angle,0);
                    right.localRotation=Quaternion.Euler(0,angle,0);
                    left.localPosition=new Vector3(-6,0,0);right.localPosition=new Vector3(6,0,0);
                }catch{Dispose();throw;}
            }
            var up=earth.GetSurfaceNVector(Lat,Lon);
            var north=earth.GetSurfaceNVector(Lat+.001,Lon)-up;
            root.transform.SetPositionAndRotation((Vector3)earth.GetWorldSurfacePosition(Lat,Lon,altitude),
                Quaternion.LookRotation((Vector3)north.normalized,(Vector3)up));
            if(!root.activeSelf)root.SetActive(true);
            bool close=!lite && d2<(fullSteel?1800*1800:1500*1500);
            if(fullSteel!=close && !towerFace.Busy)Steel(material,close);
            if(!CheckHardware())return;
            var v=FlightGlobals.ActiveVessel;
            bool ready=v && v.mainBody==earth && !v.packed && TimeWarp.CurrentRate<=4;
            if(!ready || observed!=v)ResetGuidance();
            if(ready && !FlightDriver.Pause){
                observed=v;
                Vector3 p=root.transform.InverseTransformPoint(v.transform.position);
                eastError=p.x;northError=p.z;
                var speedLocal=root.transform.InverseTransformDirection((Vector3)v.srf_velocity);
                forecastError=Forecast(p.x,p.z,speedLocal.x,speedLocal.z);
                float pin=p.y+pinHeight;
                radius=Math.Sqrt((double)p.x*p.x+(double)p.z*p.z);
                vertical=Vector3.Dot((Vector3)v.srf_velocity,(Vector3)up);
                double speed=v.srfSpeed;
                telemetry=radius<90 && p.y>0 && p.y<165 && speed>=0 && speed<100000 &&
                    Math.Abs(vertical)<=speed+.1;
                serviceReady=telemetry && radius<4 && speed<.5 && p.y>14 && p.y<135;
                if(!serviceReady)service=false;
                if(!telemetry)armed=false;
                bool held=state=="star.hold";
                state=Guidance(armed,held,radius,pin,vertical,speed,height);
                if(state=="star.hold" && !InCorridor(forecastError,held))state="star.align";
                if(telemetry && radius<15 && vertical>1.5)state="star.launch";
                if(state=="star.launch"){armed=service=false;tracking=true;}
                if(Supporting){
                    targetHeight=height;targetAngle=0;
                }else if(tracking){
                    targetHeight=armed?Mathf.Clamp(pin-Rail,24,132):Park;
                    targetAngle=Open;
                    if(state=="star.hold"){
                        alignedTime+=Mathf.Min(Time.deltaTime,.1f);
                        if(alignedTime>=.65f)targetAngle=0;
                    }else alignedTime=0;
                }else alignedTime=0;
            }
            if(!armed || TimeWarp.CurrentRate!=1)requestSupport=false;
            if(!FlightDriver.Pause && TimeWarp.CurrentRate<=4){
                float dt=Mathf.Min(Time.deltaTime,.1f);
                if(!telemetry && tracking){targetHeight=Park;targetAngle=Open;}
                // A service request parks the catch carriage first. Keep it there until
                // the hose boom clears the guide rails, including on a launch abort.
                bool clear=Mathf.Abs(height-Park)<.4f && angle>31;
                ServiceStep(service && clear,telemetry && radius<.4,dt,ref swivel,ref extension);
                bool interlock=service || swivel<89.9f;
                float destination=interlock?Park:targetHeight;
                bool moving=Mathf.Abs(destination-height)>3;
                angle=Mathf.MoveTowards(angle,moving || interlock?Open:targetAngle,dt*8);
                if(!moving || angle>25)height=Mathf.MoveTowards(height,destination,dt*3.8f);
            }
            disconnect.localRotation=Quaternion.Euler(0,swivel,0);
            shoe.localPosition=new Vector3(-extension,0,0);
            cables.localPosition=new Vector3(0,height+4,-21);
            cables.localScale=new Vector3(1,145-height-4,1);
            pulleys.localRotation=Quaternion.Euler((height-Park)*Mathf.Rad2Deg,0,0);
            lift.localPosition=new Vector3(0,height,-21);
            left.localRotation=Quaternion.Euler(0,-angle,0);
            right.localRotation=Quaternion.Euler(0,angle,0);
            FollowDeck();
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
            ReleaseTower();
            foreach(var facility in facilities)facility.Dispose();
        }
        void ReleaseTower(){
            ClearMechanisms();
            if(root){root.SetActive(false);Object.Destroy(root);}
            root=null;mast=lift=left=right=cables=pulleys=disconnect=shoe=null;extension=0;
            ResetGuidance();height=targetHeight=Park;angle=targetAngle=Open;swivel=90;
            foreach(var mesh in meshes)if(mesh)Object.Destroy(mesh);
            meshes.Clear();
        }

        sealed partial class Steelwork:Form {
            const int Iron=0x373b40,Frame=0x585c5d,Ochre=0xd5a145,Concrete=0x99988e;
            public Steelwork():base(new Batch(),Vector3.zero){}
            public Batch Tower(){
                Box(22,22,-4,3,Concrete,43,0,-31);
                Box(40,39,-3,.24f,Concrete,43);
                for(int i=0;i<4;i++){
                    var p=V(i<2?-8:8,0,i==0 || i==3?-39:-23);
                    var q=V(i==0 || i==3?-8:8,0,i<2?-23:-39);
                    Box(1.9f,1.9f,2,144,Iron,41,p.x,p.z);
                    for(int bay=0;bay<9;bay++){
                        var lo=Vector3.up*(3+bay*15.5f);var hi=lo+Vector3.up*15.5f;
                        Beam(p+hi,q+hi,.57f,Frame,41,4);
                        Beam(p+lo,q+hi,.37f,Frame,41,4);
                        Beam(q+lo,p+hi,.37f,Frame,41,4);
                    }
                }
                Box(18.5f,18.5f,142,144,Frame,41,0,-31);
                Box(9,11,144,146,Iron,41,0,-31);
                Box(7,8,98.16f,98.5f,Frame,41,9,-25);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(8,92,-25+s*2),V(12,98.3f,-25+s*2),.37f,Steel);
                    Beam(V(8,98.54f,-25+s*3.7f),V(12,98.54f,-25+s*3.7f),.11f,Ochre);
                    Box(3.8f,2.1f,143.7f,144.2f,Iron,41,7*s,-22);
                    for(int k=-1;k<=1;k+=2)Box(.23f,1.41f,144,145.52f,Steel,41,7*s+1.41f*k,-22);
                }
                Beam(V(7,144,-38),V(7,151,-38),.15f,Steel);
                // Six splayed support legs. Individual annular segments leave the exhaust bore open.
                for(int i=0;i<6;i++){
                    float a=i*Mathf.PI/3;
                    Beam(Polar(10,0,a),Polar(7.9f,12,a),1.58f,Concrete,43,28);
                }
                for(int i=0;i<24;i++){
                    float a=i*Mathf.PI/12;
                    // Curved annular faces per station, with a bevel at each rim.
                    for(int j=0;j<3;j++){
                        float t=a+j*Mathf.PI/36,u=t+Mathf.PI/36;
                        Lip(t,u,9.54f,11,9.54f,14.16f,Frame);
                        Lip(t,u,9.54f,14.16f,9.22f,14.5f,Steel);
                        Lip(t,u,9.22f,14.5f,4.95f,14.5f,Frame);
                        Lip(t,u,4.95f,14.5f,4.95f,11,Iron);
                        Lip(t,u,4.95f,11,9.54f,11,Iron);
                    }
                    Box(1.22f,1.14f,14.5f,15.4f,Iron,41,5.6f*Mathf.Cos(a),5.6f*Mathf.Sin(a),a);
                }
                return m;
            }
            void Lip(float a,float b,float r,float y,float end,float h,int colour){
                Quad(Polar(r,y,b),Polar(r,y,a),Polar(end,h,a),Polar(end,h,b),colour,41);
            }
            void ServiceStair(float floor,int flight){
                float sign=(flight&1)==0?1:-1;
                float y=floor+.31f+flight*3.875f,x=sign>0?-5.82f:-4.18f;
                float z=-32+sign*3;
                for(int s=-1;s<=1;s+=2){
                    float side=x+s*.72f;
                    Beam(V(side,y-.13f,z),V(side,y+3.745f,z-6*sign),.11f,Frame,41,4);
                    Beam(V(side,y+1,z),V(side,y+4.875f,z-6*sign),.053f,Ochre,42,4);
                    for(int j=0;j<3;j++){
                        var p=V(side,y+j*1.9375f,z-3*j*sign);
                        Beam(p,p+Vector3.up,.044f,Ochre,42,4);
                    }
                }
                // Horizontal treads, front risers and alternating switchback landings.
                for(int j=0;j<20;j++){
                    float h=y+(j+1)*.19375f,d=z-j*.3f*sign;
                    var a=V(x-.71f*sign,h,d);
                    var b=V(x+.71f*sign,h,d);
                    var step=V(0,0,-.3f*sign);
                    Quad(a,b,b+step,a+step,Steel);
                    Quad(a-Vector3.up*.194f,b-Vector3.up*.194f,b,a,Frame);
                }
                Box(3.2f,1.29f,y+3.71f,y+3.875f,Steel,41,-5,z-6.64f*sign);
            }
            void LaunchHardware(){
                // Segmented cooling plate, distribution headers and flood pipes.
                Drum(56,5.9f,5.9f,.26f,.81f,Iron,41);
                Drum(56,5.46f,5.46f,.8f,.87f,Steel,41);
                for(int j=0;j<24;j++){
                    float a=j*Mathf.PI/12,b=(j+1)*Mathf.PI/12;
                    Beam(Polar(6.2f,.95f,a),Polar(6.2f,.95f,b),.32f,Frame,41,6);
                    Beam(Polar(9.7f,11.73f,a),Polar(9.7f,11.73f,b),.17f,Steel,41,6);
                    Beam(Polar(9.7f,13.74f,a),Polar(9.7f,13.74f,b),.19f,Iron,41,6);
                    Beam(Polar(1.8f,.885f,a),Polar(5.44f,.885f,a),.026f,Iron,41,4);
                    if(j%4==0)continue;
                    var p=Polar(9.58f,0,a);
                    Box(.83f,1.04f,11,14.5f,Iron,41,p.x,p.z,a);
                    Beam(Polar(9.99f,12.92f,a),Polar(10.32f,12.92f,a),.32f,Ochre,42,8);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s*3.21f;
                    Beam(V(x,1.06f,5.13f),V(x,1.06f,17),.54f,Frame,41,10);
                    Beam(V(x,1.06f,17),V(x,-2,17),.54f,Frame,41,10);
                    for(int i=0;i<4;i++){
                        float z=7+i*2.75f;
                        Beam(V(x,1.06f,z-.11f),V(x,1.06f,z+.11f),.66f,Steel,41,10);
                        Box(1.46f,.44f,.21f,.65f,Concrete,43,x,z);
                    }
                }
            }
            public Batch Equipment(){
                for(int i=0;i<9;i++){
                    float y=4+i*15.5f;
                    // Continuous service deck around the stairwell.
                    Box(10.25f,14,y,y+.31f,Steel,41,1.875f,-31);
                    Box(3.75f,2.68f,y,y+.31f,Steel,41,-5.125f,-25.34f);
                    Box(3.75f,1.7f,y,y+.31f,Steel,41,-5.125f,-37.15f);
                    Box(2.46f,2.5f,y+.31f,y+2.8f,Frame,41,4.6f,-35);
                    Box(2.23f,.14f,y+.46f,y+2.56f,Iron,41,4.6f,-33.75f);
                    Box(.84f,.22f,y+2.13f,y+2.35f,0xffcc92,5,4.6f,-33.6f);
                    for(int j=0;j<6;j++){
                        float z=-37+2*j;
                        Beam(V(9.3f,y+1,z),V(9.3f,y+1.24f,z),j%2==0?.61f:.33f,Frame,41,8);
                    }
                    Box(2.7f,11.8f,y+.35f,y+.63f,Frame,41,8.25f,-32);
                    Box(13,.085f,y+1.3f,y+1.39f,Ochre,42,0,-24);
                    for(int j=-6;j<=6;j+=2)Box(.067f,.067f,y,y+1.36f,Ochre,42,j,-24);
                    for(int j=0;j<4;j++)ServiceStair(y,j);
                }
                LaunchHardware();
                BoosterInterface();
                for(int i=0;i<6;i++){
                    float r=i%2==0?.49f:.23f;
                    Beam(V(9.3f,1,-37+2*i),V(9.3f,135,-37+2*i),r,Steel,41,8);
                }
                for(int side=-1;side<=1;side+=2)
                    Box(.56f,.72f,2,141,Steel,41,side*8,-21.9f);
                return m;
            }
            public Batch Ropes(){
                // A single scaled mesh spans the varying free length of all four ropes.
                for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2){
                    float x=s*7+k*.48f;
                    Beam(V(x,0,0),V(x,1,0),.091f,Iron,41,6);
                }
                return m;
            }
            public Batch Wheels(){
                for(int s=-1;s<=1;s+=2){
                    Beam(V(s*7-1.6f,0,0),V(s*7+1.6f,0,0),.23f,Steel,41,8);
                    for(int k=-1;k<=1;k+=2){
                        float x=s*7+k*.48f;
                        for(int i=0;i<16;i++){
                            float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;
                            Vector3 rim=V(x,Mathf.Sin(a),Mathf.Cos(a));
                            Beam(rim,V(x,Mathf.Sin(b),Mathf.Cos(b)),.17f,Frame,41,5);
                            if(i%2==0)Beam(V(x,0,0),rim,.104f,Ochre,42,4);
                        }
                    }
                }
                return m;
            }
            public Batch Umbilical(){
                Drum(32,1.39f,1.39f,-3.5f,4,Frame,41);
                Box(2.8f,24,-.38f,0,Frame,41,0,12);
                for(int sign=-1;sign<=1;sign+=2){
                    float x=sign*1.23f;
                    Box(.19f,24,2.22f,2.41f,Steel,41,x,12);
                    Box(.09f,24,1.05f,1.14f,Ochre,42,x,12);
                    for(int j=0;j<8;j++){
                        Beam(V(x,0,j*3),V(x,2.3f,j*3),.09f,Frame,41,4);
                        Beam(V(x,0,j*3),V(x,2.3f,j*3+3),.12f,Steel,41,4);
                    }
                    Beam(V(sign*.53f,2.75f,0),V(sign*.53f,2.75f,22),.31f,White,42,8);
                    Beam(V(sign*.53f,2.75f,22),V(sign*.53f,1,23.5f),.31f,Steel,41,8);
                }
                Loft(Rect(2.89f,1.06f,-.72f,.22f,23.5f),Rect(3.31f,1.19f,2.5f,.22f,23.5f),Iron,41);
                ServiceLines();
                return m;
            }
            public Batch Carriage(){
                // Open carriage girders expose the cross-bracing and hydraulic cylinders.
                for(int s=-1;s<=1;s+=2){
                    Box(18,2.1f,s*3.56f-.44f,s*3.56f+.44f,Frame,41);
                    for(int i=0;i<4;i++){
                        float x=-8+i*4;
                        Beam(V(x,-3.25f,s*.81f),V(x+4,3.25f,s*.81f),.32f,Frame,41,4);
                        Beam(V(x,3.25f,s*.81f),V(x+4,-3.25f,s*.81f),.23f,Steel,41,4);
                    }
                    Beam(V(0,-1.47f,s*.84f),V(s*4,-1.47f,s*.84f),.44f,Iron,41,14);
                    Beam(V(s*3.84f,-1.47f,s*.84f),V(s*6,-1.47f,s*.84f),.23f,Steel,41,12);
                    for(int i=-1;i<=1;i++){
                        float y=i*3.68f;
                        Beam(V(s*7.7f,y,.02f),V(s*9.26f,y,.02f),.87f,Frame,41,16);
                        Beam(V(s*9.27f,y,.02f),V(s*9.41f,y,.02f),.47f,Ochre,42,14);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Box(2.1f,2.2f,-5,5,Iron,41,s*8);
                    Drum(24,1.3f,1.3f,-2.6f,2.6f,Ochre,42,s*6);
                }
                return m;
            }
            public Batch Arm(){
                for(int s=-1;s<=1;s+=2){
                    float x=s*.92f;
                    Box(.41f,35,1.7f,2.2f,Frame,41,x,17.5f);
                    Box(.41f,35,-2,-1.61f,Frame,41,x,17.5f);
                    for(int j=0;j<10;j++){
                        float y=(j%2==0?-1:1)*1.76f;
                        Beam(V(x,y,j*3.5f),V(x,-y,(j+1)*3.5f),.19f,Steel,41,4);
                        if(s>0)Beam(V(-x,1.8f,j*3.5f),V(x,1.8f,j*3.5f),.15f,Frame,41,4);
                    }
                }
                Box(2.2f,32,2.2f,2.48f,Iron,41,0,18);
                for(int i=0;i<8;i++){
                    float z=14+i*2;
                    Box(1.84f,1.89f,2.48f,2.69f,Ochre,42,0,z);
                    Box(1.55f,1.84f,2.69f,Rail,Dark,0,0,z);
                    for(int side=-1;side<=1;side+=2)
                        Beam(V(0,.6f,z),V(side*.91f,2.27f,z),.146f,Steel,41,5);
                }
                Loft(Rect(2.28f,.46f,-2,0,34.85f),Rect(2.31f,.95f,2.38f,0,34.85f),White,42);
                for(int i=-1;i<=1;i+=2){
                    Beam(V(i*.76f,-1.17f,35.06f),V(i*.76f,-1.17f,35.34f),.22f,Frame,41,12);
                    Box(.24f,.43f,1.82f,2.14f,0xffbd59,5,i*.78f,35.16f);
                }
                ArmRigging();
                return m;
            }
        }
    }
}
