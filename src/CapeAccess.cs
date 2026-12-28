using UnityEngine;

namespace ReCivil {
    internal sealed partial class SpaceportScene {
        readonly bool[] withdrawn=new bool[4];
        static bool Departing(Plot plot){
            var v=FlightGlobals.ActiveVessel;
            if(!v || !v.loaded || v.packed || v.LandedOrSplashed || v.situation!=Vessel.Situations.FLYING ||
               v.heightFromTerrain>360 || v.verticalSpeed<1)return false;
            double y=(v.latitude-plot.Lat)*111195;
            double x=Runway.Delta(v.longitude-plot.Lon)*111195*System.Math.Cos(plot.Lat*Grid.Rad);
            return x*x+y*y<235*235;
        }
        void AnimateArm(Plot plot,Site site){
            bool available=!site.Contact.LostSupport(plot.Pivot);
            if(site.Arm.activeSelf!=available)site.Arm.SetActive(available);
            if(!available || site.ArmContact.Damaged)return;
            if(Departing(plot))withdrawn[plot.Arm]=true;
            float target=withdrawn[plot.Arm]?1:0;
            if(!FlightDriver.Pause)site.Travel=Mathf.MoveTowards(site.Travel,target,Time.deltaTime/9f);
            float t=site.Travel;
            site.Arm.transform.localRotation=Quaternion.Euler(0,plot.Stowed*t*t*(3-2*t),0);
        }
        int panelArms;
        internal void Panel(){
            if(Event.current.type==EventType.Layout){
                panelArms=0;
                foreach(var plot in plots){
                    if(plot.Arm==0 || !showing.TryGetValue(plot,out var site) || !site.Arm ||
                       !site.Arm.activeSelf || site.Distance>5000*5000)continue;
                    panelArms|=1<<plot.Arm;
                }
            }
            if(panelArms==0)return;
            GUILayout.Space(5);
            GUILayout.Label(Texts.T("cape.access"));
            foreach(var plot in plots){
                if((panelArms & 1<<plot.Arm)==0)continue;
                GUILayout.BeginHorizontal();
                GUILayout.Label(Texts.Name(plot.Id,plot.Pad.Name),GUILayout.Width(231));
                string action=withdrawn[plot.Arm]?"cape.extend":"cape.stow";
                if(GUILayout.Button(Texts.T(action)))withdrawn[plot.Arm]=!withdrawn[plot.Arm];
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(4);
        }
    }
}
