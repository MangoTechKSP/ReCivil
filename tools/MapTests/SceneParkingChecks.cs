#if MAP_SCENERY_OFFLINE
using System;
using System.Collections.Generic;

namespace ReCivil.MapTests {
    // Compile the shipping park, update and release paths with a moving
    // world origin. No native scene objects or assets are needed.
    public static class SceneParkingChecks {
        static void Check(bool yes,string note){if(!yes)throw new Exception(note);}
        static int rebases,shows,hides,releases;
        static class Time { public static float realtimeSinceStartup=>10; }
        static class Debug { public static void LogWarning(string message){throw new Exception(message);} }
        static class VegetationBridge { public struct Site { public bool Same(Site site)=>true; } }
        class Handle { public static implicit operator bool(Handle h)=>h!=null; }
        class GameObject:Handle {
            public bool activeSelf=true;
            public int layer;
            public bool placed,masked;
            public GameObject(params object[] args){}
            public GameObject transform=>this;
            public T GetComponent<T>() where T:new()=>new T();
            public void SetPositionAndRotation(Vector3 p,Quaternion q){placed=true;rebases++;}
            public void SetActive(bool on){
                Check(on!=activeSelf,"Redundant activation");
                if(on){Check(placed,"Restored before rebase");shows++;}
                else{placed=false;hides++;}
                activeSelf=on;
            }
        }
        struct Vector3 {
            public Vector3 normalized=>this;
            public static Vector3 operator -(Vector3 a,Vector3 b)=>default;
        }
        struct Quaternion { public static Quaternion LookRotation(Vector3 n,Vector3 u)=>default; }
        class CelestialBody:Handle {
            public Vector3 GetSurfaceNVector(double lat,double lon)=>default;
            public Vector3 GetWorldSurfacePosition(double lat,double lon,double height)=>default;
        }
        class Material:Handle {}
        static readonly Material material=new Material();
        static readonly CelestialBody body=new CelestialBody();
        static class Area {
            public static void ShowSurface(GameObject root,bool show,ref bool hidden){
                if(hidden!=show)return;
                root.masked=hidden=!show;
            }
        }
        class Pads {
            sealed class Plot { public string Id=>"Pad"; }
            sealed class Site {
                public GameObject Root=new GameObject();
                public bool MapHidden,MapMasked,Arm,Requested,Close,Busy;
                public float Ground,Low,Rails,Retry,Distance;
                public Site Contact=>this;
                public Site ArmContact=>this;
                public Site Grade=>this;
                public bool Ready=>true;
                public float Level=>0;
                public float Lowest=>0;
                public void Release(){Check(!Root.activeSelf,"Eviction made a hidden pad visible");releases++;}
            }
            class Job { public Site Site; }
            readonly Dictionary<Plot,Site> showing=new Dictionary<Plot,Site>();
            bool parked,airports,wasLite,following;
            float refresh;
            double lastLat,lastLon;
            int scans,publications;
            Job pending;
            VegetationBridge.Site previous;
            void Scan(double lat,double lon,bool lite,VegetationBridge.Site k,float p){
                scans++;
                if(lon==12)Dispose();
            }
            void Publish(CelestialBody b,Material m,float time){publications++;}
            void Position(CelestialBody b,Plot p,Site s)=>s.Root.SetPositionAndRotation(default,default);
            float TrackOffset(Plot p,Site s)=>0;
            void AnimateArm(Plot p,Site s){}
            bool AdvanceGrade(CelestialBody b,Plot p,Site s,ref int n)=>throw new Exception("Repeated grade");
            void Begin(Plot p,Site s)=>throw new Exception("Repeated upload");
            /* PADS */
            public void VerifyContacts(){
                var first=new Site();
                var off=new Site();off.Root.activeSelf=false;
                showing.Add(new Plot(),first);
                showing.Add(new Plot(),off);
                for(int i=0;i<600;i++)Park(body);
                Check(first.Root.masked && first.Root.activeSelf && rebases==600 && !off.Root.activeSelf,
                    "Lost active pad contact or moved a disabled root");
                for(int i=0;i<600;i++)Park();
                Check(!first.Root.activeSelf && rebases==600,"Suspended contact still ticking");
                Park(body);
                Check(first.Root.activeSelf && first.Root.masked && rebases==601 && publications==0 && scans==0,
                    "Reacquired contact before positioning, or rebuilt a hidden pad");
                Tick(body,material,0,0,true,false,default,false);
                Check(first.Root.activeSelf && !first.Root.masked && !off.Root.activeSelf,"Masked pad after wake");
            }
            public void Verify(){
                var first=new Site();
                showing.Add(new Plot(),first);
                for(int i=0;i<23;i++)showing.Add(new Plot(),new Site());
                var inactive=new Site();inactive.Root.activeSelf=false;showing.Add(new Plot(),inactive);
                refresh=20;pending=new Job{Site=first};
                for(int i=0;i<600;i++)Park();
                Check(hides==24 && !first.Root.activeSelf && pending!=null && scans==0 && releases==0,"Pad parking");
                Tick(body,material,0,0,true,false,default,false);
                Check(scans==1 && publications==1 && shows==24 && !inactive.Root.activeSelf && first.Root.activeSelf,"Pad wake");
                Park();Tick(body,material,0,12,true,false,default,false);
                Check(scans==2 && releases==25 && shows==24 && pending==null,"Pad switch");
                showing.Add(new Plot(),new Site());
                Park();Tick(body,material,0,0,false,false,default,false);
                Check(releases==26 && !parked && showing.Count==0,"Pad deactivation");
            }
        }
        class Wall {
            static class GreatWall { public static bool InRegion(double lat,double lon)=>lat==40; }
            class MeshFilter { public object sharedMesh; }
            class MeshRenderer { public Material sharedMaterial;public ShadowCastingMode shadowCastingMode; }
            enum ShadowCastingMode {On,Off}
            class Section {
                public double Lat=>40;
                public double Lon=>116;
                public Section MeshData(bool near)=>throw new Exception("Repeated wall build");
                public object Upload(string id)=>throw new Exception("Repeated wall upload");
            }
            class Piece {
                public GameObject Root=new GameObject();
                public object Mesh;
                public bool MapHidden,Near=true;
                public void Release(){Check(!Root.activeSelf,"Wall visibility on eviction");releases++;}
            }
            class Candidate {public Section Section;public float Distance2=>100;}
            readonly Dictionary<Section,Piece> visible=new Dictionary<Section,Piece>();
            readonly List<Candidate> targets=new List<Candidate>();
            readonly List<object> selected=new List<object>(),remove=new List<object>();
            readonly object all=new object();
            bool parked,wasLite;
            double lastLat=40,lastLon=116;
            float refresh=20;
            int scans;
            void Select(double lat,double lon,bool lite){scans++;}
            bool Sample(Section s,CelestialBody earth,int budget)=>throw new Exception("Repeated terrain sample");
            /* WALL */
            public void Verify(){
                for(int i=0;i<72;i++){
                    var s=new Section();visible.Add(s,new Piece());
                    targets.Add(new Candidate{Section=s});
                }
                for(int i=0;i<600;i++)Park();
                Check(hides==72 && scans==0 && releases==0 && rebases==0,"Wall parking");
                Tick(body,material,40,116,true,false);
                Check(scans==1 && shows==72 && rebases==72 && releases==0,"Wall wake");
                Park();Tick(body,material,0,0,true,false);
                Check(releases==72 && visible.Count==0 && shows==72 && !parked,"Wall departure");
            }
        }
        public static void Run(){
            new Pads().Verify();
            rebases=shows=hides=releases=0;
            new Pads().VerifyContacts();
            rebases=shows=hides=releases=0;
            new Wall().Verify();
            Console.WriteLine("PASS 24 pads and 72 wall sections, 600 parked frames, wake without rebuild, location switch and shutdown");
        }
    }
}
#endif
