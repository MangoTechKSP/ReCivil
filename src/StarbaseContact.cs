using System;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Starbase {
        // All boundaries are in the same x/z frame as the steelwork. Turning
        // only the centre leaves the factory annex and tower base unprotected.
        static PadGrade.Slab[] WorksExtent(string kind){
            switch(kind){
                case "Tower":return new[]{
                    new PadGrade.Slab(-20,20,-19.5f,19.5f),
                    new PadGrade.Slab(-11,11,-42,-19.5f)};
                case "Farm":return new[]{new PadGrade.Slab(-104.5f,104.5f,-35.5f,35.5f)};
                case "SecondPad":return new[]{new PadGrade.Slab(-35.5f,35.5f,-54.5f,54.5f)};
                case "Factory":return new[]{
                    new PadGrade.Slab(-108.5f,116.5f,-39,78),
                    new PadGrade.Slab(-88,178,78,395),
                    new PadGrade.Slab(116.5f,177,51.5f,78)};
                default:throw new ArgumentException("Unknown Starbase work area");
            }
        }
        static Vector2 RotateWorks(float angle,Vector2 local){
            float yaw=angle*Mathf.Deg2Rad;
            float sin=Mathf.Sin(yaw),cos=Mathf.Cos(yaw);
            return new Vector2(cos*local.x+sin*local.y,cos*local.y-sin*local.x);
        }
        static void ClearWorks(Grid grid,Vector2 origin,float bearing,PadGrade.Slab[] extent){
            if(grid.Clearances==null)grid.Clearances=new System.Collections.Generic.List<Grid.Clearance>();
            if(grid.RouteExclusions==null)grid.RouteExclusions=new System.Collections.Generic.List<Grid.Clearance>();
            var half=Vector2.one*(grid.Size*.5f+35);
            foreach(var piece in extent){
                float centre=(piece.West+piece.East)*.5f;
                var a=origin+RotateWorks(bearing,new Vector2(centre,piece.South-3));
                var b=origin+RotateWorks(bearing,new Vector2(centre,piece.North+3));
                var zone=new Grid.Clearance(a,b,piece.East-piece.West+6);
                grid.ExcludeTraffic(zone.Offset(Vector2.zero,45));
                if(!zone.Overlaps(-half,half))continue;
                grid.Clearances.Add(zone);
                grid.RouteExclusions.Add(zone);
            }
        }
        // Do a few probes at a time. Use sea level for surveyed wet margins.
        // A failed sample is retried at the same coordinate the next frame.
        static bool ReadGrade(PadGrade grade,CelestialBody earth,double lat,double lon,float bearing,int budget){
            if(grade.Ready)return true;
            double scale=111195*Math.Cos(lat*Grid.Rad);
            return grade.Advance(ref budget,p=>{
                Vector2 d=RotateWorks(bearing,p);
                var y=earth.TerrainAltitude(lat+d.y/111195.0,lon+d.x/scale,true);
                return y>=-50?Math.Max(y,0):double.NaN;
            });
        }
        PadGrade towerGrade;
        bool fullSteel;
        readonly FacilitySurface towerFace=new FacilitySurface(),hoistFace=new FacilitySurface(),
            portFace=new FacilitySurface(),starboardFace=new FacilitySurface(),
            serviceFace=new FacilitySurface(),plateFace=new FacilitySurface(),
            cableFace=new FacilitySurface(),pulleyFace=new FacilitySurface();
        bool TowerDown=>towerFace.LostSupport(new Vector3(0,143,-31));
        bool HoistDown=>hoistFace.Collapsed || portFace.Collapsed || starboardFace.Collapsed || cableFace.Collapsed || pulleyFace.Collapsed;
        bool ServiceDown=>serviceFace.Collapsed || plateFace.Collapsed;
        bool Offline=>TowerDown || HoistDown || ServiceDown;
        void ClearMechanisms(){
            cableFace.Dispose();pulleyFace.Dispose();
            plateFace.Dispose();serviceFace.Dispose();starboardFace.Dispose();portFace.Dispose();
            hoistFace.Dispose();towerFace.Dispose();towerGrade=null;fullSteel=false;
        }
        Transform Mechanism(string key,Transform parent,Batch batch,Material material,FacilitySurface surface,float ground){
            string id="Starbase/"+key;
            var sections=new FacilitySections(batch,id,100,floor:ground);
            var part=Part(key,parent,batch,material);
            surface.Bind(Damage,id,part.gameObject,sections,false);
            return part;
        }
        void Steel(Material material,bool near){
            // The ring and the tower each own one section. Service decks share
            // the tower's mask and cannot float after their supports collapse.
            var model=new Steelwork();
            var batch=model.Tower();
            if(near)model.Equipment();
            int stop=batch.Triangles;
            towerGrade.Foundation(batch,!near);
            var sections=new FacilitySections(batch,"Starbase/Tower",38,0,stop);
            if(!mast){
                mast=Part("Launch mount and mast",root.transform,batch,material);
                mast.localRotation=Quaternion.Euler(0,PadBearing,0);
            }else{
                var filter=mast.GetComponent<MeshFilter>();
                var old=filter.sharedMesh;
                filter.sharedMesh=batch.Upload("ReCivil launch mount and mast");
                meshes.Add(filter.sharedMesh);
                meshes.Remove(old);
                UnityEngine.Object.Destroy(old);
            }
            towerFace.Bind(Damage,"Starbase/Tower",mast.gameObject,sections);
            fullSteel=near;
        }
        static void Visible(Transform part,bool active){
            if(part.gameObject.activeSelf!=active)part.gameObject.SetActive(active);
        }
        bool CheckHardware(){
            bool standing=!TowerDown;
            Visible(lift,standing);Visible(pulleys,standing);Visible(cables,standing && !hoistFace.Collapsed && !pulleyFace.Collapsed);
            Visible(left,!hoistFace.Collapsed);Visible(right,!hoistFace.Collapsed);
            Visible(disconnect,standing);Visible(shoe,!serviceFace.Collapsed);
            if(!Offline)return true;
            // Freeze child transforms so their debris stays at the failed pose.
            if(observed || telemetry || armed || service || SupportRequested)ResetGuidance();
            return false;
        }
        void FollowDeck(){
            // Inverse of the free-span scale, so debris settles at the
            // same world ground as the unscaled carriage components.
            cableFace.SetFloor(-(height+4)/Mathf.Max(1,141-height));
            hoistFace.SetFloor(-height);
            portFace.SetFloor(-height);starboardFace.SetFloor(-height);
        }
    }
}
