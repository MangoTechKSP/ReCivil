using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;

static class DamageReview {
    static int Main(string[] args){
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            string file=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(file)?Assembly.LoadFrom(file):null;
        };
        try{Run(args[1],args.Skip(2).ToArray());return 0;}catch(Exception e){Console.WriteLine(e);return 1;}
    }
    static void CheckHarbour(string id,Batch b,int lod){
        if(id!="BOC" && id!="OSM27087018" && id!="OSM42293714")return;
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        var style=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("paramsUV",hidden).GetValue(b);
        var uv=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("uv",hidden).GetValue(b);
        int[] bands=new int[4];float apertures=0;int screens=0;
        float tip=id=="BOC"?367.4f:id=="OSM27087018"?374f:178.54f;
        if(Math.Abs(b.V.Max(point=>point.y)-tip)>.02f)throw new Exception(id+" incorrect crown height");
        for(int j=0;j<b.Triangles;j++){
            int a=b.Index(j*3);
            int kind=(int)style[a].x;
            if(kind<48 || kind>50)continue;
            int x=b.Index(j*3+1),y=b.Index(j*3+2);
            if(!b.Powered(a)||!b.Powered(x)||!b.Powered(y))throw new Exception(id+" missed a power circuit");
            if(kind==48)screens++;
            if(kind==49){
                var u=uv[x]-uv[a];var v=uv[y]-uv[a];
                apertures+=Math.Abs(u.x*v.y-u.y*v.x)*.5f;
            }
            if(kind==50){
                int band=(int)uv[a].y;
                if(band<0 || band>3 || uv[x].y!=band || uv[y].y!=band)
                    throw new Exception("Inconsistent time band");
                bands[band]++;
            }
        }
        if(id=="BOC" && screens!=42)throw new Exception("Bank facade lost panes "+screens);
        if(id=="OSM42293714" && Math.Abs(apertures-1748)>.01f)throw new Exception("Missing circular apertures");
        if(id=="OSM27087018"){
            if(bands.Any(n=>n!=6))throw new Exception("Clock must wrap all three sides");
            foreach(long cycle in new long[]{-2,0,1,71000}){
                for(int q=0;q<24;q++){
                    double ut=cycle*21600.0+q*900;
                    int local=(q+8)%24;
                    if(Landmark.PlazaQuarter(ut)!=local || Landmark.PlazaQuarter(ut-.001)!=(local+23)%24)
                        throw new Exception("Hong Kong clock drift");
                }
            }
        }
        Console.WriteLine("PASS "+id+" LOD "+lod+" height, circuits and facade");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(string pluginData,string[] selected){
        StructureHealth.CheckImpacts();
        DamageChecks.Basic();
        if(selected.Length==0){
            DenseModelReview.Run();
            FacilityReview.Run(pluginData);
        }
        int count=0,tiers=0;
        var grid=new Grid(4823,6160);
        foreach(var mark in Landmark.All.OrderByDescending(l=>l.Id=="ChinaZun")){
            if(selected.Length>0 && !selected.Contains(mark.Id))continue;
            var near=new Batch();var glass=new Batch();var far=new Batch();
            new Landmark(near,Vector3.zero,mark,false,glass).Build();
            new Landmark(far,Vector3.zero,mark,true).Build();
            for(int lod=0;lod<2;lod++){
                if(lod==1 && far.Triangles==0)continue;
                var source=lod==0?near:far;
                CheckHarbour(mark.Id,source,lod);
                var shell=new LandmarkShell(mark.Id,source,far,lod==0?glass:new Batch());
                var housing=new Housing(2500);housing.AddLandmark(shell,0);
                var lot=housing.All[0];float hp=StructureHealth.Capacity(lot);
                DamageChecks.Contact(mark.Id+" lod "+lod,housing,lot,source.Triangles==0?glass:source);
                if(mark.Id=="ChinaZun"){
                    Console.WriteLine("China Zun LOD "+lod+" capacity "+hp.ToString("0"));
                    DamageChecks.Tower(grid,housing,lot);
                }
                var sim=new Collapse(grid,lot,shell.Extent.center,Vector3.right*22,hp*2,2);
                if(!sim.Total || sim.Pieces<=32)throw new Exception(mark.Id+" missing shell fragments");
                sim.Settle();
                if(sim.MeshData.V.Any(v=>!(v.sqrMagnitude<3e7f)))throw new Exception(mark.Id+" invalid debris");
                tiers++;
            }
            count++;
        }
        if(count==0 || selected.Any(s=>!Landmark.All.Any(l=>l.Id==s)))throw new Exception("Unknown model");
        Console.WriteLine("PASS "+count+" buildings and "+tiers+" collision and settling meshes");
    }
}
