using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        // The normal district list can contain hundreds of visual-only tiles.
        // Keep a separate index for permanent user-built landing surfaces.
        readonly List<Area> platforms=new List<Area>();
        bool mapSleeping;

        void MapFrame(){
            if(!mapSleeping){
                float light=Mathf.Max(0,nightLight);
                scene.Tick(earth,view,null,false);
                snow.Tick(earth,false,material,leaf);
                falls.Draw(earth,view,false,lite,light);
                geology?.Draw(earth,view,false,lite || modelDetail<48,light);
                cloudMirror.Tick(null,Quaternion.identity,false,light);
                Reflect(false,light);
                if(active)cityLights?.Suspend();
                else cityLights?.Clear();
                cars.Clear();pedestrians.Clear();
                foreach(var area in areas){
                    area.Visible(false,roads,blocks,view,lite,DetailFraction);
                    area.TrafficActive=area.WalkingActive=false;
                }
                mapSleeping=true;
            }
            if(!active)return;
            // A slow vessel can acquire a new contact even if none is live yet.
            // All other geometry stays stationary until the flight view returns.
            foreach(var area in solidBuildings && !damage ? areas : platforms)
                area.Rebase(earth);
        }
    }
}
