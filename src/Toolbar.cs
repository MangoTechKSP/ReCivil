using KSP.UI.Screens;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        ApplicationLauncherButton cityButton;
        Texture2D cityIcon;
        bool toolbarStarted;

        void StartToolbar(){
            if(toolbarStarted)return;
            toolbarStarted=true;
            GameEvents.onGUIApplicationLauncherReady.Add(AddCityButton);
            GameEvents.onGUIApplicationLauncherDestroyed.Add(ForgetCityButton);
            if(ApplicationLauncher.Ready)AddCityButton();
        }
        void StopToolbar(){
            if(!toolbarStarted)return;
            toolbarStarted=false;
            GameEvents.onGUIApplicationLauncherReady.Remove(AddCityButton);
            GameEvents.onGUIApplicationLauncherDestroyed.Remove(ForgetCityButton);
            RemoveCityButton();
            if(cityIcon)Destroy(cityIcon);
            cityIcon=null;
        }
        void ForgetCityButton(){cityButton=null;}
        void RemoveCityButton(){
            var old=cityButton;
            // Removal can invoke the stock toggle callback. Hiding the icon
            // from the settings window must leave the window itself open.
            cityButton=null;
            if(old && ApplicationLauncher.Instance)ApplicationLauncher.Instance.RemoveModApplication(old);
        }
        void AddCityButton(){
            if(!toolbarStarted || !showButton || cityButton || !ApplicationLauncher.Instance)return;
            if(!cityIcon)cityIcon=MakeCityIcon();
            cityButton=ApplicationLauncher.Instance.AddModApplication(
                OpenCityPanel,CloseCityPanel,null,null,null,null,ApplicationLauncher.AppScenes.FLIGHT,cityIcon);
            if(cityButton && panel)cityButton.SetTrue(false);
        }
        void SetToolbarVisible(bool value){
            if(value==showButton)return;
            showButton=value;
            PlayerPrefs.SetInt(Preference+"button",value?1:0);PlayerPrefs.Save();
            if(!value)RemoveCityButton();
            else if(ApplicationLauncher.Ready)AddCityButton();
        }
        void OpenCityPanel(){if(cityButton && !panel)OpenBrowser();}
        void CloseCityPanel(){if(cityButton)DismissPanel();}
        void DismissPanel(){
            panel=false;groundPick=false;navigation.Close();CancelSiteValidation();
            resetPanelFocus=true;pendingSite=null;pendingPad=false;confirmation=null;
            LeaveLaunchSites();ReleasePositionLock();RangeLock(false);
            Save();
        }
        void SetPanel(bool value){
            panel=value;
            if(!panel)DismissPanel();
            if(!cityButton)return;
            // Suppress launcher callbacks when Alt+Y or Save changes the state.
            if(panel)cityButton.SetTrue(false);
            else cityButton.SetFalse(false);
        }

        // Pixel-aligned windows and a stepped crown stay legible at stock size.
        internal static Texture2D MakeCityIcon(){
            const int size=38;
            var icon=new Texture2D(size,size,TextureFormat.RGBA32,false){
                name="ReCivil skyline",hideFlags=HideFlags.HideAndDontSave,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
            };
            var pixels=new Color32[size*size];
            Color32 dark=new Color32(10,26,39,255),aqua=new Color32(58,222,193,255);
            Color32 ivory=new Color32(224,251,255,255),orange=new Color32(255,151,48,255);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float dx=Mathf.Max(0,Mathf.Abs(x-18.5f)-11),dy=Mathf.Max(0,Mathf.Abs(y-18.5f)-11);
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                if(r>=7)continue;
                Color32 c=r>5.6f?new Color32(81,158,170,255):dark;
                if(y>=6 && x>=6 && x<=12 && y<18+(x-6)*.55f){
                    c=(x==8 || x==10) && y%3!=1 && y<17?dark:aqua;
                }
                if(y>=6 && x>=15 && x<=22 && (y<26 || (y<29 && x>=17 && x<=20))){
                    c=y<24 && y%3==0 && x>=17 && x<=20?dark:ivory;
                }
                if(y>=6 && x>=25 && x<=31 && y<25-(x-25)*.62f){
                    c=(x==27 || x==29) && y<20?dark:aqua;
                }
                if(x>=5 && x<=32 && y>=5 && y<=6)c=ivory;
                if(x>=18 && x<=19 && y>=29 && y<32)c=ivory;
                if((x-18.5f)*(x-18.5f)+(y-31.5f)*(y-31.5f)<3)c=orange;
                c.a=(byte)(255*Mathf.Clamp01(7-r));
                pixels[y*size+x]=c;
            }
            icon.SetPixels32(pixels);icon.Apply(false,true);
            return icon;
        }
    }
}
