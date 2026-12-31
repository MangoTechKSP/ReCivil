using System;
using System.Collections.Generic;
using System.Linq;
using ReCivil;

// Verify the encoded emitter orientation at every corner. A single swapped UV
// can move an aperture to a different optical mode during a shallow approach.
static class ApproachGeometryChecks {
    static void Check(bool ok,string description){
        if(!ok){
            Console.Error.WriteLine("Approach check failed: "+description);
            throw new Exception(description);
        }
    }
    static void CheckIncheonGround(Runway r,Batch art,bool reversed){
        var datum=new Runway.Profile(8);
        var fit=ApproachGround.Create(r,datum,reversed,art);
        Check(fit!=null && fit.Count==116 && !fit.Ready,"Missing Incheon approach study "+r.Low);
        var original=art.V.ToArray();
        int calls=0;
        // Hold the test ground 2 m above the level runway. Both the flush
        // stopway fittings and elevated approach rows need to move.
        for(int frame=0;!fit.Ready && frame<20;frame++){
            int before=calls;
            fit.Advance(6371000.0,0,(_,lat,lon)=>{calls++;return 10;});
            Check(calls>before && calls-before<=8,"Unbounded approach survey");
        }
        Check(calls==116 && fit.Ready && fit.Changed,"Incomplete Incheon survey");
        fit.Apply(art);
        int flush=0,raised=0;
        for(int i=0;i<original.Length;i++){
            var p=original[i];
            float dz=Math.Abs(p.z)-(float)(r.Length*.5);
            var moved=art.V[i];
            if(dz<-.5f || art.Surface(i)==33)Check(p==moved,"Approach survey moved deck or PAPI");
            if(art.Surface(i)!=5 || art.FacadeUV(i).x!=-82 || dz<1)continue;
            Check(moved.y>p.y+.5f && moved.x==p.x && moved.z==p.z,"Missed off-end Incheon lamp");
            if(dz<121)flush++;else raised++;
        }
        Check(flush>0 && raised>0,"Missing stopway or raised bars");
        var lit=r.Lit;
        try{
            r.Lit=false;
            Check(ApproachGround.Create(r,datum,reversed,art)==null,"Unlit Incheon survey");
        }finally{r.Lit=lit;}
    }
    static void CheckTaoyuanGround(Runway row,Batch mesh,bool rev){
        const double earth=6371010,rad=Math.PI/180;
        var datum=new Runway.Profile(10);
        var study=ApproachGround.Create(row,datum,rev,mesh);
        Check(study!=null && study.Count==(row.LowOffset>0?76:116),"Taoyuan approach probes");
        if(row.LowOffset>0)return;
        // A lone spike must not lift a row above the normal survey ceiling.
        while(!study.Ready)study.Advance(earth,0,(_,lat,lon)=>18.95);
        Check(!study.Changed,"Unconfirmed Taoyuan spike");
        study=ApproachGround.Create(row,datum,rev,mesh);
        int calls=0;
        double heading=row.Bearing(rev)*rad;
        double Slope(double lat,double lon){
            calls++;
            double e=(lon-row.Lon)*Math.Cos(row.Lat*rad)*rad*earth,n=(lat-row.Lat)*rad*earth;
            double x=e*Math.Cos(heading)-n*Math.Sin(heading);
            return Math.Abs(x)<5?17.3:Math.Abs(x)<12?18.95:17;
        }
        while(!study.Ready){
            int before=calls;
            study.Advance(earth,0,(_,lat,lon)=>Slope(lat,lon));
            Check(calls>before && calls-before<=8,"Taoyuan probe slice");
        }
        var original=mesh.V.ToArray();
        study.Apply(mesh);
        bool crest=false;
        for(int i=0;i<original.Length;i++){
            var p=original[i];
            double end=Math.Abs(p.z)-row.Length*.5;
            if(end<0 || mesh.Surface(i)==33)Check(p==mesh.V[i],"Taoyuan moved pavement or PAPI");
            if(mesh.Surface(i)==5 && end>25 && end<125){
                Check(mesh.V[i].y>8.6 && mesh.V[i].y<9.12,"Taoyuan inner bar clearance");
                crest=true;
            }
            mesh.V[i]=p;
        }
        Check(crest && calls==116,"Taoyuan crest not sampled");
    }


    static void CheckMadridGround(Runway row,Batch flat,bool rev,bool near,ApproachLights book){
        string first=rev?row.High:row.Low,last=rev?row.Low:row.High;
        bool Has(string end)=>first==end || last==end;
        int lamps=Has("18L") || Has("32R")?30:0;
        int tail=Has("14L")?24:Has("14R")?18:0;
        var level=new Runway.Profile(8);
        var test=ApproachGround.Create(row,level,rev,flat);
        if(lamps+tail==0){
            Check(test==null,"No survey needed for the inset 18R array");
            return;
        }
        Check(test!=null && test.Count==lamps+tail,"Madrid ground budget "+first);
        int calls=0;
        while(!test.Ready){
            int start=calls;
            test.Advance(6371000.0,0,(_,lat,lon)=>{calls++;return 10;});
            Check(calls>start && calls-start<=8 && calls<=lamps+tail,"Madrid probe slice");
            if(!test.Ready)Check(test.ArrestorRise==0,"Partial Madrid ramp escaped");
        }
        float lift=test.ArrestorRise;
        Check(calls==lamps+tail && (tail==0?lift==0:lift>1 && lift<=3.6f),
              "Madrid visual ramp at "+first+" "+lift);
        if(tail==0)return;
        var raised=new Batch();
        AirfieldArt.BuildLayout(raised,(float)row.Length,row.Width,first,last,true,false,near,row.Code,
            rev?row.HighOffset:row.LowOffset,rev?row.LowOffset:row.HighOffset,false,true,
            book.Find(row.Code,first),book.Find(row.Code,last),row.ApronAlong,lift);
        Check(raised.Triangles==flat.Triangles+8,"Madrid decorative ramp cost "+first);
        int sign=first=="14L" || first=="14R"?-1:1;
        bool bed=false;
        for(int i=0;i<raised.V.Count;i++){
            var v=raised.V[i];
            if(sign*v.z>row.Length*.5+120 && Math.Abs(v.y-lift)<.01f)bed=true;
        }
        Check(bed,"Madrid raised the wrong end "+first);
        test=ApproachGround.Create(row,level,rev,flat);
        calls=0;
        while(!test.Ready)test.Advance(6371000.0,0,(_,lat,lon)=>++calls>lamps?double.NaN:10);
        Check(test.ArrestorRise==0 && test.Changed==(lamps!=0),"Bad pad data affected the lamp survey");
    }
    internal static void Run(List<Runway> rows){
        var book=new ApproachLights("GameData/ReCivil/PluginData");
        int lanes=0,fixtures=0;
        foreach(var row in rows){
            bool madrid=row.Code=="LEMD",taoyuan=row.Code=="RCTP",atlanta=row.Code=="KATL";
            bool bay=row.Code=="KSFO" && (row.Low=="10L" || row.Low=="10R");
            bool london=row.Code=="EGLL",beijing=row.Code=="ZBAD",yyz=row.Code=="CYYZ";
            bool tokyo=row.Code=="RJTT",lax=row.Code=="KLAX",jfk=row.Code=="KJFK";
            bool syd=row.Code=="YSSY",pek=row.Code=="ZBAA",pvg=row.Code=="ZSPD",ams=row.Code=="EHAM",icn=row.Code=="RKSI",fra=row.Code=="EDDF",sea=row.Code=="KSEA",hk=row.Code=="VHHH",singapore=row.Code=="WSSS",paris=row.Code=="LFPG";
            if(!bay && !london && !beijing && !tokyo && !lax && !jfk && !hk && !singapore && !paris && !sea && !fra && !icn && !ams && !pvg && !pek && !syd && !yyz && !madrid && !taoyuan && !atlanta)continue;
            lanes++;
            foreach(bool rev in new[]{false,true})foreach(bool near in new[]{false,true}){
                string low=rev?row.High:row.Low,high=rev?row.Low:row.High;
                float a=rev?row.HighOffset:row.LowOffset,b=rev?row.LowOffset:row.HighOffset;
                float length=(float)row.Length;
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,low,high,true,false,near,row.Code,
                    a,b,row.Concrete,true,book.Find(row.Code,low),book.Find(row.Code,high));
                // Missing optional data must leave the same lens positions and
                // slopes, including a completely dark 11L PAPI in either orientation.
                var fallback=new Batch();
                AirfieldArt.BuildRunway(fallback,length,row.Width,low,high,true,false,near,row.Code,
                    a,b,row.Concrete,true);
                Check(mesh.V.Count==fallback.V.Count,"Site guide changed the mesh size at "+row.Code);
                for(int j=0;j<mesh.V.Count;j++)if(mesh.Surface(j)==33 || fallback.Surface(j)==33){
                    Check(mesh.Surface(j)==fallback.Surface(j) && mesh.V[j]==fallback.V[j] &&
                          mesh.SurfaceSeed(j)==fallback.SurfaceSeed(j),"Missing catalogue changed "+row.Code+" PAPI");
                }
                bool asphalt=jfk && (low=="04R" || high=="04R");
                int kind=bay || tokyo || asphalt || hk || singapore || syd?55:beijing || lax || jfk || sea || atlanta || pvg?56:57;
                var stopway=new int[2];
                if(taoyuan){
                    Check(Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==Batch.AsphaltStyle)==(near?97:13)*4 &&
                          Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==56)==(a>0?8:0),"Taoyuan slabs "+low);
                    CheckTaoyuanGround(row,mesh,rev);
                }else if(madrid){
                    int asphaltCount=Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==Batch.AsphaltStyle);
                    Check(asphaltCount==(near?49:7)*4,"Madrid asphalt and rubber "+low);
                }else if(yyz){
                    int asphaltVertices=Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==Batch.AsphaltStyle);
                    Check(asphaltVertices==(near?85:13)*4,"Toronto deck and tyre material "+low);
                    int corners=0;
                    foreach(var point in mesh.V)if(Math.Abs(Math.Abs(point.x)-row.Width*.5f)<.001f &&
                        Math.Abs(Math.Abs(point.z)-length*.5f)<.001f && Math.Abs(point.y)<.02f)corners++;
                    Check(corners>=4,"Missing Toronto deck "+low);
                }else if(pek){
                    bool east=low=="01" || high=="01",west=low=="18R" || high=="18R";
                    Check(Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==55)==(east?0:4) &&
                          Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==56)==(west?8:east?4:0),
                          "Capital concrete ends and asphalt centre "+low);
                }else if(ams){
                    Check(mesh.V.Count>0,"Empty Schiphol pavement "+low);
                }else if(icn){
                    Check(Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==55)==4 &&
                          Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==56)==8,
                          "Incheon asphalt and concrete sections "+low);
                }else if(fra){
                    bool segmented=row.Low=="07L" || row.Low=="18";
                    Check(Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==56)==(segmented?4:0),
                          "Frankfurt slab sections "+low);
                }else if(paris){
                    int dormant=0;
                    for(int i=0;i<mesh.V.Count;i++)if(mesh.Surface(i)==0 && mesh.FacadeUV(i).x==-82){
                        Check(mesh.Tint(i)==0x41484b,"Unpowered Paris light colour");
                        dormant++;
                    }
                    Check(dormant==(row.Width>50?0:near?1488:804),"Paris inner approach power state "+low+" "+dormant);
                }else Check(Enumerable.Range(0,mesh.V.Count).Count(i=>mesh.Surface(i)==kind)==4,
                      "Invalid single-quad deck at "+row.Code+"/"+low);
                int count=0,flashes=0;
                var extents=new float[2];
                var touchdown=new int[2];
                var sequences=new int[2];
                var approach=new float[2];
                for(int i=0;i<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5 || mesh.FacadeUV(i).x!=-82)continue;
                    int code=(int)Math.Round(mesh.FacadeUV(i).y/4);
                    int dir=Math.Sign(code),mode=Math.Abs(code);
                    Check(mode>=1 && (mode<=6 || (mode>=10 && mode<=(tokyo || hk || singapore || fra || icn || pvg || pek || syd?29:24)) || (mode>=30 && mode<=34)),
                        "Unexpected optical mode");
                    var centre=(mesh.V[i]+mesh.V[i+2])*.5f;
                    for(int j=i;j<i+4;j++){
                        var uv=mesh.FacadeUV(j);
                        float x=uv.y-code*4,z=uv.x+81;
                        var delta=mesh.V[j]-centre;
                        Check(mesh.Surface(j)==5 && Math.Abs(x)==1 && Math.Abs(z)==1 &&
                            Math.Abs(delta.x-x*.24f)<.001f && Math.Abs(delta.z-z*.24f)<.001f,
                            "Runway lamp optical corner alignment");
                    }
                    int side=dir>0?0:1;
                    float d=-dir*centre.z-length/2+(side==0?a:b);
                    // At 26R and 27L the powered red runway edges precede
                    // the displaced threshold even with the approach switched off.
                    if(paris && row.Width<50 && d>0){
                        Check(mode==4 && Math.Abs(Math.Abs(centre.x)-row.Width*.5f-1.1f)<.01f &&
                              mesh.Tint(i)==0xff3120 && d<=(side==0?a:b),"Inner edge at "+low+"/"+high);
                    }else extents[side]=Math.Max(extents[side],d);
                    if(madrid && mode==1 && centre.y>.13f && d>0)
                        approach[side]=Math.Max(approach[side],d);
                    if(mode>=6){flashes++;sequences[side]++;}
                    if((lax || jfk || sea || atlanta || (madrid && centre.y>.13f)) && mode==1 && d<=-30 && d>=-915 &&
                       Math.Abs(centre.x)>10 && Math.Abs(centre.x)<14.1f)touchdown[side]++;
                    if((tokyo || hk || singapore || paris || fra || icn || ams || pvg || pek || syd || taoyuan) && mode==1 && d<=-29.99f && d>=-900.01f &&
                       Math.Abs(centre.x)>7 && Math.Abs(centre.x)<15)touchdown[side]++;
                    if(icn && d < -length-1){
                        float beyond=-d-length;
                        Check(mode==1 && mesh.Tint(i)==0xff3120 &&
                              (Math.Abs(beyond-60)<.01f || Math.Abs(beyond-120)<.01f),
                              "Incheon outbound stopway lamp "+low);
                        stopway[side]++;
                    }
                    if(beijing && mode==1){
                        bool inbound=dir*centre.z<0;
                        Check(inbound==(mesh.Tint(i)!=0xff3822),"Daxing threshold or end light reversed");
                        if(inbound)Check((dir>0?low:high)!="11L","Departure-only threshold has landing lights");
                    }
                    i+=3;count++;
                }
                Check(count>0,"Missing directional lights "+row.Code);
                if(bay)Check(flashes==(row.Low=="10L"?17:5),"SFO sequencer count");
                if(jfk)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool alsf=id=="04R" || id=="22L" || id=="13L",malsr=id=="31R";
                    Check(sequences[j]==(alsf?15:malsr?5:0),"JFK sequencer count at "+id);
                    if(alsf || malsr)Check(Math.Abs(extents[j]-(alsf?2402.5f:2400f)*.3048f)<.01f,"JFK approach extent at "+id);
                    Check(touchdown[j]==(alsf || malsr || id=="04L"?180:0),"JFK touchdown lights at "+id);
                }
                if(madrid)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool landing=id=="18L" || id=="18R" || id=="32L" || id=="32R";
                    Check(sequences[j]==0 && Math.Abs(approach[j]-(landing?900:0))<.01f,
                          "Madrid approach direction at "+id+" "+approach[j]);
                    Check(touchdown[j]==(landing?(near?90:30):0),"Madrid touchdown at "+id+" "+touchdown[j]);
                }
                if(yyz)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool alsf=id=="05" || id=="06L";
                    int expected=alsf?15:id=="23"?0:id=="24R"?2:id=="33R"?4:5;
                    Check(sequences[j]==expected,"Toronto sequence at "+id);
                    if(id=="23")Check(extents[j]<=(j==0?a:b)+.01f,"Toronto displaced edge at 23");
                    else{
                        float feet=alsf?2402.5f:id=="24R"?1400:2400;
                        Check(Math.Abs(extents[j]-feet*.3048f)<.01f,"Toronto span at "+id+" "+extents[j]);
                    }
                }
                if(syd)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    int expected=id=="16R"?17:id=="34L"?4:id=="07"?2:0;
                    float reach=id=="16R"?816:id=="34L"?415:id=="16L"?951:id=="34R"?346.8f:0;
                    bool touchdownZone=id=="16R" || id=="34L" || id=="34R";
                    Check(sequences[j]==expected,"Sydney approach or identification sequence at "+id);
                    if(reach>0)Check(Math.Abs(extents[j]-reach)<.01f,"Sydney approach reach at "+id);
                    Check(touchdown[j]==(touchdownZone?(near?90:30):0),"Sydney touchdown lights at "+id);
                }
                if(pek)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool precision=id=="01" || id=="36L" || id=="36R";
                    Check(sequences[j]==20 && Math.Abs(extents[j]-900)<.01f,"Capital approach at "+id);
                    Check(touchdown[j]==(precision?(near?90:30):0),"Capital touchdown at "+id);
                }
                if(pvg)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool inner=id=="17L" || id=="35R" || id=="16R" || id=="34L";
                    Check(sequences[j]==20 && Math.Abs(extents[j]-900)<.01f,"Pudong approach at "+id);
                    Check(touchdown[j]==(inner?(near?90:30):0),"Pudong touchdown at "+id);
                }
                if(ams)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    int reach=id=="04" || id=="22"?450:id=="27"?750:
                              id=="24" || id=="09" || id=="18L" || id=="36L"?0:900;
                    Check(sequences[j]==0,"Schiphol unexpected flasher "+id);
                    if(reach>0)Check(Math.Abs(extents[j]-reach)<.01f,"Schiphol approach length "+id);
                    else Check(extents[j]<=(j==0?a:b)+.01f,"Schiphol unlit approach "+id);
                    Check(touchdown[j]==(reach<750?0:near?90:30),"Schiphol touchdown "+id);
                }
                if(icn)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    Check(stopway[j]==12,"Incheon stopway count "+id);
                    Check(sequences[j]==20 && Math.Abs(extents[j]-900)<.01f,"Incheon approach at "+id);
                    Check(touchdown[j]==(near?90:30),"Incheon touchdown at "+id);
                }
                if(fra)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool takeoff=id=="18" || id=="36";
                    int flashesExpected=takeoff?0:id=="07C" || id=="07R"?19:22;
                    Check(sequences[j]==flashesExpected,"Frankfurt sequencer at "+id+" "+sequences[j]);
                    Check(Math.Abs(extents[j]-(takeoff?0:900))<.01f,"Frankfurt length at "+id);
                    Check(touchdown[j]==(takeoff?0:near?120:30),"Frankfurt touchdown at "+id);
                }
                if(sea)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool alsf=id.StartsWith("16",StringComparison.Ordinal);
                    Check(sequences[j]==(alsf?15:5),"Seattle sequencer count at "+id);
                    Check(Math.Abs(extents[j]-(alsf?2402.5f:2400f)*.3048f)<.01f,"Seattle approach extent at "+id);
                    Check(touchdown[j]==(alsf || id=="34R"?180:0),"Seattle touchdown lights at "+id);
                }
                if(lax)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool alsf=id=="24R" || id=="25L";
                    Check(sequences[j]==(alsf?15:5),"LAX sequencer count at "+id);
                    Check(Math.Abs(extents[j]-(alsf?2402.5f:2400f)*.3048f)<.01f,"LAX approach extent at "+id);
                    Check(touchdown[j]==(alsf || id=="6R" || id=="7L"?180:0),"LAX touchdown lights at "+id);
                }
                if(london)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    int span=id=="09L"?860:id=="09R"?939:id=="27L"?922:905;
                    Check(Math.Abs(extents[j]-span)<.01f,"Calvert approach extent at "+id);
                }
                if(tokyo)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    float span=id=="04" || id=="05"?0:id=="23"?870:900;
                    Check(Math.Abs(extents[j]-span)<.01f,"Haneda approach extent at "+id);
                    Check(touchdown[j]==(span==0?0:near?180:60),"Haneda touchdown lights at "+id);
                }
                if(hk){
                    Check(flashes==42,"VHHH requires two complete 900 to 300 m sequences");
                    for(int j=0;j<2;j++){
                        Check(Math.Abs(extents[j]-900)<.01f,"VHHH approach extent");
                        Check(touchdown[j]==(near?180:60),"VHHH touchdown lights");
                    }
                }
                if(singapore || paris)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool inner=paris && row.Width<50;
                    int flashing=inner?0:singapore && id!="20R"?22:2;
                    Check(sequences[j]==flashing,"Approach and identification flashes at "+row.Code+" "+id+" "+sequences[j]);
                    if(!inner)Check(Math.Abs(extents[j]-900)<.01f,"Approach reach at "+row.Code+" "+id+" "+extents[j]);
                    else Check(extents[j]<.01f,"Active inner approach at "+id);
                    Check(touchdown[j]==(inner || id=="20R"?0:near?120:30),"Touchdown lighting at "+row.Code+" "+id+" "+touchdown[j]);
                }
                if(atlanta)for(int j=0;j<2;j++){
                    string id=j==0?low:high;
                    bool alsf=id=="08L" || id=="09R" || id=="27L" || id=="10" || id=="28";
                    bool malsr=id=="26L" || id=="26R";
                    float feet=alsf?2402.5f:malsr?2400:id=="27R"?1400:5;
                    Check(Math.Abs(extents[j]-feet*.3048f)<.01f && sequences[j]==(alsf?15:malsr?5:0) &&
                          touchdown[j]==(alsf || id=="26R"?180:0),"Atlanta lighting "+id);
                }
                if(taoyuan)for(int j=0;j<2;j++){
                    Check(sequences[j]==0 && Math.Abs(extents[j]-900)<.01f &&
                          touchdown[j]==(near?90:30),"Taoyuan CAT II arrays "+low);
                }
                if(madrid)CheckMadridGround(row,mesh,rev,near,book);
                if(icn)CheckIncheonGround(row,mesh,rev);
                fixtures+=count;
            }
        }
        Check(lanes==73,"Missing studied runway pair");
        Console.WriteLine("Checked {0} directional fixtures on {1} lanes in both orientations and LODs.",fixtures,lanes);
    }
}
