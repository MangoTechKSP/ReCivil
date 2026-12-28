using System;

namespace ReCivil {
    // The mount and the level-ground VAB start have separate coordinates.
    // Only the latter is a spawn candidate. AirportSites validates the terrain.
    internal sealed class RocketPad {
        public readonly string Id,Name,Aliases;
        public readonly double Lat,Lon,Heading,MountLat,MountLon;
        public readonly PadFamily Family;
        RocketPad(string id,string name,string aliases,double latitude,double longitude,
                  double heading,PadFamily family,double east,double north){
            Id=id;Name=name;Aliases=aliases;Heading=heading;Family=family;
            MountLat=latitude;MountLon=longitude;
            Lat=latitude+north/111195;
            Lon=family==PadFamily.Starship?Starbase.EastPadLongitude:
                longitude+east/(111195*Math.Cos(latitude*Math.PI/180));
        }
        public static readonly RocketPad[] All={
            new RocketPad("StarbaseEast","Starbase East","\u661f\u8230\u57fa\u5730\u4e1c\u533a \u661f\u8266\u57fa\u5730\u6771\u5340 \u57fa\u5730\u6771\u5340 \u535a\u5361\u5947\u5361 Boca Chica Starship SpaceX Texas \u0421\u0428\u0410 \u30b9\u30bf\u30fc\u30d9\u30fc\u30b9",25.997,-97.156,90,PadFamily.Starship,65,0),
            new RocketPad("KSC39A","Kennedy LC-39A","\u80af\u5c3c\u8fea\u822a\u5929\u4e2d\u5fc3 39A \u80af\u5c3c\u8fea\u822a\u5929\u4e2d\u5fc3 39A NASA KSC Falcon Heavy SpaceX Florida \u30b1\u30cd\u30c7\u30a3\u5b87\u5b99\u30bb\u30f3\u30bf\u30fc \u041a\u0435\u043d\u043d\u0435\u0434\u0438",28.608389,-80.604333,90,PadFamily.Falcon,110,12),
            new RocketPad("KSC39B","Kennedy LC-39B","\u80af\u5c3c\u8fea\u822a\u5929\u4e2d\u5fc3 39B \u80af\u5c3c\u8fea\u822a\u5929\u4e2d\u5fc3 39B NASA KSC SLS Artemis Florida \u30b1\u30cd\u30c7\u30a3\u5b87\u5b99\u30bb\u30f3\u30bf\u30fc \u041a\u0435\u043d\u043d\u0435\u0434\u0438",28.62711233,-80.62101503,90,PadFamily.Artemis,130,-38),
            new RocketPad("CCS40","Cape Canaveral SLC-40","\u5361\u7eb3\u7ef4\u62c9\u5c14\u89d2 40 \u5361\u7d0d\u7dad\u62c9\u723e\u89d2 40 Falcon 9 SpaceX Florida CCSFS \u30ab\u30ca\u30d9\u30e9\u30eb\u5cac \u041a\u0430\u043d\u0430\u0432\u0435\u0440\u0430\u043b",28.56194122,-80.57735736,90,PadFamily.Falcon,-110,5),
            new RocketPad("CCS41","Cape Canaveral SLC-41","\u5361\u7eb3\u7ef4\u62c9\u5c14\u89d2 41 \u5361\u7d0d\u7dad\u62c9\u723e\u89d2 41 ULA Atlas V Vulcan CCSFS \u30ab\u30ca\u30d9\u30e9\u30eb\u5cac \u041a\u0430\u043d\u0430\u0432\u0435\u0440\u0430\u043b",28.58341025,-80.58303644,90,PadFamily.Atlas,108,16),
            new RocketPad("VAFB4E","Vandenberg SLC-4E","\u8303\u767b\u5821 4E \u8303\u767b\u5821 4E SpaceX Falcon California \u30f4\u30a1\u30f3\u30c7\u30f3\u30d0\u30fc\u30b0 \u0412\u0430\u043d\u0434\u0435\u043d\u0431\u0435\u0440\u0433",34.6320341,-120.6106353,180,PadFamily.Falcon,98,0),
            new RocketPad("JSLC921","Jiuquan 921","\u9152\u6cc9\u536b\u661f\u53d1\u5c04\u4e2d\u5fc3 921 \u9152\u6cc9\u885b\u661f\u767c\u5c04\u4e2d\u5fc3 921 Shenzhou CZ-2F \u795e\u821f \u9152\u6cc9\u885b\u661f\u767a\u5c04\u30bb\u30f3\u30bf\u30fc \u0426\u0437\u044e\u0446\u044e\u0430\u043d\u044c",40.957893,100.290944,90,PadFamily.LongMarch,-105,22),
            new RocketPad("WSLC101","Wenchang 101","\u6587\u660c\u822a\u5929\u53d1\u5c04\u573a 101 \u6587\u660c\u822a\u5929\u767c\u5c04\u5834 101 Hainan CZ-5 \u957f\u5f81\u4e94\u53f7 \u6587\u660c\u822a\u5929\u767a\u5c04\u5834 \u0412\u044d\u043d\u044c\u0447\u0430\u043d",19.614334,110.951011,90,PadFamily.LongMarch,-124,0),
            new RocketPad("WSLC201","Wenchang 201","\u6587\u660c\u822a\u5929\u53d1\u5c04\u573a 201 \u6587\u660c\u822a\u5929\u767c\u5c04\u5834 201 Hainan CZ-7 \u957f\u5f81\u4e03\u53f7 \u6587\u660c\u822a\u5929\u767a\u5c04\u5834 \u0412\u044d\u043d\u044c\u0447\u0430\u043d",19.618452,110.955356,90,PadFamily.LongMarch,114,0),
            new RocketPad("XSLC2","Xichang LC-2","\u897f\u660c\u536b\u661f\u53d1\u5c04\u4e2d\u5fc3 2 \u897f\u660c\u885b\u661f\u767c\u5c04\u4e2d\u5fc3 2 CZ-3 \u897f\u660c\u885b\u661f\u767a\u5c04\u30bb\u30f3\u30bf\u30fc \u0421\u0438\u0447\u0430\u043d",28.245504,102.026768,90,PadFamily.LongMarch,-96,12),
            new RocketPad("TSLC7","Taiyuan LC-7","\u592a\u539f\u536b\u661f\u53d1\u5c04\u4e2d\u5fc3 7 \u592a\u539f\u885b\u661f\u767c\u5c04\u4e2d\u5fc3 7 CZ-4 \u592a\u539f\u885b\u661f\u767a\u5c04\u30bb\u30f3\u30bf\u30fc \u0422\u0430\u0439\u044e\u0430\u043d\u044c",38.8489311,111.6079339,180,PadFamily.LongMarch,98,0),
            new RocketPad("Baikonur31","Baikonur 31/6","\u62dc\u79d1\u52aa\u5c14 31/6 \u62dc\u79d1\u52aa\u723e 31/6 Soyuz Kazakhstan \u0411\u0430\u0439\u043a\u043e\u043d\u0443\u0440 \u0421\u043e\u044e\u0437 \u30d0\u30a4\u30b3\u30cc\u30fc\u30eb",45.996034,63.564003,51,PadFamily.Soyuz,-113,-22),
            new RocketPad("Vost1S","Vostochny 1S","\u4e1c\u65b9\u822a\u5929\u53d1\u5c04\u573a 1S \u6771\u65b9\u822a\u5929\u767c\u5c04\u5834 1S Soyuz Russia \u0412\u043e\u0441\u0442\u043e\u0447\u043d\u044b\u0439 \u0421\u043e\u044e\u0437 \u30dc\u30b9\u30c8\u30c1\u30cc\u30a4",51.884395,128.333932,51,PadFamily.Soyuz,116,0),
            new RocketPad("CSGELA4","Kourou ELA-4","\u5e93\u9c81 ELA-4 \u5e93\u9c81 ELA-4 Ariane 6 ESA Centre spatial guyanais Guyane \u30af\u30fc\u30eb\u30fc \u041a\u0443\u0440\u0443",5.256319,-52.786838,90,PadFamily.Ariane,110,14),
            new RocketPad("SDSCSLP","Satish Dhawan SLP","\u8428\u8fea\u4ec0\u00b7\u8fbe\u4e07\u7b2c\u4e8c\u53d1\u5c04\u53f0 \u85a9\u8fea\u4ec0\u00b7\u9054\u4e07\u7b2c\u4e8c\u767c\u5c04\u53f0 Sriharikota India ISRO \u0936\u094d\u0930\u0940\u0939\u0930\u093f\u0915\u094b\u091f\u093e \u30b5\u30c6\u30a3\u30b7\u30e5\u30fb\u30c0\u30ef\u30f3 \u0421\u0430\u0442\u0438\u0448 \u0414\u0445\u0430\u0432\u0430\u043d",13.7199,80.2304,90,PadFamily.India,-108,15),
            new RocketPad("TNSCLP1","Tanegashima LP-1","\u79cd\u5b50\u5c9b LP-1 \u79cd\u5b50\u5cf6 LP-1 JAXA Yoshinobu \u7a2e\u5b50\u5cf6\u5b87\u5b99\u30bb\u30f3\u30bf\u30fc \u5927\u578b\u30ed\u30b1\u30c3\u30c8\u767a\u5c04\u5834 \u5409\u4fe1 \u0422\u0430\u043d\u044d\u0433\u0430\u0441\u0438\u043c\u0430",30.400813,130.977748,90,PadFamily.Japan,-96,0),
            new RocketPad("Mahia1A","M\u0101hia LC-1A","\u9a6c\u5e0c\u4e9a\u534a\u5c9b 1A \u99ac\u5e0c\u4e9e\u534a\u5cf6 1A Rocket Lab Mahia Electron New Zealand \u30de\u30d2\u30a2 \u041c\u0430\u0445\u0438\u044f",-39.262833,177.864469,180,PadFamily.Electron,48,51),
            new RocketPad("Wallops2","Wallops LC-2","\u6c83\u6d1b\u666e\u65af 2 \u6c83\u6d1b\u666e\u65af 2 Rocket Lab NASA Electron Virginia MARS 0C \u30ef\u30ed\u30c3\u30d7\u30b9 \u0423\u043e\u043b\u043b\u043e\u043f\u0441",37.833262,-75.488235,90,PadFamily.Electron,-66,18),
        };
    }
}
