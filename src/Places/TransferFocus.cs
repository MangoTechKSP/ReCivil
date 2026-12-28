using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // PRE 1.21 records newly loaded landed craft in world coordinates, then
    // temporarily switches to each one. That position can be in the old
    // floating-origin frame during a long jump. Leave its range updates alone.
    internal static class TransferFocus
    {
        const string Id="mangotech.recivil.transfer.focus";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static Vessel owner;
        static Harmony patch;
        static MethodInfo enqueue;

        internal static bool Begin(Vessel v)
        {
            if(ReferenceEquals(v,null) || !ReferenceEquals(owner,null))return false;
            try
            {
                foreach(var a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if(a.IsDynamic || a.GetName().Name!="PhysicsRangeExtender")continue;
                    var settings=a.GetType("PhysicsRangeExtender.PreSettings",true);
                    if(!(bool)settings.GetProperty("ModEnabled").GetValue(null) ||
                       !(bool)settings.GetProperty("TerrainExtenderEnabled").GetValue(null))return true;
                    var terrain=a.GetType("PhysicsRangeExtender.TerrainExtender",true);
                    var queue=(ICollection)terrain.GetProperty("VesselsLandedToLoad").GetValue(null);
                    if(queue.Count!=0)return false;
                    var instance=UnityEngine.Object.FindObjectOfType(terrain);
                    if(!ReferenceEquals(instance,null) &&
                        ((bool)terrain.GetField("_initialLoading",Private).GetValue(instance) ||
                         (bool)terrain.GetField("_loading",Private).GetValue(instance)))return false;

                    var pre=a.GetType("PhysicsRangeExtender.PhysicsRangeExtender",true);
                    var method=pre.GetMethod("NewVesselIsLoaded",Private,null,new[]{typeof(Vessel)},null);
                    if(method?.ReturnType!=typeof(void))throw new MissingMethodException(pre.FullName,"NewVesselIsLoaded");
                    patch=new Harmony(Id);
                    enqueue=method;
                    patch.Patch(method,prefix:new HarmonyMethod(typeof(TransferFocus),nameof(AllowFocus)));
                    owner=v;
                    break;
                }
                return true;
            }
            catch(Exception e)
            {
                End();
                Debug.LogWarning("[ReCivil] Cannot protect transfer from PRE focus changes: "+e.Message);
                return false;
            }
        }

        static bool AllowFocus()=>ReferenceEquals(owner,null) || !ReferenceEquals(FlightGlobals.ActiveVessel,owner);

        internal static void End()
        {
            owner=null;
            var h=patch;
            patch=null;
            if(h==null)return;
            try{h.Unpatch(enqueue,HarmonyPatchType.Prefix,Id);}
            catch(Exception e){Debug.LogWarning("[ReCivil] PRE focus cleanup: "+e.Message);}
            finally{enqueue=null;}
        }
    }
}
