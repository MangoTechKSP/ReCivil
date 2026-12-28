using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Frame coordinates are metres east and north of each architectural
    // datum. Only the selected beds receive underplanting. No airport-wide
    // noise field or texture classification is used to choose their location.
    public static class Gardens {
        public struct Sprig {
            public Vector3 Position;
            public int Model;
            public float Yaw,Scale;
            public uint Seed;
        }
        public struct Bed {
            public Vector2 Centre;
            public float Radius,Angle,Lift;
            public int Tree,Border;
        }
        // Use a common origin at each mapped bed, even when crossing tile
        // boundaries. Each individual stem has a single owning tile.
        public static void Collect(Grid grid,bool terminals){
            if(grid.Distant)return;
            void Plot(double lat,double lon,float east,float north,float radius,float angle,int tree,int border,float lift=0){
                if(Math.Abs(lat-grid.Lat)>.04)return;
                var p=grid.Local(lat+north/111195.0,lon+east/(111195*Math.Cos(lat*Grid.Rad)));
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))>grid.Size*.5f+radius+9)return;
                if(grid.Beds==null)grid.Beds=new List<Bed>();
                grid.Beds.Add(new Bed{Centre=p,Radius=radius,Angle=angle,Tree=tree,Border=border,Lift=lift});
            }
            // Cape cabbage-palm margins and low scrub. These sit outside the
            // launch grounds and paved faces, on the support-campus edges.
            // Retain the normal Gardens.Plant water, clearing and road checks.
            if(Math.Abs(grid.Lat-28.58)<.068 && Math.Abs(grid.Lon+80.61)<.11) {
                Plot(28.586116,-80.651013,162,5,3.6f,34,0,21);
                Plot(28.586116,-80.651013,182,10,3.3f,81,0,21);
                Plot(28.586116,-80.651013,207,14,2.7f,15,-1,21);
                Plot(28.586116,-80.651013,245,-4,3.4f,212,0,21);
                Plot(28.586116,-80.651013,-176,-167,3.2f,182,-1,21);
                Plot(28.586116,-80.651013,367,-445,4.4f,187,0,21);
                Plot(28.586116,-80.651013,384,-425,5.4f,91,0,21);
                Plot(28.608389,-80.604333,136,-474,4.4f,16,-1,21);
                Plot(28.608389,-80.604333,-62,-455,4.1f,177,-1,21);
                Plot(28.608389,-80.604333,-59,-485,4.8f,79,-1,21);
                Plot(28.608389,-80.604333,-64,-516,4.1f,145,-1,21);
                Plot(28.56194122,-80.57735736,-103,-233,4.5f,112,-1,21);
                Plot(28.56194122,-80.57735736,-98,-242,3.7f,172,-1,21);
                Plot(28.56194122,-80.57735736,57,-231,4.8f,96,-1,21);
                Plot(28.56194122,-80.57735736,54,-242,3.9f,52,-1,21);
                Plot(28.58341025,-80.58303644,-130,-564,5.1f,191,-1,21);
                Plot(28.58341025,-80.58303644,-126,-551,5.6f,120,-1,21);
                Plot(28.58341025,-80.58303644,48,-572,4.8f,44,-1,21);
                Plot(28.58341025,-80.58303644,41,-553,5.5f,102,-1,21);
                Plot(28.58341025,-80.58303644,51,-592,4.2f,186,-1,21);
            }
            if(terminals){
                // Native coastal scrub, kept off pavement and wet meadow.
                Plot(34.73443329,-120.56683984,1.53f,-46.1f,5,53,-1,21);
                Plot(34.73443329,-120.56683984,25.8f,-72.02f,4,6,-1,21);
                Plot(34.73443329,-120.56683984,28.08f,-47.97f,2.6f,84,-1,21);
                // KTTS coordinates use the canonical 15-to-33 runway heading.
                if(Math.Abs(grid.Lat-28.615)<.05){
                    const double lat=28.6148893,lon=-80.69437095;
                    double east=-80.6826803-lon,north=28.5970261-lat;
                    double heading=Math.Atan2(east*Math.Cos(lat*Grid.Rad),north);
                    void Scrub(float x,float z,float r,float az){
                        Plot(lat,lon,(float)(x*Math.Cos(heading)+z*Math.Sin(heading)),
                            (float)(z*Math.Cos(heading)-x*Math.Sin(heading)),r,az,-1,21);
                    }
                    Scrub(-439,124,4,58);Scrub(-431,68,5,36);Scrub(-482,2183,1.5f,42);
                }
                Plot(TerminalRJTT.Lat,TerminalRJTT.Lon,-1239.8f,-938.6f,6f,50,5,22);
                Plot(TerminalRJTT.Lat,TerminalRJTT.Lon,-1268.4f,-955.1f,3f,147,2,23);
                Plot(TerminalRJTT.Lat,TerminalRJTT.Lon,112.2f,-10.3f,1.8f,80,-1,22);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,82.86f,-391.69f,1.78f,35.5f,-1,22,.13f);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,114.61f,-369.05f,1.78f,35.5f,-1,23,.13f);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,147.99f,-345.24f,1.78f,35.5f,-1,22,.13f);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,240.8f,-279.04f,1.78f,35.5f,-1,23,.13f);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,274.18f,-255.23f,1.78f,35.5f,-1,22,.13f);
                Plot(TerminalRKSI.Lat,TerminalRKSI.Lon,305.93f,-232.58f,1.78f,35.5f,-1,23,.13f);
                Plot(TerminalFAOR.Lat,TerminalFAOR.Lon,-202.6f,61.1f,7f,84,5,22);
                Plot(TerminalFAOR.Lat,TerminalFAOR.Lon,-164.2f,43.9f,4f,56,-1,23);
                Plot(TerminalFAOR.Lat,TerminalFAOR.Lon,-336.2f,-272.5f,4f,133,-1,21);
                Plot(TerminalYSSY.Lat,TerminalYSSY.Lon,-232.16f,51.32f,5.8f,66,5,22);
                Plot(TerminalYSSY.Lat,TerminalYSSY.Lon,-187.11f,126.82f,4.1f,125,0,23);
                Plot(TerminalYSSY.Lat,TerminalYSSY.Lon,-341.43f,-7.98f,2.4f,41,-1,22);
                Plot(TerminalKLAX.Lat,TerminalKLAX.Lon,690.74f,120.63f,2.6f,80,0,23);
                Plot(TerminalKLAX.Lat,TerminalKLAX.Lon,636.14f,115.1f,2.6f,24,-1,22);
                Plot(TerminalKLAX.Lat,TerminalKLAX.Lon,648.17f,181.57f,2.6f,58,0,23);
                Plot(TerminalSBGR.Lat,TerminalSBGR.Lon,-169.82f,268.37f,2.5f,47,-1,22);
                Plot(TerminalSBGR.Lat,TerminalSBGR.Lon,-148.56f,270.61f,2.4f,25,-1,23);
                Plot(TerminalSBGR.Lat,TerminalSBGR.Lon,-727.66f,109.35f,2.5f,66,-1,22);
                Plot(TerminalSBGR.Lat,TerminalSBGR.Lon,-689.86f,125.99f,2.5f,29,-1,23);
                Plot(TerminalKJFK.Lat,TerminalKJFK.Lon,234.8f,652f,1.55f,90,-1,22);
                Plot(TerminalKJFK.Lat,TerminalKJFK.Lon,234.3f,675f,1.55f,90,-1,23);
                Plot(TerminalKJFK.Lat,TerminalKJFK.Lon,230.5f,685f,1.5f,50,-1,22);
                Plot(TerminalLFPG.Lat,TerminalLFPG.Lon,1588f,-464f,5f,97,-1,22);
                Plot(TerminalLFPG.Lat,TerminalLFPG.Lon,1670f,-460f,4f,73,-1,23);
                Plot(TerminalLFPG.Lat,TerminalLFPG.Lon,-1713f,446f,1.5f,154,-1,22);
                Plot(TerminalEHAM.Lat,TerminalEHAM.Lon,42.37f,-131.6f,6.3f,74,-1,23);
                Plot(TerminalEHAM.Lat,TerminalEHAM.Lon,-286.07f,-67.29f,5.3f,25,-1,22);
                Plot(TerminalEHAM.Lat,TerminalEHAM.Lon,-330.19f,43.5f,3.1f,83,-1,22);
                Plot(TerminalOMDB.Lat,TerminalOMDB.Lon,-300.9f,-295.2f,4.5f,35,5,22);
                Plot(TerminalOMDB.Lat,TerminalOMDB.Lon,-280.6f,-310f,4f,36,-1,23);
                Plot(TerminalOMDB.Lat,TerminalOMDB.Lon,-139.7f,-397.7f,4f,20,5,22);
                Plot(TerminalRJAA.Lat,TerminalRJAA.Lon,-217.62f,676.8f,3.6f,60,-1,22);
                Plot(TerminalRJAA.Lat,TerminalRJAA.Lon,-119.99f,572.73f,1.7f,76,-1,23);
                Plot(TerminalKORD.Lat,TerminalKORD.Lon,-536.8f,-17f,5.3f,37,-1,22);
                Plot(TerminalKORD.Lat,TerminalKORD.Lon,-387.8f,-129.8f,6.4f,130,-1,23);
                Plot(TerminalKORD.Lat,TerminalKORD.Lon,-577.5f,275.25f,4.2f,26,-1,22);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,-1284f,100f,2.6f,19,-1,22);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,-1245f,137f,2.6f,62,-1,23);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,-1257f,-124f,2.6f,105,-1,22);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,-961f,148f,2.6f,148,-1,23);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,1398f,113f,2.6f,11,-1,22);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,1378f,117f,2.6f,54,-1,23);
                Plot(TerminalKATL.Lat,TerminalKATL.Lon,1414f,57f,2.6f,97,-1,22);
                Plot(TerminalEDDF.Lat,TerminalEDDF.Lon,-646.83f,1079.85f,3.6f,70,-1,22);
                Plot(TerminalEDDF.Lat,TerminalEDDF.Lon,1012.88f,1311.52f,3.8f,108,-1,23);
                Plot(TerminalEDDF.Lat,TerminalEDDF.Lon,748.24f,-1538.35f,3.1f,54,-1,22);
                Plot(TerminalKDFW.Lat,TerminalKDFW.Lon,110.6f,46.7f,4f,66,-1,22);
                Plot(TerminalKDFW.Lat,TerminalKDFW.Lon,-107.9f,878.9f,4f,68,-1,23);
                Plot(TerminalKDFW.Lat,TerminalKDFW.Lon,181.2f,-101.6f,3.5f,58,-1,22);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,380.8f,209.2f,2.5f,55,-1,22);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,-253.2f,-133.6f,2.5f,68,-1,23);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,-196.3f,-227.2f,2.5f,81,-1,22);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,-292.3f,-221.4f,2.5f,94,-1,23);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,140.4f,10.1f,2.5f,107,-1,22);
                Plot(TerminalRCTP.Lat,TerminalRCTP.Lon,61.1f,134.4f,2.5f,120,-1,23);
                Plot(TerminalLEMD.Lat,TerminalLEMD.Lon,-1097.26f,28.95f,2.4f,88,-1,22);
                Plot(TerminalLEMD.Lat,TerminalLEMD.Lon,-1762.89f,-193.69f,4f,73,-1,23);
                Plot(TerminalLEMD.Lat,TerminalLEMD.Lon,-1736.1f,202.72f,4.3f,132,-1,22);
                Plot(TerminalKSEA.Lat,TerminalKSEA.Lon,354.0f,-220.5f,3.2f,34,5,22);
                Plot(TerminalKSEA.Lat,TerminalKSEA.Lon,344.2f,133.1f,3f,302,5,23);
                Plot(TerminalKSEA.Lat,TerminalKSEA.Lon,394.2f,280.6f,2f,72,-1,22);
                Plot(TerminalEDDM.Lat,TerminalEDDM.Lon,-309.36f,22.31f,2.2f,65,-1,22);
                Plot(TerminalEDDM.Lat,TerminalEDDM.Lon,-165.99f,39.08f,2.1f,15,-1,23);
                Plot(TerminalEDDM.Lat,TerminalEDDM.Lon,-189.32f,-181.45f,1.8f,49,-1,22);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,359.7f,-42.7f,1.78f,36,-1,22);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,-337f,139.1f,1.78f,83,-1,23);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,-335.1f,174.8f,1.78f,130,-1,22);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,-328.1f,206.0f,1.78f,177,-1,23);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,266.8f,243.3f,1.78f,224,-1,22);
                Plot(TerminalVTBS.Lat,TerminalVTBS.Lon,293.3f,290.2f,1.78f,271,-1,23);
                Plot(TerminalCYVR.Lat,TerminalCYVR.Lon,270.7f,-78.2f,4.5f,31,2,22);
                Plot(TerminalCYVR.Lat,TerminalCYVR.Lon,468.6f,-106.1f,4f,173,7,23);
                Plot(TerminalCYVR.Lat,TerminalCYVR.Lon,495.7f,-119.5f,4.1f,60,2,22);
                Plot(TerminalLSZH.Lat,TerminalLSZH.Lon,158.37f,-653.53f,2.6f,65,-1,22);
                Plot(TerminalLSZH.Lat,TerminalLSZH.Lon,291.48f,-514.04f,2.0f,15,-1,23);
                Plot(TerminalLSZH.Lat,TerminalLSZH.Lon,327.64f,-363.09f,2.3f,49,-1,22);
                Plot(TerminalCYYZ.Lat,TerminalCYYZ.Lon,-106f,558.3f,5.8f,71,5,22);
                Plot(TerminalCYYZ.Lat,TerminalCYYZ.Lon,212.5f,618.7f,6.3f,33,0,23);
                Plot(TerminalCYYZ.Lat,TerminalCYYZ.Lon,149.6f,617.4f,3.2f,132,-1,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,26.6f,-446.4f,2.84f,31,2,23);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,65.2f,-435.1f,2.84f,58,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,-9.8f,-452.4f,2.84f,85,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,-93.3f,-309.2f,2.84f,112,2,23);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,-93.4f,-266.1f,2.84f,139,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,291.9f,-162.8f,2.84f,166,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,302.7f,-339.5f,2.84f,193,2,23);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,324.2f,-317.9f,2.84f,220,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,255.4f,-125.7f,2.84f,247,2,22);
                Plot(TerminalOTHH.Lat,TerminalOTHH.Lon,317.3f,-204.3f,2.84f,274,2,23);
                Plot(TerminalLTFM.Lat,TerminalLTFM.Lon,267.76f,-522.67f,4.7f,61,-1,22);
                Plot(TerminalLTFM.Lat,TerminalLTFM.Lon,209.37f,-637.97f,3.5f,87,-1,23);
                Plot(TerminalLTFM.Lat,TerminalLTFM.Lon,330.5f,-693.29f,3.1f,48,-1,23);
                Plot(TerminalKMIA.Lat,TerminalKMIA.Lon,350.8f,112.6f,6.7f,47,2,22);
                Plot(TerminalKMIA.Lat,TerminalKMIA.Lon,379.6f,171.9f,6.4f,78,2,23);
                Plot(TerminalKMIA.Lat,TerminalKMIA.Lon,526.3f,-21.6f,8.1f,84,2,23);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,117f,536f,4.2f,27,-1,23);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-3f,536f,4.2f,46,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,82f,536f,4.2f,65,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,32f,536f,4.2f,84,-1,23);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-28f,516f,4.2f,103,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,102f,506f,4.2f,122,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,12f,506f,4.2f,141,-1,23);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-2100f,-337f,5.2f,160,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-2130f,-352f,5.2f,179,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-2085f,-307f,5.2f,198,-1,23);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-2170f,-367f,5.2f,217,2,22);
                Plot(TerminalVABB.Lat,TerminalVABB.Lon,-2075f,-362f,5.2f,236,2,22);
                Plot(TerminalLIRF.Lat,TerminalLIRF.Lon,500.6f,-202.5f,4.8f,61,5,22);
                Plot(TerminalLIRF.Lat,TerminalLIRF.Lon,721.9f,-345.7f,4f,127,-1,23);
                Plot(TerminalLIRF.Lat,TerminalLIRF.Lon,310.9f,-535.2f,5.3f,47,5,23);
                Plot(TerminalMMMX.Lat,TerminalMMMX.Lon,403.9f,-1728.8f,8.43f,36,2,22);
                Plot(TerminalMMMX.Lat,TerminalMMMX.Lon,478f,-1672.1f,5.71f,85,2,23);
                Plot(TerminalMMMX.Lat,TerminalMMMX.Lon,377.6f,-1820.5f,5.43f,115,2,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-240.64f,158.48f,3.53f,22,2,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-244.04f,168.94f,4.0f,61,2,23);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-206.09f,168.64f,3.2f,100,1,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-206.63f,180.02f,3.43f,139,2,23);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-201.49f,190.1f,3.1f,178,2,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-189.62f,211.83f,3.9f,37,1,23);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-171.15f,187.33f,3.68f,76,2,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-168.75f,199.67f,3.35f,115,-1,23);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-141.93f,204.17f,3.31f,154,2,22);
                Plot(TerminalZSPD.Lat,TerminalZSPD.Lon,-133.2f,208.05f,3.45f,13,1,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,294f,25f,3.85f,13,-1,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,396f,1f,4.5f,72,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,330f,19f,4.5f,131,2,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,366f,7f,3.85f,10,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,258f,1f,4.5f,69,-1,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,162f,79f,4.5f,128,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,258f,-29f,3.85f,7,2,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,3682f,910f,4.5f,66,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,3670f,1120f,4.5f,125,-1,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,3664f,880f,3.85f,4,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,3664f,1090f,4.5f,63,2,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,825f,173f,4.5f,122,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,789f,173f,3.85f,1,-1,22);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,741f,185f,4.5f,60,2,23);
                Plot(TerminalVIDP.Lat,TerminalVIDP.Lon,855f,161f,4.5f,119,2,22);
                Plot(TerminalSBGL.Lat,TerminalSBGL.Lon,-450.3f,577.2f,7.81f,23,0,22);
                Plot(TerminalSBGL.Lat,TerminalSBGL.Lon,-317.9f,480.1f,8.36f,92,2,23);
                Plot(TerminalSBGL.Lat,TerminalSBGL.Lon,209.5f,169.3f,7.12f,166,2,22);
                Plot(TerminalHECA.Lat,TerminalHECA.Lon,44f,289f,6.51f,12,0,22);
                Plot(TerminalHECA.Lat,TerminalHECA.Lon,8f,277f,6.13f,40,0,23);
                Plot(TerminalHECA.Lat,TerminalHECA.Lon,-112f,217f,5.81f,58,2,22);
                Plot(TerminalHECA.Lat,TerminalHECA.Lon,575f,1755f,6.13f,98,2,23);
                Plot(TerminalHECA.Lat,TerminalHECA.Lon,479f,1719f,6.05f,172,0,22);
                Plot(TerminalLIMC.Lat,TerminalLIMC.Lon,-592.42f,-113.19f,9f,70,2,22);
                Plot(TerminalLIMC.Lat,TerminalLIMC.Lon,-647.18f,-32.26f,4f,11,-1,22);
                Plot(TerminalLIMC.Lat,TerminalLIMC.Lon,393.39f,2331.55f,4f,35,-1,23);
                Plot(TerminalLIMC.Lat,TerminalLIMC.Lon,345.06f,2317.81f,5f,95,-1,22);
                Plot(TerminalSAEZ.Lat,TerminalSAEZ.Lon,-228.33f,-135.94f,5.31f,22,-1,23);
                Plot(TerminalSAEZ.Lat,TerminalSAEZ.Lon,-44.89f,275.35f,4.16f,62,-1,22);
                Plot(TerminalSAEZ.Lat,TerminalSAEZ.Lon,-286.15f,157.02f,11.24f,139,2,22);
                Plot(TerminalLEBL.Lat,TerminalLEBL.Lon,9.62f,-206.64f,7.15f,19,2,22);
                Plot(TerminalLEBL.Lat,TerminalLEBL.Lon,-110.25f,133.26f,6.14f,48,2,23);
                Plot(TerminalLEBL.Lat,TerminalLEBL.Lon,40.11f,-167.45f,4.85f,65,-1,22);
                Plot(TerminalLEBL.Lat,TerminalLEBL.Lon,85.78f,-154.32f,8.47f,110,-1,23);
                Plot(TerminalEKCH.Lat,TerminalEKCH.Lon,366.32f,247.26f,3f,17,-1,22);
                Plot(TerminalEKCH.Lat,TerminalEKCH.Lon,204.28f,544.64f,9f,23,0,23);
                Plot(TerminalEKCH.Lat,TerminalEKCH.Lon,262.65f,336.53f,4f,54,1,22);
                Plot(TerminalEKCH.Lat,TerminalEKCH.Lon,1036.49f,479.63f,6f,110,-1,23);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-146.23f,-2.43f,4f,52,2,22);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-157.83f,-5.5f,4f,18,-1,23);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-151.37f,-53.44f,3.5f,22,-1,22);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-148.31f,-65.04f,3.5f,64,-1,23);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-145.24f,-76.64f,3.5f,48,2,22);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-142.17f,-88.25f,3.5f,77,-1,23);
                Plot(TerminalFACT.Lat,TerminalFACT.Lon,-139.11f,-99.85f,3.5f,105,-1,22);
                Plot(TerminalSCEL.Lat,TerminalSCEL.Lon,-174.91f,224.15f,5.19f,84,-1,22);
                Plot(TerminalSCEL.Lat,TerminalSCEL.Lon,-53.58f,285.97f,3.51f,52,2,23);
                Plot(TerminalSCEL.Lat,TerminalSCEL.Lon,39.2f,325.43f,3.31f,23,-1,22);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-17.51f,153.24f,3.84f,45,2,22);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-63.41f,188.19f,3.75f,22,2,23);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-36.55f,159.37f,3.34f,100,-1,22);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-43.86f,131.47f,3.54f,19,-1,23);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-63.02f,150.25f,3.1f,63,-1,22);
                Plot(TerminalNZAA.Lat,TerminalNZAA.Lon,-28.07f,196.15f,3.12f,37,-1,23);
                Plot(TerminalYMML.Lat,TerminalYMML.Lon,180.07f,-102.52f,3.42f,94,-1,23);
                Plot(TerminalYMML.Lat,TerminalYMML.Lon,136.12f,-162.08f,3.55f,15,2,22);
                Plot(TerminalYMML.Lat,TerminalYMML.Lon,156.96f,-169.73f,3.17f,96,-1,23);
                // The gardens south of Jewel, outside both viaducts.
                Plot(TerminalWSSS.Lat,TerminalWSSS.Lon,-236.2f,-335,6,60,0,22);
                Plot(TerminalWSSS.Lat,TerminalWSSS.Lon,-144.3f,-374.4f,6,120,0,23);
                // Beijing Capital T3. On top of the modelled island surface,
                // including the 15 cm terminal clearance above the terrain.
                void Island(float x,float z,float az){
                    Plot(TerminalZBAA.Lat,TerminalZBAA.Lon,x,z,2.2f,az,-1,22,.34f);
                }
                Island(119.88f,-1846.15f,36);Island(151.64f,-1842.25f,79);Island(186.38f,-1837.99f,121);
                Island(263.80f,-1828.48f,127);Island(298.54f,-1824.21f,84);Island(330.30f,-1820.31f,42);
                // Low planting on either side of Denver's transit station.
                Plot(TerminalKDEN.Lat,TerminalKDEN.Lon,57.83f,-347.83f,8,25,-1,23);
                Plot(TerminalKDEN.Lat,TerminalKDEN.Lon,-59,-351,8,155,-1,21);
                // SFO's three planted islands sit inside separate curved ramps.
                Plot(TerminalKSFO.Lat,TerminalKSFO.Lon,-185.25f,-61.79f,5,124,-1,22);
                Plot(TerminalKSFO.Lat,TerminalKSFO.Lon,-176.72f,23.30f,5,46,2,23);
                Plot(TerminalKSFO.Lat,TerminalKSFO.Lon,-131.84f,-124.76f,6,204,5,22);
                // Interchange Plaza, clear of the six bridge landings.
                Plot(TerminalEGLL.Lat,TerminalEGLL.Lon,-111,71,4.5f,0,1,23);
                Plot(TerminalEGLL.Lat,TerminalEGLL.Lon,-111,40,4,180,1,23);
                Plot(TerminalEGLL.Lat,TerminalEGLL.Lon,-111,-96,4.5f,0,6,23);
                // T1 roundabout and two T2 South Annex islands.
                Plot(TerminalVHHH.Lat,TerminalVHHH.Lon,641.5f,-72.9f,4,54,0,22);
                Plot(TerminalVHHH.Lat,TerminalVHHH.Lon,953.7f,22.6f,4,261,-1,22);
                Plot(TerminalVHHH.Lat,TerminalVHHH.Lon,964.8f,-88.4f,6.5f,152,9,23);
            }
            // Huashan Road plaza and the planting strip east of Two ITC.
            Plot(31.199667587,121.433386767,-23.895f,-60.717f,1.72f,77,-1,22);
            Plot(31.199667587,121.433386767,-33.585f,-39.858f,1.72f,134,-1,23);
            Plot(31.199667587,121.433386767,-41.168f,-23.533f,1.72f,191,-1,22);
            Plot(31.199667587,121.433386767,-47.065f,-10.836f,1.72f,248,-1,23);
            Plot(31.199667587,121.433386767,-55.070f,6.396f,1.72f,305,-1,22);
            Plot(31.198543014,121.431828261,29.609f,0.567f,2.65f,77,5,22);
            Plot(31.198543014,121.431828261,27.617f,9.344f,2.65f,134,5,23);
            Plot(31.198543014,121.431828261,23.633f,26.898f,2.65f,191,5,22);
            // The south approach of Neuschwanstein, below the Bower.
            Plot(47.5574925,10.7495006,-35.4f,-49.1f,6,123,7,21);
            Plot(47.5574925,10.7495006,6,-36.6f,5,83,1,21);
            Plot(47.5574925,10.7495006,43,-23.9f,6,70,7,21);
            // A double gap on the south side of Red Hill preserves the
            // ceremonial approach. Hillside scrub is part of the stone model.
            if(Math.Abs(grid.Lat-29.6578)<.04){
                for(int i=-8;i<=8;i++){
                    if(i==2 || i==3)continue;
                    Plot(29.6578,91.1170,13*i,-153+Mathf.Abs(i)*.8f,4.5f,90,2,21);
                }
            }
        }
        internal static void Plant(District d){
            var g=d.G;
            if(g.Beds==null)return;
            float half=g.Size*.5f;
            bool Accept(Vector2 p,float reach){
                if(p.x< -half || p.x>=half || p.y< -half || p.y>=half)return false;
                if((d.Zone(p)&(District.Water|District.Verge))!=0)return false;
                if(g.RouteExclusions!=null)foreach(var rect in g.RouteExclusions)if(!rect.AllowsBeds && rect.Contains(p,reach))return false;
                var guard=Vector2.one*reach;
                return !PlacedSite.Cleared(g,p-guard,p+guard);
            }
            foreach(var b in g.Beds){
                var c=b.Centre;
                // These can be inside a conservative terminal mask. Explicit
                // beds still yield to mapped roads, water and player edits.
                d.Circle(c,b.Radius+3,District.Block);
                if(b.Tree>=0 && Accept(c,b.Radius)){
                    int kind=b.Tree==7 || b.Tree==2?1:b.Tree==0?2:0;
                    float size=Mathf.Min(b.Tree==2?.82f:.61f,b.Radius*(b.Tree==2?.19f:.116f));
                    d.Plants.Add(new Plant{Kind=kind,Variety=b.Tree,Size=size,Yaw=b.Angle,
                        Position=Batch.P(c,g.H(c)+b.Lift-.19f)});
                }
                // Three sweeps of colour leave a narrow maintenance gap.
                void Arc(int id,int count,float distance,float from,float to,float size){
                    for(int j=0;j<count;j++){
                        float u=(float)j/(count-1);
                        float yaw=b.Angle+Mathf.Lerp(from,to,u);
                        float a=yaw*Mathf.Deg2Rad;
                        float scale=size*(1+.098f*Mathf.Sin(3.17f*j+distance));
                        float r=b.Radius*(distance+.028f*Mathf.Sin(4.77f*j+b.Angle));
                        var p=c+new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r);
                        if(!Accept(p,scale*.95f))continue;
                        if(d.Understory==null)d.Understory=new List<Sprig>();
                        d.Understory.Add(new Sprig{Position=Batch.P(p,g.H(p)+b.Lift-.04f),
                            Yaw=yaw+39*j,Scale=scale,Model=id,Seed=unchecked((uint)(j*7207+id*1031+Mathf.RoundToInt(b.Angle*5)))});
                    }
                }
                Arc(21,6,.34f,14,256,.96f);
                Arc(b.Border,9,.64f,33,194,1);
                Arc(b.Border,5,.64f,237,314,.93f);
                Arc(3,11,.79f,14,170,.79f);
                Arc(3,7,.78f,215,318,.87f);
            }
        }
    }
}
