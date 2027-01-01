using System;
using System.Linq;
using ReCivil;

static class Program {
    // Project back onto the collider's midpoint normal using a dot product
    // independent of the great-circle distance used by Runway.DeckAltitude.
    static double CheckDeck(Runway r,double lat,double lon){
        const double radius=6371010,datum=1640.24,rad=Math.PI/180;
        double deck=r.DeckAltitude(radius,datum,lat,lon);
        double dot=Math.Sin(r.Lat*rad)*Math.Sin(lat*rad)
                  +Math.Cos(r.Lat*rad)*Math.Cos(lat*rad)*Math.Cos((lon-r.Lon)*rad);
        if(!(Math.Abs((radius+deck)*dot-(radius+datum))<1e-6))
            throw new Exception("Runway deck projection failed: "+r.Code+" "+r.Low);
        return deck-datum;
    }
    // Keep the original envelope for every generic airport. At Pudong the
    // simulated departure pad and the surveyed building are disjoint.
    static bool Outside(UnityEngine.Vector3 p,string code,bool southbound){
        if(code!="ZSPD")return p.x>322 || (p.y>3 && (p.x<140 || Math.Abs(p.z)>225));
        if(p.y<=3 && Math.Abs(p.x)<=235.1f)return false;
        float x=(southbound?-p.x:p.x)-686.6f;
        float z=(southbound?-p.z:p.z)-609.75f;
        bool gallery=x>=-192 && x<=35 && Math.Abs(z)<=709;
        bool main=x>=35 && x<=250 && Math.Abs(z)<=208;
        bool returnGates=x>=35 && x<=130 && Math.Abs(z)>=374 && Math.Abs(z)<=708;
        return p.y < -3.1f || p.y>38 || !(gallery || main || returnGates);
    }
    static void CheckPudong(bool detail){
        var model=new Batch();var reverse=new Batch();
        AirfieldArt.Build(model,4000,60,"35R","17L",true,true,detail,"ZSPD",235,115,true);
        AirfieldArt.Build(reverse,4000,60,"17L","35R",true,true,detail,"ZSPD",115,235,true);
        if(model.Triangles<=0 ||
           model.V.Any(p=>Outside(p,"ZSPD",false)) || reverse.V.Any(p=>Outside(p,"ZSPD",true)))
            throw new Exception("Pudong envelope or LOD");
        var forward=model.V.Where(p=>p.x>490).ToArray();
        var back=reverse.V.Where(p=>p.x< -490).ToArray();
        if(forward.Length!=back.Length)throw new Exception("Pudong orientation count");
        for(int i=0;i<forward.Length;i++){
            var a=forward[i];var b=back[i];
            if(Math.Abs(a.x+b.x)>.002f || Math.Abs(a.z+b.z)>.002f || a.y!=b.y)
                throw new Exception("Pudong moved with simulated side");
        }
        foreach(float z in new[]{-1765f,1885f})
            if(!model.V.Any(p=>Math.Abs(p.z-z)<1.06f && Math.Abs(p.y-.055f)<.001f))
                throw new Exception("Pudong displaced threshold");
        var foot=forward.Where(p=>p.y==-3).ToList();
        void Plan(float left,float right,float length){
            var building=foot.Where(p=>p.x>left-.01f && p.x<right+.01f).ToArray();
            if(building.Length==0 || Math.Abs(building.Min(p=>p.x)-left)>.01f ||
               Math.Abs(building.Max(p=>p.x)-right)>.01f ||
               Math.Abs(building.Min(p=>p.z)-(609.75f-length/2))>.01f ||
               Math.Abs(building.Max(p=>p.z)-(609.75f+length/2))>.01f)
                throw new Exception("Pudong footprint "+length);
        }
        Plan(668.1f,705.1f,1374);
        Plan(749.6f,877.6f,402);
        void Bearing(float x,float height){
            if(!forward.Any(p=>Math.Abs(p.x-(686.6f+x))<.01f && Math.Abs(p.y-height)<.01f))
                throw new Exception("Pudong roof support "+x);
        }
        Bearing(-29,27.5f);Bearing(25.3f,19.6f);Bearing(56,27.3f);Bearing(100.4f,19.7f);
        Bearing(111.4f,19.7f);Bearing(194,35.4f);Bearing(194,18.6f);Bearing(243.3f,28.2f);
        // Only the two elevated bridge decks cross the 19 m open strip
        // between the gallery and hall eaves. Reject any triangle intruding
        // into the centre of the court or the space underneath either link.
        int links=0;
        for(int i=0;i<model.Triangles*3;i+=3){
            var a=model.V[model.Index(i)];var b=model.V[model.Index(i+1)];var c=model.V[model.Index(i+2)];
            if(Math.Max(a.x,Math.Max(b.x,c.x))<=718.6f || Math.Min(a.x,Math.Min(b.x,c.x))>=737.6f)continue;
            float low=Math.Min(a.z,Math.Min(b.z,c.z))-609.75f;
            float high=Math.Max(a.z,Math.Max(b.z,c.z))-609.75f;
            if(low>220 || high< -220)continue;
            if(Math.Min(a.y,Math.Min(b.y,c.y))<5.39f ||
               !((low>=144 && high<=198) || (low>=-198 && high<=-144)))
                throw new Exception("Pudong courtyard obstructed");
            if(a.y==5.4f && b.y==5.4f && c.y==5.4f && high-low==54)
                links|=low>0?1:2;
        }
        if(links!=3)throw new Exception("Missing 54 m Pudong link");
        var pivots=model.V.Where((p,i)=>model.Tint(i)==0x547588 && p.y==4.25f)
                          .Select(p=>p.z).Distinct().ToList();
        if(pivots.Count!=28*2)throw new Exception("Pudong gate count");
    }
    static void CheckPudongPlacement(System.Collections.Generic.List<Runway> strips){
        var field=strips.Where(r=>r.Code=="ZSPD").ToArray();
        var rwy=field.Single(r=>r.Primary);
        const double rad=Math.PI/180;
        double h=rwy.Bearing(true)*rad;
        double lat=rwy.Lat+(609.75*Math.Cos(h)-686.6*Math.Sin(h))/111195;
        double lon=rwy.Lon+(609.75*Math.Sin(h)+686.6*Math.Cos(h))/(111195*Math.Cos(rwy.Lat*rad));
        if(rwy.Low!="17L" || rwy.High!="35R" ||
           Coordinates.Distance(lat,lon,31.1512721,121.7973889,6371010)>1)
            throw new Exception("Recheck Pudong survey against the primary runway");
        // Project the entire terminal rectangle onto each runway normal.
        // All triangles lie on the same side of each protected strip.
        double margin=double.MaxValue;
        foreach(var strip in field){
            double n=(rwy.Lat-strip.Lat)*111195;
            double e=(rwy.Lon-strip.Lon)*111195*Math.Cos(rwy.Lat*rad);
            double a=strip.Heading*rad;
            double proj=e*Math.Cos(a)-n*Math.Sin(a);
            double cx=Math.Cos(h-a),cz=Math.Sin(h-a);
            double centre=proj+715.5*cx+609.75*cz;
            double radius=220.5*Math.Abs(cx)+709*Math.Abs(cz);
            margin=Math.Min(margin,Math.Abs(centre)-radius-strip.Width*.5);
        }
        if(!(margin>450))throw new Exception("Pudong runway clearance "+margin);
        Console.WriteLine("Pudong T1 full envelope clears all "+field.Length+" strips by "+margin.ToString("0.0")+" m or more");
    }

    static void CheckSupport(System.Collections.Generic.List<Runway> strips){
        var vg=strips.Single(r=>r.Code=="KVBG");
        foreach(double gap in new[]{-40.0,0,39.63,140.0}){
            var y=Enumerable.Range(0,13).Select(i=>145+gap*i/12+(i==7?1:0)).ToArray();
            var grade=vg.Fit(6371010,y);
            if(Math.Abs(grade.Slope)>.02 || Math.Sign(gap)!=Math.Sign(grade.Slope))
                throw new Exception("Runway gradient sign or limit");
            for(int i=0;i<=12;i++){
                vg.At(i/12d,out var lat,out var lon);
                double top=vg.DeckAltitude(6371010,grade,lat,lon);
                if(top<y[i]+.239 || (Math.Abs(gap)<50 && top>y[i]+2.4))
                    throw new Exception("Runway profile intersects terrain");
            }
        }
        var slf=strips.Single(r=>r.Code=="KTTS");
        if(slf.Low!="15" || slf.High!="33" || Math.Abs(slf.Length-4572)>12 || Math.Abs(slf.Width-91.44)>.06)
            throw new Exception("Shuttle runway survey");
        double h=slf.ApronSpawn(1,out var a,out var b);
        if(Math.Abs(h-(slf.Heading+90)%360)>.001 || Math.Abs(slf.Range2(a,b)-(358*358+2166*2166))>.1)
            throw new Exception("Shuttle apron bearing or position");
        for(int i=0;i<ShuttleLanding.TaxiCount;i++){
            ShuttleLanding.TaxiPart(i,(float)slf.Length,slf.Width,out var c,out var size,out var yaw);
            if(!(size.x>0 && size.z>0 && Math.Abs(c.y+.5*size.y)<.0001 && Math.Abs(yaw)<=360))
                throw new Exception("SLF wheel contact "+i);
            if(i==4 && (Math.Abs(c.x+358)+30.5>size.x*.5 || Math.Abs(c.z-2166)+30.5>size.z*.5))
                throw new Exception("SLF parking clearance");
        }
        Console.WriteLine("SLF apron, "+ShuttleLanding.TaxiCount+" physical surfaces and KVBG sloped terrain passed");
    }
    static int Main(){
        string[] hubs={"KDEN","ZBAA","ZBAD","WSSS","LEMD","KIAD","RJTT","LFPG","KJFK","YSSY",
                       "EGLL","OMDB","ZSPD","VHHH","KLAX","EDDF","RKSI","LTFM","VTBS","OTHH","FAOR"};
        int errors=0;
        foreach(string id in hubs){
            var near=new Batch();var far=new Batch();
            AirfieldArt.Build(near,4500,60,"09L","27R",true,true,true,id,340,280,true);
            AirfieldArt.Build(far,4500,60,"09L","27R",true,true,false,id);
            Console.WriteLine("{0} near={1}, far={2}",id,near.Triangles,far.Triangles);
            if(near.Triangles<=far.Triangles || far.Triangles<=0 ||
               near.V.Concat(far.V).Any(p=>!(p.sqrMagnitude<5000*5000)) ||
               near.V.Concat(far.V).Any(p=>Outside(p,id,false)))errors++;
        }
        // Check the upper shells in both LODs. A generic hall would close the
        // Pudong courtyard and miss the ten independent vaults in Hong Kong.
        foreach(bool detail in new[]{false,true}){
            CheckPudong(detail);
            var hkg=new Batch();
            AirfieldArt.Build(hkg,3800,60,"07C","25C",true,true,detail,"VHHH");
            var ridges=hkg.V.Where(p=>p.x==266 && p.y>30 && Math.Abs(p.z)<176)
                .Select(p=>(int)Math.Floor((p.z+176)/35.2)).Distinct();
            if(ridges.Count()!=10 || !hkg.V.Any(p=>p.x==315 && p.y<14 && p.y>11))
                throw new Exception("Hong Kong roof modules");
            foreach(string code in new[]{"ZSPD","VHHH"}){
                var secondary=new Batch();
                AirfieldArt.Build(secondary,4000,60,"09","27",true,false,detail,code);
                if(secondary.V.Any(p=>p.y>3))throw new Exception("Secondary strip terminal "+code);
            }
        }
        int nearMax=0,farMax=0;
        string nearest="",farthest="";
        var strips=Runway.Read("GameData/ReCivil/PluginData/airports.tsv");
        CheckSupport(strips);
        AirfieldArt.CheckTaxiGuidance();
        ApronChecks.Run(strips);
        PapiChecks.Run(strips);
        BayRunwayChecks.Run(strips);
        ApproachGeometryChecks.Run(strips);
        TerminalChecks.Check(strips);
        CheckPudongPlacement(strips);
        int longEnds=0;
        foreach(var r in strips){
            CheckDeck(r,r.Lat,r.Lon);
            foreach(bool reverse in new[]{false,true}){
                r.Spawn(reverse,out double lat,out double lon);
                if(CheckDeck(r,lat,lon)>.35)longEnds++;
                if(r.Primary){
                    r.ApronSpawn(reverse?-1:1,out lat,out lon);
                    CheckDeck(r,lat,lon);
                }
            }
            var near=new Batch();var far=new Batch();
            AirfieldArt.Build(near,(float)r.Length,r.Width,r.Low,r.High,r.Lit,r.Primary,true,r.Code,r.LowOffset,r.HighOffset,r.Concrete);
            AirfieldArt.Build(far,(float)r.Length,r.Width,r.Low,r.High,r.Lit,r.Primary,false,r.Code,r.LowOffset,r.HighOffset,r.Concrete);
            if(near.Triangles>nearMax){nearMax=near.Triangles;nearest=r.Code;}
            if(far.Triangles>farMax){farMax=far.Triangles;farthest=r.Code;}
            if(r.Code=="KTTS"){
                if(near.Triangles<=far.Triangles || far.Triangles<=0 || near.Triangles<30000 ||
                   near.BuildingStart<=0 || far.BuildingStart<=0 ||
                   near.V.Concat(far.V).Any(p=>!(p.sqrMagnitude<3400*3400) || (Math.Abs(p.x)<45 &&
                     Math.Abs(p.z)<r.Length*.5 && p.y>.24f)))throw new Exception("Shuttle envelope or LOD");
                continue;
            }
            if(near.Triangles<=far.Triangles || far.Triangles<=0 ||
               near.V.Concat(far.V).Any(p=>!(p.sqrMagnitude<5100*5100) || Outside(p,r.Code,r.Low=="17L"))){
                Console.Error.WriteLine("{0} {1} near={2}, far={3}",r.Code,r.Low,near.Triangles,far.Triangles);
                errors++;
            }
        }
        if(longEnds==0)throw new Exception("Missing long-runway regression cases");
        Console.WriteLine("Deck projection passed for both ends and primary aprons. Ends above 0.35 m: "+longEnds);
        Console.WriteLine("Catalog: {0} strips, near peak {1} at {2}, far peak {3} at {4}",strips.Count,nearMax,nearest,farMax,farthest);
        Console.WriteLine("Airfield mesh failures: "+errors);
        return errors;
    }
}
