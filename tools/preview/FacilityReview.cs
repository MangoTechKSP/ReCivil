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
            if(t>=first && (style==33 || style==46))Check(id>0,name,"unassigned lamp");
            if(t<first){
                Check(id==0,name,"structural mask leaked into wheel deck");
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
    // Inspect the streamed airport meshes after their surveyed terrain shifts,
    // including the far model. The waterfall is a separate indoor surface.
    static void NightSurfaces(string code,Batch mesh,bool near){
        if(code!="WSSS" && code!="KSFO")return;
        var uv=(List<Vector2>)typeof(Batch).GetField("uv",All).GetValue(mesh);
        int glass=0,water=0,pool=0,halls=0;
        byte darkest=255,brightest=0;
        bool start=false,end=false;
        float high=0;
        for(int j=0;j<mesh.Triangles;j++){
            int a=mesh.Index(3*j),kind=Style(mesh,a);
            if(kind!=47 && (kind<52 || kind>54))continue;
            int b=mesh.Index(3*j+1),c=mesh.Index(3*j+2);
            Check(mesh.Powered(a) && mesh.Powered(b) && mesh.Powered(c),code,"unpowered glazed face");
            var u=uv[a];var v=uv[b];var w=uv[c];
            float det=(v.x-u.x)*(w.y-u.y)-(v.y-u.y)*(w.x-u.x);
            if(kind==47){
                if(Math.Abs(det)>1e-6f && mesh.LampGain(a)>0)halls++;
                continue;
            }
            Check(mesh.LampGain(a)>0 && Math.Abs(det)>1e-6f,code,"unmapped Jewel panel");
            if(kind==52){
                glass++;
                Check(u==Vector2.right && v==Vector2.up && w==Vector2.zero,code,"triangular gasket basis");
                darkest=Math.Min(darkest,mesh.LampGain(a));brightest=Math.Max(brightest,mesh.LampGain(a));
            }else if(kind==53){
                water++;
                for(int k=0;k<3;k++){
                    var p=uv[mesh.Index(3*j+k)];
                    Check(p.x>=0 && p.x<=1 && p.y>=0 && p.y<=22.371f,code,"unwrapped cascade coordinates");
                    start|=p.x==0;end|=p.x==1;high=Math.Max(high,p.y);
                }
                Check(Math.Abs(u.x-v.x)<.07f && Math.Abs(u.x-w.x)<.07f,code,"water crossed the U seam");
            }else{
                pool++;
                Check(u==Vector2.zero && Math.Abs(v.magnitude-10.86f)<.001f &&
                      Math.Abs(w.magnitude-10.86f)<.001f,code,"off-centre pool");
            }
        }
        Check(halls>24,code,"terminal glazing");
        if(code=="WSSS"){
            Check(glass>=(near?7168:1008) && darkest<=25 && brightest>=150,code,"printed and clear panes");
            Check(water>=(near?160:64) && pool>=(near?40:16) && start && end && Math.Abs(high-22.37f)<.001f,
                  code,"missing lip, water drop or basin");
        }
        Console.WriteLine("PASS "+code+(near?" near":" far")+" passenger faces "+halls+
                          ", roof "+glass+", cascade "+water+", basin "+pool);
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
                NightSurfaces((string)field.Key,batch,near);
                Strike((string)field.Key,batch);
            }
            count++;
        }
        Console.WriteLine("PASS "+count+" graded terminal sites at both distances");
    }
    static void CheckLane(Housing index,string id,int station,float width,float z){
        int stamp=131;
        foreach(char c in id+"/0/"+station)stamp=unchecked(stamp*31+c);
        var gone=new HashSet<int>{stamp};
        for(int j=-1;j<=1;j++){
            var point=new Vector3(j*width*.245f,0,z);
            var a=point+Vector3.up;
            var b=point-Vector3.up;
            var hit=index.First(a,b,null,out _,false);
            Check(hit!=null && hit.Stamp==stamp,id,"wrong owner at "+station+" x="+point.x+" got "+hit?.Shell.Name);
            var residual=index.First(a,b,gone,out _,false);
            Check(residual==null,id,"failed section still responds at "+station+" x="+point.x+" via "+residual?.Shell.Name);
        }
    }
    static void Deck(Batch original,string code,float length,float width){
        var call=typeof(Batch).GetMethod("FlightSurface",All);
        var args=new object[]{null};
        var surface=(Batch)call.Invoke(original,args);
        var terminal=(Batch)args[0];
        Check(terminal!=null && terminal.Triangles==original.Triangles-original.BuildingStart,code,"concourse split");
        string id="deck/"+code+"/test";
        var page=new FacilitySections(surface,id,128,deckWidth:width,start:-length*.5f,end:length*.5f);
        var index=page.Buildings;
        Check(index!=null && index.All.Count>0,code,"empty deck damage mask");
        for(int i=0;i<surface.Triangles;i++){
            int a=surface.Section(surface.Index(i*3));
            Check(a>0 && a==surface.Section(surface.Index(i*3+1)) &&
                a==surface.Section(surface.Index(i*3+2)),code,"unassigned deck or optical face");
        }
        // Remove just the targeted station, keeping all other layers live.
        int count=Mathf.CeilToInt(length/256);
        for(int i=-count;i<count;i++){
            float lo=Mathf.Max(i*128,-length*.5f),hi=Mathf.Min((i+1)*128,length*.5f);
            CheckLane(index,id,i,width,(lo+hi)*.5f);
        }
        Strike(code+"/fallback",terminal);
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
                Deck(apron,code,shuttle?4572:3800,shuttle?91.44f:60);
                Strike(code,apron,apron.BuildingStart);
            }
            // The last 26R station overlaps the end of the surveyed wheel deck.
            var paris=new Batch();
            AirfieldArt.Build(paris,4204.63f,45.1f,"08L","26R",true,true,!far,"LFPG",0,600.15f);
            Deck(paris,"LFPG",4204.63f,45.1f);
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
        foreach(string piece in new[]{"Ropes","Wheels"}){
            var mesh=(Batch)steel.GetMethod(piece,All).Invoke(Make(steel),null);
            Strike("Starbase/"+piece,mesh,0,100,piece=="Ropes"?-1:-145);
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
