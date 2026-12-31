#if DESK_LAYOUT_OFFLINE
using System;

namespace ReCivil.MapTests {
    // The real AirportSites event and OnGUI methods drive the tracker desk.
    // Count the automatic Layout passes Unity would start before the callback.
    public sealed class DeskLayoutChecks {
        enum EventType { Layout, Repaint, MouseDown, MouseUp }
        sealed class Event {
            public static readonly Event current=new Event();
            public EventType type;
            public int mousePosition;
        }
        struct Rect {
            public float width,height,x,y;
            public bool Contains(int position)=>position>0;
        }
        static class Application { public static bool isFocused=true; }
        static class HighLogic { public static bool LoadedSceneIsFlight; }
        static class Screen { public static int width=1600,height=900; }
        static class Mathf {
            public static float Min(float a,float b)=>Math.Min(a,b);
            public static float Max(float a,float b)=>Math.Max(a,b);
            public static float Clamp(float v,float lo,float hi)=>Math.Min(hi,Math.Max(lo,v));
        }
        static class GUILayout {
            public static float Width(float v)=>v;
            public static float Height(float v)=>v;
            public static Rect Window(int id,Rect r,Action<int> draw,string title,float w,float h){
                draw(id);r.width=w;r.height=h;return r;
            }
        }
        static class PlayerPrefs {public static string GetString(string key,string value)=>value;}
        static class Texts {
            internal static void Load(string folder,string language){}
            internal static string T(string key)=>key;
        }
        static class KSP {
            internal static class Localization {
                internal static class Localizer {public static string CurrentLanguage=>"en-us";}
            }
        }
        static class Vector2 {public static int zero=>0;}
        static class LaunchCatalog {public static object Read(bool retry)=>new object();}
        static class ControlTypes {public static int ALLBUTCAMERAS=>1;}
        static class InputLockManager {
            public static int sets,removes;
            public static void SetControlLock(int mask,string key){sets++;}
            public static void RemoveControlLock(string key){removes++;}
        }
        const string Lock="desk",Pref="prefix",DataFolder="data";
        bool installed,visible,blocked,hidden,typing,resetFocus,showDepartures,exitDepartures,openDepartures;
        bool actual=true,closeOnMouse,Supported=true;
        int scroll,writes,layoutPasses,windows;
        object directory,desk,launchSelection,deskButton;
        Rect rect;
        int GetInstanceID()=>13;
        void InstallDesk(){installed=true;}
        bool useGUILayout {set{Require(actual!=value,"duplicate native setter");actual=value;writes++;}}
        void DeskWindow(int id){
            Require(actual && deskReady && id==13,"drawing with a stale layout");
            windows++;
            if(closeOnMouse && Event.current.type==EventType.MouseUp)CloseDesk();
        }
        /* DESK_METHODS */
        static void Require(bool ok,string reason){if(!ok)throw new Exception(reason);}
        void Pass(EventType type,bool draws){
            if(type==EventType.Layout && actual)layoutPasses++;
            int prior=windows;
            Event.current.type=type;OnGUI();
            Require(windows==prior+(draws?1:0),"window count on "+type);
        }
        void Pair(bool draws){
            Pass(EventType.Layout,draws);Pass(EventType.Repaint,draws);
        }
        void Exercise(){
            OnEnable();Begin();
            for(int i=0;i<600;i++)Pair(false);
            Require(installed && !actual && writes==1 && layoutPasses==0,"closed tracking window");
            // The toolbar fires between Layout and Repaint.
            OpenDesk();Pass(EventType.MouseUp,false);Pass(EventType.Repaint,false);
            Pair(true);
            Require(!blocked && actual && layoutPasses==1,"opening");
            Event.current.mousePosition=1;Pair(true);
            Require(blocked,"pointer lock");
            HideUI();HideUI();
            Require(!actual && !blocked && !typing && resetFocus,"hidden lock");
            int initial=writes;
            for(int i=0;i<600;i++){Pair(false);OnApplicationFocus(true);}
            Require(writes==initial && layoutPasses==2,"hidden toolbar");
            ShowUI();Pass(EventType.Repaint,false);Pair(true);
            Event.current.mousePosition=0;typing=true;Pair(true);
            Require(blocked,"typing lock");
            Application.isFocused=false;OnApplicationFocus(false);Pair(false);
            Require(!actual && !blocked && !typing,"lost focus");
            Application.isFocused=true;OnApplicationFocus(true);
            Pass(EventType.MouseDown,false);Pair(true);
            Require(!blocked,"stale input");
            OnDisable();OnEnable();Pass(EventType.Repaint,false);Pair(true);
            closeOnMouse=true;Pass(EventType.MouseUp,true);Pair(false);
            Require(!actual && !visible && !blocked,"close inside window");
            closeOnMouse=false;HideUI();OpenDesk();Pair(false);
            ShowUI();Pass(EventType.Repaint,false);Pair(true);
            typing=true;Pair(true);Forget();Pair(false);
            Require(!blocked && !actual && !visible && InputLockManager.sets==InputLockManager.removes,"launcher destroyed");
            int parked=writes;
            for(int i=0;i<300;i++){HideUI();ShowUI();OnApplicationFocus(true);Pair(false);}
            Require(writes==parked,"closed event churn");
            Console.WriteLine("PASS tracking desk, 600 closed + 600 hidden frames, 300 idle transitions, "+
                writes+" setter calls, "+layoutPasses+" visible layouts, "+InputLockManager.sets+" balanced locks");
        }
        public static void Run(){
            new DeskLayoutChecks().Exercise();
            foreach(bool flight in new[]{false,true}){
                HighLogic.LoadedSceneIsFlight=flight;
                var other=new DeskLayoutChecks{Supported=flight};
                other.Begin();other.Pair(false);
                Require(!other.installed && !other.actual && other.layoutPasses==0,"flight or unsupported scene");
            }
        }
    }
}
#endif
