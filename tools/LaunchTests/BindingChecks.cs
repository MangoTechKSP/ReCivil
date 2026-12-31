using System;
using System.Reflection;

// Test doubles for the optional assembly scan. The tests call the same Bind,
// Unbind, CameraBusy and surface query code that runs in the flight scene.
public sealed class Vessel {
    public static implicit operator bool(Vessel v)=>v!=null;
}

public static class ReVehiclesGateApi {
    public static float Span=35.8f;
    public static bool Offline,NumberFirst;
    public static bool TryGetEnvelope(Vessel vessel,out string name,out float length,out float span,out float height){
        if(Offline)throw new InvalidOperationException();
        name="MAX 9";length=42.16f;span=Span;height=13.1f;
        return true;
    }
    public static bool TryGetDoor(Vessel vessel,string id,out UnityEngine.Vector3 point,out UnityEngine.Vector3 normal){
        if(Offline)throw new InvalidOperationException();
        point=new UnityEngine.Vector3(1,2,3);normal=new UnityEngine.Vector3(-2,0,0);
        if(NumberFirst)return id=="1L";
        if(id=="R1")normal=default;
        return id=="L1" || id=="R1";
    }
}
namespace UnityEngine {
    public struct Vector3 {
        public float x,y,z;
        public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public float sqrMagnitude=>x*x+y*y+z*z;
        public Vector3 normalized {
            get{
                float length=(float)Math.Sqrt(sqrMagnitude);
                return new Vector3(x/length,y/length,z/length);
            }
        }
    }
    public sealed class Collider {
        public bool enabled=true,isTrigger;
        public readonly GameObject gameObject=new GameObject();
        public static implicit operator bool(Collider c)=>c!=null;
    }
    public sealed class GameObject { public bool activeInHierarchy=true; }
    public static class Debug { public static void LogWarning(string message){} }
}

namespace ReCam {
    public static class CameraApi {
        public static bool Busy;
        public static bool PositionBusy()=>Busy;
    }
}

namespace ReVehicles {
    public static class ReVehiclesBridge {
        public static bool Available {get;set;}
        public static bool CabinActive {get;set;}
    }
}

namespace ReCivil {
    using UnityEngine;
    using ReVehicles;
    using ReCam;
    static class AssemblyLoader {
        internal sealed class Loaded {
            internal string name;
            internal Assembly assembly;
            internal Loaded(string name,Assembly assembly){this.name=name;this.assembly=assembly;}
        }
        internal static Loaded[] loadedAssemblies=Array.Empty<Loaded>();
    }
    static class LegacyReCam {
        public static bool Installed;
        public static void Install(){Installed=true;}
        public static bool Busy()=>Installed;
        public static void Uninstall(){Installed=false;}
    }
    sealed class Flight {
        public static implicit operator bool(Flight f)=>f!=null;
        public bool isActiveAndEnabled=true;
        public int SurfaceQueries;
        public int PreviewQueries;
        public bool ApronPreview(string airport,out double latitude,out double longitude,out double heading,out int radius){
            PreviewQueries++;
            latitude=longitude=heading=0;radius=0;
            if(airport!="WIOK")return false;
            latitude=-8.5;longitude=140.4;heading=179.5;radius=33;
            return true;
        }
        public bool OpenLaunchSites(string query=null,bool pad=false)=>true;
        public bool OpenPosition()=>true;
        public bool HidePosition()=>true;
        public bool ShowingPosition=>false;
        public Runway AirfieldSurface(Collider collider,out bool taxiway){
            SurfaceQueries++;
            taxiway=true;
            return new Runway{Code="KSFO",Low="10L",High="28R"};
        }
    }
    static class BindingChecks {
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        static void CheckAircraft(AircraftGeometry geometry){
            var jet=new Vessel();
            Check(geometry!=null && !geometry.TryEnvelope(null,out _),"Missing vessel");
            Check(geometry.TryEnvelope(jet,out var e) && e.Known && e.Variant=="MAX 9" &&
                e.Length==42.16f && e.Span==35.8f && e.Height==13.1f,"Aircraft dimensions");
            var jumbo=new AircraftGeometry.Envelope("747-400",70.67f,64.92f,19.51f);
            Check(!e.Exceeds(33) && jumbo.Exceeds(33) && !jumbo.Exceeds(55),"Apron size check");
            Check(!jumbo.Exceeds(0) && new AircraftGeometry.Envelope("Tall",20,15,24).Exceeds(55),"Height and unknown radius");
            Check(!new AircraftGeometry.Envelope("Limit",24,32,10).Exceeds(23),"Inclusive margin");
            foreach(float width in new[]{0,-2,float.NaN,float.PositiveInfinity}){
                ReVehiclesGateApi.Span=width;
                Check(!geometry.TryEnvelope(jet,out e) && !e.Known,"Invalid span");
            }
            ReVehiclesGateApi.Span=35.8f;
            Check(geometry.TryDoor(jet,"L1",out var p,out var n) && p.y==2 && n.x==-1,"Left door");
            foreach(string id in new[]{"R1","L9","",null})
                Check(!geometry.TryDoor(jet,id,out p,out n) && p.sqrMagnitude==0 && n.sqrMagnitude==0,"Invalid door");
            // Airbus and 747 use 1L. The 737 uses L1. Never guess aliases.
            Check(!geometry.TryDoor(jet,"1L",out p,out n),"737 accepted a different door ID");
            ReVehiclesGateApi.NumberFirst=true;
            Check(!geometry.TryDoor(jet,"L1",out p,out n) && p.sqrMagnitude==0 && n.sqrMagnitude==0 &&
                geometry.TryDoor(jet,"1L",out p,out n) && p.y==2 && n.x==-1,"Number-first door handoff");
            ReVehiclesGateApi.NumberFirst=false;
            ReVehiclesGateApi.Offline=true;
            Check(!geometry.TryEnvelope(jet,out e) && !geometry.TryDoor(jet,"L1",out p,out n),"Provider exception");
            ReVehiclesGateApi.Offline=false;
            var unsupported=new AircraftGeometry(typeof(string));
            Check(!unsupported.TryEnvelope(jet,out _) && !unsupported.TryDoor(jet,"R1",out _,out _),"Missing API");
        }
        internal static void Run(){
            var current=new Flight();
            var plugin=typeof(BindingChecks).Assembly;
            var camera=new AssemblyLoader.Loaded("ReCam",plugin);
            var legacy=new AssemblyLoader.Loaded("ReCam",typeof(string).Assembly);
            var vehicle=new AssemblyLoader.Loaded("ReVehicles",plugin);
            foreach(var cam in new[]{camera,legacy}){
                foreach(bool first in new[]{true,false}){
                    AssemblyLoader.loadedAssemblies=first?new[]{cam,vehicle}:new[]{vehicle,cam};
                    ReVehiclesBridge.Available=true;
                    ReVehiclesBridge.CabinActive=true;
                    CameraApi.Busy=false;
                    PositionApi.Bind(current);
                    CheckAircraft(PositionApi.Aircraft);
                    Check(PositionApi.CabinActive && PositionApi.CameraBusy(),"Cabin owner skipped");
                    PositionApi.Unbind(new Flight());
                    Check(PositionApi.CabinActive,"Foreign teardown removed owner");
                    ReVehiclesBridge.CabinActive=false;
                    Check(!PositionApi.CabinActive && PositionApi.CameraBusy()==(cam==legacy),"Camera state after leaving cabin");
                    CameraApi.Busy=true;
                    Check(PositionApi.CameraBusy(),"ReCam owner skipped");
                    PositionApi.Unbind(current);
                    Check(PositionApi.Aircraft==null && !PositionApi.CameraBusy()&&!LegacyReCam.Installed,"Leaked owner after teardown");
                }
            }
            var surface=new Collider();
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Unbound surface");
            AssemblyLoader.loadedAssemblies=Array.Empty<AssemblyLoader.Loaded>();
            PositionApi.Bind(current);
            Check(!PositionApi.CameraBusy(),"Stale owner on next flight");
            Check(PositionApi.TryGetApronPreview("WIOK",out var lat,out var lon,out var hdg,out var radius) &&
                lat==-8.5 && lon==140.4 && hdg==179.5 && radius==33,"Apron preview output order");
            Check(!PositionApi.TryGetApronPreview(null,out lat,out lon,out hdg,out radius) &&
                lat==0 && lon==0 && hdg==0 && radius==0 && current.PreviewQueries==1,"Invalid preview request");
            Check(!PositionApi.TryGetApronPreview("none",out lat,out lon,out hdg,out radius) &&
                lat==0 && lon==0 && hdg==0 && radius==0 && current.PreviewQueries==2,"Unknown airport");
            Check(PositionApi.TryGetAirfieldSurface(surface,out var name,out var low,out var high,out var taxi)
                && name=="KSFO" && low=="10L" && high=="28R" && taxi,"Surface labels");
            current.isActiveAndEnabled=false;
            Check(!PositionApi.TryGetApronPreview("WIOK",out lat,out lon,out hdg,out radius) &&
                lat==0 && lon==0 && hdg==0 && radius==0 && current.PreviewQueries==2,"Disabled preview");
            Check(!PositionApi.TryGetAirfieldSurface(surface,out name,out low,out high,out taxi) &&
                name==null && low==null && high==null && !taxi && current.SurfaceQueries==1,"Disabled flight exposed stale surface");
            current.isActiveAndEnabled=true;
            Check(PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _) && current.SurfaceQueries==2,"Re-enabled flight lost surface");
            surface.isTrigger=true;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out name,out low,out high,out taxi)
                && name==null && low==null && high==null && !taxi,"Trigger labels");
            surface.isTrigger=false;
            surface.enabled=false;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Disabled surface");
            surface.enabled=true;
            surface.gameObject.activeInHierarchy=false;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Inactive surface");
            var replacement=new Flight();
            PositionApi.Bind(replacement);
            PositionApi.Unbind(current);
            surface.gameObject.activeInHierarchy=true;
            Check(PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _) && replacement.SurfaceQueries==1 &&
                current.SurfaceQueries==2,"Old teardown detached the replacement flight");
            PositionApi.Unbind(replacement);
            Check(!PositionApi.TryGetApronPreview("WIOK",out lat,out lon,out hdg,out radius),"Unbound preview");
            Console.WriteLine("PASS both camera load orders, legacy toolbar, aircraft envelopes and doors, teardown and surface queries");
        }
    }
}
