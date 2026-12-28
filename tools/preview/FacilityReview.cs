using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;

// Run the same constructors as the streaming workers in the release DLL.
// No GameObject or physics subsystem is required.
static class FacilityReview {
    const BindingFlags All=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static;
    static readonly Assembly Plugin=typeof(Batch).Assembly;
    static readonly Func<Batch,int,int> Style=(Func<Batch,int,int>)Delegate.CreateDelegate(
        typeof(Func<Batch,int,int>),typeof(Batch).GetMethod("Surface",All));
    static readonly FieldInfo Floor=typeof(Lot).GetField("LocalFloor",All);
    static Type Kind(string name)=>Plugin.GetType("ReCivil."+name,true);
    static object Make(Type type,params object[] args)=>Activator.CreateInstance(type,All,null,args,null);
    static void Check(bool good,string name,string issue){
        if(!good)throw new Exception(name+" "+issue);
    }
    static int tested,sections,protectedFaces,concrete;
    struct Sample {
        internal Vector3 Point,Normal;
        internal float Area;
    }
    static void Strike(string name,Batch mesh,int first=0,float span=88,float ground=0,bool optional=false){
        Check(first>=0 && mesh.Triangles>0,name,"no facility geometry");
        var parts=new FacilitySections(mesh,name,span,first,floor:ground);
        int n=parts.Buildings?.All.Count??0;
        Check(optional || n!=0,name,"no damage sections");
        var samples=new Sample[n+1];
        for(int t=0;t<mesh.Triangles;t++){
            int a=mesh.Index(3*t),b=mesh.Index(3*t+1),c=mesh.Index(3*t+2);
            int id=mesh.Section(a),style=Style(mesh,a);
            if(id!=mesh.Section(b) || id!=mesh.Section(c) || id<0 || id>n)
                throw new Exception(name+" inconsistent mask at triangle "+t);
            if(t<first || style==33 || style==46){
                Check(id==0,name,"runway, inset or approach aid included in damage");
                protectedFaces++;
            }
            if(id==0)continue;
            if(style==43)concrete++;
            Vector3 p=mesh.V[a],q=mesh.V[b],r=mesh.V[c];
            Vector3 v=Vector3.Cross(q-p,r-p);
            float area=v.sqrMagnitude;
            if(area>samples[id].Area)
                samples[id]=new Sample{Point=(p+q+r)/3,Normal=v.normalized,Area=area};
        }
        var stamps=new HashSet<int>();
        for(int i=1;i<=n;i++){
            var hit=samples[i];var lot=parts.Buildings.All[i-1];
            string tag=lot.Shell.Name;
            Check(stamps.Add(lot.Stamp),tag,"duplicate damage key");
            Check(Floor.GetValue(lot)!=null,tag,"missing floor datum");
            Check(hit.Area>0 && lot.Shell.Closest(hit.Point,.003f,out _),tag,"no actual surface");
            Vector3 delta=hit.Normal*.27f;
            Check(lot.Sweep(hit.Point-delta,hit.Point+delta,out float f) && f>=0 && f<=1,tag,"missed face");
            float hp=StructureHealth.Capacity(lot);
            var response=StructureHealth.Resolve(lot,hit.Point,hit.Normal*94,hp*3);
            Check(hp>0 && response.Valid && response.Damage>0 && !float.IsInfinity(response.Damage),tag,"no damage");
            sections++;
        }
        tested++;
    }
    static void Airfields(string pluginData){
        var atlas=Kind("TerminalAtlas");var reader=Make(atlas,pluginData);
        var fields=(IDictionary)atlas.GetField("Fields",All).GetValue(reader);
        var read=atlas.GetMethod("Read",All);
        var build=Kind("TerminalMesh").GetMethod("Build",All);
        var grade=Kind("TerminalGrade");var advance=grade.GetMethod("Advance",All);
        int count=0;
        foreach(DictionaryEntry field in fields){
            object data=read.Invoke(reader,new[]{field.Value});
            var datum=Make(grade,data);
            Func<double,double,double> terrain=(lat,lon)=>50+Math.Sin(lat*200)*5+Math.Cos(lon*375)*6;
            while(!(bool)advance.Invoke(datum,new object[]{7,6371000.0,terrain})){}
            foreach(bool near in new[]{false,true}){
                var batch=(Batch)build.Invoke(null,new object[]{data,near,datum});
                Strike((string)field.Key,batch);
            }
            count++;
        }
        Console.WriteLine("PASS "+count+" graded terminal sites at both distances");
    }
    public static void Run(string pluginData){
        var pads=Kind("RocketPad");
        var all=(IEnumerable)pads.GetField("All",All).GetValue(null);
        foreach(bool far in new[]{false,true}){
            foreach(object entry in all){
                var family=(PadFamily)pads.GetField("Family",All).GetValue(entry);
                if(family==PadFamily.Starship)continue;
                string id=(string)pads.GetField("Id",All).GetValue(entry);
                Strike(id,PadArt.Build(family,id,far,true),0,64);
                if(PadArt.CrewHinge(id,out Vector3 pivot,out _))
                    Strike(id+"/access",PadArt.BuildCrewArm(id,far),0,64,-pivot.y);
            }
            foreach(var site in CapeWorks.Sites)Strike(site.Id,CapeWorks.Build(site.Id,far),0,64);
            foreach(var site in VandenbergWorks.Sites)
                Strike(site.Id,VandenbergWorks.Build(site.Id,far),0,64,0,site.Id=="VAFB4Landing");
            var works=Kind("Starbase+SiteWorks");
            foreach(var shape in Enum.GetValues(Kind("Starbase+FacilityKind"))){
                var batch=(Batch)works.GetMethod("Build",All).Invoke(Make(works,!far),new[]{shape});
                Strike("Starbase/"+shape,batch,0,74);
            }
            foreach(var code in new[]{"KTTS","ZSPD","ZXXX"}){
                var apron=new Batch();bool shuttle=code=="KTTS";
                AirfieldArt.Build(apron,shuttle?4572:3800,shuttle?91.44f:60,
                    shuttle?"15":"17L",shuttle?"33":"35R",true,true,!far,code);
                Strike(code,apron,apron.BuildingStart);
            }
        }
        var steel=Kind("Starbase+Steelwork");
        foreach(bool close in new[]{false,true}){
            var model=Make(steel);
            var batch=(Batch)steel.GetMethod("Tower",All).Invoke(model,null);
            if(close)steel.GetMethod("Equipment",All).Invoke(model,null);
            Strike("Starbase/Tower",batch,0,38);
            var index=new FacilitySections(batch,"Starbase/Tower",38);
            Check(index.Buildings.All.Count==2,"Starbase","expected separate ring and tower sections");
            int supports=0;
            foreach(var lot in index.Buildings.All)if(lot.DistanceSquared(new Vector3(0,143,-31))<16)supports++;
            Check(supports==1,"Starbase","ambiguous tower interlock");
        }
        foreach(float lift in new[]{24f,86f,132f}){
            foreach(string piece in new[]{"Carriage","Arm","Umbilical","ServicePlate"}){
                var batch=(Batch)steel.GetMethod(piece,All).Invoke(Make(steel),null);
                float baseY=piece=="Arm" || piece=="Carriage"?-lift:-102;
                Strike("Starbase/"+piece,batch,0,100,baseY);
            }
        }
        Console.WriteLine("PASS "+tested+" pad, campus, hoist, crew arm and apron meshes");
        Airfields(pluginData);
        Check(protectedFaces>0 && concrete>0,"Audit","missing runway or wall controls");
        Console.WriteLine("PASS "+sections+" swept facility sections, "+protectedFaces+
            " protected faces and "+concrete+" damageable above-grade concrete faces");
    }
}
