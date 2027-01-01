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
            var eastSite=grid.Local(Lat,EastPadLongitude);
            grid.ExcludeTraffic(new Grid.Clearance(eastSite-Vector2.up*95,eastSite+Vector2.up*95,190));
            var main=grid.Local(Lat,Lon);
            grid.ExcludeTraffic(new Grid.Clearance(main+new Vector2(-420,36),main+new Vector2(70,36),230));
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

        bool mapParked;
        // A hidden camera has no geographic position. Supplying its zero
        // coordinates to the distance culler tears down all four sites.
        // Never suspend a carriage that owns or is requesting rail support.
        bool ParkScenery(bool suspend){
            if(!suspend || SupportRequested){mapParked=false;return false;}
            if(mapParked)return true;
            ResetGuidance();
            if(root && root.activeSelf)root.SetActive(false);
            foreach(var site in facilities)site.Hide();
            mapParked=true;
            return true;
        }

        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,bool suspend=false){
            if(ParkScenery(suspend))return;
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
                    cables=Mechanism("Hoist ropes",mast,new Steelwork().Ropes(),material,cableFace,
                        -(height+4)/Mathf.Max(1,141-height));
                    pulleys=Mechanism("Crown sheaves",mast,new Steelwork().Wheels(),material,pulleyFace,-145);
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
                    PoseHardware();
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
            PoseHardware();
        }
        void PoseHardware(){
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
            mapParked=false;
            ReleaseTower();
            foreach(var facility in facilities)facility.Dispose();
        }
        void ReleaseTower(){
            bool frozen=Offline;
            ClearMechanisms();
            if(root){root.SetActive(false);Object.Destroy(root);}
            root=null;mast=lift=left=right=cables=pulleys=disconnect=shoe=null;
            ResetGuidance();targetHeight=Park;targetAngle=Open;
            if(!frozen){height=Park;angle=Open;swivel=90;extension=0;}
            foreach(var mesh in meshes)if(mesh)Object.Destroy(mesh);
            meshes.Clear();
        }

        sealed partial class Steelwork:Form {
            const int Iron=0x373b40,Frame=0x585c5d,Ochre=0xd5a145,Concrete=0x99988e;
            public Steelwork():base(new Batch(),Vector3.zero){}
            public Batch Tower(){
                Box(22,22.5f,-4,3,Concrete,43,0,-30.75f);
                Box(40,39,-3,.24f,Concrete,43);
                for(int i=0;i<4;i++){
                    var p=V(i<2?-8:8,0,i==0 || i==3?-39:-23);
                    var q=V(i==0 || i==3?-8:8,0,i<2?-23:-39);
                    Box(1.9f,1.9f,2,p.z>-30?143.42f:144,Column,41,p.x,p.z);
                    for(int bay=0;bay<9;bay++){
                        var lo=Vector3.up*(3+bay*15.5f);var hi=lo+Vector3.up*15.5f;
                        Wash(p+hi,q+hi,.57f,Column,(byte)(bay==8 || bay==5?63:31));
                        Wash(p+lo,q+hi,.37f,Brace,(byte)(bay==8 || bay==5?43:18));
                        Wash(q+lo,p+hi,.37f,Brace,(byte)(bay==8 || bay==5?33:12));
                    }
                }
                Box(18.5f,16.95f,142,144,Frame,41,0,-31.775f);
                Box(9,11,144,146,Iron,41,0,-31);
                // Keep the slewing platform behind the moving carriage and the rope falls.
                Box(7,6,98.16f,98.5f,Frame,41,9,-25.5f);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(8,92,-25+s*2),V(12,98.3f,-25+s*2),.37f,Steel);
                    Beam(V(8,98.54f,-25.5f+s*2.86f),V(12,98.54f,-25.5f+s*2.86f),.11f,Ochre);
                    // The wire falls tangent to the sheaves through an open slot.
                    Box(3.8f,2.38f,142.96f,143.42f,Iron,41,7*s,-22.36f);
                    for(int k=-1;k<=1;k+=2)Box(.23f,1.41f,143.42f,145.52f,Steel,41,7*s+1.41f*k,-22);
                }
                MastServices();
                BoosterInterface();
                Drum(48,5.9f,5.9f,.26f,.81f,Iron,41);
                Drum(48,5.46f,5.46f,.8f,.87f,Steel,41);
                // Six splayed support legs. Individual annular segments leave the exhaust bore open.
                for(int i=0;i<6;i++){
                    float a=i*Mathf.PI/3;
                    Beam(Polar(10,0,a),Polar(7.9f,12,a),1.58f,Concrete,43,28);
                }
                // Original six-legged ring, with twenty hold-down and engine-start stations.
                for(int i=0;i<20;i++){
                    float a=i*Mathf.PI/10;
                    for(int j=0;j<4;j++){
                        float t=a+j*Mathf.PI/40,u=t+Mathf.PI/40;
                        Lip(t,u,9.54f,11,9.54f,14.16f,i%4==0?0xa6a095:0xb8b3a6);
                        Lip(t,u,9.54f,14.16f,9.22f,14.5f,0xe1d9c9);
                        Lip(t,u,9.22f,14.5f,4.95f,14.5f,Frame);
                        Lip(t,u,4.95f,14.5f,4.95f,11,Iron);
                        Lip(t,u,4.95f,11,9.54f,11,Iron);
                    }
                    var foot=Polar(5.61f,0,a);
                    Box(1.22f,1.12f,14.5f,15.12f,Iron,41,foot.x,foot.z,a);
                    Box(1.07f,.79f,15.12f,15.4f,Brace,41,foot.x-.07f*Mathf.Cos(a),foot.z-.07f*Mathf.Sin(a),a);
                    for(int j=0;j<2;j++){
                        float t=a+j*Mathf.PI/20,u=t+Mathf.PI/20;
                        Beam(Polar(8.76f,10.1f,t),Polar(8.76f,10.1f,u),.38f,Frame,41,6);
                    }
                }
                return m;
            }
            // Low-gain, power-dependent spill on the beams nearest the floodlights.
            void Wash(Vector3 a,Vector3 b,float radius,int colour,byte level){
                int first=m.V.Count;
                Beam(a,b,radius,colour,5,4);
                for(int i=first;i<m.V.Count;i++)m.SetLamp(i,level);
            }
            const int Column=0x909392,Brace=0xa7acac,Tube=0x33383c,Joint=0x252b30;
            void MastServices(){
                // Feet, deck edges, insulated downcomers and guide strips remain at long range.
                for(int s=-1;s<=1;s+=2){
                    Box(.56f,.42f,2,141,Steel,41,s*8,-22.073f);
                    Box(.38f,.46f,4,142,Tube,41,s*3.1f,-23);
                    for(int k=-1;k<=1;k+=2){
                        Box(2.54f,2.54f,3,5.5f,Frame,41,s*8,-31+k*8);
                        Box(2.16f,2.16f,140.7f,142,Steel,41,s*8,-31+k*8);
                    }
                    Box(.39f,.4f,144,144.43f,Iron,41,s*8,-39);
                    Box(.26f,.27f,144.43f,144.75f,0xff3c20,5,s*8,-39);
                }
                for(int i=0;i<6;i++){
                    float r=i%2==0?.49f:.23f,z=-37+2*i;
                    Beam(V(9.3f,1,z),V(9.3f,135,z),r,i%2==0?0xcdc9bd:Steel,41,8);
                    Beam(V(9.3f,135,z),V(6,135,z),r,Frame,41,6);
                }
                for(int i=0;i<9;i++){
                    float y=4+i*15.5f;
                    Box(10.25f,14,y,y+.31f,Steel,41,1.875f,-31);
                    Box(2.46f,2.5f,y+.31f,y+2.8f,Frame,41,4.6f,-35);
                    Box(2.23f,.14f,y+.46f,y+2.56f,Iron,41,4.6f,-33.75f);
                    Box(.84f,.22f,y+2.13f,y+2.35f,0xffcc92,5,4.6f,-33.6f);
                    Box(13.95f,.4f,y,y+.37f,Column,41,0,-24.2f);
                    for(int s=-1;s<=1;s+=2){
                        float x=6.35f*s;
                        Box(1.18f,.61f,y+.3f,y+.81f,Iron,41,x,-24.15f);
                        if(i==8 || i==5){
                            Box(2.31f,.8f,y+1.53f,y+2.54f,Joint,41,x,-24.1f);
                            for(int k=-1;k<=1;k++)
                                Box(.59f,.2f,y+1.67f,y+2.42f,0xd5e8ff,5,x+k*.73f,-23.64f);
                            Box(.19f,.32f,y+.81f,y+1.61f,Iron,41,x,-24.1f);
                        }
                        Box(.98f,.12f,y+.46f,y+.72f,0xffead1,5,x,-23.81f);
                        Box(1.27f,1.34f,y,y+.31f,Frame,41,s*7.06f,-32);
                        Box(.21f,1.05f,y+.04f,y+.24f,0xffe3b4,5,s*7.75f,-32);
                    }
                }
                Beam(V(7,144,-38),V(7,151,-38),.15f,Steel);
                Drum(8,.18f,.18f,151,151.38f,0xff3c20,5,7,-38);
                for(int k=-1;k<=1;k+=2){
                    Box(1.08f,14.48f,143.2f,144.42f,Tube,41,7*k,-30.76f);
                    Box(6.3f,1.03f,141.51f,142.27f,Iron,41,6.4f*k,-22.12f);
                    Box(1.3f,.18f,141.62f,142.04f,0xffeed3,5,k*6.4f,-21.55f);
                }
            }
            void Lip(float a,float b,float r,float y,float end,float h,int colour){
                Quad(Polar(r,y,b),Polar(r,y,a),Polar(end,h,a),Polar(end,h,b),colour,41);
            }
            void MastDetails(){
                // Splices at the module joints and a separate cable tray behind the falls.
                for(int s=-1;s<=1;s+=2){
                    for(int i=1;i<9;i++){
                        float y=3+15.5f*i;
                        for(int k=-1;k<=1;k+=2){
                            Box(2.02f,2.02f,y-.51f,y+.51f,Brace,41,s*8,-31+k*8);
                            Box(2.1f,2.1f,y-.14f,y+.14f,Frame,41,s*8,-31+k*8);
                        }
                        Box(1,.45f,y+.74f,y+1.15f,Frame,41,s*3.1f,-22.9f);
                        Box(.96f,1.53f,y-.63f,y+.63f,Brace,41,s*8,-30.97f);
                    }
                    for(int i=0;i<3;i++)Box(.09f,.13f,4,142,Iron,41,s*(2.84f+i*.26f),-22.74f);
                    for(int i=0;i<9;i++){
                        float y=4.32f+15.5f*i;
                        Box(.09f,13.6f,y+.94f,y+1.02f,Frame,41,s*6.96f,-31);
                        for(int j=0;j<=6;j++)
                            Box(.08f,.08f,y,y+1,Frame,41,s*6.96f,-37.7f+j*2.24f);
                        // The ladder and stair headwell remain open on the back edge.
                        Box(.46f,1.15f,y+1.17f,y+1.59f,Joint,41,s*6.91f,-32);
                        Box(.48f,.92f,y+1.22f,y+1.52f,0xffebc8,5,s*7.17f,-32);
                    }
                    for(int j=0;j<=8;j++){
                        Box(.085f,.085f,144,145.11f,Frame,41,s*8.92f,-39.58f+j*1.91f);
                        Box(.085f,.085f,144,145.11f,Frame,41,s*j*1.11f,-39.58f);
                    }
                    Box(.087f,15.42f,145.04f,145.12f,Frame,41,s*8.92f,-31.96f);
                    Box(.09f,15.42f,144.54f,144.62f,Frame,41,s*8.92f,-31.96f);
                    Box(1.14f,7.87f,146,146.6f,Column,41,s*3,-31);
                    for(int j=0;j<8;j++)
                        Box(.79f,.074f,146.56f,146.74f,Frame,41,s*3,-34.38f+j*.96f);
                    for(int j=0;j<4;j++)
                        Box(8.73f,.11f,144.31f+j*.4f,144.48f+j*.4f,Column,41,0,-31+5.5f*s);
                }
                Box(17.84f,.09f,145.04f,145.12f,Frame,41,0,-39.58f);
                Box(17.84f,.09f,144.54f,144.62f,Frame,41,0,-39.58f);
                for(int k=0;k<4;k++){
                    float x=(k<2?4:8.3f),z=(k%2==0?-34:-39);
                    Beam(V(7,149.7f,-38),V(x,144.05f,z),.042f,Frame,41,4);
                }
            }
            void TableDetails(){
                // The shield is faceted and continuous. The galleries, hangers and paired
                // headers are exposed below its lip. No clamp protrudes into the bore.
                for(int i=0;i<20;i++){
                    float a=i*Mathf.PI/10;
                    var seam=Polar(9.55f,0,a);var box=Polar(9.18f,0,a);
                    Box(.072f,.078f,11,14.22f,Column,41,seam.x,seam.z,a);
                    Loft(Rect(.66f,.61f,10.47f,box.x,box.z,a),Rect(.83f,.83f,11.03f,box.x,box.z,a),Brace,41);
                    for(int k=0;k<2;k++){
                        float t=a+k*Mathf.PI/20,u=t+Mathf.PI/20;
                        Beam(Polar(8.76f,9.29f,t),Polar(8.76f,9.29f,u),.33f,Brace,41,7);
                        Beam(Polar(9.33f,10.69f,t),Polar(9.33f,10.69f,u),.105f,Tube,41,5);
                    }
                    Beam(Polar(9.19f,9.03f,a),Polar(9.19f,10.64f,a),.084f,Joint,41,5);
                    Beam(Polar(8.56f,8.9f,a),Polar(9.19f,9.03f,a),.082f,Joint,41,5);
                    Beam(Polar(5.94f,14.86f,a),Polar(7.43f,14.86f,a),.22f,Steel,41,8);
                    Beam(Polar(6.57f,14.86f,a),Polar(7.56f,14.86f,a),.32f,Tube,41,8);
                    var ram=Polar(7.66f,0,a);
                    Box(.38f,.84f,14.5f,15.26f,Iron,41,ram.x,ram.z,a);
                    var head=Polar(5.58f,0,a);
                    Box(.53f,.45f,15.04f,15.35f,Joint,41,head.x+.51f*Mathf.Cos(a),head.z+.51f*Mathf.Sin(a),a);
                    if(i%5==1){
                        var p=Polar(9.58f,0,a);
                        Box(.15f,1.07f,11.24f,13.93f,Frame,41,p.x,p.z,a);
                        var q=Polar(9.65f,0,a);
                        Box(.12f,.91f,11.38f,13.78f,0xb8b0a3,41,q.x,q.z,a);
                    }
                }
                for(int i=0;i<6;i++){
                    float a=i*Mathf.PI/3;
                    var lo=Polar(10,.27f,a);var hi=Polar(7.9f,12,a);
                    Drum(16,1.94f,1.75f,.24f,.94f,0x706b60,43,lo.x,lo.z);
                    Beam(Vector3.Lerp(lo,hi,.67f),Vector3.Lerp(lo,hi,.91f),1.62f,0x696459,41,20);
                    for(int s=-1;s<=1;s+=2){
                        float b=a+s*.194f;
                        Beam(Polar(8.78f,9.27f,b),Polar(8.79f,8.29f,b),.23f,Frame,41,6);
                        Beam(Polar(8.79f,8.29f,b),Polar(7.86f,8.29f,a),.23f,Frame,41,6);
                    }
                    var p=Polar(9.2f,0,a+.42f);
                    Box(.62f,1.29f,10.28f,10.55f,Iron,41,p.x,p.z,a+.42f);
                    Box(.53f,1.1f,10.19f,10.32f,0xffeed3,5,p.x,p.z,a+.42f);
                }
                // Protected access to the equipment gallery from the rear apron.
                for(int k=0;k<3;k++){
                    float y=.24f+k*3.42f,x=-12.58f-k%2*1.27f,z=k%2==0?-2.4f:2.4f,sign=k%2==0?1:-1;
                    for(int s=-1;s<=1;s+=2){
                        float w=x+s*.57f;
                        Beam(V(w,y,z),V(w,y+3.42f,-z),.103f,Tube,41,4);
                        Beam(V(w,y+1,z),V(w,y+4.42f,-z),.056f,Steel,41,4);
                        for(int j=0;j<=3;j++){
                            var p=V(w,y+j*1.14f,z+j*1.6f*sign);
                            Beam(p,p+Vector3.up,.047f,Frame,41,4);
                        }
                    }
                    for(int j=0;j<18;j++){
                        float h=y+.19f*(j+1),d=z+sign*j*4.8f/18;
                        var p=V(x-.59f*sign,h,d);var q=V(x+.59f*sign,h,d);var step=V(0,0,sign*4.8f/18);
                        Quad(p,p+step,q+step,q,Frame,41);
                        Quad(p,q,q-Vector3.up*.19f,p-Vector3.up*.19f,Tube,41);
                    }
                    Box(2.54f,1.24f,y+3.28f,y+3.42f,Iron,41,-13.21f,-z+sign*.61f);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<3;j++){
                        float low=.28f+j*3.42f;
                        Beam(V(-14.3f,low,s*3.44f),V(-12.05f,low+3.32f,s*3.44f),.072f,Brace,41,4);
                        Beam(V(-14.3f,low+3.32f,s*3.44f),V(-12.05f,low,s*3.44f),.072f,Brace,41,4);
                        Box(2.47f,.09f,low+3.36f,low+3.48f,Frame,41,-13.21f,s*3.44f);
                    }
                    Box(.18f,.18f,.24f,10.54f,Frame,41,-14.31f,s*3.44f);
                    Box(.18f,.18f,.24f,10.54f,Frame,41,-12.04f,s*3.44f);
                }
                Box(3.4f,1.11f,10.36f,10.5f,Frame,41,-10.355f,3.02f);
                for(int s=-1;s<=1;s+=2){
                    Box(3.12f,.08f,11.39f,11.48f,Column,41,-10.52f,3.02f+s*.51f);
                    for(int j=0;j<4;j++)Box(.08f,.08f,10.45f,11.4f,Frame,41,-12.05f+j,3.02f+s*.51f);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=2.43f*s;
                    Beam(V(x,15.66f,-11.35f),V(x,18.15f,-9.82f),.106f,Brace,41,6);
                    Beam(V(x,5.82f,-10.84f),V(x,10.37f,-10.84f),.52f,Tube,41,8);
                    Box(.57f,.47f,10.24f,10.47f,0xffe6c3,5,x,-11.18f);
                }
                Box(2.47f,.24f,13.19f,15.65f,Tube,41,0,-11.32f);
                for(int j=0;j<6;j++)Box(2.26f,.12f,13.36f+j*.36f,13.49f+j*.36f,Frame,41,0,-11.47f);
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
                TableDetails();
                for(int j=0;j<24;j++){
                    float a=j*Mathf.PI/12,b=(j+1)*Mathf.PI/12;
                    Beam(Polar(6.2f,.95f,a),Polar(6.2f,.95f,b),.32f,Frame,41,6);
                    Beam(Polar(1.8f,.885f,a),Polar(5.44f,.885f,a),.026f,Iron,41,4);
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
                    Box(3.75f,2.68f,y,y+.31f,Steel,41,-5.125f,-25.34f);
                    Box(3.75f,1.7f,y,y+.31f,Steel,41,-5.125f,-37.15f);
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
                MastDetails();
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
                Box(2.5f,24,-.38f,0,Frame,41,0,12);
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
                    Box(18,1.5f,s*3.56f-.44f,s*3.56f+.44f,Tube,41,0,.15f);
                    for(int i=0;i<4;i++){
                        float x=-8+i*4;
                        Beam(V(x,-3.25f,s*.56f+.21f),V(x+4,3.25f,s*.56f+.21f),.32f,Frame,41,4);
                        Beam(V(x,3.25f,s*.56f+.21f),V(x+4,-3.25f,s*.56f+.21f),.23f,Steel,41,4);
                    }
                    Beam(V(0,-1.47f,s*.54f+.27f),V(s*4,-1.47f,s*.54f+.27f),.44f,Iron,41,14);
                    Beam(V(s*3.84f,-1.47f,s*.54f+.27f),V(s*6,-1.47f,s*.54f+.27f),.23f,Steel,41,12);
                    for(int i=-1;i<=1;i++){
                        float y=i*3.68f;
                        Beam(V(s*7.7f,y,.02f),V(s*9.26f,y,.02f),.87f,Frame,41,16);
                        Beam(V(s*9.27f,y,.02f),V(s*9.41f,y,.02f),.47f,Ochre,42,14);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Box(2.1f,1.76f,-5,5,Joint,41,s*8,.14f);
                    Box(1.51f,1.49f,-12.98f,-3.97f,Tube,41,s*6,.11f);
                    Beam(V(s*8,-4,0),V(s*6,-12.5f,.18f),.42f,Tube,41,8);
                    Drum(16,.94f,.94f,-13.25f,-12.47f,Frame,41,s*6,.17f);
                    Drum(24,1.02f,1.02f,-2.6f,2.6f,Frame,41,s*6);
                }
                return m;
            }
            public Batch Arm(){
                // The laminated rails sit on tubular chords. A deep, moving knee
                // carries the root back to the lower hinge on the same carriage.
                for(int s=-1;s<=1;s+=2){
                    float x=s*.92f;
                    Beam(V(x,1.92f,.17f),V(x,1.92f,35),.31f,Tube,41,8);
                    Beam(V(x,-1.82f,.31f),V(x,-1.82f,34.6f),.29f,Tube,41,8);
                    Beam(V(x,1.94f,35),V(x,-1.82f,34.6f),.25f,Tube,41,8);
                    Beam(V(s*.53f,-12.83f,.38f),V(x,-1.82f,11.96f),.38f,Tube,41,8);
                    Beam(V(s*.53f,-12.83f,.38f),V(x,1.93f,3.6f),.32f,Tube,41,8);
                    Beam(V(s*.53f,-12.83f,.38f),V(x,-1.83f,.83f),.27f,Joint,41,6);
                    Beam(V(s*.61f,-9.33f,1.16f),V(x,-1.82f,4.6f),.135f,Steel,41,6);
                    Beam(V(s*.61f,-9.33f,1.16f),V(s*.79f,-4.5f,3.51f),.245f,Iron,41,8);
                    for(int j=0;j<10;j++){
                        float y=(j%2==0?-1:1)*1.84f;
                        Beam(V(x,y,j*3.47f),V(x,-y,(j+1)*3.47f),.21f,Tube,41,6);
                        if(j%2==1)Beam(V(x,-1.83f,j*3.47f),V(x,1.88f,j*3.47f),.155f,Joint,41,5);
                        if(s>0)Beam(V(-x,1.85f,j*3.47f),V(x,1.85f,j*3.47f),.15f,Frame,41,4);
                    }
                    // Bundled lines rise with the lower struts, then follow the top tubes.
                    Beam(V(s*.82f,-11.82f,.66f),V(s*1.2f,1.59f,3.66f),.072f,0x995132,41,5);
                    Beam(V(s*1.2f,1.59f,3.66f),V(s*1.2f,1.59f,33.95f),.072f,0x995132,41,5);
                    for(int j=0;j<6;j++){
                        float z=4+j*5.8f;
                        Beam(V(s*1.2f,1.59f,z),V(x,1.93f,z),.083f,Frame,41,4);
                    }
                    Beam(V(x,1.92f,34.93f),V(x,2.32f,35.38f),.104f,Steel,41,5);
                    Box(.25f,.29f,1.91f,2.18f,0xffbd59,5,x,35.13f);
                    Beam(V(x,1.92f,34.99f),V(x,1.92f,35.04f),.32f,Frame,41,8);
                    Box(.44f,.14f,1.67f,2.12f,Iron,41,x,35.05f);
                }
                for(int j=0;j<3;j++){
                    float y=-10.4f+3.3f*j,z=.89f+.73f*j;
                    Beam(V(-.76f,y,z),V(.76f,y,z),.17f,Tube,41,5);
                }
                for(int j=0;j<4;j++){
                    float z=12+j*6;
                    Beam(V(-1.14f,-1.74f,z),V(1.14f,-1.74f,z),.15f,Joint,41,6);
                }
                Box(2.2f,32,2.16f,2.39f,Iron,41,0,18);
                for(int i=0;i<8;i++){
                    float z=14+i*2;
                    Box(1.84f,1.91f,2.39f,2.64f,0x867350,41,0,z);
                    Box(1.55f,1.85f,2.64f,Rail,Joint,41,0,z);
                    for(int side=-1;side<=1;side+=2)
                        Beam(V(0,-1.68f,z),V(side*.91f,2.26f,z),.12f,Frame,41,5);
                }
                Beam(V(-.92f,-1.82f,34.6f),V(.92f,-1.82f,34.6f),.26f,Tube,41,8);
                Beam(V(-.92f,1.92f,35),V(.92f,1.92f,35),.23f,Tube,41,8);

                ArmRigging();
                return m;
            }
        }
    }
}
