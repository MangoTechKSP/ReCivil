using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // The released layout has ten fixed slots. The pin lives beside Row, with
    // its own press and deferred command, outside the native item arrays.
    internal sealed class CurrentReCam
    {
        const string Owner="mangotech.recivil.recam1014.position";
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
        const BindingFlags Static=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
        static readonly Guid Module=new Guid("294f8c12-55f7-439e-b4d0-a6cf5de6a71a");
        static CurrentReCam current;
        Harmony hooks;
        readonly MethodInfo[] targets;
        readonly MethodInfo toggle;
        readonly FieldInfo owner,top,motion,hidden,replay,studio,director;
        readonly PropertyInfo row,interactive,visible,pause,replaying,filming,taking,moving,drone;
        object scene,layout;
        Texture2D pin;
        Rect held;
        bool pressed,failed,room,requestedOpen;
        int heldFrame,requestedFrame;
        object requestedBy;
        Vessel requestedVessel;

        internal static bool Installed=>current!=null;
        internal static bool Matches(Assembly asm)=>!asm.IsDynamic && asm.GetName().Name=="ReCam" &&
            asm.GetName().Version==new Version(1,0,14,0) && asm.ManifestModule.ModuleVersionId==Module;

        static FieldInfo Field(Type type,string name,Type expected,BindingFlags flags=Instance){
            var field=type.GetField(name,flags);
            if(field==null || field.FieldType!=expected)throw new MissingFieldException(type.FullName,name);
            return field;
        }
        static PropertyInfo Property(Type type,string name,Type expected,BindingFlags flags=Instance){
            var p=type.GetProperty(name,flags);
            if(p==null || p.PropertyType!=expected || p.GetGetMethod(true)==null || p.GetIndexParameters().Length!=0)
                throw new MissingMemberException(type.FullName,name);
            return p;
        }
        static MethodInfo Method(Type type,string name,Type result,params Type[] args){
            var method=type.GetMethod(name,Instance,null,args,null);
            if(method==null || method.ReturnType!=result || method.ContainsGenericParameters)
                throw new MissingMethodException(type.FullName,name);
            return method;
        }
        CurrentReCam(Assembly asm){
            var api=asm.GetType("ReCam.CameraApi",true);
            var host=asm.GetType("ReCam.ReCamScene",true);
            var bar=asm.GetType("ReCam.ToolbarLayout",true);
            var travel=asm.GetType("ReCam.ToolbarMotion",true);
            owner=Field(api,"owner",typeof(object),Static);
            top=Field(host,"top",bar);
            motion=Field(bar,"Motion",travel);
            hidden=Field(host,"hidden",typeof(bool));
            Field(bar,"Strip",typeof(Rect));
            Field(host,"topWindow",typeof(Rect));
            Field(host,"paintTop",typeof(Action<Rect,Texture,Color>));
            Field(host,"visible",typeof(bool));
            Field(host,"requestedTab",typeof(int));
            Field(host,"requestedView",typeof(int));
            row=Property(bar,"Row",typeof(Rect));
            interactive=Property(travel,"Interactive",typeof(bool));
            visible=Property(travel,"Visible",typeof(bool));
            pause=Property(asm.GetType("ReCam.ToolbarApi",true),"IsPaused",typeof(Func<bool>),Static);
            replay=Field(host,"replay",asm.GetType("ReCam.ReplayController",true));
            studio=Field(host,"studio",asm.GetType("ReCam.FlightStudio",true));
            director=Field(host,"director",asm.GetType("ReCam.ShotDirector",true));
            replaying=Property(replay.FieldType,"Busy",typeof(bool));
            filming=Property(studio.FieldType,"Busy",typeof(bool));
            taking=Property(studio.FieldType,"RecordingCamera",typeof(bool));
            moving=Property(director.FieldType,"Playing",typeof(bool));
            drone=Property(director.FieldType,"DroneActive",typeof(bool));
            toggle=Method(host,"Toggle",typeof(void));
            targets=new[]{
                Method(bar,"Arrange",typeof(void),typeof(int),typeof(int),typeof(int),typeof(float),typeof(float),typeof(float)),
                Method(bar,"Pointed",typeof(bool),typeof(Vector2),typeof(bool)),
                Method(host,"DrawTopWindow",typeof(void),typeof(int)),
                Method(host,"UpdateTop",typeof(bool),typeof(Vector2))
            };
        }
        internal static void Install(Assembly asm){
            if(Installed || !Matches(asm))return;
            try{
                var link=new CurrentReCam(asm);
                current=link;
                link.hooks=new Harmony(Owner);
                var names=new[]{nameof(Arranged),nameof(Pointed),nameof(Drawn),nameof(Updated)};
                for(int i=0;i<names.Length;i++)
                    link.hooks.Patch(link.targets[i],postfix:new HarmonyMethod(typeof(CurrentReCam),names[i]));
                Debug.Log("[ReCivil] ReCam 1.0.14 position shortcut active.");
            }catch(Exception e){
                // PositionApi also checks camera ownership for transfers from
                // other panels. Keep the verified probes if only UI patching fails.
                if(current!=null){
                    current.failed=true;
                    current.RemoveHooks();
                }
                Debug.LogWarning("[ReCivil] ReCam 1.0.14 shortcut skipped. "+e.Message);
            }
        }
        internal static void Uninstall(){
            var link=current;
            if(link==null)return;
            current=null;
            link.RemoveHooks();
            link.Reset();
            if(link.pin)UnityEngine.Object.Destroy(link.pin);
        }
        void RemoveHooks(){
            if(hooks==null)return;
            bool removed=true;
            foreach(var method in targets){
                try{
                    if(Harmony.GetPatchInfo(method)?.Owners.Contains(Owner)==true)
                        hooks.Unpatch(method,HarmonyPatchType.All,Owner);
                }catch(Exception e){
                    removed=false;
                    Debug.LogWarning("[ReCivil] ReCam shortcut cleanup: "+e.Message);
                }
            }
            if(removed)hooks=null;
        }
        void Reset(){
            Cancel();
            room=false;
            scene=layout=null;
        }
        void Disable(Exception error){
            failed=true;
            Reset();
            Debug.LogWarning("[ReCivil] ReCam position shortcut disabled. "+error.Message);
        }
        internal static bool Busy(){
            var link=current;
            if(link==null)return false;
            if(FlightDriver.Pause || ((Func<bool>)link.pause.GetValue(null))?.Invoke()==true)return true;
            var host=link.owner.GetValue(null);
            if(host==null)return false;
            var recorder=link.replay.GetValue(host);
            var stage=link.studio.GetValue(host);
            var shot=link.director.GetValue(host);
            return recorder==null || stage==null || shot==null || (bool)link.replaying.GetValue(recorder) ||
                (bool)link.filming.GetValue(stage) || (bool)link.taking.GetValue(stage) ||
                (bool)link.moving.GetValue(shot) || (bool)link.drone.GetValue(shot);
        }
        static bool External(){
            if(!HighLogic.LoadedSceneIsFlight || !Application.isFocused || MapView.MapIsEnabled)return false;
            var camera=CameraManager.Instance;
            return camera!=null && camera.currentCameraMode!=CameraManager.CameraMode.IVA &&
                camera.currentCameraMode!=CameraManager.CameraMode.Internal && !PositionApi.CabinActive;
        }
        static Rect Button(Rect line)=>new Rect(line.x-line.height,line.y,line.height,line.height);
        static void Arranged(object __instance,ref Rect ___Strip){
            var link=current;
            if(link==null || link.failed)return;
            try{
                var host=link.owner.GetValue(null);
                if(!ReferenceEquals(host,link.scene))link.Reset();
                if(host==null || !ReferenceEquals(link.top.GetValue(host),__instance))return;
                link.scene=host;link.layout=__instance;
                var button=Button((Rect)link.row.GetValue(__instance));
                if(link.pressed && (button.x!=link.held.x || button.width!=link.held.width))link.Cancel();
                link.room=button.width>0 && button.x>=0;
                if(!link.room || !External()){link.Reset();return;}
                // Native tooltips recenter the window using Strip.width.
                float grow=Mathf.Max(0,___Strip.xMin-button.x);
                ___Strip.xMin-=grow;
                ___Strip.xMax+=grow;
            }catch(Exception e){link.Disable(e);}
        }
        bool Available(object bar){
            if(!room || !ReferenceEquals(bar,layout) || !ReferenceEquals(scene,owner.GetValue(null)) ||
               (bool)hidden.GetValue(scene) || !External())return false;
            var state=motion.GetValue(bar);
            return (bool)visible.GetValue(state) && (bool)interactive.GetValue(state);
        }
        Rect Hit(Rect button){
            if(pressed){
                button.yMin=Mathf.Min(button.yMin,held.yMin);
                button.yMax=Mathf.Max(button.yMax,held.yMax);
            }
            return button;
        }
        // Both the flight camera lock and ReVehicles query Pointed. Keep the
        // drag captured through MouseUp, even outside the animated button.
        static void Pointed(object __instance,Vector2 pointer,ref bool __result){
            var link=current;
            if(link==null || link.failed || __result)return;
            try{
                if(link.Available(__instance))
                    __result=link.pressed || Button((Rect)link.row.GetValue(__instance)).Contains(pointer);
            }catch(Exception e){link.Disable(e);}
        }
        static void Drawn(object __instance,object ___top,Rect ___topWindow,Action<Rect,Texture,Color> ___paintTop,
                          int ___requestedTab,int ___requestedView){
            var link=current;
            if(link==null || link.failed || !ReferenceEquals(__instance,link.scene))return;
            try{
                if(!link.Available(___top) || ___paintTop==null){link.Cancel();return;}
                if(___requestedTab>=0 || ___requestedView>=0){link.Cancel();return;}
                var button=Button((Rect)link.row.GetValue(___top));
                var area=link.Hit(button);
                area.position-=___topWindow.position;
                var e=Event.current;
                var type=e.type;
                bool over=area.Contains(e.mousePosition);
                if(type==EventType.Repaint){
                    if(!link.pin)link.pin=LegacyReCam.MakePin();
                    float inset=Mathf.Round(button.width*.15f)-(over?button.width*.036f:0);
                    var icon=new Rect(button.x+inset,button.y+inset,button.width-2*inset,button.height-2*inset);
                    Color old=GUI.color;
                    try{
                        ___paintTop(new Rect(icon.x,icon.y+1,icon.width,icon.height),link.pin,new Color(.035f,.12f,.19f,.72f));
                        ___paintTop(icon,link.pin,PositionApi.IsOpen()?new Color(.53f,.95f,1):over?new Color(1,.83f,.4f):Color.white);
                    }finally{GUI.color=old;}
                }
                // A hidden or replaced window may never receive MouseUp. Own
                // only our press flag, never Unity's global hotControl.
                if(e.button!=0)return;
                if(type==EventType.MouseDown && over && GUI.enabled && GUIUtility.hotControl==0){
                    e.Use();
                    link.Cancel();
                    if(PositionApi.CameraBusy())return;
                    link.pressed=true;link.held=button;
                    link.heldFrame=Time.frameCount;
                    link.requestedVessel=FlightGlobals.ActiveVessel;
                    return;
                }
                if(!link.pressed)return;
                if(type==EventType.MouseDrag){e.Use();return;}
                if(e.rawType!=EventType.MouseUp)return;
                bool valid=type==EventType.MouseUp && over && GUI.enabled && GUIUtility.hotControl==0 &&
                    unchecked((uint)(Time.frameCount-link.heldFrame))<=1;
                if(type==EventType.MouseUp)e.Use();
                link.pressed=false;
                if(!valid || !ReferenceEquals(link.requestedVessel,FlightGlobals.ActiveVessel) || PositionApi.CameraBusy()){
                    link.Cancel();return;
                }
                link.requestedOpen=!PositionApi.IsOpen();
                link.requestedFrame=Time.frameCount;
                link.requestedBy=__instance;
            }catch(ExitGUIException){throw;}
            catch(Exception e){link.Disable(e);}
        }
        void Cancel(){
            pressed=false;
            requestedBy=requestedVessel=null;
        }
        static void Updated(object __instance,object ___top,bool ___visible){
            var link=current;
            if(link==null || link.failed || !ReferenceEquals(__instance,link.scene))return;
            try{
                if(!link.Available(___top)){link.Cancel();return;}
                if(link.pressed){
                    if(unchecked((uint)(Time.frameCount-link.heldFrame))>1 ||
                       (!Input.GetMouseButton(0) && !Input.GetMouseButtonUp(0)) || PositionApi.CameraBusy() ||
                       !ReferenceEquals(link.requestedVessel,FlightGlobals.ActiveVessel))link.Cancel();
                    else link.heldFrame=Time.frameCount;
                }
                if(link.requestedBy==null || Time.frameCount==link.requestedFrame)return;
                bool valid=ReferenceEquals(link.requestedBy,__instance) && unchecked(Time.frameCount-link.requestedFrame)==1 &&
                    link.requestedVessel && ReferenceEquals(link.requestedVessel,FlightGlobals.ActiveVessel);
                link.Cancel();
                if(!valid || PositionApi.CameraBusy() || PositionApi.IsOpen()==link.requestedOpen)return;
                if(!link.requestedOpen)PositionApi.Close();
                else if(PositionApi.Open() && ___visible)link.toggle.Invoke(__instance,null);
            }catch(Exception e){link.Disable(e);}
        }
    }
}
