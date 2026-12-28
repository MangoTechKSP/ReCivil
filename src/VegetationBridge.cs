using System;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // The ModuleManager rule runs before the scatter loader. This only tracks
    // the current space centre so our own trees leave the flight line clear.
    internal sealed class VegetationBridge
    {
        internal struct Site {
            public double Latitude,Longitude;
            public float Radius;
            public bool Enabled=>Radius>0;
            public Vector3 Centre(CelestialBody body)=>(Vector3)body.GetWorldSurfacePosition(Latitude,Longitude,0);
            public bool Excludes(Vector3 local,Vector3 tree,float crown){
                if(!Enabled || Mathf.Abs(local.y-tree.y)>12000)return false;
                float dx=tree.x-local.x,dz=tree.z-local.z,r=Radius+crown;
                return dx*dx+dz*dz<=r*r;
            }
        }
        internal Site Ksc {get;private set;}
        float nextSite;
        static Site CurrentSite(CelestialBody body){
            var sc=SpaceCenter.Instance;
            if(sc && sc.cb && sc.cb!=body)return default;
            double lat=double.NaN,lon=double.NaN;
            if(sc && sc.SpaceCenterTransform && sc.SpaceCenterTransform.gameObject.activeInHierarchy){
                Vector3d pos=sc.SpaceCenterTransform.position;
                if(Math.Abs((pos-body.position).magnitude-body.Radius)<12000){
                    lat=body.GetLatitude(pos);lon=body.GetLongitude(pos);
                }
            }
            if(double.IsNaN(lat) && !Switcher(out lat,out lon)){
                if(!sc || !sc.cb)return default;
                lat=sc.Latitude;lon=sc.Longitude;
            }
            if(!(Math.Abs(lat)<=90 && Math.Abs(lon)<=360))return default;
            float radius=sc?(float)sc.AreaRadius:1500;
            if(!(radius>0 && radius<20000))radius=1500;
            var trigger=sc?sc.spaceCenterAreaTrigger as SphereCollider:null;
            if(trigger && trigger.enabled){
                float extent=trigger.radius*Mathf.Abs(trigger.transform.lossyScale.x);
                if(extent>radius && extent<20000)radius=extent;
            }
            return new Site{Latitude=lat,Longitude=lon,Radius=radius};
        }
        // The map decal can intentionally be parked at a pole. Only the
        // active PQSCity node is a valid fallback for a hidden facility.
        static readonly Type loader=AccessTools.TypeByName("regexKSP.KSCLoader");
        static bool Switcher(out double lat,out double lon){
            lat=lon=double.NaN;
            if(loader==null)return false;
            try{
                object root=loader.GetField("instance")?.GetValue(null);
                if(root==null)return false;
                var sites=loader.GetField("Sites")?.GetValue(root);
                if(sites==null)return false;
                var t=sites.GetType();
                var id=t.GetField("lastSite")?.GetValue(sites) as string;
                // Mirrors KSCSwitcher.Start. Never consult the original site after a selection.
                if(string.IsNullOrEmpty(id))id=t.GetField("defaultSite")?.GetValue(sites) as string;
                if(string.IsNullOrEmpty(id))return false;
                var node=t.GetMethod("GetSiteByName",new[]{typeof(string)})?.Invoke(sites,new object[]{id}) as ConfigNode;
                var city=node?.GetNode("PQSCity");
                var inv=System.Globalization.CultureInfo.InvariantCulture;
                const System.Globalization.NumberStyles style=System.Globalization.NumberStyles.Float;
                return city!=null && double.TryParse(city.GetValue("latitude"),style,inv,out lat) &&
                    double.TryParse(city.GetValue("longitude"),style,inv,out lon);
            }catch(Exception){return false;}
        }
        void RefreshSite(CelestialBody body,bool enabled){
            if(enabled && Time.unscaledTime<nextSite)return;
            if(!enabled && !Ksc.Enabled){nextSite=0;return;}
            var next=enabled?CurrentSite(body):default;
            nextSite=enabled?Time.unscaledTime+.5f:0;
            var old=Ksc;
            if(next.Radius==old.Radius && (!next.Enabled ||
                (next.Centre(body)-old.Centre(body)).sqrMagnitude<4))return;
            Ksc=next;
            if(next.Enabled)Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] KSC tree exclusion {0:F6}, {1:F6}, radius {2:F0} m",next.Latitude,next.Longitude,next.Radius));
        }
        public void Tick(CelestialBody body,bool enabled){
            try{RefreshSite(body,enabled);}
            catch(Exception ex){
                nextSite=Time.unscaledTime+30;
                Debug.LogWarning("[ReCivil] Unable to update space center clearance: "+ex.Message);
            }
        }
    }
}
