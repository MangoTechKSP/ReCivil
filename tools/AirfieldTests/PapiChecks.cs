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
    static void CheckAtlanta(Runway row,ApproachLights book){
        var site=AirfieldArt.Layout.Atlanta;
        float length=(float)row.Length;
        int probes=row.Low=="09L"?7:row.Low=="08R"?14:row.Low=="08L"?98:88;
        foreach(bool rev in new[]{false,true}){
            string a=rev?row.High:row.Low,b=rev?row.Low:row.High;
            float x=rev?row.HighOffset:row.LowOffset,y=rev?row.LowOffset:row.HighOffset;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,row.Concrete)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x+1,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,false)!=site,"Atlanta gate "+a);
            var raw=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            float feet=a=="08R" || a=="09L"?0:a=="27R"?1400:2400;
            Test(raw.Count==4 && raw.Degrees==3 && raw.Count==fallback.Count && raw.Degrees==fallback.Degrees &&
                 raw.Side==fallback.Side && raw.Station==fallback.Station &&
                 AirfieldArt.SiteGuide(site,a,raw,false).Count==0 &&
                 Math.Abs(AirfieldArt.ApproachSpan(site,a)-feet*.3048f)<.001f,"Atlanta guidance "+a);
            foreach(bool near in new[]{true,false}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,x,y,true,false);
                int blank=0,starters=0,green=0,red=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float s=length*.5f+v.z;
                    if(mesh.Tint(i)==0x64ff93 && mode>0){
                        Test(Math.Abs(s-x+1.524f)<.003f,"Atlanta green threshold "+a);green++;
                        if(mode==5)red++;
                    }
                    if(mode==-1 && mesh.Tint(i)==0xff3120 && Math.Abs(s+1.524f)<.003f)red++;
                    if(s>0 && s<x && v.y<.11f && Math.Abs(v.x)<.01f){
                        Test(mode==-1,"Atlanta reciprocal centreline "+a);blank++;
                    }
                    if(s>0 && s<x && mode==4 && mesh.Tint(i)==0xff3120)starters++;
                    i+=3;
                }
                Test(green==(feet==0?8:a=="26R" || a=="26L" || a=="27R"?18:49) && red==8 &&
                     blank==(a=="27R"?10:0) && starters==(a=="27R"?4:0),"Atlanta end rows "+a);
                var fit=ApproachGround.Create(row,new Runway.Profile(10),rev,mesh);
                Test(fit!=null && fit.Count==probes,"Atlanta survey "+a);
                int calls=0;
                while(!fit.Ready){
                    int start=calls;
                    fit.Advance(6371010,0,(_,lat,lon)=>{calls++;return 13;});
                    Test(calls>start && calls-start<=8,"Atlanta survey slice");
                }
                var old=mesh.V.ToArray();
                fit.Apply(mesh);
                for(int i=0;i<old.Length;i++){
                    var p=old[i];
                    if(Math.Abs(p.z)<length*.5 || mesh.Surface(i)==33)Test(p==mesh.V[i],"Atlanta moved deck or PAPI");
                    if(mesh.Surface(i)==5 && Math.Abs(p.z)>length*.5+20)
                        Test(mesh.V[i].y>p.y+1.5f,"Atlanta missed approach bar "+a);
                }
                var dark=new Batch();
                AirfieldArt.BuildRunway(dark,length,row.Width,a,b,false,false,near,row.Code,x,y,true,false);
                Test(!Enumerable.Range(0,dark.V.Count).Any(i=>dark.Surface(i)==5 || dark.Surface(i)==33),
                     "Atlanta unlit array "+a);
            }
        }
    }


    static void CheckTaoyuan(Runway row,ApproachLights book){
        float length=(float)row.Length;
        var site=AirfieldArt.Layout.Taoyuan;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            float x=reverse?row.HighOffset:row.LowOffset,y=reverse?row.LowOffset:row.HighOffset;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,row.Concrete)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x+1,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,x,y,true)!=site,"Taoyuan gate "+a);
            var guide=AirfieldArt.SiteGuide(site,a,default,true);
            Test(guide.Count==4 && guide.Side=='L' && guide.Degrees==3 &&
                 guide.Station==(a=="05L"?404:a=="05R"?393:394) &&
                 AirfieldArt.SiteGuide(site,a,book.Find(row.Code,a),false).Count==0 &&
                 AirfieldArt.ApproachSpan(site,a)==900,"Taoyuan left PAPI "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,x,y,true,false);
                int green=0,red=0,edges=0,centre=0,pre=0,side=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float s=length*.5f+v.z;
                    if(mode==1 && mesh.Tint(i)==0x64ff93){
                        Test(Math.Abs(s-x-1.5f)<.003f && Math.Abs(v.x)<30,"Taoyuan no wings "+a);green++;
                    }
                    if(mode==-1 && mesh.Tint(i)==0xff3120 && Math.Abs(s-.4f)<.003f)red++;
                    if(mode==1 && v.y>.13f && s<x && mesh.Tint(i)==0xff3120)side++;
                    if(v.y<.11f){
                        if(Math.Abs(v.x)<.01f){
                            centre++;
                            if(s<x){Test(mode==-1,"Taoyuan reciprocal rollout "+a);pre++;}
                        }else{
                            edges++;
                            if(s<x)Test(mode==4 && mesh.Tint(i)==0xff3120,"Taoyuan red starter "+a);
                        }
                    }
                    i+=3;
                }
                Test(green==20 && red==8 && side==(near?54:18) && centre==(int)(length/15) &&
                     edges==2*(int)(length/30) && pre==(a=="05R"?7:a=="23L"?23:0),"Taoyuan optics "+a);
                var dark=new Batch();
                AirfieldArt.BuildRunway(dark,length,row.Width,a,b,false,false,near,row.Code,x,y,true,false);
                Test(!Enumerable.Range(0,dark.V.Count).Any(i=>dark.Surface(i)==5 || dark.Surface(i)==33),
                     "Taoyuan unlit array "+a);
            }
        }
    }


    static void CheckMadrid(Runway row,ApproachLights book){
        float length=(float)row.Length;
        var site=AirfieldArt.Layout.Madrid;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            float x=reverse?row.HighOffset:row.LowOffset,y=reverse?row.LowOffset:row.HighOffset;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,false)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x+1,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,x,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,x,y,false)!=site,"Madrid gate "+a);
            var raw=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            int station=a=="18R"?422:a=="18L"?416:a=="32L"?381:a=="32R"?386:0;
            Test(raw.Station==station && fallback.Station==station && raw.Count==fallback.Count &&
                 (x>0?raw.Count==4 && raw.Side=='B' && raw.Degrees==3 && fallback.Side=='B' && fallback.Degrees==3:
                      fallback.Known && fallback.Count==0) && AirfieldArt.SiteGuide(site,a,raw,false).Count==0 &&
                 AirfieldArt.ApproachSpan(site,a)==(x>0?900:0),"Madrid guides "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,x,y,false,false);
                int green=0,red=0,touch=0,side=0;
                float extent=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float s=length*.5f+v.z-x;
                    if(mode==1 && mesh.Tint(i)==0x64ff93 && Math.Abs(s-1.5f)<.003f)green++;
                    if(mode==1 && mesh.Tint(i)==0xff3120 && Math.Abs(v.y-.12f)<.001f)red++;
                    if(mode==1 && v.y>.13f && s<0){
                        extent=Math.Max(extent,-s);
                        if(mesh.Tint(i)==0xff3120)side++;
                    }
                    if(mode==1 && s>=29 && s<=915 && Math.Abs(v.x)>10 && Math.Abs(v.x)<15)touch++;
                    i+=3;
                }
                Test(green==(x>0?30:0) && red==8 && Math.Abs(extent-(x>0?900:0))<.003f &&
                     touch==(x>0?(near?90:30):0) && side==(x>0?(near?54:18):0),"Madrid optics "+a);
            }
        }
    }

    static void CheckToronto(Runway row,ApproachLights book){
        float length=(float)row.Length;
        var site=AirfieldArt.Layout.Toronto;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            float x=reverse?row.HighOffset:row.LowOffset,y=reverse?row.LowOffset:row.HighOffset;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,false)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x+1,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,x,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,x,y,false)!=site,"Toronto gate "+a);
            var guide=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            int station=a=="05"?492:a=="23"?393:a=="06L"?435:a=="24R"?483:
                        a=="06R"?462:a=="24L"?461:a=="15L"?453:a=="33R"?396:a=="15R"?493:462;
            float span=a=="23"?0:a=="24R"?426.72f:731.52f;
            Test(guide.Side==(a=="15R"?'R':'L') && guide.Count==4 && guide.Degrees==3 && guide.Station==station &&
                 fallback.Side==guide.Side && fallback.Station==station && fallback.Count==4 && fallback.Degrees==3 &&
                 AirfieldArt.SiteGuide(site,a,guide,false).Count==0 &&
                 Math.Abs(AirfieldArt.ApproachSpan(site,a)-span)<.001f,"Toronto guides "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,x,y,false,false);
                int cl=0,blank=0,green=0,flash=0,seq=0,touch=0,side=0;
                float extent=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float distance=length*.5f+v.z-x;
                    if(Math.Abs(v.y-.095f)<.001f && Math.Abs(v.x)<.01f){
                        cl++;
                        if(distance<0){
                            Test(mode==-1 && mesh.Tint(i)==0xff3120,"Toronto displaced centreline "+a);
                            blank++;
                        }
                    }
                    if(mode==1 && mesh.Tint(i)==0x64ff93 && Math.Abs(distance-1.5f)<.003f)green++;
                    if((mode==1 || mode>=30) && distance<0)extent=Math.Max(extent,-distance);
                    if(distance<0 && mode==1 && mesh.Tint(i)==0xff3120)side++;
                    if(mode==1 && distance>=29 && distance<=915 && Math.Abs(v.x)>10 && Math.Abs(v.x)<15)touch++;
                    if(mode==6)flash++;
                    if(mode>=10)seq++;
                    if(a=="33R" && distance<0 && mode>0)
                        Test(Math.Abs(distance+293)>40 && Math.Abs(distance+598.9f)>40,"33R conflict");
                    i+=3;
                }
                Test(blank==(a=="05"?3:a=="23"?14:a=="24R"?4:0),"Toronto rollout lamps "+a);
                bool al=a=="05" || a=="06L";
                Test((row.Low=="15R"?cl==0:cl>140) && green==(al?41:21) && Math.Abs(extent-span)<.003f &&
                     flash==(a=="24R"?2:0) && touch==(al?180:0) && side==(al?54:0) &&
                     seq==(al?15:a=="33R"?4:a=="23" || a=="24R"?0:5),"Toronto optics "+a);
            }
        }
    }

    static void CheckSydney(Runway row,ApproachLights book){
        float length=(float)row.Length;
        var site=AirfieldArt.Layout.Sydney;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            float x=reverse?row.HighOffset:row.LowOffset,y=reverse?row.LowOffset:row.HighOffset;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,false)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x+1,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,x,y,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,x,y,false)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,x,y,false)!=site,"Sydney gate "+a);
            var guide=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            int station=a=="07"?436:a=="25"?464:a=="16L"?350:a=="34R"?352:a=="16R"?415:412;
            float span=a=="16L"?951:a=="16R"?816:a=="34R"?346.8f:a=="34L"?415:0;
            Test(guide.Side=='B' && guide.Count==4 && guide.Degrees==3 && guide.Station==station &&
                 fallback.Side=='B' && fallback.Station==station && fallback.Count==4 && fallback.Degrees==3 &&
                 AirfieldArt.SiteGuide(site,a,guide,false).Count==0 &&
                 AirfieldArt.ApproachSpan(site,a)==span,"Sydney guides "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,x,y,false,false);
                int cl=0,green=0,flash=0,touch=0,side=0;
                float extent=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float distance=length*.5f+v.z-x;
                    if(Math.Abs(v.y-.095f)<.001f && Math.Abs(v.x)<.01f)cl++;
                    if(mode==1 && mesh.Tint(i)==0x64ff93 && Math.Abs(distance-1.5f)<.003f)green++;
                    if(mode==1 && distance<0)extent=Math.Max(extent,-distance);
                    if(distance<0 && mode==1 && mesh.Tint(i)==0xff3120)side++;
                    if(mode==1 && distance>=59 && distance<=901 && Math.Abs(v.x)>9 && Math.Abs(v.x)<14)touch++;
                    if(mode==6)flash++;
                    i+=3;
                }
                bool detailed=span>0 && a!="16L";
                Test(cl==(a.Length==2?0:(int)(length/15)) && green==17 && Math.Abs(extent-span)<.003f &&
                     flash==(a=="07"?2:0) && touch==(detailed?(near?90:30):0) &&
                     side==(detailed?(near?54:18):0),"Sydney optics "+a);
            }
        }
    }

    static void CheckCapital(Runway row,ApproachLights book){
        float length=(float)row.Length;
        var site=AirfieldArt.Layout.Capital;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            bool detailed=a=="01" || a=="36L" || a=="36R";
            bool wings=row.Low!="18L";
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,0,0,row.Concrete)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,1,0,row.Concrete)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,0,0,!row.Concrete)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length+1,row.Width,0,0,row.Concrete)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width+1,0,0,row.Concrete)!=site,"ZBAA gate "+a);
            var guide=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            int station=a=="01"?438:a=="19"?414:a=="18L"?423:420;
            float slope=a=="19"?3.2f:3;
            Test(guide.Side=='L' && guide.Count==4 && guide.Degrees==slope && guide.Station==station &&
                 fallback.Side=='L' && fallback.Station==station && fallback.Count==4 && fallback.Degrees==slope &&
                 AirfieldArt.SiteGuide(site,a,guide,false).Count==0 &&
                 AirfieldArt.ApproachSpan(site,a)==900,"ZBAA PAPI "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,0,0,row.Concrete,false);
                int centre=0,green=0,flash=0,touch=0,side=0,wing=0,edge=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float distance=length*.5f+v.z;
                    if(Math.Abs(v.y-.095f)<.001f){
                        if(Math.Abs(v.x)<.01f)centre++;
                        else{
                            Test(Math.Abs(Math.Abs(v.x)-row.Width*.5f-1.1f)<.001f,"ZBAA edge position "+a);
                            edge++;
                        }
                    }
                    if(mode==1 && mesh.Tint(i)==0x64ff93 && distance<2){
                        if(Math.Abs(v.x)>row.Width*.5f)wing++;else green++;
                    }
                    if(distance<0 && mode==1 && mesh.Tint(i)==0xff3120)side++;
                    if(mode==1 && distance>=59 && distance<=901 && Math.Abs(v.x)>9 && Math.Abs(v.x)<14)touch++;
                    if(mode>=10 && mode<=29 && distance<0)flash++;
                    i+=3;
                }
                Test(centre==(int)(length/15) && edge==2*(int)(length/60) &&
                     green==(row.Width==50?17:20) && wing==(wings?10:0) &&
                     flash==20 && touch==(detailed?(near?90:30):0) &&
                     side==(detailed?(near?54:18):0),"ZBAA optics "+a);
            }
        }
    }

    static void CheckPudong(Runway row,ApproachLights book){
        float length=(float)row.Length;
        bool inner=row.Low=="17L" || row.Low=="16R";
        var site=AirfieldArt.Layout.Pudong;
        foreach(bool reverse in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            Test(AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,0,0,true)==site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,1,0,true)!=site &&
                 AirfieldArt.LayoutFor(row.Code,a,b,length,row.Width,0,0,false)!=site,"ZSPD gate "+a);
            var guide=book.Find(row.Code,a);
            var fallback=AirfieldArt.SiteGuide(site,a,default,true);
            int station=a=="16L"?454:a=="34R"?455:row.Low=="17L"?464:452;
            Test(guide.Side=='L' && guide.Count==4 && guide.Degrees==3 && guide.Station==station &&
                 fallback.Side=='L' && fallback.Station==station && fallback.Count==4 && fallback.Degrees==3 &&
                 AirfieldArt.SiteGuide(site,a,guide,false).Count==0 &&
                 AirfieldArt.ApproachSpan(site,a)==900,"ZSPD PAPI "+a);
            foreach(bool near in new[]{false,true}){
                var mesh=new Batch();
                AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,0,0,true,false);
                int centre=0,green=0,flash=0,touch=0,side=0;
                for(int i=0;i+3<mesh.V.Count;i++){
                    if(mesh.Surface(i)!=5)continue;
                    var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                    int mode=(int)((mesh.FacadeUV(i).y+1)*.25f);
                    float distance=length*.5f+v.z;
                    if(Math.Abs(v.y-.095f)<.001f && Math.Abs(v.x)<.01f)centre++;
                    if(mode==1 && mesh.Tint(i)==0x64ff93 && distance<2)green++;
                    if(distance<0 && mode==1 && mesh.Tint(i)==0xff3120)side++;
                    if(mode==1 && distance>=59 && distance<=901 && Math.Abs(v.x)>9 && Math.Abs(v.x)<14)touch++;
                    if(mode>=10 && mode<=29 && distance<0)flash++;
                    i+=3;
                }
                Test(centre==(int)(length/(row.Low=="17R"?30:15)) && green==30 && flash==20 &&
                     touch==(inner?(near?90:30):0) && side==(inner?(near?54:18):0),"ZSPD optics "+a);
            }
        }
    }

    static void CheckSchiphol(Runway row,ApproachLights book){
        float length=(float)row.Length;
        foreach(bool reverse in new[]{false,true})foreach(bool near in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            var mesh=new Batch();
            AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,
                reverse?row.HighOffset:row.LowOffset,reverse?row.LowOffset:row.HighOffset,
                false,false,book.Find(row.Code,a),book.Find(row.Code,b));
            int centre=0,back=0,starter=0,green=0;
            for(int i=0;i+3<mesh.V.Count;i++){
                if(mesh.Surface(i)!=5)continue;
                var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                int mode=(int)((mesh.FacadeUV(i).y+1)*.25f)*(reverse?-1:1);
                if(mesh.Tint(i)==0x64ff93 && Math.Abs(mode)==1)green++;
                if(Math.Abs(v.y-.095f)<.001f){
                    float station=length*.5f+(reverse?-v.z:v.z);
                    if(row.Low=="18L" && station<row.LowOffset){
                        Test(Math.Abs(station-390.9f)>=42 && mode==1,"EHAM 18L crossing or reverse light");
                        starter++;
                    }
                    if(Math.Abs(v.x)<.01f){
                        centre++;
                        if(mode!=1)back++;
                    }
                }
                i+=3;
            }
            Test(green==(row.Width>50?40:30),"EHAM threshold lights "+row.Low);
            if(row.Low=="06")Test(centre==228 && Math.Abs(row.LowOffset-255.83f)<.01f &&
                Math.Abs(row.HighOffset-49.16f)<.01f,"EHAM Kaagbaan painted length and thresholds");
            if(row.Low=="04")Test(centre==0,"EHAM Oostbaan centreline");
            if(row.Low=="09")Test(centre==229 && back==115,"EHAM 09/27 directional spacing");
            if(row.Low=="18L")Test(starter>0,"EHAM 18L starter absent");
        }
    }
    static void CheckIncheon(Runway row,ApproachLights book){
        float length=(float)row.Length;
        foreach(bool reverse in new[]{false,true})foreach(bool near in new[]{false,true}){
            string a=reverse?row.High:row.Low,b=reverse?row.Low:row.High;
            var mesh=new Batch();
            AirfieldArt.BuildRunway(mesh,length,row.Width,a,b,true,false,near,row.Code,
                                    0,0,false,false,book.Find(row.Code,a),book.Find(row.Code,b));
            int centre=0,edges=0;
            var green=new int[2];var stop=new int[2];var flashes=new int[2];var span=new float[2];
            for(int i=0;i+3<mesh.V.Count;i++){
                if(mesh.Surface(i)!=5)continue;
                var v=(mesh.V[i]+mesh.V[i+2])*.5f;
                int side=v.z>0?1:0,sign=side==0?1:-1;
                int mode=(int)((mesh.FacadeUV(i).y+1)*.25f)*sign;
                float d=Math.Abs(v.z)-length*.5f;
                if(mesh.Tint(i)==0x64ff93 && mode==1)green[side]++;
                if(d>0 && mode<0){
                    Test(mode==-1 && d<120.01f && mesh.Tint(i)==0xff3120,"RKSI stopway direction");
                    stop[side]++;
                }
                if(mode>=10)flashes[side]++;
                if(d>span[side])span[side]=d;
                if(Math.Abs(v.y-.095f)<.001f){
                    if(Math.Abs(v.x)<.01f)centre++;else edges++;
                }
                i+=3;
            }
            Test(centre==(int)(length/15) && edges==2*(int)(length/60),"RKSI light intervals");
            for(int j=0;j<2;j++)
                Test(green[j]==30 && stop[j]==12 && flashes[j]==20 && Math.Abs(span[j]-900)<.01,
                     "RKSI approach geometry "+(j==0?a:b));
            var dark=new Batch();
            AirfieldArt.BuildRunway(dark,length,row.Width,a,b,false,false,near,row.Code,
                                    0,0,false,false,book.Find(row.Code,a),book.Find(row.Code,b));
            for(int i=0;i<dark.V.Count;i++)Test(dark.Surface(i)!=5 && dark.Surface(i)!=33,"RKSI unlit");
        }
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
                bool close=rev && (both || row.Code=="KDEN" || row.Code=="KSFO" || row.Code=="ZBAD" || row.Code=="RJTT" || row.Code=="KLAX" || row.Code=="KJFK" || row.Code=="LFPG" || row.Code=="KSEA" || row.Code=="EDDF" || row.Code=="RKSI" || row.Code=="EHAM" || row.Code=="ZSPD" || row.Code=="ZBAA" || row.Code=="YSSY" || row.Code=="CYYZ" || row.Code=="LEMD" || row.Code=="RCTP" || row.Code=="KATL");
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
                    if(row.Code=="RCTP")g=AirfieldArt.SiteGuide(AirfieldArt.Layout.Taoyuan,(s<0)!=rev?row.Low:row.High,g,row.Lit);
                    if(row.Code=="LEMD" && ((s<0)!=rev?row.LowOffset:row.HighOffset)==0)continue;
                    if(row.Code=="EHAM"){
                        string end=(s<0)!=rev?row.Low:row.High;
                        if(end=="18L" || end=="36L")continue;
                    }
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
        foreach(var row in rows)if(row.Code=="KATL")CheckAtlanta(row,book);
        foreach(var row in rows)if(row.Code=="RCTP")CheckTaoyuan(row,book);
        foreach(var row in rows)if(row.Code=="LEMD")CheckMadrid(row,book);
        foreach(var row in rows)if(row.Code=="CYYZ")CheckToronto(row,book);
        foreach(var row in rows)if(row.Code=="YSSY")CheckSydney(row,book);
        foreach(var row in rows)if(row.Code=="ZBAA")CheckCapital(row,book);
        foreach(var row in rows)if(row.Code=="ZSPD")CheckPudong(row,book);
        var schiphol=AirfieldArt.Layout.Schiphol;
        foreach(var row in rows){
            if(row.Code!="EHAM")continue;
            CheckSchiphol(row,book);
            float l=(float)row.Length;
            Test(AirfieldArt.LayoutFor("EHAM",row.Low,row.High,l,row.Width,row.LowOffset,row.HighOffset,false)==schiphol &&
                 AirfieldArt.LayoutFor("EHAM",row.High,row.Low,l,row.Width,row.HighOffset,row.LowOffset,false)==schiphol &&
                 AirfieldArt.LayoutFor("EHAM",row.Low,row.High,l,row.Width,row.LowOffset+1,row.HighOffset,false)!=schiphol,
                 "Schiphol reciprocal gate "+row.Low);
            foreach(string end in new[]{row.Low,row.High}){
                var fallback=AirfieldArt.SiteGuide(schiphol,end,default,true);
                var g=book.Find("EHAM",end);
                int span=end=="04" || end=="22"?450:end=="27"?750:
                         end=="24" || end=="09" || end=="18L" || end=="36L"?0:900;
                Test(AirfieldArt.ApproachSpan(schiphol,end)==span,"EHAM approach "+end);
                if(end=="18L" || end=="36L"){
                    Test(!g.Known && fallback.Known && fallback.Count==0,"EHAM departure "+end);
                    continue;
                }
                int eye=end=="04"?50:end=="22"?48:end=="09"?64:end=="27"?67:end=="18C"?68:70;
                float angle=end=="22"?3.1f:3;
                double station=(eye*.3048-.72)/Math.Tan((angle-1.0/6)*Math.PI/180);
                Test(g.Count==4 && g.Side==(end=="24"?'B':'L') && g.Degrees==angle &&
                     Math.Abs(g.Station-station)<.01 && fallback.Count==4 && fallback.Degrees==angle &&
                     fallback.Side==g.Side && fallback.Station==g.Station,"EHAM PAPI "+end);
            }
        }
        var incheon=AirfieldArt.Layout.Incheon;
        foreach(var row in rows){
            if(row.Code!="RKSI")continue;
            CheckIncheon(row,book);
            float length=(float)row.Length;
            Test(AirfieldArt.LayoutFor(row.Code,row.Low,row.High,length,row.Width,0,0,false)==incheon &&
                 AirfieldArt.LayoutFor(row.Code,row.High,row.Low,length,row.Width,0,0,false)==incheon &&
                 AirfieldArt.LayoutFor(row.Code,row.High,row.Low,length,row.Width,1,0,false)!=incheon &&
                 AirfieldArt.LayoutFor(row.Code,row.Low,row.High,length,45,0,0,false)!=incheon &&
                 AirfieldArt.LayoutFor(row.Code,row.Low,row.High,length,row.Width,0,0,true)!=incheon,
                 "RKSI runway dimensions and reciprocal "+row.Low);
            foreach(string end in new[]{row.Low,row.High}){
                var g=book.Find("RKSI",end);
                var fallback=AirfieldArt.SiteGuide(incheon,end,default,true);
                double feet=end[1]=='5' || end[1]=='3'?64.64:67.14;
                double station=(feet*.3048-.72)/Math.Tan((3-1.0/6)*Math.PI/180);
                Test(g.Count==4 && g.Side=='L' && g.Degrees==3 && Math.Abs(g.Station-station)<.01 &&
                     fallback.Count==4 && fallback.Side=='L' && fallback.Station==g.Station &&
                     AirfieldArt.ApproachSpan(incheon,end)==900,"RKSI approach "+end);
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
        Test(sources==1547 && other==161 && book.Count==known.Count,"Approach data coverage");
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
