using System;
using System.Reflection;
using UnityEngine;

namespace ReCivil
{
    internal sealed class FireWeather
    {
        static readonly int Wind = Shader.PropertyToID("_Wind");
        Func<bool> enabled;
        Func<string,double,double,object> assets;
        MethodInfo localWind;
        Func<Vector3,double,float,float,bool,Vector3> forecast;
        float refresh;
        Vector3 wind;
        Vector3 sampleUp;

        public FireWeather()
        {
            foreach (var item in AssemblyLoader.loadedAssemblies)
            {
                if (item.name != "ReAtmo") continue;
                try
                {
                    var asm = item.assembly;
                    enabled = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),
                        asm.GetType("ReAtmo.ReAtmoScene", true).GetProperty("Active").GetGetMethod());
                    var sample = asm.GetType("ReAtmo.RenderCore.EarthWeather", true).GetMethod("Sample",
                        new[] { typeof(Vector3), typeof(double), typeof(float), typeof(float), typeof(bool) });
                    forecast = (Func<Vector3,double,float,float,bool,Vector3>)Delegate.CreateDelegate(
                        typeof(Func<Vector3,double,float,float,bool,Vector3>), sample);
                    // With the complete integration, use the same planet configuration
                    // and forecast clock as ReAtmo's atmospheric effects.
                    var get = asm.GetType("ReAtmo.Rendering.PlanetAssetCache")?.GetMethod("Get",
                        new[] { typeof(string), typeof(double), typeof(double) });
                    if (get == null) break;
                    assets = (Func<string,double,double,object>)Delegate.CreateDelegate(
                        typeof(Func<string,double,double,object>), get);
                    localWind = asm.GetType("ReAtmo.EnvironmentFeature")?.GetMethod("LocalWind",
                        BindingFlags.Static | BindingFlags.NonPublic, null, new[] { get.ReturnType,
                            typeof(Matrix4x4), typeof(Vector3), typeof(double), typeof(float),
                            typeof(float), typeof(bool) }, null);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[ReCivil] ReAtmo fire wind compatibility: " + ex.GetBaseException().Message);
                }
                break;
            }
        }

        Vector3 Sample(CelestialBody body, Vector3 up)
        {
            if (forecast == null || !enabled() || !body) return Vector3.zero;
            var rotation = body.scaledBody != null ? body.scaledBody.transform.rotation : body.transform.rotation;
            var time = Planetarium.GetUniversalTime();
            if (localWind != null)
            {
                var planet = assets(body.bodyName, body.Radius, body.atmosphereDepth);
                if (planet != null)
                    return (Vector3)localWind.Invoke(null, new object[] { planet, Matrix4x4.Rotate(rotation),
                        up, time, 25f, 25f, false });
            }
            return rotation * forecast(Quaternion.Inverse(rotation) * up, time, 25, 25, false);
        }

        public Vector3 Apply(Material mat, Transform tile)
        {
            // Co-located impacts share a forecast. Never retain a transform
            // belonging to an unloaded district.
            float now = Time.unscaledTime;
            if (now >= refresh || (sampleUp - tile.up).sqrMagnitude > .000004f)
            {
                refresh = now + .4f;
                sampleUp = tile.up;
                try
                {
                    wind = Sample(FlightGlobals.currentMainBody, sampleUp);
                    if (!(wind.sqrMagnitude < 1e6f)) wind = Vector3.zero;
                }
                catch (Exception ex)
                {
                    if (localWind != null) localWind = null;
                    else forecast = null;
                    wind = Vector3.zero;
                    Debug.LogWarning("[ReCivil] Smoke wind fallback: " + ex.GetBaseException().Message);
                }
            }
            Vector3 flow = tile.InverseTransformDirection(wind);
            mat.SetVector(Wind, new Vector4(flow.x, 0, flow.z, 0));
            return new Vector3(flow.x,0,flow.z);
        }
    }
}
