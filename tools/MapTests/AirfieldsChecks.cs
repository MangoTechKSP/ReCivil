// Run AirfieldsChecks.ps1 to insert the production Tick and Dispose methods.
#if AIRFIELDS_OFFLINE
using System;
using System.Collections.Generic;

namespace ReCivil.MapTests {
    public static class AirfieldsChecks {
        public static void Run(){
            var fields=new Airfields();
            fields.Check();
            Console.WriteLine("PASS Airfields map parking, contact changes, craft switch, warp, resume and shutdown");
        }
    }

    internal sealed class Airfields {
        // The stand-ins count requests, including calls that would do no visible work.
        public sealed class CelestialBody {}
        public sealed class Material {}
        sealed class MeshRenderer {}
        sealed class MeshFilter {}
        // Geometry is checked by AirfieldTests. Track which plan is
        // registered before the first visible mesh in map view.
        struct TaxiPlan {
            public readonly int Count;
            public TaxiPlan(float length,float width,int side,bool apron,bool lit,float along=0){
                Count=side==0?0:apron?4:3;
            }
        }
        struct Vector2 {
            public readonly float x,y;
            public Vector2(float x,float y){this.x=x;this.y=y;}
            public static Vector2 operator *(Vector2 a,float b)=>new Vector2(a.x*b,a.y*b);
            public static Vector2 operator +(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y);
            public static Vector2 operator -(Vector2 a,Vector2 b)=>new Vector2(a.x-b.x,a.y-b.y);
        }
        static Vector2 Course(Runway r)=>new Vector2(0,1);
        static bool Intersects(VegetationBridge.Site site,double lat,double lon,Vector2 a,Vector2 b,float width)=>false;
        readonly Dictionary<Runway,int> parallel=new Dictionary<Runway,int>();
        struct Vector3 {
            public readonly float z;
            public Vector3(float x,float y,float z){this.z=z;}
        }
        // AirfieldTests covers layout selection. Feed the measured extensions
        // here to isolate the contact box in a frame with no rendered mesh.
        static class AirfieldArt {
            public enum Layout { Generic, HongKong }
            public static Layout LayoutFor(string code,string low,string high,float length,float width,float a,float b,bool concrete)
                =>code=="VHHH" && low=="07C" && high=="25C" && !concrete?Layout.HongKong:Layout.Generic;
            public static float HongKongPad(string id,float shift)=>596-shift;
        }
        static class Time { public static float unscaledTime; }
        static class TimeWarp {
            public enum Modes { HIGH }
            public static float CurrentRate=1;
            public static Modes WarpMode=>Modes.HIGH;
        }
        public static class VegetationBridge {
            public struct Site {
                public bool Measured=>false;
                public bool Same(Site other)=>true;
            }
        }
        sealed class BoxCollider {
            public bool enabled=true;
            public Vector3 size,center;
        }
        sealed class GameObject {
            public int layer,visibilityCalls;
            public GameObject(string name,params Type[] parts){}
            public T AddComponent<T>() where T:new()=>new T();
        }
        static class Area {
            public static void ShowSurface(GameObject root,bool show,ref bool hidden){
                root.visibilityCalls++;hidden=!show;
            }
        }
        sealed class Runway {
            public string Code,Low="09",High="27";
            public float LowOffset=0,HighOffset=0;
            public bool Concrete=false;
            public bool Primary=>true;
            public bool Lit=>true;
            public float ApronAlong=>0;
            public double Lon=>12;
            public float Width=45;
            public double Length=3000;
            public double Lat;
            public static double Delta(double d)=>d;
            public double Range2(double lat,double lon)=>Math.Pow((lat-Lat)*111195,2)+Math.Pow((lon-12)*109000,2);
        }
        sealed class RunwayIndex {
            public readonly Runway A=new Runway{Code="AAA",Lat=10},B=new Runway{Code="BBB",Lat=11};
            public int Queries;
            public void Query(double lat,double lon,double radius,List<Runway> result){
                Queries++;
                foreach(var r in new[]{A,B})if(r.Range2(lat,lon)<=radius*radius)result.Add(r);
            }
        }
        sealed class TerminalScene {
            public int Scans,Ticks,Hides,Disposals;
            public bool Visible;
            public double LastLat;
            public void Scan(RunwayIndex index,double lat,double lon,bool lite,float precision,VegetationBridge.Site ksc){
                Scans++;LastLat=lat;
            }
            public void Tick(CelestialBody earth,Material material,bool built,bool render){Ticks++;Visible=render;}
            public void Hide(){Hides++;Visible=false;}
            public void Dispose(){Disposals++;}
            public bool Mapped(string code)=>false;
        }
        sealed class ApproachGround { public bool Ready=>true; }
        bool FitApproach(Strip item,CelestialBody body)=>throw new InvalidOperationException("Unexpected terrain read");
        sealed class Strip {
            public ApproachGround Ground=>null;
            public TaxiPlan Plan;
            public Runway Row;
            public GameObject Root;
            public BoxCollider Deck;
            public bool Mesh,Detail,Reversed,MapHidden,TaxiOn,Released;
            public bool Mapped=>false;
            public int Alt,Rebases,TaxiCalls;
            public Strip Contact=>this;
            public bool Registered=true;
            public bool Busy=>false;
            public void Wheels(object state,bool enabled,bool active){
                Deck.enabled=enabled;Taxi(enabled && active);
            }
            public void Taxi(bool enabled){TaxiCalls++;TaxiOn=enabled;}
            public void Rebase(CelestialBody earth){Rebases++;}
            public void Release(){Released=true;}
        }
        readonly List<Strip> live=new List<Strip>();
        readonly List<Runway> nearby=new List<Runway>();
        readonly RunwayIndex index=new RunwayIndex();
        readonly TerminalScene surveyed=new TerminalScene();
        readonly Dictionary<Runway,int> terminals=new Dictionary<Runway,int>();
        VegetationBridge.Site stock;
        float scan;
        double lastLat,lastLon;
        object damage=>null;
        bool parked,terminalsHidden,inactive;
        int models,datums;
        static bool Conflicts(VegetationBridge.Site site,Runway row)=>false;
        static double PudongRange2(Runway r,double lat,double lon)=>r.Range2(lat,lon);
        int Datum(CelestialBody body,Runway r)=>++datums;
        void Model(Strip strip,Material mat,bool detail){models++;strip.Mesh=true;strip.Detail=detail;}

        /* AIRFIELDS_METHODS */

        static void Require(bool condition,string reason){
            if(!condition)throw new InvalidOperationException(reason);
        }
        static bool DeckAt(double altitude,float heightFromTerrain,double latitude=10,bool airDeck=true,bool flight=true){
            var v=(altitude,heightFromTerrain,latitude);
            /* FLIGHT_DECK */
            return localDeck;
        }
        public void Check(){
            // KSP can report -1 for a packed orbit or an unavailable ground ray.
            // Do not mistake a low-altitude ray miss for a reason to drop support.
            Require(!DeckAt(400000,-1) && !DeckAt(24000,0) && !DeckAt(15000,14000),"orbital or high deck");
            Require(DeckAt(23999,-1) && DeckAt(40,-1,84.95) && DeckAt(40,0),"low deck unavailable");
            Require(!DeckAt(40,1,85) && !DeckAt(40,1,airDeck:false) && !DeckAt(40,1,flight:false),"ineligible deck");
            terminals.Add(index.A,1);terminals.Add(index.B,-1);
            var body=new CelestialBody();var mat=new Material();
            Time.unscaledTime=1;
            void Frame(bool render,bool deck,bool contacts=false,double lat=10,bool active=true){
                Time.unscaledTime+=.016f;
                Tick(body,mat,lat,12,active,false,deck,true,default,1,render,contacts);
            }
            Strip Current(Runway r,bool hidden,bool deck){
                Require(live.Count==1 && live[0].Row==r && !live[0].Released,"wrong live runway");
                var s=live[0];
                Require(s.Plan.Count==4,"missing apron plan");
                Require(s.MapHidden==hidden && s.Deck.enabled==deck && s.TaxiOn==deck,"visibility or contact mismatch");
                return s;
            }
            Frame(true,true);
            var a=Current(index.A,false,true);
            Require(a.Deck.size.z==3000 && a.Deck.center.z==0,"generic deck extension");
            Require(a.Mesh && surveyed.Visible && surveyed.Scans==1,"initial flight");
            Frame(false,false);
            Current(index.A,true,false);
            Require(!surveyed.Visible && surveyed.Hides==1,"terminals not hidden on map entry");
            var idle=(index.Queries,surveyed.Scans,surveyed.Ticks,surveyed.Hides,a.Rebases,a.TaxiCalls,a.Root.visibilityCalls,models);
            for(int i=0;i<180;i++)Frame(false,false,lat:11);
            Require(idle==(index.Queries,surveyed.Scans,surveyed.Ticks,surveyed.Hides,a.Rebases,a.TaxiCalls,a.Root.visibilityCalls,models),
                "parked frames queried, rendered or touched strips");
            Frame(true,false,lat:11);
            var b=Current(index.B,false,false);
            Require(a.Released && b.Mesh && surveyed.Visible && surveyed.LastLat==11,"stale runway after map craft change");

            // Wake contacts before the scan timer expires, without enabling runway physics.
            Frame(false,false,lat:11);
            int scans=surveyed.Scans,rebases=b.Rebases,ticks=surveyed.Ticks;
            Frame(false,false,true,11);
            Current(index.B,true,false);
            Require(surveyed.Scans==scans+1 && surveyed.Ticks==ticks+1 && b.Rebases==rebases+1 && !surveyed.Visible,
                "contact-only wake did not refresh hidden facilities");
            Frame(false,false,lat:11);
            Frame(false,false,lat:11);
            Require(b.Rebases==rebases+1 && surveyed.Ticks==ticks+1,"contacts kept updating after disable");

            b.Registered=false;
            for(int i=0;i<120;i++)Frame(false,false,true,11);
            Current(index.B,true,false);
            Require(b.Rebases==rebases+1 && surveyed.Ticks==ticks+121 && !surveyed.Visible,
                "bare strip moved or separate terminal stopped following the map");
            ticks+=120;
            Frame(false,false,lat:11);
            // Keep decks physically current even if terminal work and mesh upload are asleep.
            scans=surveyed.Scans;int builds=models;
            for(int i=0;i<90;i++)Frame(false,true,lat:11);
            Current(index.B,true,true);
            Require(b.Rebases==rebases+91 && surveyed.Scans==scans && surveyed.Ticks==ticks+1 && models==builds,
                "deck-only map work");
            TimeWarp.CurrentRate=10;
            int reads=datums;
            Frame(false,true);
            Require(b.Released && live.Count==0 && datums==reads,"warp created a permanent deck datum");
            TimeWarp.CurrentRate=1;
            index.A.Code="VHHH";index.A.Width=60;index.A.Length=3809.28;
            index.A.Low="07C";index.A.High="25C";index.A.LowOffset=329.47f;index.A.HighOffset=449.75f;
            Frame(false,true);
            var fresh=Current(index.A,true,true);
            Require(Math.Abs(fresh.Deck.size.z-4222.06)<.001 &&
                Math.Abs(fresh.Deck.center.z-(fresh.Reversed?60.14:-60.14))<.001,"centre runway wheel support");
            Require(!fresh.Mesh && models==builds && datums==reads+1,"map should create only the new deck");
            Frame(true,true);
            Require(Current(index.A,false,true)==fresh && fresh.Mesh && models==builds+1 &&
                surveyed.Visible && surveyed.LastLat==10 && surveyed.Scans==scans+1,"resume missed terminal refresh or rebuilt deck");
            Frame(false,false,active:false);
            Frame(false,false,active:false);
            Require(fresh.Released && live.Count==0 && surveyed.Disposals==1,"repeated inactive disposal");
            Frame(true,false);
            Current(index.A,false,false);
        }
    }
}
#endif
