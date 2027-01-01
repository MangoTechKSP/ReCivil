using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // The ModuleManager rule runs before the scatter loader. This only tracks
    // the active space centre so local traffic and vegetation stay off the flight line.
    internal sealed class VegetationBridge
    {
        internal struct Site {
            public double Latitude,Longitude;
            public float Radius;
            public bool Enabled=>Radius>0;
            public Grid.Clearance Runway,Pad;
            public bool Measured=>Runway.HalfWidth>0 && Pad.HalfWidth>0;

            public void SetDecks(Grid.Clearance runway,Grid.Clearance pad){
                // The safety strip extends past the ends. The road clip adds
                // separate allowances for road width and vehicle overhang.
                Runway=runway.Offset(Vector2.zero,48);
                Pad=pad.Offset(Vector2.zero,60);
                Radius=Mathf.Max(Runway.Centre.magnitude+Runway.HalfWidth+Runway.HalfLength,
                    Pad.Centre.magnitude+Pad.HalfWidth+Pad.HalfLength);
            }
            static bool Equal(Grid.Clearance a,Grid.Clearance b){
                return (a.Centre-b.Centre).sqrMagnitude<9 &&
                    Math.Abs(a.HalfLength-b.HalfLength)<3 && Math.Abs(a.HalfWidth-b.HalfWidth)<3 &&
                    Mathf.Abs(Vector2.Dot(a.Along,b.Along))>.999996f;
            }
            public bool Same(Site other){
                if(!Enabled || !other.Enabled)return Enabled==other.Enabled;
                if(Measured!=other.Measured)return false;
                double north=(Latitude-other.Latitude)*111195;
                double east=RunwayDelta(Longitude-other.Longitude)*Math.Cos(Grid.Rad*Latitude)*111195;
                if(north*north+east*east>4)return false;
                return Measured ? Equal(Runway,other.Runway) && Equal(Pad,other.Pad) :
                    Math.Abs(Radius-other.Radius)<1;
            }
            static double RunwayDelta(double value)=>value-360*Math.Floor((value+180)/360);
            public void Protect(Grid grid){
                if(!Enabled)return;
                var p=grid.Local(Latitude,Longitude);
                if(!Measured){
                    grid.ExcludeTraffic(new Grid.Clearance(p-Vector2.up*Radius,p+Vector2.up*Radius,Radius*2));
                    return;
                }
                grid.ExcludeTraffic(Runway.Offset(p,90));
                grid.ExcludeTraffic(Pad.Offset(p,110));
                var a=p+Pad.Centre;var b=p+Runway.Centre;
                if((b-a).sqrMagnitude>1)grid.ExcludeTraffic(new Grid.Clearance(a,b,320));
                var tile=Vector2.one*(grid.Size*.5f+50);
                Reserve(grid,Runway.Offset(p,0),tile);
                Reserve(grid,Pad.Offset(p,0),tile);
            }
            static void Reserve(Grid grid,Grid.Clearance deck,Vector2 edge){
                if(!deck.Overlaps(-edge,edge))return;
                if(grid.Clearances==null)grid.Clearances=new List<Grid.Clearance>();
                if(grid.RouteExclusions==null)grid.RouteExclusions=new List<Grid.Clearance>();
                grid.Clearances.Add(deck);
                grid.RouteExclusions.Add(deck);
            }
            // Use the same cut for pavement, vehicle routes and foot traffic. A
            // separate grid keeps the temporary clearance out of the site editor.
            public List<Feature> Clip(Grid g,List<Feature> data){
                if(!Enabled || Measured || data.Count==0)return data;
                var p=g.Local(Latitude,Longitude);
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))>g.Size*.5f+Radius+50)return data;
                var mask=new Grid(g.X,g.Y){Sites=new[]{new PlacedSite{
                    Lat=Latitude,Lon=Longitude,Radius=Radius+16
                }}};
                return PlacedSite.ClearRoads(mask,data);
            }
            public Vector3 Centre(CelestialBody body)=>(Vector3)body.GetWorldSurfacePosition(Latitude,Longitude,0);
            public bool Excludes(Vector3 local,Vector3 tree,float crown){
                if(!Enabled || Mathf.Abs(local.y-tree.y)>12000)return false;
                float dx=tree.x-local.x,dz=tree.z-local.z,r=Radius+crown;
                if(dx*dx+dz*dz>r*r)return false;
                if(!Measured)return true;
                var p=new Vector2(dx,dz);
                return Runway.Contains(p,crown) || Pad.Contains(p,crown);
            }
        }
        internal Site Ksc {get;private set;}
        float nextSite;
        static Site CurrentSite(CelestialBody body){
            var sc=SpaceCenter.Instance;
            if(sc && sc.cb && sc.cb!=body)return default;
            double lat=double.NaN,lon=double.NaN;
            var root=body.pqsController ? body.pqsController.transform.Find("KSC") : null;
            var city=root ? root.GetComponent<PQSCity>() : null;
            if(city && city.repositionToSphere && city.repositionRadial.sqrMagnitude>1){
                // Same body-fixed axes as KSCSwitcher.LLAtoECEF. This also
                // handles sites specified exclusively by repositionRadial.
                var r=city.repositionRadial;
                lat=Math.Atan2(r.y,Math.Sqrt((double)r.x*r.x+(double)r.z*r.z))/Grid.Rad;
                lon=Math.Atan2(r.z,r.x)/Grid.Rad;
            }else if(sc && sc.SpaceCenterTransform && sc.SpaceCenterTransform.gameObject.activeInHierarchy){
                Vector3d pos=sc.SpaceCenterTransform.position;
                if(Math.Abs((pos-body.position).magnitude-body.Radius)<12000){
                    lat=body.GetLatitude(pos);lon=body.GetLongitude(pos);
                }
            }
            if(double.IsNaN(lat))Switcher(out lat,out lon);
            if(double.IsNaN(lat)){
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
            // Include both thresholds even when the stock trigger is unusually small.
            var site=new Site{Latitude=lat,Longitude=lon,Radius=Mathf.Max(2550,radius)};
            if(KscDeckGuard.TryGetFootprints(body,lat,lon,out var runway,out var pad))
                site.SetDecks(runway,pad);
            return site;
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
                if(city==null || !double.TryParse(city.GetValue("latitude"),style,inv,out var y) ||
                    !double.TryParse(city.GetValue("longitude"),style,inv,out var x))return false;
                lat=y;lon=x;return true;
            }catch(Exception){return false;}
        }
        bool RefreshSite(CelestialBody body,bool enabled){
            if(enabled && Time.unscaledTime<nextSite)return false;
            if(!enabled && !Ksc.Enabled){nextSite=0;return false;}
            var next=enabled?CurrentSite(body):default;
            nextSite=enabled?Time.unscaledTime+.5f:0;
            var old=Ksc;
            if(next.Same(old))return false;
            Ksc=next;
            if(next.Enabled)Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] KSC {0:F6}, {1:F6}. {2}, extent {3:F0} m",next.Latitude,next.Longitude,
                next.Measured?"Measured flight surfaces":"Fallback clearance",next.Radius));
            return true;
        }
        public bool Tick(CelestialBody body,bool enabled){
            var before=Ksc;
            try{return RefreshSite(body,enabled);}
            catch(Exception ex){
                nextSite=Time.unscaledTime+30;
                Debug.LogWarning("[ReCivil] Unable to update space center clearance: "+ex.Message);
            }
            return !before.Same(Ksc);
        }
    }
}
