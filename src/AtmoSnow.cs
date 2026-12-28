using System;
using System.Collections;
using System.Reflection;
using System.Linq.Expressions;
using UnityEngine;

namespace ReCivil {
    // Read only the last completed *local* view. Asking PlanetCollector.For to
    // construct a new one here could reset another mod's camera command buffers.
    internal sealed class AtmoSnow {
        internal sealed class Api {
            const BindingFlags all=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static|BindingFlags.Instance;
            readonly FieldInfo cache;
            IDictionary entries;
            readonly Func<Camera> camera;
            readonly Func<bool> ready,enabled;
            readonly Func<object,int> frame;
            readonly Func<object,IList> views;
            readonly Func<object,object> storm,layer;
            readonly Func<object,Vector4> snow,season,surface,east,north;
            readonly Func<object,Vector3> eye;
            readonly Func<object,Matrix4x4> rotation;
            readonly Func<object,Texture> chart,sheet;
            readonly Func<object,bool> covered;

            // Compile once. Avoid allocating a boxed matrix and several boxed
            // vectors on each flight frame. API drift disables only this bridge.
            static Func<object,T> Read<T>(Type type,string name) {
                var input=Expression.Parameter(typeof(object),"object");
                var field=Expression.PropertyOrField(Expression.Convert(input,type),name);
                return Expression.Lambda<Func<object,T>>(Expression.Convert(field,typeof(T)),input).Compile();
            }
            static Func<T> Get<T>(Type type,string name) {
                var method=type.GetProperty(name,all).GetGetMethod(true);
                return (Func<T>)Delegate.CreateDelegate(typeof(Func<T>),method);
            }

            public Api(Assembly assembly) {
                var scene=assembly.GetType("ReAtmo.ReAtmoScene",true);
                ready=Get<bool>(assembly.GetType("ReAtmo.ReAtmoLoader",true),"Ready");
                enabled=Get<bool>(scene,"Active");
                camera=Get<Camera>(scene,"LocalCamera");
                var collector=assembly.GetType("ReAtmo.Rendering.PlanetCollector",true);
                var entry=collector.GetNestedType("Entry",all);
                cache=collector.GetField("entries",all);
                if(cache==null || !typeof(IDictionary).IsAssignableFrom(cache.FieldType))
                    throw new MissingFieldException(collector.FullName,"entries");
                frame=Read<int>(entry,"Frame");views=Read<IList>(entry,"Views");
                var planet=assembly.GetType("ReAtmo.RenderCore.PlanetView",true);
                snow=Read<Vector4>(planet,"SnowSurface");season=Read<Vector4>(planet,"Season");
                surface=Read<Vector4>(planet,"Surface");eye=Read<Vector3>(planet,"CameraPosKm");
                rotation=Read<Matrix4x4>(planet,"WorldToBody");
                east=Read<Vector4>(planet,"RainEast");north=Read<Vector4>(planet,"RainNorth");
                chart=Read<Texture>(planet,"RainMap");
                layer=Read<object>(planet,"StormLayer");storm=Read<object>(planet,"Storm");
                sheet=Read<Texture>(assembly.GetType("ReAtmo.RenderCore.StormField",true),"SnowMap");
                covered=Read<bool>(assembly.GetType("ReAtmo.RenderCore.VolumeCloudLayer",true),"CoverageReady");
            }

            static Texture Valid(Texture map) {
                if(!map || (map is RenderTexture rt && !rt.IsCreated()))return null;
                return map;
            }
            public SnowMaps Current(CelestialBody body) {
                if(!ready() || !enabled())return default;
                Camera cam=camera();
                if(!cam)return default;
                // Defer reading the static field until ReAtmo initialized its
                // shader IDs. A compatibility probe can bind without graphics.
                if(entries==null)entries=(IDictionary)cache.GetValue(null);
                var entry=entries[cam];
                if(entry==null)return default;
                int age=Time.frameCount-frame(entry);
                if(age<0 || age>2)return default;
                var list=views(entry);
                // A local camera has only the current body. Do not borrow a
                // scaled, map or preview camera's planet in multi-camera flight.
                if(list.Count!=1)return default;
                object view=list[0];
                bool settled=snow(view).x>0 && season(view).y>0;
                object field=storm(view),clouds=layer(view);
                if(field==null || clouds==null || !covered(clouds))return default;
                var radius=eye(view);
                return new SnowMaps{
                    Chart=Valid(chart(view)),Sheet=settled?Valid(sheet(field)):null,CloudsOnly=!settled,
                    East=east(view),North=north(view),RadiusKm=radius,Rotation=rotation(view),
                    // Recover the old chart origin in the *current* floating
                    // origin. The capture camera may be moving or zooming.
                    Eye=(Vector3)(body.position+(Vector3d)radius*1000.0),
                    Fallback=settled?Mathf.Clamp01(surface(view).z):0
                };
            }
        }

        Api api;
        bool applied;
        public string Status { get; private set; }="status.atmoNeed";
        public AtmoSnow() {
            foreach(var item in AssemblyLoader.loadedAssemblies){
                if(item.name!="ReAtmo")continue;
                try {
                    api=new Api(item.assembly);
                    Status="status.snowIdle";
                    Debug.Log("[ReCivil] ReAtmo snow map link ready");
                }catch(Exception e){Fail(e);}
                break;
            }
        }
        void Fail(Exception e){
            api=null;Status="status.snowFail";
            Debug.LogWarning("[ReCivil] Snow link unavailable: "+e.GetBaseException().Message);
        }
        public void Tick(CelestialBody body,bool visible,Material city,Material trees) {
            if(api==null && !applied)return;
            SnowMaps maps=default;
            if(api!=null){
                try {
                    if(visible)maps=api.Current(body);
                    Status=maps.CloudsOnly?"status.snowIdle":maps.Chart?(maps.Sheet?"status.snowBoth":"status.snowLocal"):
                        maps.Sheet?"status.snowGlobal":maps.Active?"status.snowSurface":"status.snowIdle";
                }catch(Exception e){Fail(e);}
            }
            if(!maps.Active && !applied)return;
            // Clouds can shade crowns in summer when snow rendering is disabled.
            // Leave the city shader on its fast dry path in that case.
            if(maps.CloudsOnly)default(SnowMaps).Apply(city);
            else maps.Apply(city);
            maps.Apply(trees);applied=maps.Active;
        }
    }
}
