using System;
using System.Reflection;

// Test doubles for the optional assembly scan. The tests call the same Bind,
// Unbind, CameraBusy and surface query code that runs in the flight scene.
namespace UnityEngine {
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
        public bool OpenLaunchSites(string query=null,bool pad=false)=>true;
        public bool OpenPosition()=>true;
        public bool HidePosition()=>true;
        public bool ShowingPosition=>false;
        public Runway AirfieldSurface(Collider collider,out bool taxiway){
            taxiway=true;
            return new Runway{Code="KSFO",Low="10L",High="28R"};
        }
    }
    static class BindingChecks {
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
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
                    Check(PositionApi.CabinActive && PositionApi.CameraBusy(),"Cabin owner skipped");
                    PositionApi.Unbind(new Flight());
                    Check(PositionApi.CabinActive,"Foreign teardown removed owner");
                    ReVehiclesBridge.CabinActive=false;
                    Check(!PositionApi.CabinActive && PositionApi.CameraBusy()==(cam==legacy),"Camera state after leaving cabin");
                    CameraApi.Busy=true;
                    Check(PositionApi.CameraBusy(),"ReCam owner skipped");
                    PositionApi.Unbind(current);
                    Check(!PositionApi.CameraBusy()&&!LegacyReCam.Installed,"Leaked owner after teardown");
                }
            }
            var surface=new Collider();
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Unbound surface");
            AssemblyLoader.loadedAssemblies=Array.Empty<AssemblyLoader.Loaded>();
            PositionApi.Bind(current);
            Check(!PositionApi.CameraBusy(),"Stale owner on next flight");
            Check(PositionApi.TryGetAirfieldSurface(surface,out var name,out var low,out var high,out var taxi)
                && name=="KSFO" && low=="10L" && high=="28R" && taxi,"Surface labels");
            surface.isTrigger=true;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out name,out low,out high,out taxi)
                && name==null && low==null && high==null && !taxi,"Trigger labels");
            surface.isTrigger=false;
            surface.enabled=false;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Disabled surface");
            surface.enabled=true;
            surface.gameObject.activeInHierarchy=false;
            Check(!PositionApi.TryGetAirfieldSurface(surface,out _,out _,out _,out _),"Inactive surface");
            PositionApi.Unbind(current);
            Console.WriteLine("PASS both camera load orders, legacy toolbar, teardown and surface queries");
        }
    }
}
