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
    // A twisted glass quad can turn only one half away from the camera.
    // Check both triangles against the stored material normal on the inner
    // and outer skins. The check is independent of the camera projection.
    static void CheckPetalNormals(string id,Batch panes){
        if(id!="SHITCA" && id!="SHITCB")return;
        float shoulder=id=="SHITCB"?353.8f:209.1f;
        int count=0;
        for(int j=0;j<panes.Triangles;j++){
            int a=panes.Index(3*j),b=panes.Index(3*j+1),c=panes.Index(3*j+2);
            var p=panes.V[a];var q=panes.V[b];var r=panes.V[c];
            if(Math.Min(p.y,Math.Min(q.y,r.y))<shoulder-.02f)continue;
            var geometric=Vector3.Cross(q-p,r-p);
            if(geometric.sqrMagnitude<1e-12f || !(Vector3.Dot(geometric.normalized,panes.Normals[a])>.998f))
                throw new Exception(id+" twisted crown triangle "+j);
            count++;
        }
        if(count<1100)throw new Exception(id+" missing clear petal surfaces");
        Console.WriteLine("PASS "+id+" aligned crown triangles "+count);
    }
    // A reflective cladding style alone can pass the geometry and contact
    // tests but stay black at night. Check occupied, mapped facade area in
    // both generated meshes, including a full window bank in each quadrant.
    static void CheckOffices(string id,Batch b,int lod){
        switch(id){
            case "SHITCB":case "SHITCA":case "SHITCAndaz":case "SHITCMall":
            case "SHOneITC":case "SHTwoITC":case "Glories":case "Shanghai":
            case "101":case "Shard":case "JinMao":case "ChinaZun":case "SWFC":case "BOC":
            case "WTC":case "Burj":case "Sail":case "EmiratesOffice":case "EmiratesHotel":
            case "Lotte":case "SHMetroTower":case "SHMetroCity":
            case "SHGateway1":case "SHGateway2":case "SHGateway66":
            case "ICC":case "PingAn":case "Willis":case "Merdeka":
            case "OSM636861359":case "OSM413056165":break;
            default:return;
        }
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var styles=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("paramsUV",flags).GetValue(b);
        var tex=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("uv",flags).GetValue(b);
        bool chart=id=="WTC" || id=="Burj" || id=="Sail" || id=="EmiratesOffice" || id=="EmiratesHotel";
        if(id=="Lotte" || id=="SHMetroCity" || id=="SHMetroTower" || id.StartsWith("SHGateway",StringComparison.Ordinal)){
            var site=Landmark.All.First(m=>m.Id==id);
            if(!Landmark.HasDistanceVariant(site) || Math.Abs(b.V.Max(point=>point.y)-site.Height)>.035f)
                throw new Exception(id+" incorrect height or missing distance variant");
        }
        if(id=="101"||id=="Shard"||id=="ICC"||id=="PingAn"||id=="Willis"||id=="Merdeka"){
            float top=id=="101"?508:id=="ICC"?484:id=="Willis"?527:
                      id=="Merdeka"?678.9f:id=="PingAn"?599.1f:309.6f;
            if(!Landmark.HasDistanceVariant(Landmark.All.First(m=>m.Id==id)) ||
               Math.Abs(b.V.Max(point=>point.y)-top)>.03f)throw new Exception(id+" wrong crown height or missing distance model");
        }
        if(id=="101"){
            int strips=0;
            for(int v=0;v<styles.Count;v++)if((int)styles[v].x==51){
                if(!b.Powered(v)||b.LampGain(v)==0)throw new Exception("Disconnected Taipei LED strip");
                strips++;
            }
            if(strips<100)throw new Exception("Incomplete Taipei crown lighting");
            for(int d=-8;d<=8;d++){
                double midnight=d*86400.0-28800;
                int slot=(d%7+7)%7;
                if(Landmark.TaipeiEvening(midnight+11*3600)!=-1 ||
                   Landmark.TaipeiEvening(midnight+18*3600)!=slot ||
                   Landmark.TaipeiEvening(midnight+23*3600-.1)!=slot ||
                   Landmark.TaipeiEvening(midnight+23*3600)!=-1 ||
                   Landmark.TaipeiTint(slot).w!=1 || Landmark.TaipeiTint(-1).w!=0)
                    throw new Exception("Taipei sunset or curfew failed");
            }
        }
        if(id=="SHITCA" || id=="SHITCB"){
            float deck=id=="SHITCB"?353.8f:209.1f;
            int lights=0;
            for(int v=0;v<styles.Count;v++)if((int)styles[v].x==5 && b.Tint(v)==0xcde5ea){
                if(!b.Powered(v) || b.LampGain(v)==0 || b.V[v].y<deck+.04f)
                    throw new Exception(id+" recessed light under the terrace");
                lights++;
            }
            if(lights<(lod==0?432:208))throw new Exception(id+" incomplete petal lights");
        }
        double area=0;
        var sides=new double[4];
        int windows=0;
        for(int j=0;j<b.Triangles;j++){
            int a=b.Index(3*j),k=(int)styles[a].x;
            if(k!=3 && k!=4 && k!=28 && k!=47 && k!=48)continue;
            int x=b.Index(3*j+1),y=b.Index(3*j+2);
            Vector3 cross=Vector3.Cross(b.V[x]-b.V[a],b.V[y]-b.V[a]);
            float size=cross.magnitude*.5f;
            if(size<.0001f || Math.Abs(cross.y)>size)continue;
            if(!b.Powered(a)||!b.Powered(x)||!b.Powered(y)||
               b.LampGain(a)==0||b.LampGain(x)==0||b.LampGain(y)==0)
                throw new Exception(id+" unpowered facade at "+j);
            var u=tex[x]-tex[a];var v=tex[y]-tex[a];
            float determinant=u.x*v.y-u.y*v.x;
            if(Math.Abs(determinant)<1e-7f)continue;
            if(chart){
                // Solve for dP/dV on this triangle. A powered wall can still
                // turn desks sideways or place them on the ceiling.
                var rise=((b.V[y]-b.V[a])*u.x-(b.V[x]-b.V[a])*v.x)/determinant;
                if(rise.y<.64f*rise.magnitude)throw new Exception(id+" LOD "+lod+" inverted window grid at "+j);
            }
            int side=Math.Abs(cross.x)>Math.Abs(cross.z)?(cross.x>0?0:1):(cross.z>0?2:3);
            sides[side]+=size;
            area+=size;
            windows++;
        }
        // The concrete tube at Glories has individual apertures. Even a
        // fully intact close mesh has only about 3,445 m2 of mapped glass.
        // Its distant mesh combines openings into larger groups.
        double minimum=id=="SHMetroCity"?6300:id=="SHMetroTower"?3900:
                       id=="Lotte"?82000:id=="Burj"?95000:
                       id=="Glories"?(lod==0?3100:4900):
                       id=="ICC"?80000:id=="Willis"?90000:id=="Merdeka"?74000:
                       id=="SHITCB"?52000:id=="SHITCA"?25000:7500;
        // The Emirates towers have triangular floor plates. The service
        // shaft uses reflective glazing and does not count as a rented floor.
        bool triangular=id=="EmiratesOffice" || id=="EmiratesHotel";
        if(triangular)minimum=20000;
        if(area<minimum || sides.Count(s=>s>=100)<(triangular?3:4))
            throw new Exception(id+" LOD "+lod+" missing mapped windows, area "+area+" sides "+string.Join(",",sides));
        if(id=="Glories" && lod==0 && windows<4400*2)
            throw new Exception("Missing recessed windows on the concrete shell");
        Console.WriteLine("PASS "+id+" LOD "+lod+" active window triangles "+windows+", mapped area "+Math.Round(area)+" m2, sides "+string.Join(",",sides.Select(v=>Math.Round(v))));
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
    // A sloping gain ramp and offset facade grid expose remapping at every slice.
    static void CheckFractureMapping(){
        const int tint=0x4683ab;
        Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        void Window(Batch b,int style,float x){
            b.Seed=31419+style;
            int k=b.V.Count;
            b.Face(P(x-4,1,4),P(x+4,1,4),P(x+4,81,4),P(x-4,81,4),tint,style,9.9f,78,46.8f,16.5f);
            b.SetLamp(k,20);b.SetLamp(k+1,100);b.SetLamp(k+2,180);b.SetLamp(k+3,100);
        }
        void Rear(Batch b,float x){
            b.Face(P(x+4,1,-4),P(x-4,1,-4),P(x-4,81,-4),P(x+4,81,-4),0x829185,41);
        }
        var grid=new Grid((int)Grid.TileX(121.44),(int)Grid.TileY(31.195));
        void Sample(Lot lot,float x,int style,int quality){
            var sim=new Collapse(grid,lot,P(x,9,4),P(2,2,-10),1,quality);
            var b=sim.MeshData;
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var uv=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("uv",flags).GetValue(b);
            var material=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("paramsUV",flags).GetValue(b);
            var keys=Enumerable.Range(0,b.V.Count).Where(i=>b.Tint(i)==tint && material[i].x==style).ToArray();
            string label="Fracture style "+style+" quality "+quality;
            if(keys.Length<=6 || sim.Total)throw new Exception(label+" skipped clipping");
            foreach(int i in keys){
                var p=b.V[i];
                var expected=new Vector2(16.5f+9.9f*(p.x-x+4)/8,46.8f+78*(p.y-1)/80);
                float gain=20+10*(p.x-x+4)+(p.y-1);
                if(!((uv[i]-expected).sqrMagnitude<1e-6f && material[i].y==31419+style && Math.Abs(b.LampGain(i)-gain)<.51f))
                    throw new Exception(label+" remapped UV, seed or lamp gain at "+i);
            }
            var before=keys.Select(i=>uv[i]).ToArray();
            var gains=keys.Select(b.LampGain).ToArray();
            sim.Settle();
            int dark=0;
            for(int j=0;j<keys.Length;j++){
                int k=keys[j];
                if(b.LampGain(k)==0)dark++;
                else if(b.LampGain(k)!=gains[j])throw new Exception(label+" intact gain changed");
                if(!uv[k].Equals(before[j]) || material[k].y!=31419+style)throw new Exception(label+" mapping drift");
            }
            if(style!=18 && (dark==0 || dark==keys.Length))throw new Exception(label+" partial outage");
        }
        var near=new Batch();var far=new Batch();var glass=new Batch();
        Window(near,3,0);Rear(near,0);Rear(near,-1);Window(far,3,0);Rear(far,0);
        var h=new Housing(2500);
        Lot Add(LandmarkShell shell)=>h.All[h.AddLandmark(shell,0)-1];
        var tower=Add(new LandmarkShell("Office",near,far,glass));
        for(int q=0;q<3;q++)Sample(tower,0,3,q);
        Window(glass,18,0);
        Sample(Add(new LandmarkShell("Glass",near,new Batch(),glass)),0,18,2);
        var site=new Batch();
        Rear(site,-102);Window(site,47,0);Window(site,4,112);Rear(site,112);Rear(site,0);
        var sections=new FacilitySections(site,"Airport",88,2);
        Sample(sections.Buildings.All[0],0,47,2);
        Sample(sections.Buildings.All[1],112,4,2);
        Console.WriteLine("PASS fracture UV, seed, lamp gain and section circuits");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(string pluginData,string[] selected){
        CheckFractureMapping();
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
            CheckPetalNormals(mark.Id,glass);
            for(int lod=0;lod<2;lod++){
                if(lod==1 && far.Triangles==0)continue;
                var source=lod==0?near:far;
                CheckHarbour(mark.Id,source,lod);
                CheckOffices(mark.Id,source,lod);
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
