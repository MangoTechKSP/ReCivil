using System;
using UnityEngine;
using Footprint=ReCivil.TerminalAtlas.Footprint;
using Bridge=ReCivil.TerminalAtlas.Bridge;

namespace ReCivil {
    // One east/north tangent frame per airport, independent of runway choice.
    // Airport damage uses local sections. Wheel contact remains on the tested
    // runway and apron colliders, even while a new mesh is being prepared.
    internal sealed class TerminalMesh : Form {
        const int Sill=0xd7d9d4,Glazing=0x587988,Deck=0x898c89;
        readonly bool detail;
        readonly string code;
        readonly TerminalAtlas.Site site;
        TerminalMesh(Batch batch,TerminalAtlas.Site data,bool near):base(batch,Vector3.zero){
            detail=near;site=data;code=data.Field.Code;
        }

        // Includes custom tower sites, rooftop approaches and passenger
        // links that extend outside the source terminal envelopes.
        internal static Func<Vector2,RoadFloor> BridgeDeck(string code){
            switch(code){
                case "RJTT":return TerminalRJTT.BridgeFloor;
                case "FAOR":return TerminalFAOR.BridgeFloor;
                case "KATL":return TerminalKATL.BridgeFloor;
                case "OTHH":return TerminalOTHH.BridgeFloor;
                case "KDEN":return TerminalKDEN.BridgeFloor;
                case "LEMD":return TerminalLEMD.BridgeFloor;
                case "RJAA":return TerminalRJAA.BridgeFloor;
                case "LIRF":return TerminalLIRF.BridgeFloor;
                case "RCTP":return TerminalRCTP.BridgeFloor;
                case "VTBS":return TerminalVTBS.BridgeFloor;
                case "RKSI":return TerminalRKSI.BridgeFloor;
                case "LFPG":return TerminalLFPG.BridgeFloor;
                case "EDDF":return TerminalEDDF.BridgeFloor;
                case "EDDM":return TerminalEDDM.BridgeFloor;
                case "EHAM":return TerminalEHAM.BridgeFloor;
                case "LSZH":return TerminalLSZH.BridgeFloor;
                case "WSSS":return TerminalWSSS.BridgeFloor;
                case "LTFM":return TerminalLTFM.BridgeFloor;
                case "KJFK":return TerminalKJFK.BridgeFloor;
                case "KSFO":return TerminalKSFO.BridgeFloor;
                case "SBGR":return TerminalSBGR.BridgeFloor;
                case "ZBAD":return TerminalZBAD.BridgeFloor;
                case "ZBAA":return TerminalZBAA.BridgeFloor;
                case "YSSY":return TerminalYSSY.BridgeFloor;
                case "KLAX":return TerminalKLAX.BridgeFloor;
                case "ZSPD":return TerminalZSPD.BridgeFloor;
                case "KMIA":return TerminalKMIA.BridgeFloor;
                case "FACT":return TerminalFACT.BridgeFloor;
                case "SCEL":return TerminalSCEL.BridgeFloor;
                case "YMML":return TerminalYMML.BridgeFloor;
                case "VABB":return TerminalVABB.BridgeFloor;
                case "VIDP":return TerminalVIDP.BridgeFloor;
                case "SBGL":return TerminalSBGL.BridgeFloor;
                case "HECA":return TerminalHECA.BridgeFloor;
                case "LIMC":return TerminalLIMC.BridgeFloor;
                case "LEBL":return TerminalLEBL.BridgeFloor;
                case "MMMX":return TerminalMMMX.BridgeFloor;
                default:return null;
            }
        }
        internal static Func<float,float,bool> Plot(string code){
            switch(code){
                case "YMML":return TerminalYMML.Covers;
                case "NZAA":return TerminalNZAA.Covers;
                case "SCEL":return TerminalSCEL.Covers;
                case "FACT":return TerminalFACT.Covers;
                case "EKCH":return TerminalEKCH.Covers;
                case "LEBL":return TerminalLEBL.Covers;
                case "SAEZ":return TerminalSAEZ.Covers;
                case "LIMC":return TerminalLIMC.Covers;
                case "HECA":return TerminalHECA.Covers;
                case "SBGL":return TerminalSBGL.Covers;
                case "VIDP":return TerminalVIDP.Covers;
                case "MMMX":return TerminalMMMX.Covers;
                case "ZSPD":return TerminalZSPD.Covers;
                case "LIRF":return TerminalLIRF.Covers;
                case "VABB":return TerminalVABB.Covers;
                case "KMIA":return TerminalKMIA.Covers;
                case "LTFM":return TerminalLTFM.Covers;
                case "OTHH":return TerminalOTHH.Covers;
                case "CYYZ":return TerminalCYYZ.Covers;
                case "LSZH":return TerminalLSZH.Covers;
                case "CYVR":return TerminalCYVR.Covers;
                case "VTBS":return TerminalVTBS.Covers;
                case "EDDM":return TerminalEDDM.Covers;
                case "KSEA":return TerminalKSEA.Covers;
                case "LEMD":return TerminalLEMD.Covers;
                case "RCTP":return TerminalRCTP.Covers;
                case "KDFW":return TerminalKDFW.Covers;
                case "EDDF":return TerminalEDDF.Covers;
                case "KATL":return TerminalKATL.Covers;
                case "KORD":return TerminalKORD.Covers;
                case "RJAA":return TerminalRJAA.Covers;
                case "OMDB":return TerminalOMDB.Covers;
                case "EHAM":return TerminalEHAM.Covers;
                case "LFPG":return TerminalLFPG.Covers;
                case "KJFK":return TerminalKJFK.Covers;
                case "SBGR":return TerminalSBGR.Covers;
                case "FAOR":return TerminalFAOR.Covers;
                case "KLAX":return TerminalKLAX.Covers;
                case "YSSY":return TerminalYSSY.Covers;
                case "RKSI":return TerminalRKSI.Covers;
                case "RJTT":return TerminalRJTT.Covers;
                case "KDEN":return TerminalKDEN.Covers;
                case "ZBAA":return TerminalZBAA.Covers;
                case "WSSS":return TerminalWSSS.Covers;
                case "KSFO":return TerminalKSFO.Covers;
                case "EGLL":return TerminalEGLL.Covers;
                case "ZBAD":return TerminalZBAD.Covers;
                case "VHHH":return TerminalVHHH.Covers;
                default:return null;
            }
        }
        public static void SetDatum(TerminalAtlas.Entry e){
            switch(e.Code){
                case "YMML":
                    e.Lat=TerminalYMML.Lat;e.Lon=TerminalYMML.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w272505215",e.Local(TerminalYMML.TowerLat,TerminalYMML.TowerLon)),
                        new TerminalAtlas.Datum("JetBase",e.Local(TerminalYMML.JetLat,TerminalYMML.JetLon))
                    };
                    break;
                case "NZAA":
                    e.Lat=TerminalNZAA.Lat;e.Lon=TerminalNZAA.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("r14258543",e.Local(TerminalNZAA.DomesticLat,TerminalNZAA.DomesticLon))
                    };
                    break;
                case "SCEL":
                    e.Lat=TerminalSCEL.Lat;e.Lon=TerminalSCEL.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w245330380",e.Local(TerminalSCEL.TowerLat,TerminalSCEL.TowerLon))
                    };
                    break;
                case "FACT":e.Lat=TerminalFACT.Lat;e.Lon=TerminalFACT.Lon;break;
                case "EKCH":
                    e.Lat=TerminalEKCH.Lat;e.Lon=TerminalEKCH.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("r2956891",e.Local(TerminalEKCH.HistoricLat,TerminalEKCH.HistoricLon)),
                        new TerminalAtlas.Datum("w473064747",e.Local(TerminalEKCH.TowerLat,TerminalEKCH.TowerLon))
                    };
                    break;
                case "LEBL":
                    e.Lat=TerminalLEBL.Lat;e.Lon=TerminalLEBL.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("r8472002",e.Local(TerminalLEBL.TwoLat,TerminalLEBL.TwoLon)),
                        new TerminalAtlas.Datum("w204981184",e.Local(TerminalLEBL.TowerLat,TerminalLEBL.TowerLon)),
                        new TerminalAtlas.Datum("w136628883",e.Local(TerminalLEBL.ExecutiveLat,TerminalLEBL.ExecutiveLon))
                    };
                    break;
                case "SAEZ":
                    e.Lat=TerminalSAEZ.Lat;e.Lon=TerminalSAEZ.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w1012313149",e.Local(TerminalSAEZ.FboLat,TerminalSAEZ.FboLon))
                    };
                    break;
                case "LIMC":
                    e.Lat=TerminalLIMC.Lat;e.Lon=TerminalLIMC.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w23493404",e.Local(TerminalLIMC.TwoLat,TerminalLIMC.TwoLon)),
                        new TerminalAtlas.Datum("w223077213",e.Local(TerminalLIMC.TowerLat,TerminalLIMC.TowerLon))
                    };
                    break;
                case "HECA":
                    e.Lat=TerminalHECA.Lat;e.Lon=TerminalHECA.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w25026467",e.Local(TerminalHECA.OneLat,TerminalHECA.OneLon))
                    };
                    break;
                case "SBGL":e.Lat=TerminalSBGL.Lat;e.Lon=TerminalSBGL.Lon;break;
                case "VIDP":
                    e.Lat=TerminalVIDP.Lat;e.Lon=TerminalVIDP.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w1429256812",e.Local(TerminalVIDP.OneLat,TerminalVIDP.OneLon))
                    };
                    break;
                case "MMMX":
                    e.Lat=TerminalMMMX.Lat;e.Lon=TerminalMMMX.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("w27582743",e.Local(TerminalMMMX.TwoLat,TerminalMMMX.TwoLon)),
                        new TerminalAtlas.Datum("SENEAM",e.Local(TerminalMMMX.TowerLat,TerminalMMMX.TowerLon))
                    };
                    break;
                case "ZSPD":
                    e.Lat=TerminalZSPD.Lat;e.Lon=TerminalZSPD.Lon;
                    e.Outlying=new[]{new TerminalAtlas.Datum("w469939227",TerminalZSPD.SatelliteOffset)};
                    break;
                case "LIRF":e.Lat=TerminalLIRF.Lat;e.Lon=TerminalLIRF.Lon;break;
                case "VABB":
                    e.Lat=TerminalVABB.Lat;e.Lon=TerminalVABB.Lon;
                    e.Outlying=new[]{new TerminalAtlas.Datum("w61569813",new Vector2(-1883,-521))};
                    break;
                case "KMIA":
                    e.Lat=TerminalKMIA.Lat;e.Lon=TerminalKMIA.Lon;
                    e.Outlying=new[]{
                        new TerminalAtlas.Datum("r6462115",e.Local(TerminalKMIA.PrivateLat,TerminalKMIA.PrivateLon),new Vector2(14,0)),
                        new TerminalAtlas.Datum("w108547301",e.Local(TerminalKMIA.TowerLat,TerminalKMIA.TowerLon))
                    };
                    break;
                case "LTFM":e.Lat=TerminalLTFM.Lat;e.Lon=TerminalLTFM.Lon;break;
                case "OTHH":e.Lat=TerminalOTHH.Lat;e.Lon=TerminalOTHH.Lon;break;
                case "CYYZ":
                    e.Lat=TerminalCYYZ.Lat;e.Lon=TerminalCYYZ.Lon;
                    e.Outlying=new[]{new TerminalAtlas.Datum("w23699118",e.Local(TerminalCYYZ.InfieldLat,TerminalCYYZ.InfieldLon),new Vector2(-80,-20))};
                    break;
                case "LSZH":e.Lat=TerminalLSZH.Lat;e.Lon=TerminalLSZH.Lon;break;
                case "CYVR":
                    e.Lat=TerminalCYVR.Lat;e.Lon=TerminalCYVR.Lon;
                    e.Outlying=new[]{new TerminalAtlas.Datum("w58532239",e.Local(TerminalCYVR.SouthLat,TerminalCYVR.SouthLon))};
                    break;
                case "VTBS":e.Lat=TerminalVTBS.Lat;e.Lon=TerminalVTBS.Lon;break;
                case "EDDM":e.Lat=TerminalEDDM.Lat;e.Lon=TerminalEDDM.Lon;break;
                case "KSEA":
                    e.Lat=TerminalKSEA.Lat;e.Lon=TerminalKSEA.Lon;
                    e.Outlying=new[]{new TerminalAtlas.Datum("w53199557",new Vector2(-27.91f,1414.33f))};
                    break;
                case "LEMD":e.Lat=TerminalLEMD.Lat;e.Lon=TerminalLEMD.Lon;break;
                case "RCTP":e.Lat=TerminalRCTP.Lat;e.Lon=TerminalRCTP.Lon;break;
                case "KDFW":e.Lat=TerminalKDFW.Lat;e.Lon=TerminalKDFW.Lon;break;
                case "EDDF":e.Lat=TerminalEDDF.Lat;e.Lon=TerminalEDDF.Lon;break;
                case "KATL":e.Lat=TerminalKATL.Lat;e.Lon=TerminalKATL.Lon;break;
                case "KORD":e.Lat=TerminalKORD.Lat;e.Lon=TerminalKORD.Lon;break;
                case "RJAA":e.Lat=TerminalRJAA.Lat;e.Lon=TerminalRJAA.Lon;break;
                case "OMDB":e.Lat=TerminalOMDB.Lat;e.Lon=TerminalOMDB.Lon;break;
                case "EHAM":e.Lat=TerminalEHAM.Lat;e.Lon=TerminalEHAM.Lon;break;
                case "LFPG":e.Lat=TerminalLFPG.Lat;e.Lon=TerminalLFPG.Lon;break;
                case "KJFK":e.Lat=TerminalKJFK.Lat;e.Lon=TerminalKJFK.Lon;break;
                case "SBGR":e.Lat=TerminalSBGR.Lat;e.Lon=TerminalSBGR.Lon;break;
                case "FAOR":e.Lat=TerminalFAOR.Lat;e.Lon=TerminalFAOR.Lon;break;
                case "KLAX":e.Lat=TerminalKLAX.Lat;e.Lon=TerminalKLAX.Lon;break;
                case "YSSY":e.Lat=TerminalYSSY.Lat;e.Lon=TerminalYSSY.Lon;break;
                case "RKSI":e.Lat=TerminalRKSI.Lat;e.Lon=TerminalRKSI.Lon;break;
                case "RJTT":e.Lat=TerminalRJTT.Lat;e.Lon=TerminalRJTT.Lon;break;
                case "KDEN":e.Lat=TerminalKDEN.Lat;e.Lon=TerminalKDEN.Lon;break;
                case "ZBAA":e.Lat=TerminalZBAA.Lat;e.Lon=TerminalZBAA.Lon;break;
                case "WSSS":e.Lat=TerminalWSSS.Lat;e.Lon=TerminalWSSS.Lon;break;
                case "KSFO":e.Lat=TerminalKSFO.Lat;e.Lon=TerminalKSFO.Lon;break;
                case "EGLL":e.Lat=TerminalEGLL.Lat;e.Lon=TerminalEGLL.Lon;break;
                case "ZBAD":e.Lat=TerminalZBAD.Lat;e.Lon=TerminalZBAD.Lon;break;
                case "VHHH":e.Lat=TerminalVHHH.Lat;e.Lon=TerminalVHHH.Lon;break;
            }
        }
        // Match exact OSM identities. A second building in the same airport
        // can share the name or sit under the control tower.
        internal static bool Replaced(string code,Footprint part){
            string id=part.Id;
            switch(code){
                case "YMML":return id=="w44873698" || id=="w44873697" || id=="w44874268" || id=="w438418540" || id=="w1055570520" || id=="w1248889200" || id=="w1249004521" || id=="w1249013157" || id=="w1249185609" || id=="w1249266302" || id=="w635856103";
                case "NZAA":return id=="r11818752" || id=="r14258543" || id=="r14258543.1";
                case "SCEL":return id=="w678520429" || id=="w1238707946" || id=="w582709182" || id=="w678520426" || id=="w582709183" || id=="w678520425" || id=="w1019262303" || id=="w1300771221" || id=="w727602080" || id=="w849970862";
                case "FACT":return id=="r8083063";
                case "EKCH":return id=="r12750718" || id=="r21036257" || id=="r21036258" || id=="r2956891" || id=="w242422294" || id=="w242422295" || id=="w242422297" || id=="w242422307" || id=="w616277328" || id=="w702120960";
                case "LEBL":return id=="r2828130" || id=="r8472002" || id=="w136628883" || id=="w443975050";
                case "SAEZ":return id=="w1089581820" || id=="w1089581839" || id=="w1089581825" || id=="w1089581824" || id=="w1089581823" || id=="w1089581821" || id=="w1089581822" || id=="w1089581827" || id=="w1089581828" || id=="w1012313149";
                case "LIMC":return id=="w301069563" || id=="w23493404";
                case "HECA":return id=="w53579962" || id=="w377221372" || id=="w377221373" || id=="w371191482" || id=="w24724766" || id=="w25026467" || id=="w94512676" || id=="w94512673" || id=="w93178287";
                case "SBGL":return id=="w224637843" || id=="w224637844" || id=="w369508223";
                case "VIDP":return id=="r8632270" || id=="w35261858" || id=="w1182645562" || id=="w1429256812";
                case "MMMX":return id=="w25401387" || id=="w27582743" || id=="w131358772";
                case "LIRF":return id=="w28583368" || id=="w28583394" || id=="w33313136" || id=="w33313146" || id=="w33313153" || id=="w33322809" || id=="w43242757" || id=="w43242758" || id=="w43242882" || id=="w464946019" || id=="w464946170" || id=="w634135627" || id=="w786981228" || id=="w998264000";
                case "VABB":return id=="w315613914" || id=="w61569813";
                case "KMIA":return id=="r5982859" || id=="r5982860" || id=="r5982861" || id=="r5982862" || id=="r5982863" || id=="r5982864" || id=="r5982865" || id=="r6462115";
                case "LTFM":return id=="w1461816142" || id=="w687768729";
                case "OTHH":return id=="w1250746519" || id=="w1250746517" || id=="w1250746518" || id=="w283657613" || id=="w1250736656" || id=="w1250736657" || id=="w212459176";
                case "CYYZ":return id=="w59439578" || id=="r8883468" || id=="r8883468.1" || id=="w23699118";
                case "LSZH":return id=="w44000076" || id=="w665330840" || id=="w665330841" || id=="w927823406" || id=="w927823797" || id=="w1019996850" || id=="w10676878" || id=="w159512312" || id=="w239912294" || id=="w29492352" || id=="w29492353" || id=="w44000065" || id=="w44351977" || id=="w4684660" || id=="w634617986" || id=="w924402828" || id=="w927813296" || id=="w929648468" || id=="w974071187";
                case "CYVR":return id=="r18920125" || id=="w1373487223" || id=="w58532239";
                case "VTBS":return id=="w26071844" || id=="w763466015";
                case "EDDM":return id=="r20577238" || id=="r7290182" || id=="w158982502" || id=="w360544293" || id=="w4446890" || id=="w4447199";
                case "KSEA":return id=="w23772634" || id=="w23772636" || id=="w23772637" || id=="w734002404" || id=="w1167138987" || id=="w939575460" || id=="w869951038" || id=="w734002402" || id=="w734002403" || id=="w1166065552" || id=="w1166065553";
                case "LEMD":return id=="w8031397" || id=="w27836635" || id=="w287773823";
                case "RCTP":return id=="w9847873" || id=="w9847872" || id=="w256728256" || id=="w360536646" || id=="w256728255" || id=="w256728254" || id=="w1366343649";
                case "KDFW":return id=="r6321033" || id=="r6073117" || id=="w25487580" || id=="r6640652" || id=="r6322535" || id=="r6322535.1" || id=="w1056555753" || id=="w25474794" || id=="w25488031" || id=="w101122567";
                case "EDDF":return id=="r14397742" || id=="r69086" || id=="w124998679" || id=="w34851898" || id=="w34852264" || id=="w449557297" || id=="w50084049" || id=="w502428878" || id=="w502428879" || id=="w572153980" || id=="w572153982" || id=="w572174939" || id=="w572174940" || id=="w572174941" || id=="w572174942" || id=="w572174943" || id=="w942640216" || id=="w942640217" || id=="w942640218";
                case "KATL":return id=="r10189710" || id=="w264678569" || id=="w44488346" || id=="w44488347" || id=="w24445333" || id=="w24445165" || id=="w24445168" || id=="w24445167" || id=="w24445166" || id=="w24445175" || id=="w1375871784" || id=="w1375871788" || id=="w169784353" || id=="w328278997";
                case "KORD":return id=="r13749364" || id=="r20178000" || id=="r20666733" || id=="r20666734" || id=="w163500101" || id=="w163500104" || id=="w163500105" || id=="w163500106" || id=="w163500107" || id=="w163500108" || id=="w163500109" || id=="w163500110" || id=="w163500130" || id=="w163500134" || id=="w163500141" || id=="w675104517" || id=="w682076016" || id=="w682076017";
                case "RJAA":return id=="r12656065" || id=="r8900158" || id=="w117802100" || id=="w239663217" || id=="w94054874";
                case "OMDB":return id=="w231888210" || id=="w87185819" || id=="w10315513" || id=="w264966382" || id=="w742271052" || id=="w98425182";
                case "EHAM":return id=="w1432738457" || id=="w1432738458" || id=="w1432738459" || id=="w1432738460" || id=="w1432738798" || id=="w1432738799" || id=="w1432738800" || id=="w268641326" || id=="w268641409" || id=="w1468985448" || id=="w268641325" || id=="w268641330" || id=="w268641332" || id=="w268641334" || id=="w268641335" || id=="w268641337" || id=="w268641343" || id=="w268641346" || id=="w268641352" || id=="w268641362" || id=="w268641398" || id=="w268641405" || id=="w749201920" || id=="w923134613" || id=="w923134614" || id=="w96914796";
                case "LFPG":return id=="r8473005" || id=="r8473005.1" || id=="r8473005.2" || id=="r8473005.3" || id=="r8473005.4" || id=="r8473005.5" || id=="r8473005.6" || id=="w967374659" || id=="w1375084073" || id=="r12238150" || id=="r7410183" || id=="r3766492" || id=="w509391509";
                case "KJFK":return id=="r22764807" || id=="r9077350" || id=="r9077350.1" || id=="r9077350.2";
                case "SBGR":return id=="w121476832" || id=="w383877066";
                case "FAOR":return id=="w42055017";
                case "KLAX":return id=="w413226032" || id=="w831597425" || id=="w1279233925" || id=="w544705393";
                case "YSSY":return id=="r13594723" || id=="w57010954" || id=="w57010958";
                case "RKSI":return id=="r3917466" || id=="w895137430" || id=="w895137431" || id=="w895137432" || id=="w895137433" || id=="w895137434";
                case "RJTT":return id=="w500688113" || id=="r18910656" || id=="w82592609" || id=="w723956898";
                case "KDEN":return id=="r4428836" || id=="r15409558" || id=="w81294907" || id=="w81294915" || id=="w81468339" || id=="w81468355";
                case "ZBAA":return id=="r8476282" || id=="r8476282.1" || id=="r8476282.2";
                case "WSSS":return id=="w26561741";
                case "ZSPD":
                    // T1 uses the runway frame. T2 and the connected satellite
                    // pair are built below in the terminal survey frame.
                    return id=="w41128791" || id=="w39023151" || id=="w469939227" || id=="w727016358";
                case "ZBAD":return id=="r12731810" || id=="w638506047";
                case "EGLL":return id=="r334919" || id=="r334919.1" || id=="r334919.2" || id=="r334919.3";
                case "KSFO":return id=="r14273628" || id=="w25373322" || id=="w25373323";
                case "VHHH":return id=="w772085062" || id=="w155502514" ||
                    (part.Kind=='B' && id.Length==11 && id[0]=='w' &&
                     long.TryParse(id.Substring(1),out var way) && way>=1113030446 && way<=1113030502);
                default:return false;
            }
        }
        internal static bool Replaced(string code,Bridge bridge){
            return (code=="YMML" && (bridge.Owner=="w44873697" || bridge.Owner=="w1249004521" || bridge.Owner=="w1249013157")) ||
                (code=="NZAA" && (bridge.Owner=="r11818752" || bridge.Owner=="r14258543")) ||
                (code=="SCEL" && (bridge.Owner=="w678520429" || bridge.Owner=="w1238707946" || bridge.Owner=="w582709182" || bridge.Owner=="w678520426" || bridge.Owner=="w582709183" || bridge.Owner=="w678520425" || bridge.Owner=="w849970862")) ||
                (code=="FACT" && (bridge.Owner=="r8083063")) ||
                (code=="EKCH" && (bridge.Owner=="w242422295")) ||
                (code=="SAEZ" && (bridge.Owner=="w1089581820" || bridge.Owner=="w1089581839" || bridge.Owner=="w1089581825" || bridge.Owner=="w1089581824" || bridge.Owner=="w1089581823" || bridge.Owner=="w1089581821" || bridge.Owner=="w1089581822" || bridge.Owner=="w1089581827" || bridge.Owner=="w1089581828" || bridge.Owner=="w1012313149")) ||
                (code=="LIMC" && (bridge.Owner=="w23493404")) ||
                (code=="HECA" && (bridge.Owner=="w377221372" || bridge.Owner=="w377221373" || bridge.Owner=="w24724766")) ||
                (code=="SBGL" && (bridge.Owner=="w224637843" || bridge.Owner=="w224637844" || bridge.Owner=="w369508223")) ||
                (code=="VIDP" && (bridge.Owner=="r8632270" || bridge.Owner=="w35261858" || bridge.Owner=="w1182645562" || bridge.Owner=="w1429256812")) ||
                (code=="MMMX" && (bridge.Owner=="w25401387" || bridge.Owner=="w27582743" || bridge.Owner=="w131358772")) ||
                (code=="VABB" && (bridge.Owner=="w315613914" || bridge.Owner=="w61569813")) ||
                (code=="KMIA" && (bridge.Owner=="r5982859" || bridge.Owner=="r5982860" || bridge.Owner=="r5982861" || bridge.Owner=="r5982862" || bridge.Owner=="r5982863" || bridge.Owner=="r5982864" || bridge.Owner=="r5982865" || bridge.Owner=="r6462115")) ||
                (code=="LTFM" && (bridge.Owner=="w687768729")) ||
                (code=="CYYZ" && (bridge.Owner=="w59439578" || bridge.Owner=="r8883468" || bridge.Owner=="r8883468.1" || bridge.Owner=="w23699118")) ||
                (code=="CYVR" && (bridge.Owner=="r18920125" || bridge.Owner=="w1373487223" || bridge.Owner=="w58532239")) ||
                (code=="KSEA" && (bridge.Owner=="w23772634" || bridge.Owner=="w23772636" || bridge.Owner=="w23772637" || bridge.Owner=="w734002404" || bridge.Owner=="w1167138987" || bridge.Owner=="w939575460" || bridge.Owner=="w869951038" || bridge.Owner=="w734002402" || bridge.Owner=="w734002403" || bridge.Owner=="w1166065552" || bridge.Owner=="w1166065553")) ||
                (code=="RCTP" && (bridge.Owner=="w256728256" || bridge.Owner=="w360536646" || bridge.Owner=="w256728255" || bridge.Owner=="w256728254")) ||
                (code=="KDFW" && (bridge.Owner=="r6321033" || bridge.Owner=="r6073117" || bridge.Owner=="w25487580" || bridge.Owner=="r6640652" || bridge.Owner=="r6322535" || bridge.Owner=="r6322535.1" || bridge.Owner=="w1056555753" || bridge.Owner=="w25474794" || bridge.Owner=="w25488031" || bridge.Owner=="w101122567")) ||
                (code=="KATL" && (bridge.Owner=="w1375871784" || bridge.Owner=="w169784353" || bridge.Owner=="w24445165" || bridge.Owner=="w24445166" || bridge.Owner=="w24445167" || bridge.Owner=="w24445168" || bridge.Owner=="w24445175" || bridge.Owner=="w24445333")) ||
                (code=="KORD" && (bridge.Owner=="r13749364" || bridge.Owner=="r20178000" || bridge.Owner=="r20666733" || bridge.Owner=="r20666734" || bridge.Owner=="w163500101" || bridge.Owner=="w163500104" || bridge.Owner=="w163500105" || bridge.Owner=="w163500106" || bridge.Owner=="w163500107" || bridge.Owner=="w163500108" || bridge.Owner=="w163500109" || bridge.Owner=="w163500110" || bridge.Owner=="w163500130" || bridge.Owner=="w163500134" || bridge.Owner=="w163500141" || bridge.Owner=="w675104517" || bridge.Owner=="w682076016" || bridge.Owner=="w682076017")) ||
                (code=="OMDB" && (bridge.Owner=="w231888210" || bridge.Owner=="w87185819" || bridge.Owner=="w10315513" || bridge.Owner=="w264966382")) ||
                (code=="LFPG" && (bridge.Owner=="r8473005.2" || bridge.Owner=="r8473005.4" || bridge.Owner=="r8473005.5" || bridge.Owner=="r8473005.6")) ||
                (code=="SBGR" && (bridge.Owner=="w121476832" || bridge.Owner=="w383877066")) ||
                (code=="FAOR" && (bridge.Owner=="w42055017")) ||
                (code=="RKSI" && (bridge.Owner=="r3917466" || bridge.Owner=="w895137430" || bridge.Owner=="w895137431" || bridge.Owner=="w895137432" || bridge.Owner=="w895137433" || bridge.Owner=="w895137434")) ||
                (code=="RJTT" && (bridge.Owner=="w500688113" || bridge.Owner=="r18910656" || bridge.Owner=="w82592609")) ||
                (code=="ZBAA" && (bridge.Owner=="r8476282" || bridge.Owner=="r8476282.1" || bridge.Owner=="r8476282.2")) ||
                (code=="WSSS" && (bridge.Owner=="w26561741")) ||
                (code=="ZBAD" && bridge.Owner=="r12731810") ||
                (code=="VHHH" && (bridge.Owner=="w772085062" || bridge.Owner=="w155502514"));
        }
        internal static Batch Build(TerminalAtlas.Site data,bool near,TerminalGrade grade=null){
            var batch=new Batch();
            var art=new TerminalMesh(batch,data,near);
            switch(art.code){
                case "YMML":{
                    TerminalYMML.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var tower=data.Field.Outlying[0];
                    TerminalYMML.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    first=batch.V.Count;
                    var jet=data.Field.Outlying[1];
                    TerminalYMML.BuildJet(batch,jet.Origin,0,near);
                    grade?.Align(batch,first,jet.Id);
                    break;
                }
                case "NZAA":{
                    TerminalNZAA.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var domestic=data.Field.Outlying[0];
                    TerminalNZAA.BuildDomestic(batch,domestic.Origin,0,near);
                    grade?.Align(batch,first,domestic.Id);
                    break;
                }
                case "SCEL":{
                    TerminalSCEL.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var tower=data.Field.Outlying[0];
                    TerminalSCEL.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    break;
                }
                case "FACT":TerminalFACT.Build(batch,Vector3.zero,0,near);break;
                case "EKCH":{
                    TerminalEKCH.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var historic=data.Field.Outlying[0];
                    TerminalEKCH.BuildHistoric(batch,historic.Origin,0,near);
                    grade?.Align(batch,first,historic.Id);
                    first=batch.V.Count;
                    var tower=data.Field.Outlying[1];
                    TerminalEKCH.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    break;
                }
                case "LEBL":{
                    TerminalLEBL.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var two=data.Field.Outlying[0];
                    TerminalLEBL.BuildTwo(batch,two.Origin,0,near);
                    grade?.Align(batch,first,two.Id);
                    first=batch.V.Count;
                    var tower=data.Field.Outlying[1];
                    TerminalLEBL.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    first=batch.V.Count;
                    var executive=data.Field.Outlying[2];
                    TerminalLEBL.BuildExecutive(batch,executive.Origin,0,near);
                    grade?.Align(batch,first,executive.Id);
                    break;
                }
                case "SAEZ":{
                    TerminalSAEZ.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var fbo=data.Field.Outlying[0];
                    TerminalSAEZ.BuildFbo(batch,fbo.Origin,0,near);
                    grade?.Align(batch,first,fbo.Id);
                    break;
                }
                case "LIMC":{
                    TerminalLIMC.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var two=data.Field.Outlying[0];
                    TerminalLIMC.BuildTwo(batch,two.Origin,0,near);
                    grade?.Align(batch,first,two.Id);
                    first=batch.V.Count;
                    var tower=data.Field.Outlying[1];
                    TerminalLIMC.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    break;
                }
                case "HECA":{
                    TerminalHECA.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var one=data.Field.Outlying[0];
                    TerminalHECA.BuildOne(batch,one.Origin,0,near);
                    grade?.Align(batch,first,one.Id);
                    break;
                }
                case "SBGL":TerminalSBGL.Build(batch,Vector3.zero,0,near);break;
                case "VIDP":{
                    TerminalVIDP.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var one=data.Field.Outlying[0];
                    TerminalVIDP.BuildOne(batch,one.Origin,0,near);
                    grade?.Align(batch,first,one.Id);
                    break;
                }
                case "MMMX":{
                    TerminalMMMX.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var two=data.Field.Outlying[0];
                    TerminalMMMX.BuildTwo(batch,two.Origin,0,near);
                    grade?.Align(batch,first,two.Id);
                    first=batch.V.Count;
                    var tower=data.Field.Outlying[1];
                    TerminalMMMX.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    break;
                }
                case "ZSPD":{
                    TerminalZSPD.Build(batch,Vector3.zero,0,near);
                    int start=batch.V.Count;
                    TerminalZSPD.Satellites(batch,Vector3.zero,0,near);
                    grade?.Align(batch,start,data.Field.Outlying[0].Id);
                    break;
                }
                case "LIRF":TerminalLIRF.Build(batch,Vector3.zero,0,near);break;
                case "VABB":{
                    int start=TerminalVABB.Build(batch,Vector3.zero,0,near);
                    grade?.Align(batch,start,data.Field.Outlying[0].Id);
                    break;
                }
                case "KMIA":{
                    TerminalKMIA.Build(batch,Vector3.zero,0,near);
                    int first=batch.V.Count;
                    var privateHall=data.Field.Outlying[0];
                    TerminalKMIA.BuildPrivate(batch,privateHall.Origin,0,near);
                    grade?.Align(batch,first,privateHall.Id);
                    first=batch.V.Count;
                    var tower=data.Field.Outlying[1];
                    TerminalKMIA.BuildTower(batch,tower.Origin,0,near);
                    grade?.Align(batch,first,tower.Id);
                    break;
                }
                case "LTFM":TerminalLTFM.Build(batch,Vector3.zero,0,near);break;
                case "OTHH":TerminalOTHH.Build(batch,Vector3.zero,0,near);break;
                case "CYYZ":{
                    TerminalCYYZ.Build(batch,Vector3.zero,0,near);
                    int start=batch.V.Count;
                    var infield=data.Field.Outlying[0];
                    TerminalCYYZ.BuildInfield(batch,infield.Origin,0,near);
                    grade?.Align(batch,start,data.Field.Outlying[0].Id);
                    break;
                }
                case "LSZH":TerminalLSZH.Build(batch,Vector3.zero,0,near);break;
                case "CYVR":{
                    TerminalCYVR.Build(batch,Vector3.zero,0,near);
                    int start=batch.V.Count;
                    var south=data.Field.Outlying[0];
                    TerminalCYVR.BuildSouth(batch,south.Origin,0,near);
                    grade?.Align(batch,start,data.Field.Outlying[0].Id);
                    break;
                }
                case "VTBS":TerminalVTBS.Build(batch,Vector3.zero,0,near);break;
                case "EDDM":TerminalEDDM.Build(batch,Vector3.zero,0,near);break;
                case "KSEA":{
                    int tower=TerminalKSEA.Build(batch,Vector3.zero,0,near);
                    grade?.Align(batch,tower,data.Field.Outlying[0].Id);
                    break;
                }
                case "LEMD":TerminalLEMD.Build(batch,Vector3.zero,0,near);break;
                case "RCTP":TerminalRCTP.Build(batch,Vector3.zero,0,near);break;
                case "KDFW":TerminalKDFW.Build(batch,Vector3.zero,0,near);break;
                case "EDDF":TerminalEDDF.Build(batch,Vector3.zero,0,near);break;
                case "KATL":TerminalKATL.Build(batch,Vector3.zero,0,near);break;
                case "KORD":TerminalKORD.Build(batch,Vector3.zero,0,near);break;
                case "RJAA":TerminalRJAA.Build(batch,Vector3.zero,0,near);break;
                case "OMDB":TerminalOMDB.Build(batch,Vector3.zero,0,near);break;
                case "EHAM":TerminalEHAM.Build(batch,Vector3.zero,0,near);break;
                case "LFPG":TerminalLFPG.Build(batch,Vector3.zero,0,near);break;
                case "KJFK":TerminalKJFK.Build(batch,Vector3.zero,0,near);break;
                case "SBGR":TerminalSBGR.Build(batch,Vector3.zero,0,near);break;
                case "FAOR":TerminalFAOR.Build(batch,Vector3.zero,0,near);break;
                case "KLAX":TerminalKLAX.Build(batch,Vector3.zero,0,near);break;
                case "YSSY":TerminalYSSY.Build(batch,Vector3.zero,0,near);break;
                case "RKSI":TerminalRKSI.Build(batch,Vector3.zero,0,near);break;
                case "RJTT":TerminalRJTT.Build(batch,Vector3.zero,0,near);break;
                case "KDEN":TerminalKDEN.Build(batch,Vector3.zero,0,near);break;
                case "ZBAA":TerminalZBAA.Build(batch,Vector3.zero,0,near);break;
                case "WSSS":TerminalWSSS.Build(batch,Vector3.zero,0,near);break;
                case "ZBAD":TerminalZBAD.Build(batch,Vector3.zero,0,near);break;
                case "KSFO":TerminalKSFO.Build(batch,Vector3.zero,0,near);break;
                case "EGLL":TerminalEGLL.Build(batch,Vector3.zero,0,near);break;
                case "VHHH":TerminalVHHH.Build(batch,Vector3.zero,0,near);break;
            }
            foreach(var part in data.Buildings)if(!Replaced(art.code,part)){
                int first=batch.V.Count;
                art.Hall(part);
                grade?.Align(batch,first,part.Id);
            }
            foreach(var bridge in data.Bridges)if(!Replaced(art.code,bridge)){
                int first=batch.V.Count;
                art.Gangway(bridge);
                grade?.Align(batch,first,bridge.Owner);
            }
            batch.TerminalWindows();
            return batch;
        }

        static float Eave(Footprint part){
            if(part.Kind=='B')return 7.9f;
            if(part.Height>0)return Mathf.Clamp(part.Height,3,95);
            if(part.Levels>0)return 2.1f+4.55f*part.Levels;
            // Infer only vertical extent when both source fields are blank.
            double area=0;
            var points=part.Points;
            for(int i=0,j=part.Ends[0]-1;i<part.Ends[0];j=i++)
                area+=(double)points[j].x*points[i].y-(double)points[j].y*points[i].x;
            return Mathf.Clamp(5.1f+.055f*(float)Math.Sqrt(Math.Abs(area)*.5),6,24);
        }
        void Hall(Footprint part){
            float h=Eave(part),baseY=part.Kind=='B'?4.2f:-4.6f;
            int tint=part.Kind=='B'?0xb5bdc3:part.Kind=='P'?0xafb2ae:0xd2d4cf;
            var p=part.Points;
            var roof=part.Roof;
            // Preserve concavity and every courtyard. Fan triangulation
            // would fill light wells and the gap between adjacent arms.
            for(int i=0;i<roof.Length;i+=3){
                m.Tri(Batch.P(p[roof[i]],h),Batch.P(p[roof[i+1]],h),Batch.P(p[roof[i+2]],h),tint,42);
                if(part.Kind=='B' && detail)
                    m.Tri(Batch.P(p[roof[i+2]],baseY),Batch.P(p[roof[i+1]],baseY),Batch.P(p[roof[i]],baseY),Deck);
            }
            int start=0;
            foreach(int end in part.Ends){
                float u=0;
                for(int i=start;i<end;i++){
                    Vector2 a=p[i],b=p[i+1<end?i+1:start];
                    float w=Vector2.Distance(a,b);
                    var va=Batch.P(a,0);var vb=Batch.P(b,0);
                    int glass=part.Kind=='B'?0x68848e:Glazing;
                    if(!detail){
                        m.Face(va+Vector3.up*baseY,vb+Vector3.up*baseY,vb+Vector3.up*h,
                            va+Vector3.up*h,glass,44,w,h-baseY,0,u);
                        u+=w;continue;
                    }
                    float low=part.Kind=='B'?baseY+.42f:Mathf.Min(3.5f,h*.31f);
                    float top=h-Mathf.Min(1.3f,h*.094f);
                    Vector3 along=(vb-va)/w,front=Vector3.Cross(along,Vector3.up);
                    Wall(va,vb,baseY,low,0x969a99,43,u);
                    Wall(va,vb,low,top,glass,44,u);
                    Wall(va,vb,top,h,tint,42,u);
                    if(w>=3){
                        // Shadowed drip edge and folded metal return. Break at
                        // corners rather than mitering across a narrow slot.
                        var over=front*Mathf.Min(1.38f,w*.071f);
                        Quad(va+over+Vector3.up*h,vb+over+Vector3.up*h,vb+Vector3.up*h,va+Vector3.up*h,Sill,42);
                        Wall(va+over,vb+over,h-.34f,h,Sill,41,0);
                        Quad(va+Vector3.up*(h-.34f),vb+Vector3.up*(h-.34f),
                            vb+over+Vector3.up*(h-.34f),va+over+Vector3.up*(h-.34f),0x6d7474);
                        int bays=Mathf.FloorToInt(w/8.2f);
                        for(int j=0;j<bays;j++){
                            var mid=Vector3.Lerp(va,vb,(j+.5f)/bays);
                            var a0=mid-along*.13f;var b0=mid+along*.13f;
                            var outwards=front*.38f;
                            Wall(a0+outwards,b0+outwards,low,top,Sill,41,0);
                            Wall(a0,a0+outwards,low,top,Steel,41,0);
                            Wall(b0+outwards,b0,low,top,Steel,41,0);
                        }
                    }
                    u+=w;
                }
                start=end;
            }
        }
        void Wall(Vector3 a,Vector3 b,float lo,float hi,int colour,int kind,float offset){
            var low=Vector3.up*lo;var high=Vector3.up*hi;
            m.Face(a+low,b+low,b+high,a+high,colour,kind,-1,hi-lo,lo,offset);
        }
        // Shared fork nodes have one support, without a spurious gate head
        // at the elbow where a second bridge leaves its parent.
        bool Junction(Bridge branch,Vector2 point){
            foreach(var other in site.Bridges){
                if(other==branch || other.Owner!=branch.Owner)continue;
                for(int j=1;j<other.Path.Length;j++){
                    var q=other.Path[j-1];
                    var d=other.Path[j]-q;
                    float k=Mathf.Clamp01(Vector2.Dot(point-q,d)/Mathf.Max(.01f,d.sqrMagnitude));
                    if((point-q-d*k).sqrMagnitude<1.44f)return true;
                }
            }
            return false;
        }
        void Gangway(Bridge b){
            var path=b.Path;
            float half=b.Width>0?Mathf.Clamp(b.Width*.5f,.86f,1.82f):1.27f;
            float floor=4.1f;
            for(int i=1;i<path.Length;i++){
                Vector3 a=Batch.P(path[i-1],0),c=Batch.P(path[i],0);
                var d=c-a;
                float length=d.magnitude;
                if(length<.09f)continue;
                d/=length;
                var side=Vector3.Cross(Vector3.up,d)*half;
                float top=floor+3.16f;
                var t=Vector3.up*top;var baseLine=Vector3.up*floor;
                Quad(a-side+t,c-side+t,c+side+t,a+side+t,0xd5d9d8,42);
                Quad(a+side+baseLine,c+side+baseLine,c-side+baseLine,a-side+baseLine,Deck);
                for(int sign=-1;sign<=1;sign+=2){
                    var left=(sign==1?c:a)+side*sign;
                    var right=(sign==1?a:c)+side*sign;
                    if(detail && length>=2){
                        Wall(left,right,floor,floor+.78f,0x9ea7a9,41,0);
                        Wall(left,right,floor+.78f,top-.46f,Glazing,44,0);
                        Wall(left,right,top-.46f,top,Sill,42,0);
                    }else Wall(left,right,floor,top,0x849596,41,0);
                }
                if(i==1)Wall(a+side,a-side,floor,top,Deck,41,0);
                if(i==path.Length-1)Wall(c-side,c+side,floor,top,0x3c4a51,41,0);
                if(!detail)continue;
                if(i<path.Length-1){
                    Drum(6,half*1.29f,half*1.29f,floor-.13f,top+.1f,0xaab3b1,41,c.x,c.z);
                    Beam(c-Vector3.up*1.5f,c+baseLine,.31f,Steel,41,5);
                }else if(!Junction(b,path[i])){
                    var wheel=c-d*Mathf.Min(2.65f,length*.37f);
                    Beam(wheel-Vector3.up*.55f,wheel+baseLine,.29f,Dark,41,5);
                    var angle=Mathf.Atan2(-d.x,d.z);
                    Box(half*2+.36f,1.85f,floor-.28f,top+.28f,0x525b5d,41,c.x,c.z,angle);
                    Box(half*2.36f,.87f,.16f,.66f,0x41484b,0,wheel.x,wheel.z,angle);
                    var lip=c+d*.98f;
                    Box(half*2+.06f,.28f,floor+.06f,top+.05f,0x232b2d,0,lip.x,lip.z,angle);
                }
                if(length>28)Beam((a+c)*.5f-Vector3.up*.91f,(a+c)*.5f+baseLine,.31f,Steel,41,5);
            }
        }
    }
}
