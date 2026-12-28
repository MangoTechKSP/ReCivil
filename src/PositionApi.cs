using System;
using System.Reflection;
using UnityEngine;

namespace ReCivil {
    // Optional launcher for ReCam and other flight tools. Opening the panel
    // never moves the vessel. Only a player confirmation can queue a move.
    public static class PositionApi {
        static Flight instance;
        static Func<bool> busy;
        internal static void Bind(Flight scene){
            instance=scene;busy=null;
            foreach(var a in AssemblyLoader.loadedAssemblies){
                if(a.name!="ReCam")continue;
                var method=a.assembly.GetType("ReCam.CameraApi")?.GetMethod("PositionBusy",
                    BindingFlags.Public|BindingFlags.Static,null,Type.EmptyTypes,null);
                if(method?.ReturnType==typeof(bool))busy=(Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),method);
                else {
                    try{LegacyReCam.Install();busy=LegacyReCam.Busy;}
                    catch(Exception e){Debug.LogWarning("[ReCivil] ReCam toolbar unavailable: "+e.Message);}
                }
                break;
            }
        }
        internal static void Unbind(Flight scene){
            if(instance!=scene)return;
            instance=null;busy=null;
            try{LegacyReCam.Uninstall();}
            catch(Exception e){Debug.LogWarning("[ReCivil] ReCam toolbar cleanup: "+e.Message);}
        }
        internal static bool CameraBusy(){
            try{return busy!=null && busy();}
            catch(Exception){return true;}
        }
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
