// Compiled together with src/MapFrame.cs. Calls are counted, not timed.
using System;
using System.Collections.Generic;

namespace UnityEngine {
    static class Mathf { public static float Max(float a,float b)=>Math.Max(a,b); }
    struct Quaternion { public static readonly Quaternion identity=new Quaternion(); }
}

namespace ReCivil {
    sealed class Area {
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
        readonly object view=new object(),earth=new object(),material=new object(),leaf=new object();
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
            platforms.Add(pad);
            solidBuildings=true;
            for(int i=0;i<60;i++)MapFrame();
            foreach(var a in areas)Check(a.Rebases==(a==pad?60:0),"Platform and damage mode");
            damage=false;
            MapFrame();
            foreach(var a in areas)Check(a.Rebases==(a==pad?61:1),"Acquire new building contact");
            active=false;
            MapFrame();
            Check(pad.Rebases==61,"Inactive body");
            platforms.Remove(pad);areas.Remove(pad);
            mapSleeping=false;
            MapFrame();
            Check(stops==2 && cityLights.Clears==1 && cityLights.Suspends==1,"Second map entry");
            active=true;solidBuildings=false;
            MapFrame();
            Check(pad.Rebases==61 && pad.Hides==1,"Retired platform");
        }
        public static void Main(){
            foreach(int size in new[]{0,9,500,910,4096})new Flight().Run(size);
            Console.WriteLine("PASS platforms, optional contacts, damage mode, deactivation, second entry and removal");
        }
    }
}
