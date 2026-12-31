using System;
using System.Reflection;
using UnityEngine;

namespace ReCivil {
    // Optional launcher for ReCam and other flight tools. Opening the panel
    // never moves the vessel. Only a player confirmation can queue a move.
    public static class PositionApi {
        static Flight instance;
        static Func<bool> busy;
        static VehicleCamera vehicle;
        internal static AircraftGeometry Aircraft {get;private set;}
        internal static bool CabinActive=>vehicle!=null && vehicle.Active;
        internal static void Bind(Flight scene){
            instance=scene;busy=null;vehicle=null;Aircraft=null;
            foreach(var a in AssemblyLoader.loadedAssemblies){
                if(a.name=="ReVehicles"){
                    try{
                        var type=a.assembly.GetType("ReVehicles.ReVehiclesBridge") ?? a.assembly.GetType("ReVehiclesBridge");
                        if(type!=null)vehicle=new VehicleCamera(type);
                    }catch(Exception e){Debug.LogWarning("[ReCivil] ReVehicles camera check unavailable: "+e.Message);}
                    try{
                        var api=a.assembly.GetType("ReVehicles.ReVehiclesGateApi") ?? a.assembly.GetType("ReVehiclesGateApi");
                        if(api!=null)Aircraft=new AircraftGeometry(api);
                    }catch(Exception e){Debug.LogWarning("[ReCivil] ReVehicles dimensions unavailable: "+e.Message);}
                    continue;
                }
                if(a.name!="ReCam" || busy!=null)continue;
                // ReCam and ReVehicles can be loaded in either order.
                try{
                    var method=a.assembly.GetType("ReCam.CameraApi")?.GetMethod("PositionBusy",
                        BindingFlags.Public|BindingFlags.Static,null,Type.EmptyTypes,null);
                    if(method?.ReturnType==typeof(bool) && !method.ContainsGenericParameters)
                        busy=(Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),method);
                    else {LegacyReCam.Install();busy=LegacyReCam.Busy;}
                }catch(Exception e){Debug.LogWarning("[ReCivil] ReCam toolbar unavailable: "+e.Message);}
            }
        }
        internal static void Unbind(Flight scene){
            if(instance!=scene)return;
            instance=null;busy=null;vehicle=null;Aircraft=null;
            try{LegacyReCam.Uninstall();}
            catch(Exception e){Debug.LogWarning("[ReCivil] ReCam toolbar cleanup: "+e.Message);}
        }
        internal static bool CameraBusy(){
            try{return CabinActive || (busy!=null && busy());}
            catch(Exception){return true;}
        }
        // Main-thread queries. They never enable a start, move a vessel or change the camera.
        // A catalogue match cannot guarantee deck support, clearance or occupancy.
        public static bool TryGetApronPreview(string airport,out double latitude,out double longitude,
                                              out double heading,out int surveyRadius){
            latitude=longitude=heading=0;surveyRadius=0;
            return instance && instance.isActiveAndEnabled && !string.IsNullOrWhiteSpace(airport) &&
                instance.ApronPreview(airport,out latitude,out longitude,out heading,out surveyRadius);
        }
        public static bool TryGetAirfieldSurface(Collider collider,out string airport,out string lowEnd,out string highEnd,out bool taxiway){
            airport=lowEnd=highEnd=null;taxiway=false;
            // A disabled scene can still have live deck colliders until destruction.
            if(!instance || !instance.isActiveAndEnabled || !collider || !collider.enabled ||
               !collider.gameObject.activeInHierarchy || collider.isTrigger)return false;
            var strip=instance.AirfieldSurface(collider,out taxiway);
            if(strip==null)return false;
            airport=strip.Code;lowEnd=strip.Low;highEnd=strip.High;
            return true;
        }
        public static bool FindAirport(string query)=>instance && !string.IsNullOrWhiteSpace(query) && instance.OpenLaunchSites(query);
        public static bool FindPad(string query)=>instance && !string.IsNullOrWhiteSpace(query) && instance.OpenLaunchSites(query,true);
        public static bool OpenLaunchSites()=>instance && instance.OpenLaunchSites();
        public static bool Open()=>instance && instance.OpenPosition();
        // Hiding the window never cancels a confirmed transfer or its descent.
        public static bool Close()=>instance && instance.HidePosition();
        public static bool IsOpen()=>instance && instance.ShowingPosition;
    }
    internal static class PositionText {
        public static string Locale=>Texts.Language;
        public static string T(string key)=>Texts.T(key);
    }
}
