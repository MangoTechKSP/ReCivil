#if STARBASE_MAP_OFFLINE
using System;

namespace ReCivil.MapTests {
    // The methods under test come from the tower and facility controllers.
    // Dummy roots count lifetime operations without loading a Unity player.
    public static class StarbaseMapChecks {
        sealed class Root {
            internal bool activeSelf=true;
            internal int hides;
            public static implicit operator bool(Root r){return r!=null;}
            internal void SetActive(bool active){
                if(!active)hides++;
                activeSelf=active;
            }
        }
        sealed class Facility {
            internal Root root=new Root();
            /* HIDE */
        }
        sealed class Tower {
            internal Root root=new Root();
            internal Facility[] facilities={new Facility(),new Facility(),new Facility()};
            internal bool SupportRequested;
            internal int guidanceResets;
            void ResetGuidance(){
                if(SupportRequested)throw new Exception("Rail owner lost");
                guidanceResets++;
            }
            /* PARK */
            internal bool Step(bool suspend){return ParkScenery(suspend);}
        }
        static void Check(bool value,string message){
            if(!value)throw new Exception(message);
        }
        public static void Run(){
            var t=new Tower();
            var first=t.root;
            var yard=t.facilities[2].root;
            for(int n=0;n<600;n++)Check(t.Step(true),"Hidden frame entered range culling");
            Check(t.guidanceResets==1 && first.hides==1 && !first.activeSelf,"Repeated sleep work");
            foreach(var f in t.facilities)Check(f.root.hides==1 && !f.root.activeSelf,"Facility not hidden");
            Check(!t.Step(false) && t.root==first && t.facilities[2].root==yard,"Wake must reuse roots");
            first.SetActive(true);
            foreach(var f in t.facilities)f.root.SetActive(true);
            t.SupportRequested=true;
            for(int i=0;i<600;i++)Check(!t.Step(true),"Support path was suspended");
            Check(first.activeSelf && yard.activeSelf && t.guidanceResets==1,"Support reset");
            t.SupportRequested=false;
            Check(t.Step(true) && first.hides==2 && yard.hides==2,"Missed support release");
            Check(!t.Step(false),"Ineligible flight must reach disposal");
            t.root=null;t.facilities[0].root=null;
            Check(t.Step(true) && t.guidanceResets==3 && yard.hides==2,"Partial yard");
            Check(!t.Step(false),"Missed contact transition");
            Console.WriteLine("PASS Starbase map parking, 600 hidden frames, 600 support frames, partial yard and return");
        }
    }
}
#endif
