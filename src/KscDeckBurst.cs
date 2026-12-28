using System;
using System.Collections.Concurrent;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // Optional Mirage + BurstPQS path. No external class appears in assembly
    // metadata. Bind only the public, typed height spans of a recognised API.
    public sealed partial class KscDeckGuard
    {
        static readonly ConcurrentDictionary<object,Snapshot> tickets=new ConcurrentDictionary<object,Snapshot>();

        internal delegate TValue Getter<T,TValue>(ref T instance);
        internal delegate ref TValue Element<T,TValue>(ref T instance,int index);
        static TDelegate Bind<TDelegate>(Type on,string name) where TDelegate:Delegate {
            var p=on.GetProperty(name,BindingFlags.Public|BindingFlags.Instance);
            if(p?.GetMethod==null)throw new MissingMemberException(on.FullName,name);
            return (TDelegate)Delegate.CreateDelegate(typeof(TDelegate),p.GetMethod);
        }

        internal static class HeightSpans<T,Directions,Heights>
            where T:struct where Directions:struct where Heights:struct
        {
            static Getter<T,int> count;
            static Getter<T,Directions> normals;
            static Getter<T,Heights> heights;
            static Element<Directions,Vector3d> direction;
            static Element<Heights,double> height;

            public static void Prepare(){
                count=Bind<Getter<T,int>>(typeof(T),"VertexCount");
                normals=Bind<Getter<T,Directions>>(typeof(T),"directionFromCenter");
                heights=Bind<Getter<T,Heights>>(typeof(T),"vertHeight");
                direction=Bind<Element<Directions,Vector3d>>(typeof(Directions),"Item");
                height=Bind<Element<Heights,double>>(typeof(Heights),"Item");
            }

            // This code can run on a background worker. Use only the value
            // data captured at scheduling time, without touching Unity objects.
            internal static void Apply(ref T source,KscDeckMath.Survey data){
                int n=count(ref source);
                if(n<1 || n>65536)return;
                var dirs=normals(ref source);
                var values=heights(ref source);
                for(int i=0;i<n;i++){
                    ref double h=ref height(ref values,i);
                    h=data.Limit(direction(ref dirs,i),h);
                }
            }
            public static void AfterBuild(object __instance,ref T __0){
                if(current==null)return;
                if(tickets.TryRemove(__instance,out Snapshot s) && ReferenceEquals(s,current))
                    Apply(ref __0,s.Data);
            }
        }

        // A job set belongs to one PQ build until it is disposed and pooled.
        // Removal on both completion and cancellation prevents cross-body reuse.
        static void TagJob(PQ __0,object __1){
            var s=current;
            if(s==null || __1==null || !__0 || !ReferenceEquals(__0.sphereRoot,s.Sphere) ||
                s.Sphere.isBuildingMaps || __0.subdivision<8 || __0.subdivision>24)return;
            if(!Near(__0.positionPlanet,__0.subdivision,s.Data))return;
            tickets[__1]=s;
        }
        internal static bool Near(Vector3d centre,int level,KscDeckMath.Survey survey){
            if(!(centre.sqrMagnitude>1))return false;
            double span=5600+survey.Radius*4.0/(1<<level);
            return ((centre.normalized-survey.Up)*survey.Radius).sqrMagnitude<=span*span;
        }
        static void Release(object __instance){
            tickets.TryRemove(__instance,out _);
        }

        static void InstallBatch(Harmony hooks){
            try{
                var batch=AccessTools.TypeByName("BurstPQS.BatchPQSJobSet");
                var mirage=AccessTools.TypeByName("Mirage.KopernicusMods.BatchPQSMod_MirageTerrain");
                if(batch==null || mirage==null)return;
                var data=batch.Assembly.GetType("BurstPQS.BuildHeightsData",true);
                var dirs=data.GetProperty("directionFromCenter")?.PropertyType;
                var heights=data.GetProperty("vertHeight")?.PropertyType;
                var before=AccessTools.DeclaredMethod(mirage,"OnQuadPreBuild",new[]{typeof(PQ),batch});
                var after=AccessTools.DeclaredMethod(batch,"BuildHeights",new[]{data.MakeByRefType()});
                var cleanup=AccessTools.DeclaredMethod(batch,"Dispose",Type.EmptyTypes);
                if(dirs==null || heights==null || before==null || after==null || cleanup==null ||
                    before.IsStatic || after.IsStatic || cleanup.IsStatic)throw new MissingMethodException();
                var link=typeof(HeightSpans<,,>).MakeGenericType(data,dirs,heights);
                link.GetMethod("Prepare").Invoke(null,null);
                // Install the producer last. A partial failure has no tickets.
                hooks.Patch(cleanup,prefix:new HarmonyMethod(typeof(KscDeckGuard),nameof(Release)));
                hooks.Patch(after,postfix:new HarmonyMethod(link.GetMethod("AfterBuild")));
                hooks.Patch(before,postfix:new HarmonyMethod(typeof(KscDeckGuard),nameof(TagJob)));
                Debug.Log("[ReCivil] KSC deck height guard bound to Mirage and BurstPQS");
            }catch(Exception ex){
                Debug.LogWarning("[ReCivil] KSC batch height guard unavailable. "+ex.GetBaseException().Message);
            }
        }
    }
}
