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
    // Measure the actual openings in a face-on projection. Intersect triangle
    // edges at the requested height so even a single panel across the void fails.
    static void CheckShanghaiCrown(string id,Batch b,int lod,LandmarkShell shell){
        if(id=="SWFC"){
            float HalfWidth(float height){
                float nearest=50;
                for(int i=0;i<b.Triangles;i++){
                    float lo=50,hi=-50;
                    for(int j=0;j<3;j++){
                        var a=b.V[b.Index(3*i+j)];
                        var c=b.V[b.Index(3*i+(j+1)%3)];
                        if((a.y<height)==(c.y<height))continue;
                        var hit=a+(c-a)*((height-a.y)/(c.y-a.y));
                        float x=hit.x*.64278761f+hit.z*.76604444f;
                        lo=Math.Min(lo,x);hi=Math.Max(hi,x);
                    }
                    if(lo<=hi)nearest=Math.Min(nearest,Math.Max(0,Math.Max(lo,-hi)));
                }
                return nearest;
            }
            float under=HalfWidth(433),above=HalfWidth(444.5f),upper=HalfWidth(471);
            if(under>.01f || above<24.45f || above>25.1f ||
               upper<29.05f || upper>29.55f || HalfWidth(438.25f)>.01f || HalfWidth(472.5f)>.01f)
                throw new Exception("SWFC reveal, walkway or soffit LOD "+lod+" "+under+" "+above+" "+upper);
            var across=new Vector3(.64278761f,0,.76604444f);
            var normal=new Vector3(-across.z,0,across.x);
            for(int j=-4;j<=4;j++){
                for(int n=0;n<4;n++){
                    float h=n==0?432.35f:n==1?437.32f:n==2?440.23f:453.7f;
                    var p=across*(5.1f*j+.11f)+Vector3.up*h;
                    if(shell.Sweep(p-normal*25,p+normal*25,out _)!=(n<3))
                        throw new Exception("SWFC blocked opening or missing contact at "+h+" LOD "+lod);
                }
            }
            Console.WriteLine("PASS SWFC clear span LOD "+lod+" "+(above*2)+" to "+(upper*2));
        }
        if(id!="SHGateway1" && id!="SHGateway2")return;
        // The illuminated outer cylinder has an open sloping rim. The
        // foot must have a complete circular plan at both viewing distances.
        var ring=Enumerable.Range(0,b.V.Count).Where(i=>b.Tint(i)==0x56869a &&
            Math.Abs(b.V[i].y-224.9f)<.005f).Select(i=>b.V[i]).Distinct().ToArray();
        if(ring.Length<24)throw new Exception(id+" incomplete drum LOD "+lod+" "+ring.Length);
        Vector3 centre=Vector3.zero;
        foreach(var p in ring)centre+=p;
        centre/=ring.Length;
        foreach(var p in ring)if(Math.Abs((p-centre).magnitude-12.4f)>.09f)
            throw new Exception(id+" crown out of round LOD "+lod);
        // Probe the rendered panels, glass and collision triangles together.
        // Every overhead ray must clear the well and stop at the office roof.
        for(int i=0;i<=24;i++){
            float a=(i+.37f)*Mathf.PI/12;
            var p=centre+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(i==24?0:10.7f);
            var start=p+Vector3.up*45;
            if(!shell.Sweep(start,p-Vector3.up*2,out float t) || Math.Abs(t*47-45)>.08f)
                throw new Exception(id+" capped or missing crown floor "+i+" LOD "+lod+" t="+t);
        }
        var inward=new Vector3(.50753836f,0,.86162916f)*(id=="SHGateway1"?-13:13);
        var low=centre+Vector3.up*3;
        var high=centre+Vector3.up*22;
        if(!shell.Sweep(low,low-inward,out _) || !shell.Sweep(high,high+inward,out _) ||
            shell.Sweep(high,high-inward,out _))
            throw new Exception(id+" misplaced inner lining or reversed slope LOD "+lod);
        Console.WriteLine("PASS "+id+" round crown LOD "+lod);
    }
    static void CheckPaneHistory(){
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var field=typeof(LandmarkShell).GetField("Broken",flags);
        var history=Activator.CreateInstance(field.FieldType,true);
        var add=field.FieldType.GetMethod("Add",flags);
        bool Strike(Vector3 p,float energy)=>(bool)add.Invoke(history,new object[]{p,energy,1f});
        var pane=new Batch();var frame=new Batch();
        Vector3 P(float x,float y,float z=0)=>new Vector3(x,y,z);
        pane.Face(P(-8,-8),P(8,-8),P(8,8),P(-8,8),0x728899,18);
        frame.Face(P(-.08f,-8,.07f),P(.08f,-8,.07f),P(.08f,8,.07f),P(-.08f,8,.07f),0x444444);
        var shell=new LandmarkShell("pane",frame,new Batch(),pane);
        field.SetValue(shell,history);
        var hits=new[]{P(-1.34f,-1.34f),P(-1.34f,1.34f),P(1.34f,-1.34f),P(1.34f,1.34f)};
        foreach(var p in hits)if(!Strike(p,960))throw new Exception("Lost a pane history slot");
        if(Strike(P(6,6),960))throw new Exception("Pane history exceeded its limit");
        LandmarkShell Bake(){
            var v=new System.Collections.Generic.List<Vector3>();
            typeof(LandmarkShell).GetMethod("ContactGeometry",flags).Invoke(shell,new object[]{Vector3.zero,20f,v});
            var batch=new Batch();
            for(int i=0;i<v.Count;i+=3)batch.Tri(v[i],v[i+1],v[i+2],0x444444);
            return new LandmarkShell("native",batch,new Batch(),new Batch());
        }
        var native=Bake();
        void Verify(Vector3 p,bool open){
            var d=Vector3.forward*.3f;
            if(shell.Sweep(p-d,p+d,out _)==open || native.Sweep(p+d,p-d,out _)==open)
                throw new Exception("Pane sweep or native contact differs from the visible opening");
        }
        // Eight rays per slot, starting east and rotating counterclockwise.
        // The glass fragment shader leaves a different set of gaps at each orientation.
        int[] openings={0x8d,0x41,0x14,0x72};
        for(int k=0;k<hits.Length;k++)for(int i=0;i<8;i++){
            float a=i*Mathf.PI/4;
            Verify(hits[k]+P(Mathf.Cos(a),Mathf.Sin(a))*1.58f,(openings[k]&(1<<i))!=0);
        }
        Verify(P(6,6),false);
        if(!Strike(hits[1],2900))throw new Exception("Full pane history blocked in-place expansion");
        native=Bake();
        Verify(hits[1]+Vector3.up*1.58f,true);
        Verify(P(0,1.34f),false);
        if(shell.Closest(hits[0],.2f,out _) || !shell.Closest(hits[0],2,out var rim) ||
            !native.Closest(hits[0],2,out var baked) ||
            Math.Abs((rim-hits[0]).magnitude-(baked-hits[0]).magnitude)>.002f)
            throw new Exception("Pane rim distance");
        Console.WriteLine("PASS four oriented glazing cuts, capped growth, retained frame and native contacts");
    }
    static void CheckCladding(){
        // Opaque curtain walls must still carry the structure. A steel post
        // immediately in front must intercept an impact before the glazing.
        var grid=new Grid(8192,8192);
        foreach(int style in new[]{0,3,4,15,16,18,28,31,32,47,48,51,52,53,54}){
            var batch=new Batch();
            void Panel(float x,float distance,float width,int surface){
                var a=new Vector3(x,0,distance);var b=a+Vector3.right*width;
                batch.Face(a,b,b+Vector3.up*5,a+Vector3.up*5,0x7196a5,surface);
            }
            Panel(-5,0,10,style);
            Panel(-.1f,.08f,.2f,0);
            var shell=new LandmarkShell("Cladding",batch,new Batch(),new Batch());
            var housing=new Housing(16);
            var lot=housing.All[housing.AddLandmark(shell,0)-1];
            foreach(bool post in new[]{false,true}){
                var hit=new Vector3(post?0:1.5f,2.5f,post?.08f:0);
                var response=StructureHealth.Resolve(lot,hit,Vector3.back*57,240f);
                if(!response.Valid)throw new Exception("Missing wall contact");
                var sim=new Collapse(grid,lot,hit,Vector3.back*57,2*StructureHealth.Capacity(lot),2,response);
                bool expect=!post && (style==3 || style==4 || style==18 || style==28 ||
                                      style==47 || style==48 || style==52);
                if(sim.Shards!=(expect?29:0))throw new Exception("Cladding "+style+" post "+post+" shards "+sim.Shards);
                if(!shell.Sweep(hit+Vector3.forward,hit-Vector3.forward,out _))
                    throw new Exception("Opaque wall lost its collision face");
            }
        }
        Console.WriteLine("PASS glass, steel mullions, stone, ETFE and equipment on 30 structural strikes");
    }
    static void CheckGlazing(string id,Grid grid,LandmarkShell shell,Lot lot,Batch glass){
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var broken=typeof(LandmarkShell).GetField("Broken",flags);
        var cuts=Activator.CreateInstance(broken.FieldType,true);
        var add=broken.FieldType.GetMethod("Add",flags);
        var identify=typeof(LandmarkShell).GetMethod("GlassAt",flags);
        // Use an unoccluded glazing triangle. Both ends of this short probe
        // stay close to the pane, clear of the room and facing mullions.
        for(int j=0;j<glass.Triangles;j++){
            var a=glass.V[glass.Index(3*j)];
            var b=glass.V[glass.Index(3*j+1)];
            var c=glass.V[glass.Index(3*j+2)];
            var n=Vector3.Cross(b-a,c-a);
            if(n.sqrMagnitude<.16f)continue;
            n=n.normalized;
            var p=(a+b+c)/3;
            if(!(bool)identify.Invoke(shell,new object[]{p,Vector3.zero}))continue;
            var start=p+n*.032f;var end=p-n*.032f;
            if(!shell.Sweep(start,end,out float t))continue;
            if(!(bool)add.Invoke(cuts,new object[]{p,130f,1f}))throw new Exception("Missing glass aperture");
            broken.SetValue(shell,cuts);
            if(shell.Sweep(start,end,out t)){
                broken.SetValue(shell,null);
                cuts=Activator.CreateInstance(broken.FieldType,true);
                continue;
            }
            for(int quality=0;quality<=2;quality++){
                var response=new StructureHealth.Impact{Normal=n,Alignment=1,Velocity=-n*20};
                var sim=new Collapse(grid,lot,p,-n*20,1,quality,response,.74f);
                if(sim.Total || sim.Shards<8 || sim.Shards!=sim.Pieces ||
                   sim.MeshData.V.Any(v=>(v-p).sqrMagnitude>1.1f))
                    throw new Exception(id+" glass strike displaced adjacent structure");
                sim.Settle();
                for(int i=0;i<sim.MeshData.V.Count;i++)
                    if(sim.MeshData.Powered(i))throw new Exception(id+" luminous shard");
            }
            broken.SetValue(shell,null);
            if(!shell.Sweep(start,end,out t))throw new Exception(id+" repair left an aperture");
            Console.WriteLine("PASS "+id+" glazing, repeat ray, shard locality, power and repair");
            return;
        }
        throw new Exception(id+" no exposed glazing reached");
    }
    // Verify the actual plaza features from their powered disc centres and
    // test the entry shell through clear walls as well as the opaque far mesh.
    static void CheckFifthAvenue(Batch near,Batch far,Batch glass,Batch distantGlass){
        var centres=new System.Collections.Generic.HashSet<Vector3>();
        var treads=new System.Collections.Generic.HashSet<float>();
        var seats=new System.Collections.Generic.HashSet<Vector3>();
        for(int j=0;j<near.Triangles;j++){
            int a=near.Index(3*j);var point=near.V[a];
            int tone=near.Tint(a);
            if(tone==0xffe1b4 && near.Powered(a) && near.LampGain(a)>0)centres.Add(point);
            if(tone==0xacbdc6 && Math.Abs(point.y-1.212f)<.0001f && near.Normals[a].y>.99f)
                seats.Add(point);
            if(tone==0xd0d4d5 && near.Powered(a) && near.Normals[a].y>.99f)treads.Add(point.y);
        }
        if(centres.Count!=62 || seats.Count!=18 || treads.Count!=43)
            throw new Exception("Fifth Avenue skylights, seats or stair treads missing");
        if(glass.Triangles==0 || far.Triangles==0 || near.V.Min(p=>p.y)>-6)
            throw new Exception("Fifth Avenue glass, hall or distance model missing");
        for(int lod=0;lod<2;lod++){
            var b=lod==0?near:far;
            var h=new Housing(2500);
            var shell=new LandmarkShell("NYApple",b,far,lod==0?glass:distantGlass);
            var lot=h.All[h.AddLandmark(shell,0)-1];
            foreach(float height in new[]{1.3f,4.35f,8.8f}){
                var point=Vector3.up*height;
                for(int i=0;i<32;i++){
                    float a=i*Mathf.PI/16;
                    var start=point+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*10;
                    if(!lot.Sweep(start,point,out float t) || !(t>.20f && t<.63f))
                        throw new Exception("Fifth Avenue exterior contact missing at height "+height+" LOD "+lod);
                }
            }
        }
        Console.WriteLine("PASS Fifth Avenue plaza, stair and both entry shells");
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
    static void CheckOffices(string id,Batch b,int lod,Batch panes){
        switch(id){
            case "SHITCB":case "SHITCA":case "SHITCAndaz":case "SHITCMall":
            case "SHOneITC":case "SHTwoITC":case "Glories":case "Shanghai":
            case "101":case "Shard":case "JinMao":case "ChinaZun":case "SWFC":case "BOC":
            case "WTC":case "Burj":case "Sail":case "EmiratesOffice":case "EmiratesHotel":
            case "NYColumbus":case "NYGM":case "HKTimes":case "IONOrchard":
            case "Lotte":case "SHMetroTower":case "SHMetroCity":
            case "SHGateway1":case "SHGateway2":case "SHGateway66":
            case "ICC":case "PingAn":case "Willis":case "Merdeka":
            case "OSM636861359":case "OSM413056165":break;
            default:return;
        }
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var styles=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("paramsUV",flags).GetValue(b);
        var tex=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("uv",flags).GetValue(b);
        bool chart=id=="NYGM" || id=="NYColumbus" || id=="HKTimes" || id=="IONOrchard" || id=="WTC" || id=="Burj" || id=="Sail" || id=="EmiratesOffice" || id=="EmiratesHotel";
        if(id=="Lotte" || id=="SHMetroCity" || id=="SHMetroTower" || id.StartsWith("SHGateway",StringComparison.Ordinal)){
            var site=Landmark.All.First(m=>m.Id==id);
            if(!Landmark.HasDistanceVariant(site) || Math.Abs(b.V.Max(point=>point.y)-site.Height)>.035f)
                throw new Exception(id+" incorrect height or missing distance variant");
        }
        if(id=="101"||id=="Shard"||id=="ICC"||id=="PingAn"||id=="Willis"||id=="Merdeka"){
            float top=id=="101"?508:id=="ICC"?484:id=="Willis"?527:
                      id=="Merdeka"?678.9f:id=="PingAn"?599.1f:309.6f;
            if(id=="Shard"){
                // The glazing ends at the architectural tip. A separate
                // weather cap projects above the light on the top blade.
                var glassStyle=(System.Collections.Generic.List<Vector2>)typeof(Batch).GetField("paramsUV",flags).GetValue(panes);
                float tip=Enumerable.Range(0,panes.V.Count).Where(v=>(int)glassStyle[v].x==18)
                    .Select(v=>panes.V[v].y).DefaultIfEmpty(0).Max();
                if(Math.Abs(tip-top)>.003f)throw new Exception("Shard glazing height "+tip+" LOD "+lod);
                top+=.316f;
            }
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
        double minimum=id=="NYGM"?24000:id=="SHMetroCity"?6300:id=="SHMetroTower"?3900:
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
    static void CheckJinganStore(Housing index,Lot lot,Batch source,Batch glass,int lod){
        void Check(bool valid,string label){
            if(!valid)throw new Exception("Apple Jing’an LOD "+lod+" "+label);
        }
        Check(Math.Abs(source.V.Max(p=>p.y)-14.287f)<.035f,"height");
        Check(glass.Triangles>0 && source.V.All(p=>p.x*p.x+p.z*p.z<54*54),"glass or radius");
        int emblems=0,disc=0;
        for(int j=0;j<source.Triangles;j++){
            int i=source.Index(3*j);
            if(!source.Powered(i))continue;
            if(source.Tint(i)==0xfff9ee && source.LampGain(i)==232)emblems++;
            if(source.Tint(i)==0xfff0d8 && source.LampGain(i)==185)disc++;
        }
        Check(emblems==72 && disc==(lod==0?72:36),"emblems or Forum light");
        float angle=30.52f*Mathf.Deg2Rad;
        Vector3 Point(float x,float y,float z)=>new Vector3(Mathf.Cos(angle)*x-Mathf.Sin(angle)*z,y,Mathf.Sin(angle)*x+Mathf.Cos(angle)*z);
        Vector3 Radial(float t,float r,float elev)=>Point(r*Mathf.Sin(t),elev,18.9f+r*Mathf.Cos(t));
        void Clear(Vector3 a0,Vector3 b0,string label)=>Check(index.First(a0,b0,null,out _,false)==null,label);
        void Stop(Vector3 a0,Vector3 b0,string label)=>Check(index.First(a0,b0,null,out _,false)==lot,label);
        foreach(float dx in new[]{-.81f,-.41f,0f,.41f,.81f}){
            foreach(float eye in new[]{.47f,1.1f,1.67f,2.13f}){
                Clear(Point(dx,2.72f+eye,18.9f),Point(dx,2.72f+eye,-.68f),"store approach "+dx);
                Clear(Point(dx,2.72f+eye,-.68f),Point(dx,.16f+eye,-6.72f),"inside flight "+dx);
                Clear(Point(dx,.16f+eye,-6.73f),Point(dx,.16f+eye,-16.3f),"Forum approach "+dx);
            }
            for(int j=0;j<16;j++){
                float z=-.72f-(j+.5f)*.375f,y=2.72f-(j+1)*.16f;
                Stop(Point(dx,y+.08f,z),Point(dx,y-.08f,z),"indoor tread "+j);
            }
        }
        foreach(float t in new[]{-.947f,-.311f,.311f,.947f})foreach(float side in new[]{-.034f,.034f}){
            float theta=t+side;
            Clear(Radial(theta,14.2f,4.27f),Radial(theta,20.31f,6.77f),"upper terrace route "+t);
            for(int i=0;i<15;i++){
                float r=14.37f+(i+.5f)*.386f,y=2.72f+(i+1)/6f;
                Stop(Radial(theta,r,y+.068f),Radial(theta,r,y-.068f),"outer tread "+i);
            }
        }
        foreach(int sign in new[]{-1,1})foreach(float t in new[]{1.177f,1.257f,1.32f}){
            float theta=Mathf.PI-sign*t;
            foreach(float eye in new[]{.75f,1.67f,2.14f})
                Clear(Radial(theta,15.3f,2.72f+eye),Radial(theta,21.83f,2.72f+eye),"side gallery approach");
            Stop(Radial(theta,21.83f,4.11f),Radial(theta,22.53f,4.11f),"side gallery back");
            Stop(Radial(theta,18.9f,5.12f),Radial(theta,18.9f,5.34f),"side gallery soffit");
        }
        foreach(float angleOffset in new[]{-.03f,0f,.03f}){
            float theta=.629f+angleOffset;
            Clear(Radial(theta,13.8f,4.23f),Radial(theta,16.01f,4.23f),"cafe approach");
            Stop(Radial(theta,15.99f,3.3f),Radial(theta,16.88f,3.3f),"counter");
            Stop(Radial(theta,15.35f,5.77f),Radial(theta,15.35f,6.12f),"cafe canopy");
        }
        Stop(Point(0,5.1f,-13.4f),Point(0,7.39f,-13.4f),"ceiling disc");
        foreach(float x in new[]{-2.75f,0f,2.75f}){
            float z=x==0?-17.38f:-12.86f;
            Stop(Point(x,1.21f,z),Point(x,.85f,z),"Forum table");
        }
        Clear(Point(0,3.25f,18.9f),Point(0,19,18.9f),"plaza open above");
        Console.WriteLine("PASS Apple Jing’an LOD "+lod+" lights, four flights, doors, cafe and Forum");
    }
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
        CheckCladding();
        StructureHealth.CheckImpacts();
        DamageChecks.Basic();
        CheckPaneHistory();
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
            var distantGlass=new Batch();
            bool retainsGlass=mark.Id=="JobsPavilion" || mark.Id=="NYApple";
            new Landmark(far,Vector3.zero,mark,true,retainsGlass?distantGlass:null).Build();
            CheckPetalNormals(mark.Id,glass);
            if(mark.Id=="NYApple")CheckFifthAvenue(near,far,glass,distantGlass);
            for(int lod=0;lod<2;lod++){
                if(lod==1 && far.Triangles==0)continue;
                var source=lod==0?near:far;
                CheckHarbour(mark.Id,source,lod);
                CheckOffices(mark.Id,source,lod,lod==0?glass:source);
                var shell=new LandmarkShell(mark.Id,source,far,lod==0?glass:distantGlass);
                CheckShanghaiCrown(mark.Id,source,lod,shell);
                var housing=new Housing(2500);housing.AddLandmark(shell,0);
                var lot=housing.All[0];float hp=StructureHealth.Capacity(lot);
                DamageChecks.Contact(mark.Id+" lod "+lod,housing,lot,source.Triangles==0?glass:source);
                if(mark.Id=="Apple" && lot.Sweep(new Vector3(0,56,0),Vector3.zero,out _))
                    throw new Exception("Apple Park courtyard obstruction");
                if(retainsGlass || lod==0 && (mark.Id=="Apple" ||
                    mark.Id=="AppleBay" || mark.Id=="NYColumbus" || mark.Id=="SHITCB" || mark.Id=="SHAppleJingan"))
                    CheckGlazing(mark.Id,grid,shell,lot,lod==0?glass:distantGlass);
                if(mark.Id=="SHAppleJingan")CheckJinganStore(housing,lot,source,glass,lod);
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
