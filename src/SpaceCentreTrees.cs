using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    // The KSC overview has no Flight add-on, no city tiles and no flight
    // camera. Load only the filter for the current Parallax distribution.
    [KSPAddon(KSPAddon.Startup.SpaceCentre,false)]
    public sealed class SpaceCentreTrees : MonoBehaviour {
        ComputeShader filter;
        VegetationBridge bridge;
        CelestialBody earth;

        void Start(){
            if(PlayerPrefs.GetInt("ReCivil-0.1-enabled",1)==0 || !SystemInfo.supportsComputeShaders ||
                !GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale")) ||
                !AssemblyLoader.loadedAssemblies.Any(a=>a.name=="ParallaxContinued"))return;
            earth=FlightGlobals.GetBodyByName("Earth");
            if(!earth || Math.Abs(earth.Radius-Grid.R)>2000)return;
            AssetBundle bundle=null;
            try {
                bundle=AssetBundle.LoadFromFile(Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData","recivil.bundle"));
                if(!bundle)return;
                filter=bundle.LoadAsset<ComputeShader>("Assets/Filter.compute");
                if(filter)bridge=new VegetationBridge(filter,new List<Area>()){Mode=0};
            } catch(Exception e){Debug.LogWarning("[ReCivil] KSC tree filter unavailable: "+e.Message);}
            finally {if(bundle)bundle.Unload(false);}
        }
        void Update(){if(earth && bridge!=null)bridge.Tick(earth,true);}
        void OnDestroy(){
            bridge?.Dispose();
            if(filter)Destroy(filter);
        }
    }
}
