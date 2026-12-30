// Compiled together with src/MapFrame.cs. Calls are counted, not timed.
using System;
using System.Collections.Generic;

namespace UnityEngine {
    static class Mathf { public static float Max(float a,float b)=>Math.Max(a,b); }
    struct Quaternion { public static readonly Quaternion identity=new Quaternion(); }
}

namespace ReCivil {
    sealed class CelestialBody {}
    sealed class Grid {
        public const double Rad=Math.PI/180;
        public double Lat,Lon,Cos;
        public Grid(double lat,double lon){Lat=lat;Lon=lon;Cos=Math.Cos(lat*Rad);}
    }
    sealed class BuildingSurface {
        internal Area Owner;
        public static implicit operator bool(BuildingSurface face)=>face!=null;
    }
    internal sealed partial class BuildingContacts {
        const float Range=145;
        internal readonly Dictionary<int,BuildingSurface> live=new Dictionary<int,BuildingSurface>();
    }
    sealed class Destruction {
        internal readonly List<Area> All=new List<Area>();
        internal int AreaRevision,Reads;
        internal int AreaCount=>All.Count;
        internal Area At(int i){Reads++;return All[i];}
    }
    sealed class Housing { internal float Reach=775; }
    sealed class Area {
        public Grid G;
        public Housing Housing=new Housing();
        public bool IsFacility,HasPlatform,Root=true;
        public bool TrafficActive=true,WalkingActive=true;
        public int Hides,Rebases;
        public void Visible(bool show,bool roads,bool blocks,object view,bool lite,float precision){
            if(show)throw new Exception("Map drew a district");
            ++Hides;
        }
        public void Rebase(object body){++Rebases;}
    }
    sealed class Spy {
        public int Stops,Suspends,Clears;
        public void Tick(params object[] args){++Stops;}
        public void Draw(params object[] args){++Stops;}
        public void Clear(){++Clears;}
        public void Suspend(){++Suspends;}
    }
    public sealed partial class Flight {
        readonly List<Area> areas=new List<Area>();
        readonly Spy scene=new Spy(),snow=new Spy(),falls=new Spy(),geology=new Spy(),
            cloudMirror=new Spy(),cityLights=new Spy(),cars=new Spy(),pedestrians=new Spy();
        readonly CelestialBody earth=new CelestialBody();
        readonly BuildingContacts solids=new BuildingContacts();
        readonly object view=new object(),material=new object(),leaf=new object();
        const bool lite=false,roads=true,blocks=true;
        const float DetailFraction=1,nightLight=.5f;
        const int modelDetail=100;
        bool active=true,solidBuildings,damage=true;
        int stops;
        void Reflect(bool draw,float light){if(draw)throw new Exception("Map reflection");++stops;}
        static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
        void Run(int count){
            for(int i=0;i<count;i++)areas.Add(new Area());
            for(int i=0;i<600;i++)MapFrame();
            Check(mapSleeping && scene.Stops==1 && snow.Stops==1 && falls.Stops==1 && geology.Stops==1
                && cloudMirror.Stops==1 && stops==1 && cars.Clears==1 && pedestrians.Clears==1
                && cityLights.Suspends==1 && cityLights.Clears==0,"One-time detach");
            foreach(var a in areas)Check(a.Hides==1 && a.Rebases==0 && !a.TrafficActive && !a.WalkingActive,"Idle district");
            Console.WriteLine("PASS {0} visual districts, 600 frames, {0} hides, zero transform writes",count);
            if(count==0)return;
            var pad=areas[0];
            platforms.Add(pad);pad.HasPlatform=true;
            solidBuildings=true;
            for(int i=0;i<60;i++)MapFrame();
            foreach(var a in areas)Check(a.Rebases==(a==pad?60:0),"Platform and damage mode");
            damage=false;
            var owner=areas[1];
            var terminal=new Area{IsFacility=true};
            for(int i=0;i<45;i++)solids.live.Add(i,new BuildingSurface{Owner=owner});
            solids.live.Add(45,new BuildingSurface{Owner=pad});
            solids.live.Add(46,new BuildingSurface{Owner=terminal});
            solids.live.Add(47,null);
            MapFrame();
            foreach(var a in areas)Check(a.Rebases==(a==pad?61:a==owner?1:0),"One update per physical root");
            Check(terminal.Rebases==0,"Leave airport frames under their own controller");
            solids.live.Clear();
            MapFrame();
            Check(owner.Rebases==1,"Released contact");
            active=false;
            MapFrame();
            Check(pad.Rebases==62,"Inactive body");
            platforms.Remove(pad);areas.Remove(pad);
            mapSleeping=false;
            MapFrame();
            Check(stops==2 && cityLights.Clears==1 && cityLights.Suspends==1,"Second map entry");
            active=true;solidBuildings=false;
            MapFrame();
            Check(pad.Rebases==62 && pad.Hides==1,"Retired platform");
        }
        static void Bounds(){
            var rng=new Random(151);
            int close=0,checkedPoints=0;
            foreach(double lat in new[]{-84.9,-60,-23.7,0,27.4,65,84.9})
            foreach(double lon in new[]{-180,-179.99,0,179.99,359.99}){
                var g=new Grid(lat,lon);
                for(int i=0;i<10000;i++){
                    double height=-12000+rng.NextDouble()*42000;
                    double radius=6371010+height,reach=145+rng.NextDouble()*4200;
                    double dx=(rng.NextDouble()*2-1)*reach,dz=(rng.NextDouble()*2-1)*reach;
                    double up=Math.Sqrt(radius*radius-dx*dx-dz*dz);
                    double north=up*Math.Sin(lat*Grid.Rad)+dz*g.Cos;
                    double along=up*g.Cos-dz*Math.Sin(lat*Grid.Rad);
                    double vLat=Math.Asin(north/radius)/Grid.Rad;
                    double vLon=lon+Math.Atan2(dx,along)/Grid.Rad+360*(i%3-1);
                    var window=new BuildingContacts.Window(vLat,vLon);
                    Check(window.MayReach(g,reach),"Culled a possible contact");
                    checkedPoints++;
                }
            }
            var local=new BuildingContacts.Window(51.51,-.12);
            for(int y=-32;y<32;y++)for(int x=-32;x<32;x++){
                if(local.MayReach(new Grid(51.51+y*.0137,-.12+x*.022),920))close++;
            }
            Check(close>0 && close<=25,"Remote district rejection");
            Console.WriteLine("PASS {0} geographic contacts including dateline, {1}/4096 candidate districts",checkedPoints,close);
        }
        static void Cache(){
            var c=new BuildingContacts();
            var d=new Destruction();
            for(int y=-32;y<32;y++)for(int x=-32;x<32;x++)
                d.All.Add(new Area{G=new Grid(51.51+y*.0137,-.12+x*.022)});
            var w=new BuildingContacts.Window(51.51,-.12);
            var selected=c.NearbyAreas(d,w);
            int count=selected.Count;
            Check(count>=9 && count<=25,"Bounded area cache");
            for(int i=0;i<600;i++){
                var sample=new BuildingContacts.Window(51.51+.0019*Math.Sin(i),-.12+.0019*Math.Cos(i));
                Check(c.NearbyAreas(d,sample).Count==count,"Small movements");
            }
            Check(d.Reads==4096,"Stationary map repeated the full search");
            var facility=new Area{IsFacility=true};
            d.All[0]=facility;d.AreaRevision++;
            Check(c.NearbyAreas(d,w).Contains(facility) && d.Reads==8192,"Same-size replacement");
            var moved=new BuildingContacts.Window(51.61,-.23);
            Check(c.NearbyAreas(d,moved).Contains(facility) && d.Reads==12288,"Motion and independent facility");
            c.ForgetWindow();
            Check(selected.Count==0,"Release retired regions");
            var rng=new Random(152);
            for(int i=0;i<100000;i++){
                double lat=rng.NextDouble()*180-90,lon=i%2==0?179.999:-179.999;
                var origin=new BuildingContacts.Window(lat,lon);
                var next=new BuildingContacts.Window(Math.Min(90,Math.Max(-90,lat+(rng.NextDouble()-.5)*.00399)),
                    lon+(rng.NextDouble()-.5)*.00399+360);
                var g=new Grid(Math.Min(90,Math.Max(-90,lat+.15*(rng.NextDouble()-.5))),lon+(rng.NextDouble()-.5)*(i%3==0?360:.3));
                double reach=145+rng.NextDouble()*4200;
                Check(origin.Covers(next) && (!next.MayReach(g,reach) || origin.MayReach(g,reach,true)),"Lost a padded contact");
            }
            Console.WriteLine("PASS 600 contact refreshes with one 4096-area scan, {0} cached candidates, 100000 moving windows",count);
        }
        public static void Main(){
            Bounds();Cache();
            foreach(int size in new[]{0,9,500,910,4096})new Flight().Run(size);
            Console.WriteLine("PASS platforms, optional contacts, damage mode, deactivation, second entry and removal");
        }
    }
}
