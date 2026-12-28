using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReCivil;
using UnityEngine;

static class TerminalChecks {
    const string Folder="GameData/ReCivil/PluginData";
    internal static string[] Hubs(){
        string[] rows=File.ReadAllLines("Checks/airport-priorities.tsv").Skip(1).ToArray();
        var sets=rows.Select(row=>row.Split('\t')).GroupBy(row=>row[0]).ToDictionary(x=>x.Key,x=>x.Count());
        Require(sets.Count==6 && sets["Asia"]==14 && sets["North America"]==12 && sets["Europe"]==12 &&
            sets["South America"]==4 && sets["Africa"]==3 && sets["Oceania"]==3,"Review regions");
        return rows.Select(row=>row.Split('\t')[1]).ToArray();
    }
    static void Require(bool ok,string message){
        if(!ok)throw new InvalidDataException(message);
    }
    static void Inspect(string code,Batch art,bool near){
        Require(art.Triangles>0,"Empty terminal mesh "+code+" "+near+" "+art.Triangles);
        for(int j=0;j<art.V.Count;j++){
            var p=art.V[j];
            if(!(Math.Abs(p.y)<300 && p.sqrMagnitude<14000*14000 && Math.Abs(art.Normals[j].sqrMagnitude-1)<.004f))
                throw new Exception(code+" "+near+" invalid vertex or normal "+j+" ("+p.x+","+p.y+","+p.z+")");
        }
        for(int k=0;k<art.Triangles*3;k+=3){
            int a=art.Index(k),b=art.Index(k+1),c=art.Index(k+2);
            var normal=Vector3.Cross(art.V[b]-art.V[a],art.V[c]-art.V[a]);
            if(normal.sqrMagnitude<1e-11f || Vector3.Dot(normal,art.Normals[a])<=0 ||
               Vector3.Dot(normal,art.Normals[b])<=0 || Vector3.Dot(normal,art.Normals[c])<=0)
                throw new Exception(code+" "+near+" bad triangle "+k/3+" vertex "+a);
        }
    }
    // Conservative triangle bounds in the local terminal grid. Each test
    // sweeps a four-metre vehicle corridor for the length of the covered curb.
    static void HongKongCurb(){
        foreach(bool near in new[]{false,true}){
            var b=new Batch();
            TerminalVHHH.Build(b,Vector3.zero,-.33528216f,near);
            void Lane(float x0,float x1,float z0,float z1,float y){
                var low=new Vector3(Math.Min(x0,x1)-2,y,z0);
                var high=new Vector3(Math.Max(x0,x1)+2,y+4.72f,z1);
                for(int i=0;i<b.Triangles*3;i+=3){
                    var a=b.V[b.Index(i)];var u=b.V[b.Index(i+1)];var v=b.V[b.Index(i+2)];
                    var min=Vector3.Min(a,Vector3.Min(u,v));var max=Vector3.Max(a,Vector3.Max(u,v));
                    if(max.x<=low.x || min.x>=high.x || max.y<=low.y || min.y>=high.y || max.z<=low.z || min.z>=high.z)continue;
                    throw new InvalidDataException("Hong Kong obstruction at "+x0+" height "+y+" triangle "+i/3+
                        " bounds "+min.x+","+min.y+","+min.z+" to "+max.x+","+max.y+","+max.z);
                }
            }
            Lane(688.0f,691.75f,-242,205,.12f);
            Lane(677.31f,681.2f,-242,205,16.67f);
            Lane(690.25f,695.1f,-242,205,16.67f);
        }
    }
    static void FloorChecks(){
        var corners=new List<Vector2>();
        var index=new List<int>();
        Action<int,int,int,int> rect=(x,z,width,length)=>{
            int first=corners.Count;
            corners.Add(new Vector2(x,z));corners.Add(new Vector2(x+width,z));
            corners.Add(new Vector2(x,z+length));corners.Add(new Vector2(x+width,z+length));
            foreach(int a in new[]{0,1,2,3,1,2})index.Add(first+a);
        };
        rect(-50,-40,30,80);rect(20,-40,30,80);
        rect(-20,-40,40,20);rect(-20,20,40,20);
        var hall=new RoadFloor(Vector2.zero,corners.ToArray(),index.ToArray());
        var floors=new List<RoadFloor>{hall,hall};
        Func<float,float,float,List<Vector2>> road=(a,b,z)=>new List<Vector2>{new Vector2(a,z),new Vector2(b,z)};
        var bypass=road(-80,80,-41);
        var court=road(-15,15,5);
        var roads=new List<List<Vector2>>{bypass,court,road(-80,80,0),road(-48,-25,0),road(80,-80,0)};
        var paths=RoadFloor.Trim(roads,floors,2);
        Require(paths.Count==8 && paths[0]==bypass && paths[1]==court,"Roads beside and inside the court");
        int i=2;
        foreach(int sign in new[]{1,-1}){
            foreach(var span in new[]{new[]{-80,-52},new[]{-18,18},new[]{52,80}}){
                var path=paths[i++];
                Require(path.Count==2 && Math.Abs(path[0].x-sign*span[0])<.0001 &&
                    Math.Abs(path[1].x-sign*span[1])<.0001,"Floor interval order or overlapping masks");
            }
        }
        var multi=road(-80,-62,0);multi.Add(new Vector2(-32,0));multi.Add(new Vector2(-10,0));
        multi.Add(new Vector2(0,0));multi.Add(new Vector2(40,0));multi.Add(new Vector2(90,0));
        var cut=RoadFloor.Trim(new List<List<Vector2>>{multi},floors,0);
        Require(cut.Count==3 && cut[0].Count==3 && cut[1].Count==4 && cut[2].Count==2,"Mid-path cut");
        var clear=new List<List<Vector2>>{court,bypass};
        Require(ReferenceEquals(clear,RoadFloor.Trim(clear,floors,5)),"Clear roads were copied");
    }

    static int SiteFloors(TerminalAtlas atlas,TerminalAtlas.Site site){
        var floors=new List<RoadFloor>();
        atlas.Floors(site.Field,Vector2.zero,Vector2.one*20000,floors);
        Require(floors.Count==site.Buildings.Count(p=>p.Kind!='B'),"Bridge blocked a surface road");
        foreach(var part in site.Buildings){
            if(part.Kind=='B')continue;
            // Go through an interior sample in the largest source triangle.
            int best=-1;
            float area=0;
            var ix=part.Roof;
            var p=part.Points;
            for(int j=0;j<ix.Length;j+=3){
                var u=p[ix[j+1]]-p[ix[j]];
                var v=p[ix[j+2]]-p[ix[j]];
                float a=Math.Abs(u.x*v.y-u.y*v.x);
                if(a>area){best=j;area=a;}
            }
            Require(best>=0,"Floor area");
            var center=(p[ix[best]]+p[ix[best+1]]+p[ix[best+2]])/3;
            var line=new List<Vector2>{center-Vector2.right*120,center+Vector2.right*120};
            var paths=RoadFloor.Trim(new List<List<Vector2>>{line},floors,.1f);
            foreach(var path in paths)
                Require(path[0].x>center.x || path[path.Count-1].x<center.x,"Road inside "+part.Id);
        }
        void RoadAt(Vector2 a,Vector2 b,bool open){
            var probe=new List<List<Vector2>>{new List<Vector2>{a,b}};
            var clipped=RoadFloor.Trim(probe,floors,.1f);
            Require(open?ReferenceEquals(clipped,probe):clipped.Count==0,"Curb under "+site.Field.Code+" canopy");
        }
        if(site.Field.Code=="ZSPD"){
            Vector2 Local(float x,float z)=>new Vector2(.95120304f*x-.30856568f*z,.30856568f*x+.95120304f*z);
            RoadAt(Local(-238,-175),Local(-238,175),true);
            RoadAt(Local(-218,-175),Local(-218,175),true);
            RoadAt(Local(-110,-72),Local(-110,86),false);
            RoadAt(Local(35,305),Local(35,461),false);
        }
        if(site.Field.Code=="LEBL"){
            Vector2 Local(float x,float z)=>new Vector2(.90981905f*(x+108)-.41500518f*(z-65),
                .41500518f*(x+108)+.90981905f*(z-65));
            RoadAt(Local(-221,-50),Local(-221,180),true);
            RoadAt(Local(-165,-50),Local(-165,180),false);
            RoadAt(Local(-97,-137),Local(-97,-88),true);
            RoadAt(Local(-97,221),Local(-97,252),true);
            // Two service ways entering the third finger and one bay of the second.
            RoadAt(Local(958.7f,1312.9f),Local(958.9f,1312.9f),false);
            RoadAt(Local(961.7f,1318.2f),Local(961.9f,1318.2f),false);
            RoadAt(Local(687.6f,1257.3f),Local(687.8f,1257.3f),false);
            RoadAt(Local(738,1257.3f),Local(741,1257.3f),true);
            for(int i=0;i<5;i++){
                TerminalLEBL.WidePath(i,true,out var a,out var b);
                TerminalLEBL.WidePath(i,false,out var c,out var d);
                for(int k=0;k<=64;k++){
                    Vector3 p=Vector3.Lerp(a,b,k/64f);
                    float t=Mathf.Clamp01(Vector3.Dot(p-c,d-c)/(d-c).sqrMagnitude);
                    Require((p-Vector3.Lerp(c,d,t)).sqrMagnitude>7*7,"T1 crossing sleeves");
                }
            }
            Require(TerminalLEBL.Covers(0,0),"Missing T1");
            foreach(var grade in site.Field.Outlying)
                Require(TerminalLEBL.Covers(grade.Centre.x,grade.Centre.y),"Missing outpost "+grade.Id);
        }
        if(site.Field.Code=="YMML"){
            Require(site.Field.Outlying.Length==2 && TerminalYMML.Covers(-1589,18) && TerminalYMML.Covers(573,-2169),
                "Melbourne tower and Jet Base");
            Require(!TerminalYMML.Covers(-525,-171) && !TerminalYMML.Covers(31,867),"Melbourne apron clearance");
        }
        if(site.Field.Code=="NZAA"){
            Require(site.Field.Outlying.Length==1 && TerminalNZAA.Covers(716.3f,-118.76f),"Auckland domestic terminal");
            Require(TerminalNZAA.ExtraMasks.Length==16*5 && !TerminalNZAA.Covers(-17.51f,153.24f),"Auckland plaza clearance");
        }
        if(site.Field.Code=="SCEL"){
            Require(site.Field.Outlying.Length==1 && TerminalSCEL.Covers(-40.46f,1029.99f),"Santiago control tower");
            Require(!TerminalSCEL.Covers(-174.91f,224.15f) && !TerminalSCEL.Covers(-53.58f,285.97f)
                && !TerminalSCEL.Covers(39.2f,325.43f),"Santiago landscaped grounds");
        }
        if(site.Field.Code=="EKCH"){
            Require(TerminalEKCH.Covers(-108.76f,6.40f) && TerminalEKCH.Covers(-682.92f,52.33f)
                && TerminalEKCH.Covers(-365.31f,-186.93f) && TerminalEKCH.Covers(315.47f,-214.74f),
                "Kastrup concourses");
            Require(TerminalEKCH.Covers(-1339.598f,-811.172f) && TerminalEKCH.Covers(420.407f,-1874.477f),
                "Kastrup historic terminal and south tower");
            Require(!TerminalEKCH.Covers(100,300) && !TerminalEKCH.Covers(-216,-472),"Kastrup open areas");
        }
        if(site.Field.Code=="VABB"){
            RoadAt(new Vector2(-64,293),new Vector2(218,293),true);
            RoadAt(new Vector2(-27,202),new Vector2(135,202),false);
        }
        return floors.Count;
    }
    // A sampling point can sit in the middle of a broad, unbroken roof,
    // tens of metres from the nearest vertex. Test the actual face too.
    static bool MovedRoof(Batch before,Batch after,Vector2 centre,float lift){
        for(int i=0;i<before.Triangles*3;i+=3){
            int ia=before.Index(i),ib=before.Index(i+1),ic=before.Index(i+2);
            var a=before.V[ia];var b=before.V[ib];var c=before.V[ic];
            if(before.Normals[ia].y<.25f)continue;
            double Side(Vector3 u,Vector3 v)=>(v.x-u.x)*(double)(centre.y-u.z)-(v.z-u.z)*(double)(centre.x-u.x);
            if(Side(a,b)>0 || Side(b,c)>0 || Side(c,a)>0)continue;
            if(Math.Abs(after.V[ia].y-a.y-lift)<.001 && Math.Abs(after.V[ib].y-b.y-lift)<.001 &&
                Math.Abs(after.V[ic].y-c.y-lift)<.001)return true;
        }
        return false;
    }
    static bool NearOther(TerminalAtlas.Entry e,string id,Vector2 p){
        foreach(var s in e.Outlying)if(s.Id!=id && (p-s.Centre).sqrMagnitude<25*25)return true;
        return false;
    }
    static void RemoteGrades(){
        var e=new TerminalAtlas.Entry{Lat=15,Lon=179.99,Code="TEST",
            Zones=Array.Empty<TerminalAtlas.Envelope>(),
            Outlying=new[]{
                new TerminalAtlas.Datum("inner",new Vector2(2060,0)),
                new TerminalAtlas.Datum("outer",new Vector2(-900,-1230))
            }};
        var data=new TerminalAtlas.Site{Field=e,Buildings=new[]{
            new TerminalAtlas.Footprint{Id="inner"},new TerminalAtlas.Footprint{Id="outer"}
        }};
        var grades=new TerminalGrade(data);
        int sampled=0;
        Func<double,double,double> terrain=(lat,lon)=>{
            sampled++;
            if(lon<0)return 94;
            return lat<15?31:50;
        };
        Require(!grades.Advance(1,6371010,terrain) && sampled==1,"Unexpected terrain work");
        Require(!grades.Advance(1,6371010,terrain) && sampled==2,"Skipped second remote hall");
        Require(grades.Advance(1,6371010,terrain) && sampled==3,"Repeated remote terrain probe");
        Require(grades.Offset("inner")>43 && grades.Offset("outer")<-19,"Remote grades leaked across aprons");
        foreach(var site in e.Outlying){
            double lat=e.Lat+site.Centre.y/111195.0;
            double lon=Runway.Delta(e.Lon+site.Centre.x/(111195*Math.Cos(e.Lat*Math.PI/180)));
            Require(e.Distance2(lat,lon)<.01,"Outlying approach across the antimeridian");
        }
    }
    static void GroundCheck(){
        var entry=new TerminalAtlas.Entry{Lat=15,Lon=179.99,Code="TEST"};
        entry.Zones=new[]{
            new TerminalAtlas.Envelope{Lat=entry.Lat,Lon=entry.Lon},
            new TerminalAtlas.Envelope{Lat=entry.Lat,Lon=-179.98},
            new TerminalAtlas.Envelope{Lat=entry.Lat,Lon=-179.9799}
        };
        var grade=new TerminalGrade(new TerminalAtlas.Site{
            Field=entry,Buildings=new[]{
                new TerminalAtlas.Footprint{Id="a",Kind='T'},
                new TerminalAtlas.Footprint{Id="b",Kind='P'},
                new TerminalAtlas.Footprint{Id="c",Kind='B'}
            }
        });
        Require(grade.Count==2,"Co-located ground groups");
        Require(!grade.Advance(1,6371010,(lat,lon)=>17),"Frame allowance ignored");
        Require(grade.Advance(1,6371010,(lat,lon)=>lon<0?29:17),"Second group not sampled");
        Require(grade.Advance(1,6371010,(lat,lon)=>{throw new Exception("LOD reprobe");}),"Level cache");
        float dy=grade.Offset("b");
        Require(grade.Offset("a")==0 && dy==grade.Offset("c") && dy>11.17f && dy<11.20f,"Curvature or bridge height");
        var vertices=new Batch();
        vertices.V.Add(new Vector3(1,13,2));vertices.V.Add(new Vector3(2,9,1));vertices.V.Add(new Vector3(2,14,3));
        grade.Align(vertices,1,"c");
        Require(vertices.V[0].y==13 && Math.Abs(vertices.V[2].y-vertices.V[1].y-5)<.0001,"Rigid group deformation");
    }
    internal static void Check(List<Runway> catalog){
        GroundCheck(); HongKongCurb(); RemoteGrades(); FloorChecks(); DenseTerminalCheck.Run(); int floorCount=0;
        var atlas=new TerminalAtlas(Folder);
        var all=new HashSet<string>(catalog.Select(r=>r.Code));
        var priority=Hubs();
        Require(priority.Length==48 && priority.Distinct().Count()==48 && priority.All(atlas.Fields.ContainsKey),"Priority airports");
        var expected=new Dictionary<string,int[]>{
            {"YMML",new[]{11,24}},
            {"NZAA",new[]{3,28}},
            {"SCEL",new[]{10,65}},
            {"FACT",new[]{1,10}},
            {"EKCH",new[]{10,8}},
            {"LEBL",new[]{4,0}},
            {"SAEZ",new[]{10,24}},
            {"LIMC",new[]{2,10}},
            {"HECA",new[]{9,48}},
            {"SBGL",new[]{3,81}},
            {"VIDP",new[]{4,106}},
            {"MMMX",new[]{3,67}},
            {"LIRF",new[]{14,0}},
            {"VABB",new[]{2,61}},
            {"KMIA",new[]{8,141}},
            {"LTFM",new[]{2,1}},
            {"OTHH",new[]{7,0}},
            {"CYYZ",new[]{4,111}},
            {"LSZH",new[]{19,0}},
            {"CYVR",new[]{3,71}},
            {"VTBS",new[]{2,0}},
            {"EDDM",new[]{6,0}},
            {"KSEA",new[]{11,142}},
            {"LEMD",new[]{3,0}},
            {"RCTP",new[]{7,72}},
            {"KDFW",new[]{10,172}},
            {"EDDF",new[]{19,0}},
            {"KATL",new[]{14,199}},
            {"KORD",new[]{18,210}},
            {"RJAA",new[]{5,0}},
            {"OMDB",new[]{6,160}},
            {"EHAM",new[]{26,0}},
            {"LFPG",new[]{13,29}},
            {"KJFK",new[]{4,0}},
            {"SBGR",new[]{2,52}},
            {"FAOR",new[]{1,40}},
            {"KLAX",new[]{4,0}},
            {"YSSY",new[]{3,0}},
            {"RKSI",new[]{6,62}},
            {"RJTT",new[]{4,96}},
            {"KDEN",new[]{6,0}},
            {"ZBAA",new[]{3,128}},
            {"WSSS",new[]{1,18}},
            {"KSFO",new[]{3,0}},{"ZBAD",new[]{1,24}},{"EGLL",new[]{4,0}},
            {"ZSPD",new[]{4,0}},{"VHHH",new[]{59,92}}
        };
        Require(new HashSet<string>(priority).SetEquals(expected.Keys),"All 48 priority terminals must have a model");
        int buildings=0,paths=0,holes=0,peak=0,coarse=0,drawn=0;
        long nearTotal=0,farTotal=0;
        var problems=new List<string>();
        foreach(var e in atlas.Fields.Values){
            try {
                Require(all.Contains(e.Code),"No matching airport");
                var data=atlas.Read(e);
                floorCount+=SiteFloors(atlas,data);
                int replaced=data.Buildings.Count(p=>TerminalMesh.Replaced(e.Code,p));
                int removed=data.Bridges.Count(p=>TerminalMesh.Replaced(e.Code,p));
                if(expected.TryGetValue(e.Code,out var x))
                    Require(x[0]==replaced && x[1]==removed,"Part substitution "+e.Code+" "+replaced+"/"+removed);
                else Require(replaced==0 && removed==0,"Unexpected substitution "+e.Code);
                buildings+=data.Buildings.Length;paths+=data.Bridges.Length;
                holes+=data.Buildings.Sum(p=>p.Ends.Length-1);
                Require(e.Distance2(e.Lat,e.Lon)==0,"Anchor visibility");
                foreach(var z in e.Zones)Require(e.Distance2(z.Lat,z.Lon)<500*500,"Terminal visibility");
                foreach(var b in data.Bridges)Require(data.Buildings.Any(p=>p.Id==b.Owner),"Disconnected bridge ID");
                var grade=new TerminalGrade(data);
                int samples=0;
                while(!grade.Advance(3,6371010,(lat,lon)=>{samples++;return 40+Math.Sin(lon*80)*3;}))
                    Require(samples<=grade.Count && samples%3==0,"Terrain probes");
                Require(samples==grade.Count && samples<=data.Buildings.Length+1+e.Outlying.Length,"Unexpected terrain samples");
                foreach(var part in data.Buildings)if(TerminalMesh.Replaced(e.Code,part) && !e.Outlying.Any(d=>d.Id==part.Id))
                    Require(grade.Offset(part.Id)==0,"Bespoke terminal datum");
                foreach(var outpost in e.Outlying){
                    double lat=e.Lat+outpost.Centre.y/111195.0;
                    double lon=e.Lon+outpost.Centre.x/(111195*Math.Cos(e.Lat*Math.PI/180));
                    Require(e.Distance2(lat,lon)<.01,"Outlying approach at "+e.Code);
                    Require(TerminalMesh.Plot(e.Code)(outpost.Centre.x,outpost.Centre.y),"Missing outlying mask "+e.Code);
                    var challenge=new TerminalGrade(data);
                    while(!challenge.Advance(2,6371010,(a,b)=>Math.Abs(a-lat)<1e-6 && Math.Abs(b-lon)<1e-6?64:42)){}
                    float lift=challenge.Offset(outpost.Id);
                    Require(Math.Abs(lift-(22-outpost.Centre.sqrMagnitude/12742148.0))<.001,"Outlying ground offset "+e.Code);
                    // Compare against the same spherical world. Other distant
                    // buildings already sit below the tangent plane on level ground.
                    var baseline=new TerminalGrade(data);
                    while(!baseline.Advance(2,6371010,(a,b)=>42)){}
                    lift-=baseline.Offset(outpost.Id);
                    Require(Math.Abs(lift-22)<.001,"Remote grade difference "+e.Code);
                    var control=TerminalMesh.Build(data,false,baseline);
                    var corrected=TerminalMesh.Build(data,false,challenge);
                    Require(control.V.Count==corrected.V.Count,"Terrain changes topology");
                    int remote=0,local=0,moved=0;
                    for(int i=0;i<control.V.Count;i++){
                        var p=control.V[i];var q=new Vector2(p.x,p.z);
                        float d=corrected.V[i].y-p.y;
                        if(Math.Abs(d-lift)<.001)moved++;
                        else Require(Math.Abs(d)<.001,"Nonrigid terrain correction "+e.Code);
                        if((q-outpost.Centre).sqrMagnitude<25*25){
                            Require(Math.Abs(d-lift)<.001,"Floating detached element "+e.Code);
                            remote++;
                        }else if(q.sqrMagnitude<130*130 || NearOther(e,outpost.Id,q)){
                            Require(Math.Abs(d)<.01,"Terminal moves with distant tower "+e.Code);
                            local++;
                        }
                    }
                    Require(moved>15 && local>15 && (remote>15 || MovedRoof(control,corrected,outpost.Centre,lift)),
                        "Detached building coverage "+e.Code+" "+outpost.Id+" close "+remote+" moved "+moved+" other "+local);
                }
                var near=TerminalMesh.Build(data,true,grade);
                var far=TerminalMesh.Build(data,false,grade);
                Inspect(e.Code,near,true);Inspect(e.Code,far,false);
                Require(near.Triangles>=far.Triangles,"Inverted LOD");
                peak=Math.Max(peak,near.Triangles);coarse=Math.Max(coarse,far.Triangles);
                nearTotal+=near.Triangles;farTotal+=far.Triangles;
                if(expected.ContainsKey(e.Code))Console.WriteLine(e.Code+" complete terminal meshes "+near.Triangles+"/"+far.Triangles+
                    " survey rows replaced "+replaced+" bridge ways replaced "+removed);
                drawn++;
            }catch(Exception ex){problems.Add(e.Code+" "+ex.Message);}
        }
        foreach(var line in problems.Take(12))Console.Error.WriteLine(line);
        Require(problems.Count==0,"Survey failures "+problems.Count);
        Require(drawn==2605 && buildings==5382 && paths==12466 && holes==483,"Survey inventory mismatch");
        Console.WriteLine("Verified "+floorCount+" terminal interiors with crossing roads, open courts and overhead bridges");
        Console.WriteLine("Checked "+drawn+" airports, "+buildings+" footprints, "+holes+" holes and "+paths+
            " jet bridge paths. Near and distant peaks "+peak+"/"+coarse+" aggregate "+nearTotal+"/"+farTotal);
    }
}
