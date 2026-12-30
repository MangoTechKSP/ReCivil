using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ReCivil
{
    // The old slot substitution is specific to the public 1.0.5 Windows build.
    // 1.0.14 uses a separate control and leaves every native slot untouched.
    internal static class LegacyReCam
    {
        const string Owner="mangotech.recivil.recam105.position";
        const int Pin=3;
        const BindingFlags Members=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        static readonly Guid Module=new Guid("252c03ef-34b9-4985-846c-bed33e32c281");
        static Harmony patches;
        static MethodInfo update,draw,toggle,tick,paint;
        static FieldInfo cameraOwner,icons,replay,studio,director;
        static PropertyInfo pause,replaying,filming,taking,moving;
        static Texture2D[] slots;
        static Texture2D pin,original;
        static bool covered,failed;

        internal static void Install()
        {
            if(patches!=null || CurrentReCam.Installed)return;
            foreach(var asm in AppDomain.CurrentDomain.GetAssemblies()){
                if(asm.IsDynamic || asm.GetName().Name!="ReCam")continue;
                var api=asm.GetType("ReCam.CameraApi");
                if(api==null || api.GetMethod("PositionBusy",Members)!=null)return;
                if(CurrentReCam.Matches(asm)){CurrentReCam.Install(asm);return;}
                if(asm.GetName().Version!=new Version(1,0,5,0) || asm.ManifestModule.ModuleVersionId!=Module)return;
                try{
                    var scene=asm.GetType("ReCam.ReCamScene",true);
                    cameraOwner=api.GetField("owner",Members);
                    icons=asm.GetType("ReCam.ToolbarLayout",true).GetField("icons",Members);
                    pause=asm.GetType("ReCam.ToolbarApi",true).GetProperty("IsPaused",Members);
                    replay=scene.GetField("replay",Members);
                    studio=scene.GetField("studio",Members);
                    director=scene.GetField("director",Members);
                    replaying=replay.FieldType.GetProperty("Busy",Members);
                    filming=studio.FieldType.GetProperty("Busy",Members);
                    taking=studio.FieldType.GetProperty("RecordingCamera",Members);
                    moving=director.FieldType.GetProperty("Playing",Members);
                    update=scene.GetMethod("UpdateUI",Members);
                    draw=scene.GetMethod("DrawTopWindow",Members);
                    toggle=scene.GetMethod("Toggle",Members);
                    tick=asm.GetType("ReCam.ToolbarMotion",true).GetMethod("Tick",Members);
                    paint=asm.GetType("ReCam.ToolbarLayout",true).GetMethod("Paint",Members);
                    if(cameraOwner==null || icons?.FieldType!=typeof(Texture2D[]) || pause==null ||
                       replaying==null || filming==null || taking==null || moving==null ||
                       update==null || draw==null || toggle==null || tick==null || paint==null)return;
                    patches=new Harmony(Owner);
                    patches.Patch(update,prefix:new HarmonyMethod(typeof(LegacyReCam),nameof(BeforeUI)));
                    patches.Patch(tick,prefix:new HarmonyMethod(typeof(LegacyReCam),nameof(KeepBar)));
                    patches.Patch(paint,prefix:new HarmonyMethod(typeof(LegacyReCam),nameof(Highlight)));
                    patches.Patch(draw,prefix:new HarmonyMethod(typeof(LegacyReCam),nameof(BeforeDraw)),
                        finalizer:new HarmonyMethod(typeof(LegacyReCam),nameof(AfterDraw)));
                    Debug.Log("[ReCivil] ReCam 1.0.5 position shortcut active.");
                }catch(Exception e){
                    Uninstall();
                    Debug.LogWarning("[ReCivil] ReCam shortcut skipped. "+e.Message);
                }
                return;
            }
        }

        internal static bool Busy()
        {
            if(patches==null)return CurrentReCam.Busy();
            var scene=cameraOwner.GetValue(null);
            if(FlightDriver.Pause || ((Func<bool>)pause.GetValue(null))?.Invoke()==true)return true;
            if(scene==null)return false;
            var recorder=replay.GetValue(scene);
            var stage=studio.GetValue(scene);
            var shot=director.GetValue(scene);
            return (recorder!=null && (bool)replaying.GetValue(recorder)) ||
                (stage!=null && ((bool)filming.GetValue(stage) || (bool)taking.GetValue(stage))) ||
                (shot!=null && (bool)moving.GetValue(shot));
        }

        // requestedTab is only set by the old toolbar's GUI.Button on a completed click.
        // Do not open from mouse down, hover, a tab in the main window or a keyboard event.
        static void BeforeUI(object __instance,ref int ___requestedTab,bool ___hidden,bool ___visible)
        {
            if(failed || patches==null || !HighLogic.LoadedSceneIsFlight)return;
            try{
                bool showing=PositionApi.IsOpen();
                if(___requestedTab==Pin){
                    ___requestedTab=-1;
                    if(!___hidden && Application.isFocused){
                        if(showing){
                            PositionApi.Close();
                            showing=PositionApi.IsOpen();
                        }else{
                            bool blocked=Busy();
                            if(!blocked)showing=PositionApi.Open();
                            if(!showing)ScreenMessages.PostScreenMessage(
                                Texts.T(blocked?"Resume normal flight first":"Use the external flight view on Earth"),4,ScreenMessageStyle.UPPER_CENTER);
                        }
                    }
                }
                if(showing && !covered && ___visible)toggle.Invoke(__instance,null);
                covered=showing;
                // Leave UpdateUI running so hit testing, mouse locks and the
                // other toolbar items keep working while the pin is selected.
            }catch(Exception e){Disable(e);}
        }

        static void KeepBar(ref bool trigger)
        {
            if(!failed && patches!=null && PositionApi.IsOpen())trigger=true;
        }

        static void Highlight(ref int active)
        {
            if(!failed && patches!=null && PositionApi.IsOpen())active=Pin;
        }

        // The shared label is borrowed only inside the top bar draw. Even GUI.ExitGUI
        // must restore it, so the unrelated legacy main panel keeps its own labels.
        static void BeforeDraw(object ___top,string[] ___Tabs,out string __state)
        {
            __state=null;
            if(failed || patches==null || !HighLogic.LoadedSceneIsFlight)return;
            try{
                if(slots==null || !pin){
                    var current=(Texture2D[])icons.GetValue(___top);
                    if(current==null || current.Length<=Pin || ___Tabs.Length<=Pin)return;
                    pin=MakePin();
                    slots=current;
                    original=slots[Pin];
                    slots[Pin]=pin;
                }
                __state=___Tabs[Pin];
                ___Tabs[Pin]=Texts.T("Quick positioning");
            }catch(Exception e){Disable(e);}
        }

        static void AfterDraw(string[] ___Tabs,string __state)
        {
            if(__state!=null)___Tabs[Pin]=__state;
        }

        internal static Texture2D MakePin()
        {
            // Analytic outline on ReCam's 32-unit canvas, white transparent texels
            // for clean tinted mipmaps. Constructed lazily once per flight scene.
            const int size=96;
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float dx=Mathf.Abs((x+.5f)/3-16),dy=(y+.5f)/3-19;
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                float t=Mathf.Clamp01((dx*7.2f+(dy+15.5f)*10.7f)/(7.2f*7.2f+10.7f*10.7f));
                float a=dx-7.2f*t,b=dy+15.5f-10.7f*t;
                float d=Mathf.Min(Mathf.Abs(r-3.15f),Mathf.Sqrt(a*a+b*b));
                if(dy>=-4.8f)d=Mathf.Min(d,Mathf.Abs(r-8.65f));
                pixels[y*size+x]=new Color32(255,255,255,(byte)(255*Mathf.Clamp01(3.42f-3*d)));
            }
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true){
                name="ReCivil position",hideFlags=HideFlags.HideAndDontSave,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            image.SetPixels32(pixels);image.Apply(true,true);
            return image;
        }

        static void Disable(Exception e)
        {
            failed=true;
            RestoreIcon();
            Debug.LogWarning("[ReCivil] ReCam shortcut disabled. "+e.Message);
        }

        static void RestoreIcon()
        {
            if(slots!=null && ReferenceEquals(slots[Pin],pin))slots[Pin]=original;
            if(pin)UnityEngine.Object.Destroy(pin);
            slots=null;pin=original=null;
        }

        internal static void Uninstall()
        {
            CurrentReCam.Uninstall();
            var h=patches;
            patches=null;
            covered=failed=false;
            RestoreIcon();
            if(h==null)return;
            foreach(var method in new[]{draw,paint,tick,update}){
                try{h.Unpatch(method,HarmonyPatchType.All,Owner);}
                catch(Exception e){Debug.LogWarning("[ReCivil] ReCam hook cleanup: "+e.Message);}
            }
        }
    }
}
