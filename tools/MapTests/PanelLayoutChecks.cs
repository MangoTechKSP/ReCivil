#if PANEL_LAYOUT_OFFLINE
using System;
namespace ReCivil.MapTests {
    public sealed class PanelLayoutChecks {
        // Inject the real Flight methods. The remaining code counts engine
        // calls and drives transition timing without a player or a GUI.
        enum EventType { Layout, MouseDown, Repaint }
        sealed class Event {
            public static readonly Event current=new Event();
            public EventType type;
            public int mousePosition=1;
        }
        struct Rect {
            public float width,height,x,y;
            public bool Contains(int position)=>position>0;
        }
        static class MapView { public static bool MapIsEnabled; }
        static class Application { public static bool isFocused=true; }
        static class Screen { public const int width=1600,height=900; }
        static class Mathf {
            public static float Min(float a,float b)=>Math.Min(a,b);
            public static float Max(float a,float b)=>Math.Max(a,b);
            public static float Clamp(float v,float lo,float hi)=>Math.Min(hi,Math.Max(lo,v));
        }
        static class GUILayout {
            public static int calls;
            public static float Width(float v)=>v;
            public static float Height(float v)=>v;
            public static Rect Window(int id,Rect r,Action<int> draw,string title,float w,float h){
                calls++;draw(id);r.width=w;r.height=h;return r;
            }
        }
        sealed class Route { public int Width=618,Height=542; }
        readonly Route navigation=new Route();
        bool panel,hidden,enabled=true,material=true,deskTyping=false,placeTyping=false;
        bool actual=true;
        int writes,layouts,passes,windows,lockCalls,page=6;
        bool useGUILayout {set{Require(actual!=value,"redundant native setter");actual=value;writes++;}}
        bool ShowingPosition=>panel && !hidden && !MapView.MapIsEnabled && page>=6;
        Rect rect;
        int GetInstanceID()=>17;
        void ApplyNavigation(){Require(Event.current.type==EventType.Layout,"navigation outside Layout");layouts++;}
        void RangeLock(bool value){lockCalls++;}
        void Window(int id){Require(actual && id==17,"drawing with layout disabled");windows++;}
        /* PANEL_METHODS */
        static void Require(bool value,string reason){if(!value)throw new Exception(reason);}
        void Frame(bool map){
            MapView.MapIsEnabled=map;
            SyncPanelLayout(map);
            if(actual)passes++;
        }
        void EventPass(EventType type,bool draw){
            int w=windows,a=layouts;
            Event.current.type=type;OnGUI();
            Require(windows==w+(draw?1:0),"draw "+type);
            Require(layouts==a+(draw && type==EventType.Layout?1:0),"route "+type);
        }
        void Pair(bool draw){
            EventPass(EventType.Layout,draw);EventPass(EventType.Repaint,draw);
        }
        void Exercise(){
            for(int i=0;i<600;i++){Frame(false);Pair(false);}
            Require(writes==1 && passes==0 && windows==0,"closed flight costs");
            // A late toolbar open can first arrive during Repaint.
            panel=true;EventPass(EventType.Repaint,false);
            Frame(false);EventPass(EventType.MouseDown,false);Pair(true);
            Require(writes==2 && windows==2 && lockCalls==1,"opening");
            for(int i=0;i<600;i++){Frame(true);Pair(false);}
            Require(writes==3 && passes==1 && windows==2 && lockCalls==1,"steady hidden map");
            MapView.MapIsEnabled=false;EventPass(EventType.Repaint,false);
            Frame(false);EventPass(EventType.Repaint,false);Pair(true);
            Require(writes==4 && windows==4 && lockCalls==2,"map return");
            // Change map state after LateUpdate, then return before another
            // LateUpdate. An old layout is unsafe even when useGUILayout is on.
            MapView.MapIsEnabled=true;Pair(false);
            MapView.MapIsEnabled=false;EventPass(EventType.MouseDown,false);Pair(true);
            hidden=true;Frame(false);Pair(false);hidden=false;Frame(false);Pair(true);
            Application.isFocused=false;Pair(false);Application.isFocused=true;
            EventPass(EventType.Repaint,false);Pair(true);
            page=0;Application.isFocused=false;Pair(true);Application.isFocused=true;
            panel=false;Frame(false);Pair(false);
            int parked=writes;
            for(int i=0;i<300;i++){panel=!panel;Frame(true);Pair(false);}
            Require(parked==writes,"map hotkey toggled layout");
            panel=true;Frame(false);Pair(true);
            Require(actual && windows==GUILayout.calls && windows==2*layouts,"reopen and layout balance");
            Console.WriteLine("Panel layout passed, 600 closed frames, 600 map frames, 300 hidden panel toggles, "+writes+" transitions and "+layouts+" visible layouts.");
        }
        public static void Run(){new PanelLayoutChecks().Exercise();}
    }
}
#endif
