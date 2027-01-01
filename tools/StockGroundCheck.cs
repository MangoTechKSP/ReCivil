using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReCivil;
using UnityEngine;
using Grid=ReCivil.Grid;

// CPU-only checks against the exact managed plugin that will be packaged.
static class StockGroundCheck
{
    static string pluginData;
    static void Main(string[] args){
        pluginData=Path.GetFullPath(args.Length>3?args[3]:"GameData/ReCivil/PluginData");
        AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>{
            foreach(string dir in args){
                string file=Path.Combine(dir,new AssemblyName(e.Name).Name+".dll");
                if(File.Exists(file))return Assembly.LoadFrom(file);
            }
            return null;
        };
        try { Verify(); CheckHelsinki(); CheckFrontages(); CheckDecks(); CheckApproachGrades(); CheckGrading(); CheckStarbase(); CheckFlightLine(); CheckGardens(); CheckForests(); CheckObstructionLights(); }
        catch(Exception ex){
            Console.Error.WriteLine("Ground clearance failed. "+ex.GetBaseException().ToString());
            Environment.ExitCode=1;
        }
    }
    // Trace both edges up each of the four illuminated reveals, including
    // mechanical floors and the joints between distant curtain sheets.
    static void CheckOfficeArcs(string id,Batch b,bool near,Vector3 at,MethodInfo surface){
        bool tall=id=="SHITCB";
        float lobby=tall?13.96f:11.4f,deck=tall?353.8f:209.1f;
        var tip=new Vector3[8];
        int segments=0,joins=0;
        for(int i=0;i<b.V.Count;i++){
            if(b.Tint(i)==0x96b3c4){
                Require(i+3<b.V.Count,id+" partial arc segment");
                for(int j=i;j<i+4;j++)
                    Require(b.Tint(j)==0x96b3c4 && (int)surface.Invoke(b,new object[]{j})==5 &&
                        b.Powered(j) && b.LampGain(j)>0,id+" unpowered arc");
                int k=(segments%4)*2;
                if(segments<4){
                    Require(Math.Abs(b.V[i].y-at.y-lobby)<.001f,id+" light misses lobby");
                    for(int j=0;j<k;j+=2)Require((b.V[i]-tip[j]).sqrMagnitude>300,id+" duplicate light");
                }else Require((b.V[i]-tip[k]).sqrMagnitude<1e-6f &&
                    (b.V[i+1]-tip[k+1]).sqrMagnitude<1e-6f,id+" light interrupted");
                tip[k]=b.V[i+3];tip[k+1]=b.V[i+2];
                Require(tip[k].y>b.V[i].y && (tip[k]-tip[k+1]).sqrMagnitude>.20f,id+" narrow or inverted light");
                segments++;i+=3;
            }else if(b.Tint(i)==0x47728c || b.Tint(i)==0x4c7890 || b.Tint(i)==0x507992){
                // The inset groove keeps its three hard return faces.
                int run=near?27:13,slot=near?11:4;
                Require(i+4*run<=b.V.Count,id+" partial office face");
                for(int j=1;j<run;j++){
                    if(j>=slot && j<=slot+3)continue;
                    int a=i+j*4;
                    Require((b.V[a-3]-b.V[a]).sqrMagnitude<1e-6f &&
                        (b.Normals[a-3]-b.Normals[a]).sqrMagnitude<1e-9f &&
                        (b.Normals[a-2]-b.Normals[a+3]).sqrMagnitude<1e-9f,id+" split curtain reflection");
                    joins++;
                }
                i+=run*4-1;
            }
        }
        Require(segments%4==0 && segments>=40 && joins>=300,id+" incomplete office");
        foreach(var v in tip)Require(Math.Abs(v.y-at.y-deck)<.001f,id+" light misses roof");
        // At the valley a diffuser wider than the plan chord can fold
        // back through its own return. Check both halves, including trim.
        for(int i=0;i<b.Triangles*3;i+=3){
            int a=b.Index(i),c=b.Index(i+1),d=b.Index(i+2);
            if(b.V[a].y<at.y+deck-1 && b.V[d].y<at.y+deck-1)continue;
            var face=Vector3.Cross(b.V[c]-b.V[a],b.V[d]-b.V[a]);
            Require(face.sqrMagnitude>1e-11f && Vector3.Dot(face,b.Normals[a])>0 &&
                Vector3.Dot(face,b.Normals[c])>0 && Vector3.Dot(face,b.Normals[d])>0,id+" folded crown");
        }
        Console.WriteLine("PASS "+id+(near?" packed":" far")+" four night arcs, "+segments+" lenses, "+joins+" glass joints");
    }
    static void CheckDamageReplay(){
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var surface=typeof(Batch).GetMethod("Surface",flags);
        var seed=typeof(Batch).GetMethod("SurfaceSeed",flags);
        int destroyed=0;
        foreach(bool distant in new[]{false,true}){
            var g=new Grid(8192,8192){Distant=distant};
            // A small terrain change used to round 101.5 m to different whole
            // metres when computing the damage key from the placed vertices.
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=distant?26.51f:26.54f;
            var tower=new Feature{Layer="building",H=101.5f};
            tower.Paths.Add(new List<Vector2>{Vector2.zero,new Vector2(0,19),new Vector2(27,19),new Vector2(27,0)});
            var other=new Feature{Layer="building",H=118};
            other.Paths.Add(new List<Vector2>{new Vector2(40,0),new Vector2(40,19),new Vector2(67,19),new Vector2(67,0)});
            var d=new District(g);
            d.Build(distant?new List<Feature>{other,tower}:new List<Feature>{tower,other});
            var lot=d.Housing.All.Find(l=>l.Min.x==0);
            if(!distant)destroyed=lot.Stamp;
            Require(lot.Stamp==destroyed && lot.Id==(distant?2:1),"lost tower damage after terrain or order changed");
            int masked=0,live=0;
            for(int i=0;i<d.Buildings.V.Count;i++){
                var arg=new object[]{i};
                if((int)surface.Invoke(d.Buildings,arg)!=58)continue;
                int id=(int)(float)seed.Invoke(d.Buildings,arg);
                bool target=d.Buildings.V[i].x<35;
                Require((id==lot.Id)==target && (d.Housing.All[id-1].Stamp==destroyed)==target,"wrong tower lamp masked");
                if(id==lot.Id)masked++;else live++;
            }
            Require(masked>0 && live>0,"missing lamp control");
            var fall=new Collapse(g,lot,new Vector3(0,70,4),Vector3.right,StructureHealth.Capacity(lot),0);
            fall.Settle();
            Require(fall.Total && fall.Moving==0,"total collapse replay");
            int dark=0;
            for(int i=0;i<fall.MeshData.V.Count;i++)if(fall.MeshData.Powered(i)){
                Require(fall.MeshData.LampGain(i)==0,"powered tower rubble");
                dark++;
            }
            Require(dark>0,"no tower circuit tested");
        }
        // Two opposite ties and an integer round to 102 m on one footprint.
        var prior=new Dictionary<int,int>();
        foreach(bool far in new[]{false,true}){
            var grid=new Grid(8192,8192){Distant=far};
            for(int i=0;i<grid.Heights.Length;i++)grid.Heights[i]=far?26.51f:26.54f;
            var features=new List<Feature>();
            foreach(float h in new[]{101.5f,102f,102.5f}){
                var f=new Feature{Layer="building",H=h};
                f.Paths.Add(new List<Vector2>{Vector2.zero,new Vector2(0,14),new Vector2(23,14),new Vector2(23,0)});
                features.Add(f);
            }
            if(far)features.Reverse();
            var d=new District(grid);
            d.Build(features);
            var used=new HashSet<int>();
            foreach(var l in d.Housing.All){
                int half=(int)Math.Round((l.Top-l.Base)*2);
                Require(used.Add(l.Stamp),"different heights shared damage");
                if(far)Require(prior[half]==l.Stamp,"height key depended on lot order");
                else prior[half]=l.Stamp;
            }
            Require(used.Count==3,"lost stacked parcel");
            if(far)foreach(var f in features){
                var solo=new District(grid);
                solo.Build(new List<Feature>{f});
                var lot=solo.Housing.All[0];
                Require(lot.Stamp==prior[(int)(f.H*2)],"height key depended on sibling presence");
                // The public API retains the original whole-metre key.
                var external=new Housing(grid.Size);
                external.Add(f.Paths,Vector2.zero,new Vector2(23,14),-2.5f,f.H,0,322,0,0,3);
                int original=external.All[0].Stamp;
                Require(original==prior[204] && ((lot.Stamp^original)&2047)==0,"public key or low detail bits changed");
            }
        }
    }
    static void CheckSharedClocks(MethodInfo uv,MethodInfo seed,MethodInfo surface){
        // Three contiguous roofs share both ends of a party wall. Their quarter
        // points are over 16 m away, so none of these shared seats can be moved.
        foreach(bool far in new[]{false,true})foreach(bool reverse in new[]{false,true}){
            var features=new List<Feature>();
            foreach(int a in new[]{-83,0,83,200}){
                var f=new Feature{Layer="building",H=118};
                f.Paths.Add(new List<Vector2>{new Vector2(a,0),new Vector2(a,83),new Vector2(a+83,83),new Vector2(a+83,0)});
                features.Add(f);
            }
            if(reverse)features.Reverse();
            var d=new District(new Grid(8192,8192){Distant=far,Complexity=2});
            d.Build(features);
            var model=d.Buildings;
            int heads=0;var seen=new HashSet<Vector3>();
            var keys=new HashSet<int>();
            for(int j=0;j<model.V.Count;j++){
                if((int)surface.Invoke(model,new object[]{j})!=58)continue;
                var point=(model.V[j]+model.V[j+2])*.5f;
                seen.Add(point);heads++;
                int key=(int)(float)seed.Invoke(model,new object[]{j});
                keys.Add(key);
                int expected=point.x<190?0:((200*7)&63);
                for(int k=0;k<4;k++){
                    var arg=new object[]{j+k};
                    var v=(Vector2)uv.Invoke(model,arg);
                    Require((float)seed.Invoke(model,arg)==key && Math.Abs(v.x-4*expected)==1 && Math.Abs(v.y+4)==1,"shared corner clock or ownership");
                }
                j+=3;
            }
            Require(heads==16 && seen.Count==12 && keys.Count==4,"lost a shared head or owner");
        }
    }
    static void CheckObstructionLights(){
        CheckDamageReplay();
        const BindingFlags hidden=BindingFlags.Static|BindingFlags.NonPublic;
        var roof=typeof(District).GetMethod("RoofLights",hidden);
        var tower=typeof(District).GetMethod("TowerLights",hidden);
        var uv=typeof(Batch).GetMethod("FacadeUV",BindingFlags.NonPublic|BindingFlags.Instance);
        var seed=typeof(Batch).GetMethod("SurfaceSeed",BindingFlags.NonPublic|BindingFlags.Instance);
        var surface=typeof(Batch).GetMethod("Surface",BindingFlags.NonPublic|BindingFlags.Instance);
        CheckSharedClocks(uv,seed,surface);
        Func<Batch,int,int> phase=(model,first)=>{
            int value=-1;
            for(int i=first;i<model.V.Count;i++){
                var args=new object[]{i};
                var p=(Vector2)uv.Invoke(model,args);
                int slot=(int)Math.Round(p.x*.25);
                Require(slot>=0 && slot<64 && (value<0 || slot==value),"independent lamp on one tower");
                Require(Math.Abs(p.x-slot*4)==1 && Math.Abs(p.y-4*Math.Round(p.y*.25))==1,"aperture");
                Require((int)surface.Invoke(model,args)==58 && model.Powered(i),"missing beacon style");
                Require((float)seed.Invoke(model,args)==model.Seed,"beacon overwrote lot key");
                model.SetLamp(i,0);
                Require(model.LampGain(i)==0,"disconnected obstruction lamp");
                value=slot;
            }
            return value;
        };
        var ring=new List<Vector2>{new Vector2(0,0),new Vector2(42,0),new Vector2(42,37),
            new Vector2(33,37),new Vector2(33,8),new Vector2(10,8),new Vector2(10,37),new Vector2(0,37)};
        var city=new Batch{Seed=63107};
        roof.Invoke(null,new object[]{city,ring,224f});
        Require(city.V.Count==16 && phase(city,0)>=0,"concave roof lights");
        for(int i=0;i<16;i+=4){
            var centre=(city.V[i]+city.V[i+2])*.5f;
            Require(ring.Contains(new Vector2(centre.x,centre.z)) && centre.y>224.52f,"lamp over open court");
        }
        // A later upper parcel encloses the lower roof's only lamp at the origin.
        // Exercise both the registration point and the completed parcel pass.
        var nearSeat=Vector3.zero;
        foreach(bool distant in new[]{false,true}){
            var lower=new Feature{Layer="building",H=120};
            lower.Paths.Add(new List<Vector2>{Vector2.zero,new Vector2(0,10),new Vector2(10,10),new Vector2(10,0)});
            var upper=new Feature{Layer="building",Min=120,H=155};
            upper.Paths.Add(new List<Vector2>{new Vector2(-3,-3),new Vector2(-3,3),new Vector2(3,3),new Vector2(3,-3)});
            var grid=new Grid(8192,8192){Distant=distant,Complexity=2};
            var district=new District(grid);
            district.Build(new List<Feature>{upper,lower});
            var model=district.Buildings;
            var heads=new List<Vector3>();
            for(int i=0;i<model.V.Count;i++){
                if((int)surface.Invoke(model,new object[]{i})!=58)continue;
                Require((float)seed.Invoke(model,new object[]{i})==heads.Count+1 && model.Powered(i),"roof lamp lost owner or power");
                for(int k=0;k<4;k++){
                    var tag=(Vector2)uv.Invoke(model,new object[]{i+k});
                    Require((int)Math.Round(tag.y*.25)==-1,"generated light lost small aperture");
                }
                heads.Add((model.V[i]+model.V[i+2])*.5f);
                i+=3;
            }
            Require(heads.Count==2 && (heads[1]-new Vector3(-3,155.68f,-3)).sqrMagnitude<.0001f,"clear upper lamp changed");
            var mounts=typeof(District).GetField("Mounts",BindingFlags.NonPublic|BindingFlags.Instance);
            Require(district.Details.V.Count==0,"per-lamp geometry copied to roof details");
            if(distant)Require(mounts.GetValue(district)==null,"distant roof generated fixtures");
            else {
                var groups=(System.Collections.IDictionary)mounts.GetValue(district);
                var killed=new byte[65536];
                killed[1]=255;
                int seen=0;
                foreach(object group in groups.Values){
                    var type=group.GetType();
                    var flags=BindingFlags.NonPublic|BindingFlags.Instance;
                    var members=(List<Vector4>)type.GetField("Seats",flags).GetValue(group);
                    var visible=type.GetMethod("Visible",BindingFlags.NonPublic|BindingFlags.Static);
                    var nearGroup=type.GetMethod("Near",flags);
                    foreach(var p in members){
                        int key=(int)p.w;
                        var lamp=heads[key-1];
                        Require((lamp-new Vector3(p.x,p.y,p.z)).sqrMagnitude<.000001f,"off-centre lamp");
                        Require((bool)nearGroup.Invoke(group,new object[]{lamp,160f}) &&
                            !(bool)nearGroup.Invoke(group,new object[]{lamp+Vector3.up*500,160f}),"roof group culling");
                        Require((bool)visible.Invoke(null,new object[]{p,lamp,100f,killed})==(key!=1) &&
                            (bool)visible.Invoke(null,new object[]{p,lamp,100f,null}) &&
                            !(bool)visible.Invoke(null,new object[]{p,lamp+Vector3.right*11,100f,null}),"lamp visibility after damage or repair");
                        seen|=1<<key;
                    }
                }
                Require(seen==6,"missing near roof fixture");
                var detail=new Batch();
                typeof(Batch).GetMethod("RoofFixture",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(detail,null);
                Require(detail.V.Count==162 && detail.Triangles==320,"shared lamp topology");
                for(int j=0;j<detail.V.Count;j++){
                    var offset=detail.V[j];
                    Require(!detail.Powered(j) && offset.x*offset.x+offset.z*offset.z<.013f && offset.y>=-.701f && offset.y<.054f,"misplaced housing");
                }
                Require(Math.Abs(detail.V[0].y+.695f)<.001f && Math.Abs(detail.V[161].y-.052f)<.001f,"mount or cover height");
                for(int j=0;j<detail.Triangles*3;j+=3){
                    int a=detail.Index(j),b=detail.Index(j+1),c=detail.Index(j+2);
                    var face=Vector3.Cross(detail.V[b]-detail.V[a],detail.V[c]-detail.V[a]);
                    Require(Vector3.Dot(face,detail.Normals[a]+detail.Normals[b]+detail.Normals[c])>0,"inside-out or collapsed lamp");
                }
                // Match the shader's six-centimetre depth pull. A wider
                // socket can hide the flash even when the pole is clear.
                for(int elevation=-60;elevation<=60;elevation+=5){
                    double pitch=elevation*Math.PI/180;
                    for(int az=0;az<360;az+=5){
                        double angle=az*Math.PI/180;
                        var eye=new Vector3((float)(Math.Cos(pitch)*Math.Cos(angle)),(float)Math.Sin(pitch),
                            (float)(Math.Cos(pitch)*Math.Sin(angle)));
                        for(int j=0;j<detail.Triangles*3;j+=3){
                            var a=detail.V[detail.Index(j)];
                            var e=detail.V[detail.Index(j+1)]-a;
                            var f=detail.V[detail.Index(j+2)]-a;
                            var h=Vector3.Cross(eye,f);
                            float det=Vector3.Dot(e,h);
                            if(Math.Abs(det)<1e-10f)continue;
                            float u=Vector3.Dot(-a,h)/det;
                            if(u<0 || u>1)continue;
                            var q=Vector3.Cross(-a,e);
                            float v=Vector3.Dot(eye,q)/det;
                            if(v<0 || u+v>1)continue;
                            Require(Vector3.Dot(f,q)/det<.06f,"lamp socket eclipses the flash");
                        }
                    }
                }
                grid.Complexity=1;
                var reduced=new District(grid);
                reduced.Build(new List<Feature>{upper,lower});
                Require(mounts.GetValue(reduced)==null && reduced.Buildings.V.Count==model.V.Count,"reduced precision changed the light pattern or kept hardware");
            }
            var seat=heads[0];
            float lo=Math.Min(seat.x,seat.z),hi=Math.Max(seat.x,seat.z);
            Require(Math.Abs(seat.y-120.68f)<.01f && lo>=-.01f && hi>=4 && hi<=10.01f &&
                (lo<.01f || hi>9.99f),"lower lamp buried or off roof edge");
            if(distant)Require((seat-nearSeat).sqrMagnitude<.0001f,"lower lamp shifted at distance");
            else nearSeat=seat;
        }
        // A pair of adjoining roof cuts straddles a station boundary.
        // The four parts must agree even if the two rows use different scales.
        var border=typeof(District).GetMethod("BorderPhase",hidden);
        int joined=-1;
        for(int flank=0;flank<2;flank++)for(int wing=0;wing<2;wing++){
            float width=flank==0?2088.7566f:2089.172f;
            float lowCut=(wing==0?14145:14404)*width/32768f;
            float highCut=(wing==0?14406:15088)*width/32768f;
            var min=new Vector2(lowCut,(flank==0?-.5f:.47f)*width);
            var max=new Vector2(highCut,(flank==0?-.47f:.5f)*width);
            var cut=new List<Vector2>{min,new Vector2(min.x,max.y),max,new Vector2(max.x,min.y)};
            int value=(int)border.Invoke(null,new object[]{cut,min,max,width,110f});
            Require(value>=0 && (joined<0 || joined==value),"adjoining clipped roofs have conflicting clocks");
            joined=value;
        }
        // One tall roof crosses a vertical or horizontal district boundary.
        // Each side has a separate damage key and terrain, but shares a clock.
        for(int axis=0;axis<2;axis++){
            int clock=-1;
            foreach(bool distant in new[]{false,true})for(int side=0;side<2;side++){
                var g=new Grid(8192+(axis==0?side:0),6000+(axis==1?side:0)){Distant=distant};
                for(int j=0;j<g.Heights.Length;j++)g.Heights[j]=23.2f+side*.3f;
                float x=(axis==0?.5f-side:.0374f)*g.Size,z=(axis==1?side-.5f:-.0261f)*g.Size;
                float a=.026f*g.Size,b=.021f*g.Size;
                var high=new Feature{Layer="building",H=147};
                high.Paths.Add(new List<Vector2>{new Vector2(x-a,z-b),new Vector2(x-a,z+b),
                    new Vector2(x+a,z+b),new Vector2(x+a,z-b)});
                var d=new District(g);
                d.Build(new List<Feature>{high});
                int count=0,edge=0;
                for(int j=0;j<d.Buildings.V.Count;j++){
                    if((int)surface.Invoke(d.Buildings,new object[]{j})!=58)continue;
                    var p=(d.Buildings.V[j]+d.Buildings.V[j+2])*.5f;
                    if(Math.Abs(Math.Abs(axis==0?p.x:p.z)-g.Size*.5f)<.01f)edge++;
                    var v=(Vector2)uv.Invoke(d.Buildings,new object[]{j});
                    int value=(int)Math.Round(v.x*.25);
                    Require(clock<0 || clock==value,"split roof flashed twice at district boundary");
                    clock=value;count++;j+=3;
                }
                Require(count==4 && edge==2,"clipped roof lost its corner lights");
            }
        }
        // A generic landmark borrows the shared housing. The contact shell
        // must not acquire a triangle and its renderer has a separate kill bit.
        {
            var model=new District.Structure();
            var mark=new Mark("RoofTrial","Roof trial",0,0,20,140);
            var datum=new Vector3(4,140,8);
            foreach(var mesh in new[]{model.Near,model.Far})
                mesh.Face(datum,datum+Vector3.forward,datum+Vector3.one-Vector3.up,datum+Vector3.right,0x888888);
            var seat=(Vector3)tower.Invoke(null,new object[]{model,mark,0f});
            Require((seat-datum-Vector3.up*.68f).sqrMagnitude<1e-6f,"detached shared landmark light");
            int clock=phase(model.Far,4);
            Require(model.Near.V.Count==8 && model.Far.V.Count==8 && phase(model.Near,4)==clock,"shared landmark phase");
            foreach(var mesh in new[]{model.Near,model.Far}){
                var p=(mesh.V[4]+mesh.V[6])*.5f;
                var tag=(Vector2)uv.Invoke(mesh,new object[]{4});
                Require((p-seat).sqrMagnitude<1e-6f && Math.Round(tag.y*.25f)==-1,"shared lens tag");
            }
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
            var type=typeof(District).Assembly.GetType("ReCivil.Area",true);
            var area=System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);
            var attached=type.GetMethod("FixtureAttached",flags);
            var index=type.GetField("structures",flags);
            var map=(System.Collections.IDictionary)Activator.CreateInstance(index.FieldType);
            var owner=Activator.CreateInstance(index.FieldType.GetGenericArguments()[1],true);
            var damaged=owner.GetType().GetField("Damaged");
            Require((bool)attached.Invoke(area,new object[]{2}),"no structures");
            map[2]=owner;index.SetValue(area,map);
            foreach(bool lost in new[]{false,true,false}){
                damaged.SetValue(owner,lost);
                Require(lost!=(bool)attached.Invoke(area,new object[]{2}) &&
                    (bool)attached.Invoke(area,new object[]{1}),"lamp survived loss or failed repair");
            }
        }
        foreach(string id in new[]{"OSM295407347","OSM322358860","OSM389881291","OSM612997286"}){
            var mark=Array.Find(Landmark.All,x=>x.Id==id);
            var model=new District.Structure();
            var at=new Vector3(74,22,-31);
            new Landmark(model.Far,at,mark,true).Build();
            new Landmark(model.Near,at,mark,false,model.Glass).Build();
            int a=model.Near.V.Count,b=model.Far.V.Count;
            int lamps=id=="OSM295407347" || id=="OSM612997286"?4:1;
            Require(tower.Invoke(null,new object[]{model,mark,at.y})==null,id+" double lamp housing");
            Require(model.Near.V.Count==a+4*lamps && model.Far.V.Count==b+4*lamps &&
                phase(model.Near,a)==phase(model.Far,b),id+" crown count or phase");
            for(int k=0;k<lamps*4;k+=4){
                var p=(model.Near.V[a+k]+model.Near.V[a+k+2])*.5f;
                var q=(model.Far.V[b+k]+model.Far.V[b+k+2])*.5f;
                Require((p-q).sqrMagnitude<1e-6f,id+" moving light");
            }
        }
        var expected=new Dictionary<string,int>{{"ESB",1},{"ChinaZun",8},{"PingAn",9},{"SHITCA",4},{"SHITCB",4},
            {"SHGateway1",13},{"SHGateway2",13},{"Shanghai",3},{"Merdeka",13},{"Pearl",1},{"BerlinTV",10},
            {"GuomaoA",4},{"GuomaoB",4},{"Shard",4},{"MacauTower",1},{"KLTower",1},{"Willis",6},{"Chrysler",1},{"Burj",1},{"WTC",1},{"JinMao",1}};
        var phases=new HashSet<int>();
        foreach(var mark in Landmark.All){
            int n;
            if(!expected.TryGetValue(mark.Id,out n))continue;
            var s=new District.Structure();
            var at=new Vector3(74,22,-31);
            new Landmark(s.Near,at,mark,false,s.Glass).Build();
            new Landmark(s.Far,at,mark,true).Build();
            if(mark.Id=="SHITCA" || mark.Id=="SHITCB"){
                var stored=new District.Structure();
                Require(Batch.LoadModel(Path.Combine(pluginData,"Models"),mark,at,stored),mark.Id+" packed glass");
                CheckOfficeArcs(mark.Id,stored.Near,true,at,surface);
                CheckOfficeArcs(mark.Id,s.Far,false,at,surface);
            }
            int close=s.Near.V.Count,far=s.Far.V.Count,glass=s.Glass.V.Count;
            tower.Invoke(null,new object[]{s,mark,at.y});
            Require(s.Near.V.Count-close==n*4 && s.Far.V.Count-far==n*4 && s.Glass.V.Count==glass,mark.Id+" fixture count");
            int key=phase(s.Near,close);
            Func<Batch,int,int> depth=(m,i)=>(int)Math.Round(((Vector2)uv.Invoke(m,new object[]{i})).y*.25);
            for(int i=0;i<n*4;i++){
                int tag=depth(s.Far,far+i);
                bool automaticTip=(mark.Id=="PingAn" && i<4) || mark.Id=="WTC";
                if(mark.Id=="Burj")Require(tag==4,"Burj cap clearance");
                int colour=(mark.Id=="WTC" || mark.Id=="Burj")?0xffffff:0xff2b16;
                Require(s.Near.Tint(close+i)==colour && s.Far.Tint(far+i)==colour,mark.Id+" beacon spectrum");
                if(mark.Id=="JinMao")Require(tag==3,"Jin Mao cap clearance");
                Require((automaticTip?tag==0:tag>=1 && tag<=4) && tag==depth(s.Near,close+i),mark.Id+" housing depth");
                if(mark.Id=="ESB")Require(tag==2,"Empire State cap clearance");
            }
            if(mark.Id=="Pearl" || mark.Id=="BerlinTV" || mark.Id=="KLTower" || mark.Id=="MacauTower"){
                var lanternCentre=(s.Near.V[close]+s.Near.V[close+2])*.5f-at;
                Require(lanternCentre.x*lanternCentre.x+lanternCentre.z*lanternCentre.z<1e-6f && Math.Abs(lanternCentre.y-mark.Height+.175f)<.001f &&
                    depth(s.Near,close)==(mark.Id=="BerlinTV"?4:3),mark.Id+" mast centre");
                for(int j=0;j<2;j++){
                    var mesh=j==0?s.Near:s.Far;
                    int markerStart=j==0?close:far;
                    float mastHigh=0;
                    for(int i=0;i<markerStart;i++){
                        var y=mesh.V[i].y-at.y;
                        mastHigh=Math.Max(mastHigh,y);
                        if(y>mark.Height-64)Require((int)surface.Invoke(mesh,new object[]{i})!=5,mark.Id+" permanently lit antenna");
                    }
                    Require(Math.Abs(mastHigh-mark.Height)<.001f,mark.Id+" lantern changed the tip height");
                }
            }
            if(mark.Id=="Shanghai" || mark.Id=="Merdeka"){
                bool rim=mark.Id=="Shanghai";
                var mast=new Vector3(-Mathf.Sin(mark.Angle),0,Mathf.Cos(mark.Angle))*24.9f;
                for(int j=0;j<n;j++){
                    var head=(s.Near.V[close+4*j]+s.Near.V[close+4*j+2])*.5f;
                    Require(depth(s.Near,close+4*j)==(rim?2:j==12?4:1),mark.Id+" obstruction clearance");
                    bool cap=false,edge=false;
                    for(int i=0;i<close;i++){
                        var d=s.Near.V[i]-head;
                        if(d.sqrMagnitude>.16f)continue;
                        if(s.Near.Tint(i)==0x71221d && d.y>0 && d.x*d.x+d.z*d.z<1e-6f)cap=true;
                        if(rim && s.Near.Tint(i)==0xbedee6)edge=true;
                    }
                    Require(cap && (!rim || edge),mark.Id+" beacon off its housing or rim");
                    if(rim || j==12)continue;
                    var radial=head-at-mast;radial.y=0;
                    float radius=j<4?4.93f:j<8?3.27f:2.1f;
                    Require(Math.Abs(radial.magnitude-radius-.39f)<.001f,"Merdeka lamp inside mast rib");
                }
            }
            if(mark.Id=="ChinaZun" || mark.Id=="PingAn"){
                int crown=0,lower=0,upper=0;
                for(int i=0;i<n*4;i+=4){
                    Vector3 p=(s.Near.V[close+i]+s.Near.V[close+i+2])*.5f-at;
                    float y=p.y;
                    if(Math.Abs(y-(mark.Id=="ChinaZun"?528.16f:599.35f))<.002f)crown++;
                    if(Math.Abs(y-(mark.Id=="ChinaZun"?348.0516f:285.75f))<.002f)lower++;
                    if(mark.Id=="PingAn" && Math.Abs(y-459)<.002f)upper++;
                }
                Require(crown==(mark.Id=="ChinaZun"?4:1) && lower==4 &&
                    upper==(mark.Id=="ChinaZun"?0:4),mark.Id+" crown or service lights");
            }
            Require(key==phase(s.Far,far),mark.Id+" LOD phase");
            phases.Add(key);
            // Packed near geometry does not include the optional hook list.
            var packed=new District.Structure();
            packed.Near.Face(Vector3.zero,Vector3.right,Vector3.one,Vector3.up,0);
            new Landmark(packed.Far,at,mark,true).Build();
            tower.Invoke(null,new object[]{packed,mark,at.y});
            Require(packed.Near.V.Count==4+n*4 && phase(packed.Near,4)==key,mark.Id+" packed phase");
            for(int i=0;i<n*4;i++)Require(depth(packed.Near,4+i)==depth(s.Far,far+i),mark.Id+" packed housing depth");
            if(mark.Id=="GuomaoA" || mark.Id=="GuomaoB" || mark.Id=="Shard"){
                float highest=0;
                for(int i=0;i<n*4;i+=4){
                    var p=(s.Near.V[close+i]+s.Near.V[close+i+2])*.5f;
                    var q=(packed.Near.V[4+i]+packed.Near.V[6+i])*.5f;
                    Require(depth(s.Near,close+i)==3 && (p-q).sqrMagnitude<1e-6f,mark.Id+" displaced lamp");
                    for(int j=0;j<i;j+=4){
                        var prev=(s.Near.V[close+j]+s.Near.V[close+j+2])*.5f;
                        Require((p-prev).sqrMagnitude>1,mark.Id+" duplicate light");
                    }
                    highest=Math.Max(highest,p.y-at.y);
                }
                float rise=mark.Id=="GuomaoA"?.69f:mark.Id=="GuomaoB"?.72f:.197f;
                Require(Math.Abs(highest-mark.Height-rise)<.001f,mark.Id+" unsupported crown light");
            }
            if(mark.Id=="SHGateway1" || mark.Id=="SHGateway2"){
                // Check the additional light against the mirrored dome, independent of
                // the cut count used for the curve and the office lights below it.
                int tip=4*(n-1);
                var p=(s.Near.V[close+tip]+s.Near.V[close+tip+2])*.5f;
                var q=(packed.Near.V[4+tip]+packed.Near.V[6+tip])*.5f;
                var cap=p-Vector3.up*.16f;
                Require(Math.Abs(cap.y-at.y-mark.Height)<.001f && (p-q).sqrMagnitude<.000001f &&
                    s.Near.V.Exists(v=>(v-cap).sqrMagnitude<.000001f) &&
                    s.Far.V.Exists(v=>(v-cap).sqrMagnitude<.000001f),mark.Id+" detached crown light");
            }
            if(mark.Id=="Burj"){
                var point=(packed.Near.V[4]+packed.Near.V[6])*.5f-at;
                Require(Math.Abs(point.y-827.655f)<.001f && packed.Near.Tint(4)==0xffffff,"Burj packed strobe");
            }
            if(mark.Id=="WTC" || mark.Id=="JinMao"){
                var point=(packed.Near.V[4]+packed.Near.V[6])*.5f-at;
                Require((point-new Vector3(0,mark.Id=="WTC"?541.55f:420.15f,0)).sqrMagnitude<1e-6f,
                    mark.Id+" beacon axis");
                Require(packed.Near.Tint(4)==(mark.Id=="WTC"?0xffffff:0xff2b16),mark.Id+" packed spectrum");
            }
            if(mark.Id=="Shanghai" || mark.Id=="Merdeka" || mark.Id=="ChinaZun" || mark.Id=="PingAn" || mark.Id=="WTC" || mark.Id=="JinMao" || mark.Id=="Burj")
                for(int i=0;i<n*4;i++)
                    Require((s.Near.V[close+i]-s.Far.V[far+i]).sqrMagnitude<1e-6f &&
                        (packed.Near.V[4+i]-s.Far.V[far+i]).sqrMagnitude<1e-6f,mark.Id+" moved fixture");
            expected.Remove(mark.Id);
        }
        Require(expected.Count==0 && phases.Count>=5,"missing models or lockstep skyline");
        // Check the actual collar, including a packed near model with no authoring hooks.
        foreach(string id in new[]{"Kuwait","KICC","Cocoon"}){
            var mark=Array.Find(Landmark.All,x=>x.Id==id);
            var at=new Vector3(74,22,-31);
            int expectedCount=id=="KICC"?4:3;
            foreach(bool archive in new[]{false,true}){
                var part=new District.Structure();
                new Landmark(part.Far,at,mark,true).Build();
                if(archive)Require(Batch.LoadModel(Path.Combine(pluginData,"Models"),mark,at,part),id+" packed roof");
                else new Landmark(part.Near,at,mark,false,part.Glass).Build();
                int a=part.Near.V.Count,b=part.Far.V.Count;
                Require(part.Glass.Triangles>=(id=="Cocoon"?3264:96),id+" missing gallery panes");
                tower.Invoke(null,new object[]{part,mark,at.y});
                Require(part.Near.V.Count==a+4*expectedCount && part.Far.V.Count==b+4*expectedCount &&
                    phase(part.Near,a)==phase(part.Far,b),id+" roof count or clock");
                for(int j=0;j<expectedCount;j++){
                    int u=4*j;
                    var p=(part.Near.V[a+u]+part.Near.V[a+u+2])*.5f;
                    var q=(part.Far.V[b+u]+part.Far.V[b+u+2])*.5f;
                    Require((p-q).sqrMagnitude<1e-6f,id+" moving fixture");
                    if(id=="KICC"){
                        var edge=p-at;edge.y=0;
                        Require(edge.magnitude>18 && edge.magnitude<18.3f,"KICC flare on the deck");
                    }
                    if(id=="Kuwait")Require(Math.Abs(p.y-at.y-(j==0?187.32f:j==1?147.32f:113.32f))<.001f,
                        "Kuwait tower axis");
                    if(id=="Cocoon")Require(Math.Abs(p.y-at.y-204.82f)<.001f,"Cocoon crown height");
                    for(int k=0;k<u;k+=4){
                        var other=(part.Near.V[a+k]+part.Near.V[a+k+2])*.5f;
                        Require((other-p).sqrMagnitude>25,id+" duplicate fitting");
                    }
                }
            }
        }
        foreach(string id in new[]{"Torch","Wembley","BrooklynTower","Bitexco"}){
            var mark=Array.Find(Landmark.All,x=>x.Id==id);
            var at=new Vector3(74,22,-31);
            foreach(bool archive in new[]{false,true}){
                var s=new District.Structure();
                new Landmark(s.Far,at,mark,true).Build();
                if(archive)Require(Batch.LoadModel(Path.Combine(pluginData,"Models"),mark,at,s),id+" packed crest");
                else new Landmark(s.Near,at,mark,false,s.Glass).Build();
                int a=s.Near.V.Count,b=s.Far.V.Count;
                tower.Invoke(null,new object[]{s,mark,at.y});
                Require(s.Near.V.Count==a+4 && s.Far.V.Count==b+4 && phase(s.Near,a)==phase(s.Far,b),
                    id+" crest light count or clock");
                var head=(s.Near.V[a]+s.Near.V[a+2])*.5f;
                foreach(var model in new[]{s.Near,s.Far}){
                    int first=model.V.Count-4;
                    var centre=(model.V[first]+model.V[first+2])*.5f;
                    Require((centre-head).sqrMagnitude<1e-6f,id+" crest moved with detail");
                    int clearance=id=="Torch" || id=="BrooklynTower"?3:1;
                    for(int i=first;i<model.V.Count;i++){
                        var tag=(Vector2)uv.Invoke(model,new object[]{i});
                        Require(Mathf.RoundToInt(tag.y*.25f)==clearance,id+" crest clearance");
                    }
                    bool cap=false,lens=false;
                    for(int i=0;i<first;i++){
                        var d=model.V[i]-head;
                        if(d.sqrMagnitude>.025f)continue;
                        if(model.Tint(i)==0x9da9ac && (d-Vector3.up*.109f).sqrMagnitude<1e-6f)cap=true;
                        if(model.Tint(i)==0x71221d && Math.Abs(d.y-.067f)<.001f)lens=true;
                    }
                    Require(cap && lens,id+" detached crest cap or lens");
                }
            }
        }
        // Check real packed roofs as well as the procedural fixture paths.
        foreach(string id in new[]{"SWFC","ICC","Spruce8"}){
            var mark=Array.Find(Landmark.All,x=>x.Id==id);
            var s=new District.Structure();
            var at=new Vector3(74,22,-31);
            Require(mark!=null && Batch.LoadModel(Path.Combine(pluginData,"Models"),mark,at,s),id+" packed crown");
            new Landmark(s.Far,at,mark,true).Build();
            int a=s.Near.V.Count,b=s.Far.V.Count,count=id=="SWFC"?2:4;
            tower.Invoke(null,new object[]{s,mark,at.y});
            Require(s.Near.V.Count==a+4*count && s.Far.V.Count==b+4*count,id+" crown count");
            if(id=="SWFC" || id=="ICC"){
                Require(phase(s.Near,a)==phase(s.Far,b),id+" crown clock");
                for(int j=0;j<count;j++){
                    var head=(s.Near.V[a+4*j]+s.Near.V[a+4*j+2])*.5f;
                    var tag=(Vector2)uv.Invoke(s.Near,new object[]{a+4*j});
                    Require(Mathf.RoundToInt(tag.y*.25f)==(id=="ICC"?1:2),id+" cap clearance");
                    var cap=head-Vector3.up*(id=="ICC"?.18f:.16f);
                    bool attached=false;
                    for(int i=0;i<a;i++)
                        if(s.Near.Tint(i)==0x71221d && (s.Near.V[i]-cap).sqrMagnitude<.000001f){attached=true;break;}
                    Require(attached,id+" detached crown housing");
                    if(id=="ICC"){
                        var p=head-at;
                        float u=Mathf.Cos(mark.Angle),v=Mathf.Sin(mark.Angle);
                        float edge=Mathf.Max(Mathf.Abs(p.x*u+p.z*v),Mathf.Abs(p.z*u-p.x*v));
                        Require(Mathf.Abs(edge-32.195f)<.001f,"ICC lens behind the screen");
                    }
                }
                if(id=="SWFC"){
                    var p=(s.Near.V[a]+s.Near.V[a+2])*.5f-at;
                    var q=(s.Near.V[a+4]+s.Near.V[a+6])*.5f-at;
                    Require((p-q).sqrMagnitude>80*80 && Math.Abs(p.x+q.x)+Math.Abs(p.z+q.z)<.002f,
                        "SWFC missing the opposite ridge end");
                }
            }
            for(int j=0;j<count;j++,a+=4,b+=4){
                var p=(s.Near.V[a]+s.Near.V[a+2])*.5f;
                var q=(s.Far.V[b]+s.Far.V[b+2])*.5f;
                Require((p-q).sqrMagnitude<.25f,id+" lamp changed roof location with detail");
                Require(p.y>at.y+mark.Height && q.y>at.y+mark.Height,id+" lens hidden by roof trim");
            }
        }
        Console.WriteLine("PASS obstruction lights, concave roof, lot key, power and thirty-two landmarks and shared housing teardown");
    }
    static void CheckHelsinki(){
        var clip=typeof(District).GetMethod("ClearFrontages",BindingFlags.Instance|BindingFlags.NonPublic);
        var ground=typeof(District).GetMethod("SiteGround",BindingFlags.Instance|BindingFlags.NonPublic);
        var sites=new Dictionary<string,Mark>();
        foreach(var m in Landmark.All){
            if(m.Lat<60.13 || m.Lat>60.21 || m.Lon<24.87 || m.Lon>25.01 || !m.Id.StartsWith("HEL",StringComparison.Ordinal))continue;
            sites.Add(m.Id,m);
            Require(Landmark.HasDistanceVariant(m) && m.HalfSize.x>0 && m.HalfSize.y>0,"Helsinki bounds "+m.Id);
            Require(m.Contains(Vector2.zero) && !m.Contains(new Vector2(m.Radius+1,0)),"Helsinki footprint "+m.Id);
            var grid=new Grid((int)Grid.TileX(m.Lon),(int)Grid.TileY(m.Lat));
            Require(grid.X>=9324 && grid.X<=9329 && grid.Y>=4739 && grid.Y<=4745,"Helsinki coverage "+m.Id);
        }
        Require(sites.Count==50,"Helsinki registry "+sites.Count);
        int features=0;
        for(int x=9324;x<=9329;x++)for(int y=4739;y<=4745;y++){
            var tile=new Grid(x,y);
            tile.ReadCover(pluginData);
            Require(tile.Cover!=null && tile.Cover.Length==65536,"Helsinki cover "+tile.Id);
            var data=File.ReadAllBytes(Path.Combine(pluginData,"Atlas",tile.Id+".rcz"));
            features+=ReCivil.Map.Read(data,tile).Count;
            tile.Distant=true;
            ReCivil.Map.Read(data,tile);
        }
        Require(features>0,"Empty Helsinki atlas");
        float square=float.NaN,cathedral=float.NaN;
        foreach(var m in sites.Values){
            var g=new Grid((int)Grid.TileX(m.Lon),(int)Grid.TileY(m.Lat)){Distant=true};
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=5+(float)(i/(Grid.Steps+1))*.12f;
            var d=new District(g);
            var centre=g.Local(m.Lat,m.Lon);
            float level=(float)ground.Invoke(d,new object[]{m,centre});
            if(m.Id=="HELCathedral")cathedral=level;
            else if(m.Id=="HELSenate")square=level;
            else if(m.Id=="HELSeurasaari" || m.Id=="HELAllas" || m.Id=="HELKingsGate")Require(level==0,"Water edge "+m.Id);
            else if(m.Id=="HELLoyly")Require(level==2,"Loyly deck");
            else Require(level==g.H(centre),"Helsinki terrain "+m.Id);
            Vector2 east=new Vector2(Mathf.Cos(m.Angle),Mathf.Sin(m.Angle));
            Vector2 north=new Vector2(-east.y,east.x);
            var a=centre-east;var b=centre+east;
            var path=Line("path",a,b);path.Bridge="";path.Level=0;
            var over=Line("minor",a,b);over.Level=1;
            var below=Line("service",a,b);below.Bridge="tunnel";below.Level=-1;
            var lines=new List<Feature>{path,over,below};
            var result=(List<Feature>)clip.Invoke(d,new object[]{lines});
            Require(result.Count==2 && result[0]==over && result[1]==below,"Helsinki floor "+m.Id);

            if(m.Id=="HELSeurasaari" || m.Id=="HELAlppi" || m.Id=="HELKingsGate"){
                var at=centre;
                if(m.Id=="HELSeurasaari")at+=east*6.11f;
                if(m.Id=="HELAlppi")at+=north*12.55f-east*26.45f;
                var timber=Line("path",at-east,at+east);timber.Level=1;
                var upper=Line("path",at-east,at+east);
                var road=Line("service",at-east,at+east);road.Level=1;
                var bridges=new List<Feature>{timber,upper,road};
                result=(List<Feature>)clip.Invoke(d,new object[]{bridges});
                Require(result.Count==2 && result[0]==upper && result[1]==road,"Footbridge "+m.Id);
            }

            // Short local probes on the public side of each exclusion.
            Vector2 offset;
            switch(m.Id){
                case "HELMarket":offset=east*47+north*7;break;
                case "HELStockmann":offset=-east*22-north*30;break;
                case "HELStation":offset=east*57+north*80;break;
                case "HELOlympia":offset=north*21;break;
                case "HELCathedral":offset=north*48;break;
                case "HELSeurasaari":offset=east*7+north*139;break;
                default:continue;
            }
            var driveway=Line("service",offset+a,offset+b);driveway.Level=0;driveway.Bridge="";
            result=(List<Feature>)clip.Invoke(d,new object[]{new List<Feature>{driveway}});
            Require(result.Count==1 && result[0]==driveway,"Lost through street "+m.Id);
        }
        Require(square==cathedral && square>5,"Cathedral steps do not meet Senate Square");
        var surface=typeof(Batch).GetMethod("Surface",BindingFlags.NonPublic|BindingFlags.Instance);
        foreach(string id in new[]{"HELCathedral","HELSenate","HELStation","HELUspenski","HELKallio",
                                    "HELStJohn","HELUniversity","HELGovernment","HELLibrary","HELMarket","HELAllas",
                                    "HELSeurasaari","HELEsplanadi","HELSkyWheel","HELOldMarket"}){
            var entry=sites[id];
            var local=new Batch();var panes=new Batch();
            new Landmark(local,Vector3.zero,entry,false,panes).Build();
            var placed=new District.Structure();
            var at=new Vector3(116,39,251);
            var folder=Path.Combine(pluginData,"Models");
            Require(Batch.LoadModel(folder,entry,at,placed),id+" installed mesh missing");
            Require(placed.Near.V.Count==local.V.Count,id+" packing changed vertex count");
            // Require byte-exact storage when both sides use the same runtime.
            // Mono and the CLR can round a gain differently after rotating the
            // source normal. Check that independently of the codec round trip.
            var copy=new District.Structure();
            Require(Batch.DecodeModel(Batch.EncodeModel(entry,local,panes),entry,at,copy),id+" local model decode");
            Require(copy.Near.V.Count==local.V.Count,id+" local vertex count");
            for(int v=0;v<local.V.Count;v++){
                int gain=local.LampGain(v),packed=placed.Near.LampGain(v);
                Require(copy.Near.LampGain(v)==gain,id+" local dimmer at "+v);
                Require(local.Powered(v)==placed.Near.Powered(v),id+" changed circuit at "+v);
                if(gain==packed)continue;
                Require(gain>0 && packed>0 && gain<255 && packed<255 && Math.Abs(gain-packed)==1 &&
                    (int)surface.Invoke(local,new object[]{v})==31 && (int)surface.Invoke(placed.Near,new object[]{v})==31 &&
                    (local.V[v]+at-placed.Near.V[v]).sqrMagnitude<1e-8f,id+" changed dimmer at "+v);
            }
            var far=new Batch();
            new Landmark(far,at,entry,true).Build();
            foreach(var mesh in new[]{placed.Near,far}){
                int lit=0;int lo=255,hi=0;
                for(int i=0;i<mesh.V.Count;i++){
                    if(!mesh.Powered(i))continue;
                    if((int)surface.Invoke(mesh,new object[]{i})==31 && mesh.LampGain(i)>0){
                        lit++;
                        int light=mesh.LampGain(i);lo=Math.Min(lo,light);hi=Math.Max(hi,light);
                    }
                }
                if(id=="HELEsplanadi" || id=="HELSkyWheel" || id=="HELMarket")
                    Require(hi-lo>35,id+" uniform pavement light");
                Require(lit>0,id+" missing architectural light");
            }
        }
        Console.WriteLine("PASS Helsinki 50 lots, 42 offline tile pairs, plaza, harbour, public streets and footbridge levels.");
    }
    static void CheckFrontages(){
        var clip=typeof(District).GetMethod("ClearFrontages",BindingFlags.Instance|BindingFlags.NonPublic);
        int tested=0;
        foreach(var mark in Landmark.All){
            if(mark.Id!="SHOneITC" && mark.Id!="SHTwoITC" && !mark.Id.StartsWith("OSM"))continue;
            var grid=new Grid((int)Grid.TileX(mark.Lon),(int)Grid.TileY(mark.Lat)){Distant=true};
            var d=new District(grid);
            Vector2 centre=grid.Local(mark.Lat,mark.Lon);
            var east=new Vector2(Mathf.Cos(mark.Angle),Mathf.Sin(mark.Angle));
            var north=new Vector2(-east.y,east.x);
            var from=centre-east*250;var to=centre+east*250;
            if(mark.Id=="SHOneITC"){
                from=centre-25*east+5.6f*north;
                to=centre-86*east-6.2f*north;
            }
            var lane=Line("service",from,to);lane.Bridge=null;lane.Level=0;
            var subway=Line("service",from,to);subway.Bridge="tunnel";subway.Level=-1;
            var bridge=Line("service",from,to);
            var features=new List<Feature>{subway,bridge,lane};
            var result=(List<Feature>)clip.Invoke(d,new object[]{features});
            Require(result[0]==subway && result[1]==bridge && !result.Contains(lane),"frontage "+mark.Id);
            if(mark.Id=="SHOneITC"){
                Require(result.Count==3 && result[2].Paths.Count==1,"lost driveway");
                var p=result[2].Paths[0];
                Require(p[p.Count-1]==to && Vector2.Dot(p[0]-centre,east)<-66,"driveway still inside podium");
            }
            tested++;
        }
        Require(tested>=1130,"incomplete frontage test");
        Console.WriteLine("Ground routes clipped at "+tested+" surveyed footprints with bridge and tunnel controls.");
    }
    static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
    static Feature Line(string road,params Vector2[] p){
        return new Feature{Layer="transportation",Class=road,Bridge="bridge",Level=2,Oneway=-1,
            Paths=new List<List<Vector2>>{new List<Vector2>(p)}};
    }
    // Run the mapped traffic path through the real clipper. A coincident
    // arrival road, tunnel or higher flyover must still be a continuous path.
    static void DeckSample(string code,Func<Vector2,RoadFloor> plan,Vector2 origin,Vector2 a,Vector2 b,bool covered){
        a+=origin;b+=origin;
        var grid=new Grid(8192,8192);
        int calls=0;
        grid.BridgeSources=new List<Func<RoadFloor>>{delegate{calls++;return plan(origin);}};
        var surface=Line("primary",a,b);surface.Bridge=null;surface.Level=0;
        var tunnel=Line("primary",b,a);tunnel.Bridge="tunnel";tunnel.Level=-1;
        var high=Line("primary",a,b);high.Level=5;
        var rows=new List<Feature>{surface,tunnel,high};
        var ground=PlacedSite.ClearRoads(grid,rows);
        Require(calls==0 && ground.Count==3 && ground[0]==surface && ground[1]==tunnel && ground[2]==high,
            code+" ground separation");
        string levels="12";
        switch(code){
            case "LIRF":case "KLAX":case "YSSY":case "ZBAA":case "WSSS":case "LTFM":case "EHAM":case "RJTT":case "KMIA":case "FAOR":case "FACT":case "RCTP":levels="1";break;
            case "KATL":case "LFPG":levels="13";break;
            case "LIMC":case "RKSI":case "KJFK":case "EDDM":levels="2";break;
            case "RJAA":levels="23";break;
            case "LEBL":levels="3";break;
            case "SCEL":levels="1";break;
            case "SCEL-T1":levels="4";break;
        }
        var keep=new List<Feature>(rows);
        for(int level=0;level<=4;level++){
            var route=Line("primary",b,a);route.Level=level;
            rows.Add(route);
            if(!covered || levels.IndexOf((char)('0'+Math.Max(1,level)))<0)keep.Add(route);
        }
        var clipped=PlacedSite.ClearRoads(grid,rows);
        Require(calls==1 && clipped.Count==keep.Count,code+" deck projection "+a.x+" "+a.y);
        for(int k=0;k<clipped.Count;k++)Require(clipped[k]==keep[k],code+" altered approach");
    }
    static Vector2 Pudong(float x,float z){
        return new Vector2(.95120304f*x-.30856568f*z,.30856568f*x+.95120304f*z);
    }
    static void DeckPair(string code,Func<Vector2,RoadFloor> plan,Vector2 o,float ax,float ay,float bx,float by){
        var a=new Vector2(ax,ay);var b=new Vector2(bx,by);
        DeckSample(code,plan,o,a-Vector2.right*.45f,a+Vector2.right*.45f,true);
        DeckSample(code,plan,o,b-Vector2.right*.45f,b+Vector2.right*.45f,false);
    }
    static void BarcelonaApproach(Vector2 origin,Vector2 a,Vector2 b,float join,bool before){
        // Primary ways 39521783 and 541322825 enter opposite ends of T1.
        var grid=new Grid(8192,8192);
        grid.BridgeSources=new List<Func<RoadFloor>>{delegate{return TerminalLEBL.BridgeFloor(origin);}};
        var route=Line("primary",origin+a,origin+b);
        route.Level=3;
        var clipped=PlacedSite.ClearRoads(grid,new List<Feature>{route});
        Require(clipped.Count==1 && clipped[0].Paths.Count==1,"T1 approach clipped entirely");
        var path=clipped[0].Paths[0];
        var end=before?path[0]:path[path.Count-1];
        var tangent=(before?a-b:b-a).normalized;
        var tip=end-origin+tangent*.86f;
        float x=tip.x*.90981905f+tip.y*.41500518f-108;
        Require(Mathf.Abs(x-join)<.035f,"T1 viaduct seam at "+x+" expected "+join);
    }
    static void CheckDecks(){
        foreach(string tag in new[]{"yes","viaduct","movable"}){
            var way=new Feature();way.Set("bridge",tag);way.Set("layer","2");
            Require(way.Bridge=="bridge" && way.Level==2,"Raw viaduct "+tag);
        }
        var control=new Feature();control.Set("bridge","no");control.Set("layer","-1");
        Require(control.Bridge!="bridge" && control.Level==-1,"Non-bridge road");
        foreach(var o in new[]{Vector2.zero,new Vector2(646.2f,-889.9f)}){
            DeckPair("RJTT",TerminalRJTT.BridgeFloor,o,574.61f,-339.11f,574.51f,-351.21f);
            DeckPair("FAOR",TerminalFAOR.BridgeFloor,o,-146.85f,37.23f,-158.89f,37.52f);
            DeckPair("KATL",TerminalKATL.BridgeFloor,o,1195.17f,64.76f,1182.63f,67.9f);
            DeckPair("OTHH",TerminalOTHH.BridgeFloor,o,-66.91f,-232.51f,-59.95f,-249.81f);
            DeckPair("KDEN",TerminalKDEN.BridgeFloor,o,-102.1f,-41.89f,-73.6f,-41.89f);
            DeckPair("LEMD",TerminalLEMD.BridgeFloor,o,-1156.54f,193.32f,-1137.28f,196.61f);
            DeckPair("RJAA",TerminalRJAA.BridgeFloor,o,-85.0f,-674.7f,-77.79f,-658.78f);
            DeckPair("LIRF",TerminalLIRF.BridgeFloor,o,801.4f,-192.97f,791.8f,-194.04f);
            DeckPair("RCTP",TerminalRCTP.BridgeFloor,o,-128.16f,17.53f,-130.57f,1.72f);
            DeckPair("VTBS",TerminalVTBS.BridgeFloor,o,411.06f,268.24f,450.17f,255.27f);
            DeckPair("RKSI",TerminalRKSI.BridgeFloor,o,58.72f,-99.0f,81.52f,-133.19f);
            DeckPair("LFPG",TerminalLFPG.BridgeFloor,o,1098.98f,-546.84f,1093.36f,-533.37f);
            DeckPair("EDDF",TerminalEDDF.BridgeFloor,o,734.66f,-1289.87f,754.14f,-1310.89f);
            DeckPair("EDDM",TerminalEDDM.BridgeFloor,o,119.62f,-137.32f,130.84f,-154.91f);
            DeckPair("EHAM",TerminalEHAM.BridgeFloor,o,108.52f,-34.21f,89.44f,-33.21f);
            DeckPair("LSZH",TerminalLSZH.BridgeFloor,o,58.39f,-287.52f,33.45f,-266.22f);
            DeckPair("WSSS",TerminalWSSS.BridgeFloor,o,-9.64f,-251.25f,-29.01f,-248.47f);
            DeckPair("LTFM",TerminalLTFM.BridgeFloor,o,352.62f,-143.0f,362.79f,-106.41f);
            DeckPair("KJFK",TerminalKJFK.BridgeFloor,o,-135.71f,481.57f,-144.94f,498.17f);
            DeckPair("KSFO",TerminalKSFO.BridgeFloor,o,-80.33f,-55.93f,-52.14f,-47.23f);
            DeckPair("SBGR",TerminalSBGR.BridgeFloor,o,-22.68f,262.07f,-12.21f,225.6f);
            DeckPair("ZBAD",TerminalZBAD.BridgeFloor,o,-31.92f,262.57f,-27.93f,232.84f);
            DeckPair("ZBAA",TerminalZBAA.BridgeFloor,o,483.01f,-1659.83f,462.25f,-1644.52f);
            DeckPair("YSSY",TerminalYSSY.BridgeFloor,o,1184.45f,388.55f,1188.34f,410.61f);
            DeckPair("KLAX",TerminalKLAX.BridgeFloor,o,147.15f,12.0f,160.05f,13.63f);
            DeckPair("LIMC",TerminalLIMC.BridgeFloor,o,-151.56f,-30.01f,-169.71f,-33.6f);
            DeckPair("SCEL",TerminalSCEL.BridgeFloor,o,-7.36f,170.09f,-3.04f,463.25f);
            DeckPair("SCEL-T1",TerminalSCEL.UpperFloor,o,-3.04f,463.25f,-7.36f,170.09f);
            DeckPair("YMML",TerminalYMML.BridgeFloor,o,559.46f,-742.62f,118,680);
            DeckPair("FACT",TerminalFACT.BridgeFloor,o,-79.66f,0,-118,0);
            BarcelonaApproach(o,new Vector2(-295.76080f,-349.48165f),new Vector2(-259.77540f,-334.09226f),-488,false);
            BarcelonaApproach(o,new Vector2(-389.36294f,27.33597f),new Vector2(-555.48732f,-48.88820f),-484,true);
            DeckPair("LEBL",TerminalLEBL.BridgeFloor,o,-100.65f,-111.86f,-140.69f,-130.12f);
            DeckSample("ZSPD",TerminalZSPD.BridgeFloor,o,Pudong(-217.1f,-200),Pudong(-219,211),true);
            DeckSample("ZSPD",TerminalZSPD.BridgeFloor,o,Pudong(-239,-190),Pudong(-239,190),false);
            DeckSample("ZSPD",TerminalZSPD.BridgeFloor,o,Pudong(-220,502),Pudong(-238,557),true);
            DeckSample("VABB",TerminalVABB.BridgeFloor,o,new Vector2(-64,293),new Vector2(218,293),true);
            DeckSample("VABB",TerminalVABB.BridgeFloor,o,new Vector2(-161,370),new Vector2(-160,437),true);
            DeckSample("VABB",TerminalVABB.BridgeFloor,o,new Vector2(272,369),new Vector2(272,432),true);
            DeckSample("VABB",TerminalVABB.BridgeFloor,o,new Vector2(-100,535),new Vector2(202,535),false);
            DeckSample("KMIA",TerminalKMIA.BridgeFloor,o,new Vector2(60,234),new Vector2(160,238),true);
            DeckSample("KMIA",TerminalKMIA.BridgeFloor,o,new Vector2(-53,27),new Vector2(-55,90),true);
            DeckSample("KMIA",TerminalKMIA.BridgeFloor,o,new Vector2(100,-94),new Vector2(154,-91),true);
            DeckSample("KMIA",TerminalKMIA.BridgeFloor,o,new Vector2(60,210),new Vector2(160,215),false);
            DeckSample("MMMX",TerminalMMMX.BridgeFloor,o,new Vector2(459,-1611),new Vector2(470,-1559),true);
            DeckSample("MMMX",TerminalMMMX.BridgeFloor,o,new Vector2(491,-1589),new Vector2(517,-1583),false);
        }
        Console.WriteLine("Terminal deck checks passed at two tile origins with approach, arrival, flyover and tunnel controls.");
    }
    static void CheckApproachGrades(){
        // Actual cut points and tangents of w46931641 and w436222500. Extend
        // each tangent to check the full return to the mapped bridge lift.
        ApproachGrade("KJFK",TerminalKJFK.BridgeFloor,2,new Vector2(-309.4381f,416.0748f),new Vector2(.8286412f,-.5597801f),.17f);
        ApproachGrade("VABB",TerminalVABB.BridgeFloor,1,new Vector2(-339.5f,675.5984f),new Vector2(.9953287f,.0965449f),.08f);
        // The Mumbai apron datum lies east of the neighbouring road tile.
        ApproachGrade("VABB neighbour",TerminalVABB.BridgeFloor,1,new Vector2(-339.5f,675.5984f),
            new Vector2(.9953287f,.0965449f),.08f,true);
    }
    static void ApproachGrade(string code,Func<Vector2,RoadFloor> plan,int level,Vector2 join,Vector2 dir,float height,bool adjacent=false){
        var grid=new Grid(8192,8192);
        var origin=new Vector2(adjacent?grid.Size*.5f+52:37,-64);
        for(int i=0;i<grid.Heights.Length;i++)
            grid.Heights[i]=43+.001f*grid.Size*((i%(Grid.Steps+1))/(float)Grid.Steps-.5f);
        grid.BridgeSources=new List<Func<RoadFloor>>{delegate{return plan(origin);}};
        float datum=grid.H(origin);
        if(adjacent){
            // The only way to know this elevation is the off-tile sample.
            // It includes a deliberate 1.6 m rise beyond the tile boundary.
            datum=43+.001f*origin.x+1.6f;
            var sample=new Grid.DeckDatum(origin,grid.Lat,grid.Lon+360.0/Grid.N);
            sample.SetHeight(datum+origin.sqrMagnitude/(2*Grid.R),Grid.R);
            grid.DeckDatums=new List<Grid.DeckDatum>{sample};
        }
        var tip=origin+join;
        var route=Line("primary",tip-dir*225,tip+dir*4);
        route.Level=level;
        var data=PlacedSite.ClearRoads(grid,new List<Feature>{route});
        Require(data.Count==1 && data[0].Paths.Count==1,code+" lost ramp");
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var district=new District(grid);
        typeof(District).GetMethod("Road",flags).Invoke(district,new object[]{data[0]});
        var v=district.Roads.V;
        Require(v.Count>=80,code+" short ramp");
        var flow=new Traffic(grid,data);
        var cars=(System.Collections.IList)typeof(Traffic).GetField("cars",flags).GetValue(flow);
        var ground=typeof(Traffic).GetMethod("Ground",flags);
        float previous=level*5.5f+.364f;
        for(int i=0;i<v.Count;i+=4){
            var end=(v[i+2]+v[i+3])*.5f;
            var p=new Vector2(end.x,end.z);
            float lift=end.y-grid.H(p);
            Require(lift<=previous+.002f && previous-lift<1.35f,code+" abrupt approach");
            float wheels=(float)ground.Invoke(flow,new object[]{cars[0],p});
            Require(Mathf.Abs(wheels-end.y)<.005f,code+" traffic off deck");
            if(i==0)Require(Mathf.Abs(lift-previous)<.005f,code+" expressway height");
            if(i+4==v.Count)Require((p-tip).magnitude<.04f &&
                Mathf.Abs(end.y-datum-.15f-height-Vector2.Dot(origin,origin-p)/(float)Grid.R)<.035f,code+" ramp datum");
            previous=lift;
        }
    }
    static void CheckXichang(){
        var slabs=PadGrade.Layout("XSLC2",PadFamily.LongMarch);
        var grade=new PadGrade(slabs,true);
        while(!grade.Ready){
            int remaining=4;
            grade.Advance(ref remaining,p=>1900+.62*p.x-.21*p.y);
        }
        foreach(bool far in new[]{false,true}){
            var m=PadArt.Build(PadFamily.LongMarch,"XSLC2",far,true);
            int first=m.V.Count;
            grade.Foundation(m,far);
            var shell=new LandmarkShell("XSLC2",m,new Batch(),new Batch());
            float fraction;
            for(int x=-9;x<=9;x+=3)for(int z=-9;z<=9;z+=3){
                var at=new Vector3(x,.15f,z);
                Require(!shell.Sweep(at,at+Vector3.up*185,out fraction),"Xichang blocked throat");
                Require(shell.Sweep(at,at-Vector3.up,out fraction),"Xichang open floor");
            }
            foreach(int x in new[]{-4,0,4})for(int y=6;y<=78;y+=9)
                Require(!shell.Sweep(new Vector3(x,y,-74),new Vector3(x,y,10),out fraction),"Xichang rollback path");
            bool toe=false;
            for(int i=0;i<m.V.Count;i++){
                var p=m.V[i];
                Require(p.x>=-45.501f && p.x<=45.501f && p.z>=-70.501f && p.z<=42.001f,"Xichang exposed reservation");
                if(i<first)continue;
                Require(p.y<0,"Xichang raised foundation");
                if(p.x<=-45.49f && p.z>=41.99f && p.y<=grade.Lowest-grade.Level-4)toe=true;
            }
            Require(toe,"Xichang downhill retaining toe");
        }
    }
    static void CheckRelief(){
        CheckXichang();
        // The highest point sits between the ordinary 13 m survey lines.
        var slabs=PadGrade.Layout("XSLC2",PadFamily.LongMarch);
        var grade=new PadGrade(slabs,true);
        int coarse=grade.Count;
        while(!grade.Ready){
            int left=4,before=grade.Completed;
            grade.Advance(ref left,p=>{
                double x=p.x-23.2,z=p.y+32.4;
                return 500-.04*(x*x+z*z);
            });
            Require(grade.Completed>before && grade.Completed-before==4-left &&
                left>=0 && grade.Count<=coarse+32,"Xichang refinement budget");
        }
        Require(grade.Level>=500 && grade.Level<=500.18,"Xichang ridge through apron");
        var flat=new PadGrade(slabs,true);
        int budget=coarse;
        Require(flat.Advance(ref budget,p=>23.5) && budget==0,"unnecessary flat refinement");
        foreach(bool far in new[]{false,true}){
            var original=VandenbergWorks.BuildRails(far,-.87f);
            var high=new Batch();
            VandenbergWorks.Rails(high,far,-.87f,15);
            Require(original.Triangles==high.Triangles,"Vandenberg skirt topology");
            int lower=0;
            for(int i=0;i<original.V.Count;i++){
                var a=original.V[i];var b=high.V[i];
                if(a.y> -2)Require((a-b).sqrMagnitude<1e-8f,"Vandenberg raised rail");
                else{Require(b.y< -14 && a.x==b.x && a.z==b.z,"Vandenberg open skirt");lower++;}
            }
            Require(lower>0,"missing Vandenberg retaining faces");
            var track=PadArt.Build(PadFamily.Falcon,"KSC39A",far,true,-13,-10);
            bool toe=false,joint=false,bank=false;
            foreach(var p in track.V){
                toe|=(p-new Vector3(7.48f,.078f,-270.5f)).sqrMagnitude<.0001f;
                joint|=(p-new Vector3(1.37f,-9.922f,-433.79f)).sqrMagnitude<.0001f;
                bank|=Math.Abs(p.x+56.35f)<.01f && p.y<=-13;
            }
            Require(toe && joint && bank,"Kennedy ramp, hall connection or bank");
            for(int i=0;i<track.Triangles;i++){
                int a=track.Index(i*3),b=track.Index(i*3+1),c=track.Index(i*3+2);
                if(track.Tint(a)!=0x8c8c63)continue;
                var n=Vector3.Cross(track.V[b]-track.V[a],track.V[c]-track.V[a]).normalized;
                Require(n.y>0 && Vector3.Dot(n,track.Normals[a])>.999f,"Kennedy bank normal");
            }
        }
        Console.WriteLine("Graded launch pad relief and retaining faces passed at both distances.");
    }
    static void CheckGrading(){
        CheckRelief();
        var pad=typeof(Grid).Assembly.GetType("ReCivil.RocketPad",true);
        var pads=(Array)pad.GetField("All").GetValue(null);
        int n=0,requests=0;
        foreach(object entry in pads){
            string id=(string)pad.GetField("Id").GetValue(entry);
            var family=(PadFamily)pad.GetField("Family").GetValue(entry);
            if(family==PadFamily.Starship)continue;
            var profile=new PadGrade(PadGrade.Layout(id,family));
            bool fail=true;
            Func<Vector2,double> hill=p=>{
                requests++;
                if(fail){fail=false;return double.NaN;}
                if(id=="XSLC2" && p.y< -65.9f)return 120;
                return 93+p.x*.025+p.y*.04;
            };
            int left=7;
            Require(!profile.Advance(ref left,hill) && left==6 && profile.Completed==0,id+" invalid sample");
            int cycles=0;
            while(!profile.Ready){
                int first=profile.Completed;
                left=7;
                bool done=profile.Advance(ref left,hill);
                Require(done==profile.Ready && profile.Completed-first==7-left && left>=0 &&
                    ++cycles<=profile.Count,id+" probe scheduling");
            }
            Require(profile.Level>profile.Highest && profile.Highest>profile.Lowest &&
                (id!="XSLC2" || Math.Abs(profile.Level-120.18)<.00001),id+" terrain under rear tower");
            var baseMesh=new Batch();
            profile.Foundation(baseMesh,false);
            if(profile.Highest-profile.Lowest>=1.1){
                Require(baseMesh.Triangles>0,id+" open downhill base");
                foreach(var p in baseMesh.V)Require(p.y<=0,id+" foundation above platform");
            }
            var flat=new PadGrade(profile.Slabs);
            int budget=flat.Count;
            Require(flat.Advance(ref budget,p=>23.5) && budget==0,id+" flat reset");
            var empty=new Batch();
            flat.Foundation(empty,true);
            Require(empty.Triangles==0,id+" unnecessary retaining walls");
            n++;
        }
        Require(n==pads.Length-1,"pad catalogue");
        Console.WriteLine("Grading passed for "+n+" launch mounts over "+requests+" probes, including failed reads and rear slopes.");
    }
    static void CheckStarbase(){
        Type star=typeof(Grid).Assembly.GetType("ReCivil.Starbase",true);
        const BindingFlags access=BindingFlags.Static|BindingFlags.NonPublic;
        var footprint=star.GetMethod("WorksExtent",access);
        var rotate=star.GetMethod("RotateWorks",access);
        var clear=star.GetMethod("ClearWorks",access);
        int samples=0,tests=0;
        string[] kinds={"Tower","Farm","Factory","SecondPad"};
        float[] headings={86,10,44,176};
        for(int j=0;j<kinds.Length;j++){
            string id=kinds[j];
            float angle=headings[j];
            var slabs=(PadGrade.Slab[])footprint.Invoke(null,new object[]{id});
            var grade=new PadGrade(slabs);
            Func<Vector2,Vector2> world=p=>(Vector2)rotate.Invoke(null,new object[]{angle,p});
            Func<Vector2,double> hill=p=>31+.02*world(p).x+.057*world(p).y;
            int cycles=0;
            while(!grade.Ready){
                int remaining=5;
                int before=grade.Completed;
                grade.Advance(ref remaining,hill);
                Require(grade.Completed-before==5-remaining && ++cycles<=grade.Count,id+" starbase grade scheduling");
            }
            samples+=grade.Count;
            var tile=new Grid(8192,8192);
            clear.Invoke(null,new object[]{tile,Vector2.zero,angle,slabs});
            Require(tile.Clearances.Count==slabs.Length && tile.RouteExclusions.Count==slabs.Length,id+" mast masks");
            foreach(var slab in slabs)foreach(float x in new[]{slab.West,slab.East})foreach(float z in new[]{slab.South,slab.North}){
                var p=new Vector2(x,z);
                var w=world(p);
                Require(grade.Level>hill(p) && Math.Abs(p.magnitude-w.magnitude)<.001f,id+" rotated height");
                Require(tile.RouteExclusions.Exists(rect=>rect.Contains(w,0)) &&
                    tile.Clearances.Exists(rect=>rect.Contains(w,0)),id+" uncovered corner");
                tests++;
            }
            var b=new Batch();
            grade.Foundation(b,false);
            Require(b.Triangles>0,id+" grade skirt");
            foreach(var v in b.V)Require(v.y<=0,id+" exposed foundation");
        }
        var centre=new Grid((int)Grid.TileX(-97.156),(int)Grid.TileY(25.997));
        var east=centre.Local(25.997,-97.156+65/100120.0);
        var reserve=star.GetMethod("Reserve",BindingFlags.Public|BindingFlags.Static);
        reserve.Invoke(null,new object[]{centre,false});
        Require(!centre.RouteExclusions.Exists(rect=>rect.Contains(east,0)),"Inactive east departure");
        reserve.Invoke(null,new object[]{centre,true});
        Require(centre.RouteExclusions.Exists(rect=>rect.Contains(east,0)),"Missing east departure");
        Console.WriteLine("Starbase grade and route checks passed for "+samples+" samples, "+tests+" rotated corners and the east departure.");
    }
    static void CheckFlightLine(){
        var assembly=typeof(Grid).Assembly;
        var runways=assembly.GetType("ReCivil.Airfields",true);
        var air=Activator.CreateInstance(runways,new object[]{pluginData});
        var protect=runways.GetMethod("Protect");
        var pads=assembly.GetType("ReCivil.SpaceportScene",true).GetMethod("Protect",BindingFlags.Static|BindingFlags.NonPublic);
        var plant=typeof(Gardens).GetMethod("Plant",BindingFlags.Static|BindingFlags.NonPublic);
        int n=0,trees=0,shrubs=0;
        Action<double,double,int> audit=(lat,lon,extent)=>{
            int start=(int)Grid.TileX(lon),row=(int)Grid.TileY(lat);
            for(int y=row-extent;y<=row+extent;y++)for(int x=start-extent;x<=start+extent;x++){
                var grid=new Grid(x,y);
                Gardens.Collect(grid,true);
                if(grid.Beds==null)continue;
                protect.Invoke(air,new object[]{grid,null});
                pads.Invoke(null,new object[]{grid,null,true});
                float half=grid.Size*.5f;
                foreach(var b in grid.Beds){
                    if(b.Centre.x>=-half && b.Centre.x<half && b.Centre.y>=-half && b.Centre.y<half)n++;
                    if(grid.RouteExclusions!=null)foreach(var zone in grid.RouteExclusions)
                        Require(zone.AllowsBeds || !zone.Contains(b.Centre,b.Radius),"pavement inside garden "+grid.Id+" "+b.Centre);
                }
                var district=new District(grid);
                plant.Invoke(null,new object[]{district});
                trees+=district.Plants.Count;
                if(district.Understory!=null)shrubs+=district.Understory.Count;
            }
        };
        audit(28.59,-80.63,5);
        audit(34.73443,-120.56684,1);
        Require(n==26 && trees==5 && shrubs==n*38,"coastal planting "+n+" plots, "+trees+" trees, "+shrubs+" shrubs");
        Console.WriteLine("Coastal checks passed for "+n+" beds at Cape Canaveral, Kennedy and Vandenberg, including runway and pad exclusions.");
    }
    static void CheckForests(){
        const int x=5460,y=8328;
        var climate=new ClimateMap(Path.Combine(pluginData,"climate.rcc"));
        var access=BindingFlags.NonPublic|BindingFlags.Instance;
        object canopy=typeof(ClimateMap).GetField("TreeCover",access).GetValue(climate);
        Func<bool,bool,byte,float,District> trial=(lite,measured,biome,height)=>{
            var g=new Grid(x,y){Climate=biome,SparseHabitat=lite};
            if(measured)typeof(Grid).GetField("TreeCover",access).SetValue(g,canopy);
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=height;
            g.Clearances=new List<Grid.Clearance>{new Grid.Clearance(new Vector2(0,-1200),new Vector2(0,1200),100)};
            var d=new District(g);d.Build(new List<Feature>());
            foreach(var root in d.Plants){
                Require(Math.Abs(root.Position.x)>47 || Math.Abs(root.Position.z)>1199,"canopy in runway");
                Require(!lite || !root.Infill,"secondary trees in performance mode");
            }
            return d;
        };
        var dense=trial(false,false,1,42);
        var thin=trial(true,false,1,42);
        var actual=trial(false,true,1,42);
        foreach(var group in dense.Canopy.Groups)
            Require(group.Items.Capacity==group.Items.Count,"unused dense canopy storage");
        int interior=dense.Plants.FindAll(p=>p.Infill).Count;
        Require(dense.Plants.Count>thin.Plants.Count && thin.Plants.Count>0 && interior>1300,"sparse and full stands");
        Require(trial(false,false,1,42).Plants.Count==dense.Plants.Count,"stand repeatability");
        Require(trial(false,false,1,0).Plants.Count==0 && trial(false,false,4,90).Plants.Count==0 &&
            trial(false,false,29,700).Plants.Count==0 && trial(false,false,27,4200).Plants.Count==0,"climate exclusion");
        var key=new HashSet<Vector3>();
        int regular=0,shortRange=0;
        foreach(var group in dense.Canopy.Groups)foreach(var trunk in group.Items){
            Require(key.Add(trunk.Centre),"duplicated stem");
            var m=trunk.Local;
            Require((m.MultiplyPoint3x4(Vector3.up*6)-trunk.Centre).sqrMagnitude<1e-6f &&
                Math.Abs(m.m00*m.m22-m.m20*m.m02-m.m11*m.m11)<.00001f && m.m33==1,"trunk transform");
            if(trunk.Range<=800)shortRange++;else regular++;
        }
        Require(shortRange==interior && key.Count==dense.Plants.Count,"canopy range classification");
        // Exercise the measured branch even on installations without the optional RCT.
        // Both 75% and 90% already saturate the basic cover gate. Extra density
        // must therefore be local to the closed stand, with every old stem retained.
        Func<byte,byte,bool,float,District> Stand=(percent,zone,runway,height)=>{
            var g=new Grid(x,y){Climate=zone,Cover=new byte[65536]};
            for(int i=0;i<g.Cover.Length;i++)g.Cover[i]=10;
            for(int i=0;i<g.Heights.Length;i++)g.Heights[i]=height;
            var field=typeof(Grid).GetField("DensityWindow",access);
            object window=field.GetValue(g);
            var codes=new byte[9];
            for(int i=0;i<codes.Length;i++)codes[i]=percent;
            field.FieldType.GetField("Codes",access).SetValue(window,codes);
            field.SetValue(g,window);
            if(runway)g.Clearances=new List<Grid.Clearance>{new Grid.Clearance(new Vector2(0,-1200),new Vector2(0,1200),100)};
            var d=new District(g);d.Build(new List<Feature>());
            return d;
        };
        var canopy75=Stand(75,1,true,42);
        var canopy90=Stand(90,1,true,42);
        // A distance cut must retain cool and warm tones in the same stand.
        var palette=new List<Plant>();
        for(int i=0;i<2048;i++)palette.Add(new Plant{Position=Vector3.up*42,Size=1,Yaw=i*(360f/2048)});
        var colours=new Canopy(palette,canopy90.G.Size,canopy90.G);
        int totalTone=0,edgeTone=0,edgeCount=0,lowTone=127,highTone=-127;
        foreach(var group in colours.Groups)foreach(var tree in group.Items){
            totalTone+=tree.Tone;
            // Split between adjacent yaw steps, avoiding a rounded endpoint.
            if(tree.Range<1150+1.33f*314.9f)continue;
            edgeTone+=tree.Tone;edgeCount++;
            lowTone=Math.Min(lowTone,(int)tree.Tone);highTone=Math.Max(highTone,(int)tree.Tone);
        }
        Require(edgeCount==256 && highTone-lowTone>60 && Math.Abs(edgeTone*8-totalTone)<2*2048,
            "measured forest loses cool tones at its display limit");
        // An explicit atlas grid bypasses the wilderness density window.
        var atlasGrid=new Grid(13721,6694){Cover=new byte[65536]};
        atlasGrid.Cover[128+128*256]=10;
        var atlasColours=new Canopy(palette,atlasGrid.Size,atlasGrid);
        int atlasTotal=0,atlasEdge=0,atlasCount=0;
        foreach(var group in atlasColours.Groups)foreach(var tree in group.Items){
            atlasTotal+=tree.Tone;
            if(tree.Range<1150+1.33f*314.9f)continue;
            atlasEdge+=tree.Tone;atlasCount++;
        }
        Require(atlasCount==256 && Math.Abs(atlasEdge*8-atlasTotal)<2*2048,
            "atlas forest loses cool tones at its display limit");
        var stems=new HashSet<Vector3>();
        foreach(var p in canopy75.Plants)stems.Add(p.Position);
        int added=0;
        foreach(var p in canopy90.Plants){
            if(stems.Remove(p.Position))continue;
            Require(p.Infill && (Math.Abs(p.Position.x)>47 || Math.Abs(p.Position.z)>1199),"closed canopy over runway or new primary");
            added++;
        }
        Require(stems.Count==0 && added>0 && added<canopy75.Plants.Count/8,"closed stand density and continuity");
        // The infill gate saturates at 90%. From there on, denser natural
        // cover can change a crown or a species without relocating a tree.
        Action<byte,bool> Compare=(climateCode,runway)=>{
            var a=Stand(90,climateCode,runway,42).Plants;
            var b=Stand(100,climateCode,runway,42).Plants;
            Require(a.Count==b.Count,"extra roots in a closed stand");
            int changed=0;
            for(int i=0;i<a.Count;i++){
                var before=a[i];var after=b[i];
                Require(before.Position==after.Position && before.Yaw==after.Yaw && before.Infill==after.Infill,
                    "closed stand moved a root");
                if(before.Kind==after.Kind && before.Size==after.Size && before.Variety==after.Variety)continue;
                // The runway occupies |x| <= 50 m and |z| <= 1200 m.
                Require(!runway || Math.Abs(before.Position.x)>82 || Math.Abs(before.Position.z)>1232,
                    "measured growth crossed a flight reservation");
                Require((climateCode==1 ? before.Kind==2 && after.Kind==0 :
                    before.Infill && before.Kind==after.Kind && before.Variety==after.Variety &&
                    after.Size>before.Size && after.Size<=before.Size*1.18f),"unexpected tree change in closed forest");
                changed++;
            }
            Require(changed>0,"a reservation cleared a distant stand");
        };
        Compare(1,true);Compare(1,false);Compare(26,true);Compare(26,false);
        // Above 2 km, dense conifer crowns can still grow inside a stand.
        // A clearance must retain the original dimensions around the strip.
        var lower=Stand(90,26,true,2200).Plants;
        var higher=Stand(100,26,true,2200).Plants;
        Require(lower.Count==higher.Count,"upper stand gained roots");
        int mature=0,secondary=0;
        for(int i=0;i<lower.Count;i++){
            var a=lower[i];var b=higher[i];
            Require(a.Position==b.Position && a.Kind==b.Kind && a.Variety==b.Variety &&
                a.Yaw==b.Yaw && a.Infill==b.Infill,"upper stand moved a root");
            if(a.Size==b.Size)continue;
            Require(a.Kind==1 && b.Size>a.Size && b.Size<=a.Size*(a.Infill?1.18f:1.12f) &&
                (Math.Abs(a.Position.x)>82 || Math.Abs(a.Position.z)>1232),"upper conifer crossed its limit");
            if(a.Infill)secondary++;else mature++;
        }
        Require(mature>0 && secondary>0,"upper conifer response");
        // Rotate the grade under the same candidate field. Compare the roots
        // themselves, excluding tile-edge height clamps from the rotation test.
        Func<float,float,byte,HashSet<Vector2>> Incline=(dx,dz,cover)=>{
            var g=new Grid(12835,6851){Climate=12,Cover=new byte[65536]};
            for(int i=0;i<g.Cover.Length;i++)g.Cover[i]=10;
            var field=typeof(Grid).GetField("DensityWindow",access);
            object window=field.GetValue(g);
            var codes=new byte[9];
            for(int i=0;i<codes.Length;i++)codes[i]=cover;
            field.FieldType.GetField("Codes",access).SetValue(window,codes);
            field.SetValue(g,window);
            for(int i=0;i<g.Heights.Length;i++)
                g.Heights[i]=1700+g.Size*((i%49/48f-.5f)*dx+(i/49/48f-.5f)*dz);
            var d=new District(g);
            for(int i=0;i<d.Mask.Length;i++)d.Mask[i]=District.Forest;
            Foliage.Scatter(d);
            var roots=new HashSet<Vector2>();
            foreach(var tree in d.Plants){
                var p=tree.Position;
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))<g.Size*.5f-20)roots.Add(new Vector2(p.x,p.z));
            }
            return roots;
        };
        var axial=Incline(.57735f,0,100);
        Require(axial.Count>1000 && axial.SetEquals(Incline(.408248f,.408248f,100)) &&
            axial.SetEquals(Incline(-.408248f,.408248f,100)),"mountain stand changed with aspect");
        Require(Incline(.49f,.49f,100).Count==0 && Incline(.408248f,.408248f,50).Count==0,
            "mountain cliff or sparse override");
        Console.WriteLine("Forest rehearsal passed, mature "+regular+", infill "+interior+", sparse "+thin.Plants.Count+
            ", satellite tile "+actual.Plants.Count+".");
    }
    static void CheckGardens(){
        var plant=typeof(Gardens).GetMethod("Plant",BindingFlags.Static|BindingFlags.NonPublic);
        int groups=0,stems=0;
        Action<double,double,int,int,bool> campus=(lat,lon,expectedBeds,expectedTrees,airport)=>{
            var g=new Grid((int)Grid.TileX(lon),(int)Grid.TileY(lat));
            var masked=new Grid(g.X,g.Y);
            Gardens.Collect(masked,false);
            if(airport)Require(masked.Beds==null,"airport gardens when airfields hidden");
            masked.Distant=true;masked.Beds=null;
            Gardens.Collect(masked,true);
            Require(masked.Beds==null,"distant beds");
            int beds=0,trees=0,shrubs=0;
            // The Malpensa T2 forecourt is over 2.3 km north of T1.
            int reach=lat==TerminalLIMC.Lat?1+(int)(2350/g.Size):1;
            for(int y=g.Y-reach;y<=g.Y+reach;y++)for(int x=g.X-reach;x<=g.X+reach;x++){
                var tile=new Grid(x,y);
                Gardens.Collect(tile,true);
                if(tile.Beds==null)continue;
                float half=tile.Size*.5f;
                foreach(var b in tile.Beds)if(b.Centre.x>=-half && b.Centre.x<half && b.Centre.y>=-half && b.Centre.y<half)beds++;
                for(int k=0;k<tile.Heights.Length;k++)tile.Heights[k]=34;
                var d=new District(tile);
                plant.Invoke(null,new object[]{d});
                trees+=d.Plants.Count;
                if(d.Understory!=null)foreach(var s in d.Understory){
                    Require(s.Position.x>=-half && s.Position.x<half && s.Position.z>=-half && s.Position.z<half,"wrong bed owner");
                    Require(Math.Abs(s.Position.y-(lat==TerminalZBAA.Lat?34.30f:lat==TerminalRKSI.Lat?34.09f:33.96f))<.001 && s.Scale>0,"floating stem");
                    Require((d.Zone(new Vector2(s.Position.x,s.Position.z))&District.Block)!=0,"random scatter inside bed");
                    shrubs++;
                }
                var occupied=new District(tile);
                for(int k=0;k<occupied.Mask.Length;k++)occupied.Mask[k]=District.Verge;
                plant.Invoke(null,new object[]{occupied});
                Require(occupied.Understory==null && occupied.Plants.Count==0,"roadside spill");
                Array.Clear(occupied.Mask,0,occupied.Mask.Length);
                tile.RouteExclusions=new List<Grid.Clearance>();
                foreach(var b in tile.Beds)
                    tile.RouteExclusions.Add(new Grid.Clearance(b.Centre-Vector2.right*30,b.Centre+Vector2.right*30,50));
                plant.Invoke(null,new object[]{occupied});
                Require(occupied.Understory==null && occupied.Plants.Count==0,"planted on a deck");
            }
            Require(beds==expectedBeds && trees==expectedTrees && shrubs==38*beds,
                "plant count at "+lat+" got "+beds+" beds, "+trees+" trees and "+shrubs+" shrubs");
            groups+=beds;stems+=trees+shrubs;
        };
        campus(TerminalRJTT.Lat,TerminalRJTT.Lon,3,2,true);
        campus(TerminalRKSI.Lat,TerminalRKSI.Lon,6,0,true);
        campus(TerminalFAOR.Lat,TerminalFAOR.Lon,3,1,true);
        campus(TerminalYSSY.Lat,TerminalYSSY.Lon,3,2,true);
        campus(TerminalKLAX.Lat,TerminalKLAX.Lon,3,2,true);
        campus(TerminalSBGR.Lat,TerminalSBGR.Lon,4,0,true);
        campus(TerminalKJFK.Lat,TerminalKJFK.Lon,3,0,true);
        campus(TerminalLFPG.Lat,TerminalLFPG.Lon,3,0,true);
        campus(TerminalEHAM.Lat,TerminalEHAM.Lon,3,0,true);
        campus(TerminalOMDB.Lat,TerminalOMDB.Lon,3,2,true);
        campus(TerminalRJAA.Lat,TerminalRJAA.Lon,2,0,true);
        campus(TerminalKORD.Lat,TerminalKORD.Lon,3,0,true);
        campus(TerminalKATL.Lat,TerminalKATL.Lon,7,0,true);
        campus(TerminalEDDF.Lat,TerminalEDDF.Lon,3,0,true);
        campus(TerminalKDFW.Lat,TerminalKDFW.Lon,3,0,true);
        campus(TerminalRCTP.Lat,TerminalRCTP.Lon,6,0,true);
        campus(TerminalLEMD.Lat,TerminalLEMD.Lon,3,0,true);
        campus(TerminalKSEA.Lat,TerminalKSEA.Lon,3,2,true);
        campus(TerminalEDDM.Lat,TerminalEDDM.Lon,3,0,true);
        campus(TerminalVTBS.Lat,TerminalVTBS.Lon,6,0,true);
        campus(TerminalCYVR.Lat,TerminalCYVR.Lon,3,3,true);
        campus(TerminalLSZH.Lat,TerminalLSZH.Lon,3,0,true);
        campus(TerminalCYYZ.Lat,TerminalCYYZ.Lon,3,2,true);
        campus(TerminalOTHH.Lat,TerminalOTHH.Lon,10,10,true);
        campus(TerminalLTFM.Lat,TerminalLTFM.Lon,3,0,true);
        campus(TerminalKMIA.Lat,TerminalKMIA.Lon,3,3,true);
        campus(TerminalVABB.Lat,TerminalVABB.Lon,12,8,true);
        campus(TerminalLIRF.Lat,TerminalLIRF.Lon,3,2,true);
        campus(TerminalMMMX.Lat,TerminalMMMX.Lon,3,3,true);
        campus(TerminalZSPD.Lat,TerminalZSPD.Lon,10,9,true);
        campus(TerminalVIDP.Lat,TerminalVIDP.Lon,15,11,true);
        campus(TerminalSBGL.Lat,TerminalSBGL.Lon,3,3,true);
        campus(TerminalHECA.Lat,TerminalHECA.Lon,5,5,true);
        campus(TerminalLIMC.Lat,TerminalLIMC.Lon,4,1,true);
        campus(TerminalSAEZ.Lat,TerminalSAEZ.Lon,3,1,true);
        campus(TerminalLEBL.Lat,TerminalLEBL.Lon,4,2,true);
        campus(TerminalEKCH.Lat,TerminalEKCH.Lon,4,2,true);
        campus(TerminalFACT.Lat,TerminalFACT.Lon,7,2,true);
        campus(TerminalSCEL.Lat,TerminalSCEL.Lon,3,1,true);
        campus(TerminalNZAA.Lat,TerminalNZAA.Lon,6,2,true);
        campus(TerminalYMML.Lat,TerminalYMML.Lon,3,1,true);
        campus(TerminalWSSS.Lat,TerminalWSSS.Lon,2,2,true);
        campus(TerminalZBAA.Lat,TerminalZBAA.Lon,6,0,true);
        campus(TerminalKDEN.Lat,TerminalKDEN.Lon,2,0,true);
        campus(TerminalKSFO.Lat,TerminalKSFO.Lon,3,2,true);
        campus(TerminalEGLL.Lat,TerminalEGLL.Lon,3,3,true);
        campus(TerminalVHHH.Lat,TerminalVHHH.Lon,3,2,true);
        campus(31.199667587,121.433386767,8,3,false);
        campus(47.5574925,10.7495006,3,3,false);
        campus(29.6578,91.1170,15,15,false);
        Console.WriteLine("Landscape checks passed for "+groups+" planting beds and "+stems+" individual plants.");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Verify(){
        var boundary=typeof(Grid).Assembly.GetType("ReCivil.JapanRegion",true).GetMethod("Covers");
        Func<double,double,bool> japan=(lat,lon)=>(bool)boundary.Invoke(null,new object[]{lat,lon});
        Require(japan(35.694,139.744) && japan(34.6937,135.5023) && japan(43.0621,141.3544) &&
            japan(26.2124,127.6809) && japan(30.400813,130.977748) && japan(34.21,129.29) &&
            !japan(37.5665,126.978) && !japan(35.1796,129.0756) && !japan(43.116,131.882) &&
            !japan(25.03,121.56) && !japan(31.23,121.47) && !japan(0,0) &&
            !japan(41,134) && !japan(43.8,146.74),"Japan flight region");
        Console.WriteLine("Regional flight trigger passed mainland, islands, straits and foreign controls.");
        var baseGrid=new Grid(4522,6704);
        var type=typeof(Grid).Assembly.GetType("ReCivil.VegetationBridge+Site",true);
        var reserve=type.GetMethod("Protect");var same=type.GetMethod("Same");
        var exclude=type.GetMethod("Excludes");var set=type.GetMethod("SetDecks");
        Func<double,double,object> make=(lat,lon)=>{
            var site=Activator.CreateInstance(type);
            type.GetField("Latitude").SetValue(site,lat);
            type.GetField("Longitude").SetValue(site,lon);
            type.GetField("Radius").SetValue(site,2550f);
            return site;
        };
        object old=make(baseGrid.Lat,baseGrid.Lon);
        object moved=make(-30.95,136.5);
        var cross=Line("primary",new Vector2(-900,0),new Vector2(900,0));
        var roads=new List<Feature>{cross};
        var clip=type.GetMethod("Clip");
        Require(((List<Feature>)clip.Invoke(old,new object[]{baseGrid,roads})).Count==0,"fallback");
        Require(ReferenceEquals(clip.Invoke(moved,new object[]{baseGrid,roads}),roads),"old location retained");
        Require(!(bool)same.Invoke(old,new[]{moved}),"relocation");
        Require((bool)same.Invoke(make(0,179.999999),new[]{make(0,-179.999999)}),"date line");
        int count=0;
        for(int i=0;i<72;i++){
            double theta=i*Math.PI/36;
            var axis=new Vector2((float)Math.Cos(theta),(float)Math.Sin(theta));
            var side=new Vector2(axis.y,-axis.x);
            var grid=new Grid(baseGrid.X,baseGrid.Y);
            var adjacent=new Grid(grid.X+1,grid.Y);
            var zone=make(grid.Lat,grid.Lon);
            Grid.Clearance deck=new Grid.Clearance(-axis*1280,axis*1280,74);
            Grid.Clearance pad=new Grid.Clearance(axis*310+side*540,axis*410+side*540,110);
            set.Invoke(zone,new object[]{deck,pad});
            reserve.Invoke(zone,new object[]{grid});
            reserve.Invoke(zone,new object[]{adjacent});
            Require(grid.RouteExclusions.Count==2,"missing zones");
            if(i==0)Require(adjacent.RouteExclusions!=null,"missing adjacent threshold");
            Require(!(bool)same.Invoke(zone,new[]{old}),"measurement ignored");
            Func<Vector2,float,bool> plant=(p,r)=>(bool)exclude.Invoke(zone,new object[]{Vector3.zero,new Vector3(p.x,1,p.y),r});
            Require(plant(side*96,12) && plant(pad.Centre,1) && !plant(side*150,3),"canopy overhang or excess cut");
            Require(!plant(axis*1430,9),"runway end too long");
            var unrelated=Line("minor",side*215,side*216+axis*200);
            var through=Line("motorway",-side*700,side*700);
            var doubleCut=Line("service",axis*360-side*300,axis*360+side*910);
            var touch=Line("trunk",side*101-axis*230,side*101+axis*230);
            var inside=Line("path",-axis*210,Vector2.zero,axis*300);
            var bent=Line("minor",side*220,side*200,axis*2,axis*3,-side*200,-side*220);
            var parcel=new Feature{Layer="building"};
            var source=new List<Feature>{unrelated,through,doubleCut,touch,inside,bent,parcel};
            var result=PlacedSite.ClearRoads(grid,source);
            Require(source[1].Paths[0].Count==2 && source[1].Paths.Count==1,"input mutated");
            Require(result.Count==5 && result[0]==unrelated && result[4]==parcel,"wrong surviving paths at "+i);
            Require(result[1].Paths.Count==2 && result[2].Paths.Count==3 && result[3].Paths.Count==2,"fragments rejoined");
            Require(result[1].Level==2 && result[1].Oneway==-1 && result[1].Bridge=="bridge","road flags");
            foreach(var item in result)foreach(var path in item.Paths)for(int j=1;j<path.Count;j++)
                foreach(var box in grid.RouteExclusions){
                    float low,high;
                    Require(!box.Cut(path[j-1],path[j],15,out low,out high),"road inside reserve");
                    count++;
                }
        }
        Console.WriteLine("KSC ground clearance passed at 72 headings. Checked "+count+" segment pairs, switching, canopy reach and neighboring tiles.");
    }
}
