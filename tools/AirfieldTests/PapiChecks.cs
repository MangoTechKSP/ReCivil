using System;
using System.Collections.Generic;
using System.Linq;
using ReCivil;
using UnityEngine;

// Inspect the actual four vertices emitted for every directional optical face.
// Counting the white lights alone would also accept a row wired backwards.
static class PapiChecks {
    static void Test(bool ok,string text){
        if(!ok)throw new Exception(text);
    }
    internal static void Run(List<Runway> rows){
        var book=new ApproachLights("GameData/ReCivil/PluginData");
        int sources=0,other=0,faces=0,sides=0;
        var known=new HashSet<string>();
        foreach(var row in rows){
            PapiGuide low=book.Find(row.Code,row.Low),high=book.Find(row.Code,row.High);
            void Count(PapiGuide g,string end){
                if(!g.Known)return;
                Test(known.Add(row.Code+"/"+end),"Duplicate end");
                if(g.Count!=0)sources++;else other++;
            }
            Count(low,row.Low);Count(high,row.High);
            bool both=low.Side=='B' || high.Side=='B';
            for(int reverse=0;reverse<2;reverse++){
                bool rev=reverse!=0;
                var batch=new Batch();
                var g0=rev?high:low;var g1=rev?low:high;
                float l0=rev?row.HighOffset:row.LowOffset,l1=rev?row.LowOffset:row.HighOffset;
                bool close=rev && (both || row.Code=="KDEN" || row.Code=="KSFO" || row.Code=="ZBAD" || row.Code=="RJTT" || row.Code=="KLAX" || row.Code=="KJFK" || row.Code=="LFPG" || row.Code=="KSEA" || row.Code=="EDDF");
                AirfieldArt.BuildRunway(batch,(float)row.Length,row.Width,rev?row.High:row.Low,rev?row.Low:row.High,
                    row.Lit,false,close,row.Code,l0,l1,row.Concrete,true,g0,g1);
                var lenses=new List<int>();
                for(int i=0;i<batch.V.Count;i++)if(batch.Surface(i)==33){
                    Test(i+3<batch.V.Count && batch.Surface(i+3)==33,"Lamp mesh alignment");
                    lenses.Add(i);i+=3;
                }
                if(row.Code=="ZBAD" && (row.Low=="11L" || row.High=="11L")){
                    int sign=(rev?row.High:row.Low)=="11L"?-1:1;
                    int threshold=0,wings=0;
                    for(int j=0;j<batch.V.Count;j++){
                        int tint=batch.Tint(j);
                        if(tint!=0x65ff96 && tint!=0x7bff9d)continue;
                        Test(batch.V[j].z*sign<0,"11L must have no green threshold or wing lights");
                        if(tint==0x65ff96)threshold++;else wings++;
                    }
                    Test(threshold==44 && wings==40,"29R green threshold or wing count");
                }
                if(row.Code=="RJTT" && (row.Low=="05" || row.High=="05")){
                    int sign=(rev?row.High:row.Low)=="05"?-1:1;
                    bool found=false;
                    for(int j=0;j<batch.V.Count;j++){
                        if(batch.Surface(j)!=5 || batch.V[j].z*sign<=0)continue;
                        Test(batch.V[j].z*sign<row.Length*.5+65,"05 has no approach system");
                        if(batch.Tint(j)!=0x64ff93)continue;
                        Test(Math.Abs(batch.V[j].x)<31,"05 has no green wing bars");
                        found=true;
                    }
                    Test(found,"05 must retain its green threshold");
                }
                int expected=0;
                for(int s=-1;s<=1;s+=2){
                    var g=s<0?g0:g1;
                    if(row.Code=="EDDF" && (row.Low=="18" || row.Low=="36"))continue;
                    if(row.Code=="ZBAD" && ((s<0)!=rev?row.Low:row.High)=="11L")continue;
                    if(row.Code=="RJTT" && ((s<0)!=rev?row.Low:row.High)=="05")continue;
                    if(!g.Known && row.Lit)g=new PapiGuide{Count=4,Side='L',Degrees=3,
                        Station=Mathf.Min(((float)row.Length-l0-l1)*.21f,328)};
                    if(g.Count==0)continue;
                    for(int b=-1;b<=1;b+=2){
                        if(g.Side!='B' && (b<0)!=(g.Side=='R'))continue;
                        sides++;expected+=g.Count;
                        var index=lenses.Where(j=>batch.Normals[j].z*s>.9999f && batch.V[j].x*b*s>0)
                            .OrderBy(j=>Math.Abs(batch.V[j].x)).ToArray();
                        Test(index.Length==g.Count,row.Code+" lamp bank side or bearing");
                        float previous=1;
                        for(int i=0;i<index.Length;i++){
                            int j=index[i];faces++;
                            string runwayEnd=(s<0)!=rev?row.Low:row.High;
                            int sector=row.Code!="KJFK"?0:runwayEnd=="13L"?1:runwayEnd=="22L"?2:runwayEnd=="22R"?3:0;
                            for(int corner=0;corner<4;corner++){
                                var uv=batch.FacadeUV(j+corner);
                                Test(uv.y==sector*4+(corner<2?-1:1) && Math.Abs(uv.x)==1,
                                     row.Code+" PAPI sector or aperture corner");
                            }
                            var p=(batch.V[j]+batch.V[j+2])*.5f;
                            float station=(float)row.Length*.5f-(s<0?l0:l1)-s*p.z+.53f;
                            Test(Math.Abs(station-g.Station)<.001f && Math.Abs(p.y-.72f)<.0001f,row.Code+" displaced station");
                            Test(Math.Abs(s*b*p.x-row.Width*.5f-15.24f-9*i)<.001f,"Edge and lateral spacing");
                            float limit=batch.SurfaceSeed(j);
                            Test(limit<previous && limit==batch.SurfaceSeed(j+3),row.Code+" red/white order");
                            previous=limit;
                            double cut=Math.Atan(limit)*180/Math.PI;
                            double arcMinutes=(cut-g.Degrees)*60;
                            int[] standard=g.Count==4?new[]{30,10,-10,-30}:new[]{15,-15};
                            Test(Math.Abs(arcMinutes-standard[i])<.001,"Wrong transition angle");
                        }
                        for(int k=0;k<=g.Count;k++){
                            float slope=Mathf.Tan((g.Degrees+(k-g.Count*.5f)*(g.Count==4?.32f:.4f))*Mathf.Deg2Rad);
                            for(int j=0;j<g.Count;j++)
                                Test((slope>batch.SurfaceSeed(index[j]))==(j>=g.Count-k),"Wrong approach aspect");
                        }
                    }
                }
                Test(expected==lenses.Count,row.Code+" unexpected directional faces");
            }
        }
        var frankfurt=AirfieldArt.Layout.Frankfurt;
        foreach(string end in new[]{"07L","25R","07C","25C","07R","25L"}){
            var g=book.Find("EDDF",end);
            var fallback=AirfieldArt.SiteGuide(frankfurt,end,default,true);
            int feet=end=="07L" || end=="25R"?61:end[2]=='C'?67:68;
            Test(g.Count==4 && g.Side==(end=="25R"?'R':'L') && g.Degrees==3 &&
                 fallback.Side==g.Side && fallback.Count==g.Count && fallback.Station==g.Station &&
                 Math.Abs(.72+g.Station*Math.Tan((3.0-1.0/6)*Math.PI/180)-feet*.3048)<.001,
                 "EDDF PAPI "+end);
            Test(AirfieldArt.ApproachSpan(frankfurt,end)==900,"EDDF approach "+end);
        }
        foreach(string end in new[]{"18","36"}){
            var stop=AirfieldArt.SiteGuide(frankfurt,end,default,true);
            Test(stop.Known && stop.Resolve(true,3965).Count==0 &&
                 AirfieldArt.ApproachSpan(frankfurt,end)==0,"EDDF departure only "+end);
        }
        Test(AirfieldArt.LayoutFor("EDDF","36","18",3965.41f,45.1f,0,0,true)==frankfurt &&
             AirfieldArt.LayoutFor("EDDF","07L","25L",2789.61f,45.1f,0,0,true)!=frankfurt &&
             AirfieldArt.LayoutFor("EDDF","07R","25L",3993.58f,45.1f,8,0,true)!=frankfurt,"EDDF gate");
        var sea=AirfieldArt.Layout.Seattle;
        foreach(string end in new[]{"16L","34R","16C","34C","16R","34L"}){
            var g=book.Find("KSEA",end);
            var fallback=AirfieldArt.SiteGuide(sea,end,default,true);
            Test(g.Count==4 && g.Count==fallback.Count && g.Side==fallback.Side &&
                 g.Side==(end=="16R"?'R':'L') && g.Degrees==(end=="34R"?2.75f:3) &&
                 g.Degrees==fallback.Degrees && g.Station==fallback.Station,"KSEA guide "+end);
            Test(Math.Abs(AirfieldArt.ApproachSpan(sea,end)-731.52f)<.01f,"KSEA approach "+end);
        }
        Test(AirfieldArt.LayoutFor("KSEA","34C","16C",2868.72f,45.7f,0,0,false)==sea &&
             AirfieldArt.LayoutFor("KSEA","34C","16L",2868.72f,45.7f,0,0,false)!=sea &&
             AirfieldArt.LayoutFor("KSEA","34C","16C",2868.72f,45.7f,10,0,false)!=sea,"KSEA gate");
        var paris=AirfieldArt.Layout.Paris;
        foreach(string end in new[]{"08L","26R","08R","26L","09L","27R","09R","27L"}){
            var g=book.Find("LFPG",end);
            var fallback=AirfieldArt.SiteGuide(paris,end,default,true);
            int feet=end=="08L" || end=="26R" || end=="27L"?66:63;
            Test(g.Count==4 && g.Count==fallback.Count && g.Side==fallback.Side && g.Degrees==3 &&
                 g.Degrees==fallback.Degrees && g.Station==fallback.Station,"LFPG guide "+end);
            Test(g.Side==(end.StartsWith("08") || end.StartsWith("27")?'R':'L') &&
                 Math.Abs(.72+g.Station*Math.Tan((3.0-1.0/6)*Math.PI/180)-feet*.3048)<.001,
                 "LFPG MEHT or side "+end);
            Test(AirfieldArt.ApproachSpan(paris,end)==900,"LFPG approach span "+end);
        }
        var changi=AirfieldArt.Layout.Changi;
        foreach(string end in new[]{"02L","20R","02C","20C","02R","20L"}){
            var published=book.Find("WSSS",end);
            var fallback=AirfieldArt.SiteGuide(changi,end,default,true);
            Test(published.Count==4 && published.Count==fallback.Count && published.Side==fallback.Side &&
                 published.Degrees==fallback.Degrees && published.Station==fallback.Station,"WSSS guide "+end);
            Test(AirfieldArt.ApproachSpan(changi,end)==900,"WSSS approach span "+end);
        }
        var kennedy=AirfieldArt.Layout.Kennedy;
        foreach(string end in new[]{"04L","04R","13L","13R","22L","22R","31L","31R"}){
            var published=book.Find("KJFK",end);
            var fallback=AirfieldArt.SiteGuide(kennedy,end,default,true);
            Test(published.Count==4 && published.Count==fallback.Count && published.Side==fallback.Side &&
                 published.Degrees==fallback.Degrees && published.Station==fallback.Station,"KJFK guide "+end);
            bool approach=end=="04R" || end=="22L" || end=="13L" || end=="31R";
            Test(Math.Abs(AirfieldArt.ApproachSpan(kennedy,end)-(approach?731.52f:0))<.002f,
                 "KJFK approach span "+end);
        }
        Test(sources==1495 && other==161 && book.Count==known.Count,"Approach data coverage");
        foreach(string end in new[]{"09L","09R","27L","27R"}){
            var g=book.Find("EGLL",end);
            float station=end=="09L"?417:end=="27R"?469:420;
            Test(g.Count==4 && g.Side=='L' && g.Degrees==3 && g.Station==station,"EGLL optical bank "+end);
        }
        Test(!book.Find("RJTT","05").Known,"05 has no PAPI");
        var tokyo=AirfieldArt.Layout.Haneda;
        Test(AirfieldArt.SiteGuide(tokyo,"05",default,true).Resolve(true,2500).Count==0,
            "05 must suppress the generic bank");
        Test(AirfieldArt.ApproachSpan(tokyo,"05")==0 && AirfieldArt.ApproachSpan(tokyo,"04")==0 &&
             AirfieldArt.ApproachSpan(tokyo,"23")==870 && AirfieldArt.ApproachSpan(tokyo,"34R")==900,
             "RJTT approach clearances");
        foreach(var pair in new Dictionary<string,int>{{"16L",412},{"34R",416},{"16R",434},
            {"34L",449},{"04",369},{"22",438},{"23",452}}){
            var g=book.Find("RJTT",pair.Key);
            Test(g.Count==4 && g.Side==(pair.Key=="34R"?'R':'L') && g.Degrees==3 && g.Station==pair.Value,
                "RJTT optical bank "+pair.Key);
            var fallback=AirfieldArt.SiteGuide(tokyo,pair.Key,default,true);
            Test(fallback.Count==g.Count && fallback.Side==g.Side && fallback.Degrees==g.Degrees &&
                fallback.Station==g.Station,"RJTT fallback "+pair.Key);
        }
        foreach(var pair in new Dictionary<string,float>{{"6R",390.45f},{"7L",447.75f},{"7R",447.75f}}){
            var g=book.Find("KLAX",pair.Key);
            Test(g.Count==4 && g.Side=='L' && g.Degrees==3 && g.Station==pair.Value,
                 "KLAX west optical bank "+pair.Key);
        }
        Test(!book.Find("ZBAD","11L").Known,"11L has no PAPI");
        foreach(var pair in new Dictionary<string,int>{{"01L",452},{"19R",463},
            {"17L",450},{"35R",449},{"17R",450},{"35L",448},{"29R",455}}){
            var g=book.Find("ZBAD",pair.Key);
            Test(g.Count==4 && g.Side=='L' && g.Degrees==3 && g.Station==pair.Value,
                "ZBAD optical bank "+pair.Key);
        }
        Test(book.Find("KSFO","28L").Degrees==2.85f && book.Find("KSFO","19R").Degrees==3.15f,"SFO slope");
        foreach(var r in rows.Where(row=>row.Code=="VHHH")){
            if(r.Low=="07C")Test(Math.Abs(r.LowOffset-329.47f)<.01f && Math.Abs(r.HighOffset-449.75f)<.01f,
                "VHHH centre thresholds use the projected CAD positions");
            foreach(bool rev in new[]{false,true}){
                r.Spawn(rev,out double lat,out double lon);
                double along=(lat-r.A)/(r.C-r.A)*r.Length;
                double after=rev?r.Length-along-r.HighOffset:along-r.LowOffset;
                Test(Math.Abs(after-105)<.001 && along>r.LowOffset && along<r.Length-r.HighOffset,
                     "VHHH start outside the usable deck");
                string end=rev?r.High:r.Low;
                var bank=book.Find(r.Code,end);
                Test(bank.Count==4 && bank.Side==(end=="07C"?'L':'B') && bank.Degrees==(end=="25R"?3.1f:3),
                     "VHHH PAPI angle or side at "+end);
            }
        }
        Test(book.Find("KDEN","16R").Side=='R' && book.Find("VHHH","25R").Degrees==3.1f &&
             book.Find("WSSS","20C").Side=='L' && book.Find("WSSS","02C").Side=='B',"Bank selection");
        Console.WriteLine("PAPI checks passed for "+rows.Count+" runway pairs in both orientations, "+
            sides+" banks and "+faces+" lenses. Matched "+sources+" PAPI ends and "+other+" other aids.");
    }
}
