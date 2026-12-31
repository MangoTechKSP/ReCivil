using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    internal sealed class Airfields : IDisposable {
        sealed class Strip {
            internal readonly FacilitySurface Contact=new FacilitySurface();
            internal Runway Row;
            internal Runway.Profile Alt;
            internal ApproachGround Ground;
            internal GameObject Root;
            internal Mesh Mesh;
            internal bool Detail,Reversed,Mapped,MapHidden;
            internal BoxCollider Deck;
            BoxCollider[] taxi;
            internal bool IsTaxi(Collider hit){
                if(taxi!=null)foreach(var surface in taxi)if(surface==hit)return true;
                return false;
            }
            internal void Taxi(bool enabled){
                if(enabled && taxi==null){
                    taxi=new BoxCollider[Row.Code=="KTTS"?ShuttleLanding.TaxiCount:4];
                    for(int i=0;i<taxi.Length;i++){
                        if(Row.Code=="KTTS"){
                            ShuttleLanding.TaxiPart(i,(float)Row.Length,Row.Width,out var centre,out var size,out var yaw);
                            var node=new GameObject("SLF pavement "+i){layer=Root.layer};
                            node.transform.SetParent(Root.transform,false);
                            node.transform.localPosition=centre;
                            node.transform.localRotation=Quaternion.Euler(0,yaw,0);
                            taxi[i]=node.AddComponent<BoxCollider>();taxi[i].size=size;
                            continue;
                        }
                        Row.TaxiRectangle(i,out double x,out double z,out double w,out double len);
                        var c=Root.AddComponent<BoxCollider>();
                        c.size=new Vector3((float)w,.45f,(float)len);
                        c.center=new Vector3((float)x,-.225f,(float)z);
                        taxi[i]=c;
                    }
                }
                if(taxi!=null && taxi[0].enabled!=enabled)
                    foreach(var c in taxi)c.enabled=enabled;
            }
            internal void Rebase(CelestialBody body){
                Vector3 up=body.GetSurfaceNVector(Row.Lat,Row.Lon);
                Vector3 east=body.GetSurfaceNVector(0,Row.Lon+90);
                Vector3 north=Vector3.Cross(east,up).normalized;
                Root.transform.SetPositionAndRotation(body.GetWorldSurfacePosition(Row.Lat,Row.Lon,Alt.Height),
                    Quaternion.LookRotation(north,up)*Quaternion.Euler(0,(float)Row.Heading+(Reversed?180:0),0)*
                    Quaternion.Euler((float)(Math.Atan(Alt.Slope)*Mathf.Rad2Deg*(Reversed?1:-1)),0,0));
            }
            internal void Release(){
                Contact.Dispose();
                if(Root){Root.SetActive(false);Object.Destroy(Root);}
                if(Mesh)Object.Destroy(Mesh);
            }
        }
        Destruction damage;
        internal Destruction Damage{
            set{damage=value;if(surveyed!=null)surveyed.Damage=value;}
        }
        TerminalScene surveyed;
        ApproachLights lights;
        public void LoadTerminalArt(string folder){
            try { lights=new ApproachLights(folder); }
            catch(Exception e){Debug.LogWarning("[ReCivil] Visual approach table unavailable. "+e.Message);}
            try { surveyed=new TerminalScene(folder); }
            catch(Exception e){Debug.LogWarning("[ReCivil] Airport survey unavailable. "+e.Message);}
        }
        readonly List<Strip> live=new List<Strip>();
        internal Runway Surface(Collider hit,out bool taxiway){
            taxiway=false;
            // Only live decks count. Several unrelated colliders share layer 15,
            // and the apron can be a second collider on the runway GameObject.
            foreach(var strip in live){
                if(strip.Deck==hit)return strip.Row;
                if(strip.IsTaxi(hit)){taxiway=true;return strip.Row;}
            }
            return null;
        }
        readonly List<Runway> nearby=new List<Runway>();
        internal readonly List<Runway> Rows;
        readonly RunwayIndex index;
        readonly List<Runway> scratch=new List<Runway>();
        readonly Dictionary<Runway,int> terminals=new Dictionary<Runway,int>();
        float scan;
        bool parked,terminalsHidden,inactive;
        VegetationBridge.Site stock;
        internal static bool Intersects(VegetationBridge.Site site,double lat,double lon,Vector2 start,Vector2 end,float half){
            if(!site.Measured)return false;
            var centre=new Vector2((float)(Runway.Delta(lon-site.Longitude)*111195*Math.Cos(site.Latitude*Grid.Rad)),
                (float)((lat-site.Latitude)*111195));
            start+=centre;end+=centre;
            return site.Runway.Cut(start,end,half,out _,out _) || site.Pad.Cut(start,end,half,out _,out _);
        }
        static bool Conflicts(VegetationBridge.Site site,Runway row){
            if(!site.Measured)return false;
            double yaw=row.Heading*Grid.Rad;
            var end=new Vector2((float)Math.Sin(yaw),(float)Math.Cos(yaw))*(float)(row.Length*.5);
            return Intersects(site,row.Lat,row.Lon,-end,end,row.Width*.5f);
        }
        double lastLat,lastLon;
        public Airfields(string folder){
            Rows=Runway.Read(Path.Combine(folder,"airports.tsv"));
            index=new RunwayIndex(Rows);
            foreach(var r in Rows)if(r.Primary){
                if(r.Code=="KTTS"){terminals.Add(r,1);continue;}
                if(r.Code=="KVBG" || r.Code=="KXMR")continue;
                index.Query(r.Lat,r.Lon,5000,scratch);
                int side=Clear(r,1)?1:Clear(r,-1)?-1:0;
                if(side!=0)terminals.Add(r,side);
            }
        }
        Runway lastPrimary;
        internal Runway PrimaryFor(string airport){
            // A catalogue belongs to one Airfields instance. Repeated IMGUI
            // events for the same selection need no predicate or list scan.
            if(string.IsNullOrEmpty(airport))return null;
            if(lastPrimary!=null && string.Equals(lastPrimary.Code,airport,StringComparison.OrdinalIgnoreCase))return lastPrimary;
            foreach(var row in Rows)
                if(row.Primary && string.Equals(row.Code,airport,StringComparison.OrdinalIgnoreCase))return lastPrimary=row;
            return null;
        }
        public bool Terminal(Runway r,out int side)=>terminals.TryGetValue(r,out side);
        internal int SurveyRadius(Runway r)=>r.Code!="KTTS" && surveyed!=null && surveyed.Mapped(r.Code) &&
            !r.ApronObstructed && terminals.ContainsKey(r)?r.ApronSurveyRadius:0;
        public void Protect(Grid g,HashSet<string> terrainStarts=null){
            // Terrain starts remain available when airport scenery is hidden.
            if(terrainStarts!=null && terrainStarts.Count==0)return;
            if(terrainStarts==null)surveyed?.Protect(g,index);
            index.Query(g.Lat,g.Lon,g.Size*.72+3800,scratch);
            var corner=Vector2.one*(g.Size*.5f);
            foreach(var r in scratch){
                if(terrainStarts!=null && !terrainStarts.Contains(r.Code))continue;
                var a=g.Local(r.A,r.B);var b=g.Local(r.C,r.D);
                var axis=(b-a).normalized;
                // Protect the painted blast pads without extending the physical
                // runway, or clearing a visual overrun when scenery is hidden.
                var layout=terrainStarts==null?AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,
                    r.Width,r.LowOffset,r.HighOffset,r.Concrete):AirfieldArt.Layout.Generic;
                float marginA=45,marginB=45;
                if(terrainStarts==null && r.Code=="KSFO" && !r.Concrete && r.Width>=60 && r.Width<=62 &&
                   r.Length-r.LowOffset-r.HighOffset>=3200){
                    float Overrun(string west,string east,float start,float stop){
                        if(start!=0 || Mathf.Abs(stop-91.44f)>=.1f)return 45;
                        return west=="10L" && east=="28R"?270:west=="10R" && east=="28L"?235:45;
                    }
                    marginA=Overrun(r.Low,r.High,r.LowOffset,r.HighOffset);
                    marginB=Overrun(r.High,r.Low,r.HighOffset,r.LowOffset);
                    if(marginA>45)marginB=105;
                    else if(marginB>45)marginA=105;
                }
                if(layout==AirfieldArt.Layout.Daxing){
                    if(r.Low!="29R")marginA=125;
                    if(r.High!="29R")marginB=125;
                }
                if(layout==AirfieldArt.Layout.Haneda){
                    marginA=r.Low=="34L"?100:65;
                    marginB=r.High=="34L"?100:65;
                }
                if(layout==AirfieldArt.Layout.LosAngeles){
                    marginA=Mathf.Max(45,AirfieldArt.LosAngelesOverrun(r.Low)+5);
                    marginB=Mathf.Max(45,AirfieldArt.LosAngelesOverrun(r.High)+5);
                }
                if(layout==AirfieldArt.Layout.Kennedy){
                    marginA=AirfieldArt.KennedyPadLength(r.Low)+5;
                    marginB=AirfieldArt.KennedyPadLength(r.High)+5;
                }
                if(layout==AirfieldArt.Layout.Changi){
                    marginA=r.Low=="20R"?125:65;
                    marginB=r.High=="20R"?125:65;
                    // The two visual screens span the centre strip only. Reserve
                    // this narrow transverse band separately from the approach.
                    if(r.Low=="02C" || r.High=="02C"){
                        var wing=new Vector2(axis.y,-axis.x)*170;
                        for(int endSign=-1;endSign<=1;endSign+=2){
                            var screen=(endSign<0?a:b)+axis*(579*endSign);
                            Add(g,new Grid.Clearance(screen-wing,screen+wing,24),corner);
                        }
                    }
                }
                if(layout==AirfieldArt.Layout.Paris){
                    marginA=AirfieldArt.ParisPad(r.Low)+5;
                    marginB=AirfieldArt.ParisPad(r.High)+5;
                }
                if(layout==AirfieldArt.Layout.Seattle){
                    marginA=AirfieldArt.SeattlePad(r.Low)+5;
                    marginB=AirfieldArt.SeattlePad(r.High)+5;
                }
                if(layout==AirfieldArt.Layout.Atlanta)marginA=marginB=AirfieldArt.AtlantaPad+5;
                if(layout==AirfieldArt.Layout.Taoyuan)marginA=marginB=AirfieldArt.TaoyuanPad+5;
                if(layout==AirfieldArt.Layout.Madrid){
                    marginA=Mathf.Max(45,AirfieldArt.MadridPad(r.Low)+5);
                    marginB=Mathf.Max(45,AirfieldArt.MadridPad(r.High)+5);
                }
                if(layout==AirfieldArt.Layout.Toronto){
                    marginA=Mathf.Max(45,AirfieldArt.TorontoPad(r.Low)+5);
                    marginB=Mathf.Max(45,AirfieldArt.TorontoPad(r.High)+5);
                }
                if(layout==AirfieldArt.Layout.Sydney){
                    marginA=AirfieldArt.SydneyPad(r.Low)+5;
                    marginB=AirfieldArt.SydneyPad(r.High)+5;
                }
                if(layout==AirfieldArt.Layout.Capital)marginA=marginB=AirfieldArt.CapitalPad(r.Low)+5;
                if(layout==AirfieldArt.Layout.Pudong)marginA=marginB=AirfieldArt.PudongPad(r.Low)+5;
                if(layout==AirfieldArt.Layout.Incheon)marginA=marginB=AirfieldArt.IncheonStopway+5;
                if(layout==AirfieldArt.Layout.Frankfurt){
                    marginA=Mathf.Max(45,AirfieldArt.FrankfurtPad(r.Low)+5);
                    marginB=Mathf.Max(45,AirfieldArt.FrankfurtPad(r.High)+5);
                }
                float reserve=layout==AirfieldArt.Layout.Heathrow?96:r.Width+34;
                if(layout==AirfieldArt.Layout.Atlanta)reserve=90;
                if(layout==AirfieldArt.Layout.Sydney && r.Low!="16L" && r.Low!="34R")reserve=96;
                Add(g,new Grid.Clearance(a-axis*marginA,b+axis*marginB,reserve),corner);
                if(terrainStarts!=null)continue;
                if(layout==AirfieldArt.Layout.HongKong){
                    for(int s=-1;s<=1;s+=2){
                        string id=s<0?r.Low:r.High;
                        float shift=s<0?r.LowOffset:r.HighOffset;
                        float pad=AirfieldArt.HongKongPad(id,shift);
                        var tip=s<0?a:b;
                        Add(g,new Grid.Clearance(tip-axis*(s*2),tip+axis*(s*(pad+5)),id[2]=='C'?70:154),corner);
                        if(!r.Lit)continue;
                        float reach=AirfieldArt.ApproachSpan(layout,id)-shift+6;
                        var stop=tip+axis*(s*reach);
                        var corridor=new Grid.Clearance(tip+axis*(s*pad),stop,16);
                        if(id!="25L")Add(g,corridor,corner);
                        else{
                            // The inland 25L array crosses operating roads.
                            // Protect fixtures but keep routes until the sea pier.
                            if(corridor.Overlaps(-corner,corner)){
                                if(g.Clearances==null)g.Clearances=new List<Grid.Clearance>();
                                g.Clearances.Add(corridor);
                            }
                            Add(g,new Grid.Clearance(tip+axis*(s*774),stop,16),corner);
                        }
                    }
                }
                // Reserve the narrow approach arrays separately. Extending the
                // whole deck width would erase unrelated roads beside the lights.
                if(r.Lit && (layout==AirfieldArt.Layout.Heathrow || layout==AirfieldArt.Layout.Bay ||
                             layout==AirfieldArt.Layout.Haneda || layout==AirfieldArt.Layout.LosAngeles ||
                             layout==AirfieldArt.Layout.Kennedy || layout==AirfieldArt.Layout.Changi ||
                             layout==AirfieldArt.Layout.Paris || layout==AirfieldArt.Layout.Seattle ||
                             layout==AirfieldArt.Layout.Frankfurt || layout==AirfieldArt.Layout.Incheon ||
                             layout==AirfieldArt.Layout.Schiphol || layout==AirfieldArt.Layout.Pudong ||
                             layout==AirfieldArt.Layout.Capital || layout==AirfieldArt.Layout.Sydney ||
                             layout==AirfieldArt.Layout.Toronto || layout==AirfieldArt.Layout.Madrid ||
                             layout==AirfieldArt.Layout.Taoyuan || layout==AirfieldArt.Layout.Atlanta)){
                    for(int s=-1;s<=1;s+=2){
                        string id=s<0?r.Low:r.High;
                        float length=AirfieldArt.ApproachSpan(layout,id);
                        float offset=s<0?r.LowOffset:r.HighOffset;
                        if(length<=offset+45)continue;
                        var tip=s<0?a:b;
                        float span=layout==AirfieldArt.Layout.Paris ||
                                   (layout==AirfieldArt.Layout.Changi && id=="20R")?58:50;
                        Add(g,new Grid.Clearance(tip+axis*(s*40),tip+axis*(s*(length-offset+6)),span),corner);
                    }
                }
                // Protect the off-pavement lights from procedural scenery.
                // Coordinates here are always in the canonical runway frame,
                // independent of the side selected for taxi access.
                for(int s=-1;s<=1;s+=2){
                    string id=s<0?r.Low:r.High;
                    var raw=lights?.Find(r.Code,id)??default;
                    var guide=AirfieldArt.SiteGuide(layout,id,raw,r.Lit)
                        .Resolve(r.Lit,(float)r.Length-r.LowOffset-r.HighOffset);
                    if(guide.Count==0)continue;
                    var origin=(s<0?a:b)-axis*s*((s<0?r.LowOffset:r.HighOffset)+guide.Station);
                    var transverse=new Vector2(axis.y,-axis.x);
                    for(int bank=-1;bank<=1;bank+=2){
                        if(!guide.Bank(bank))continue;
                        var outward=transverse*(bank*s);
                        var inside=origin+outward*(guide.Lateral(r.Width,0)-6);
                        var outside=origin+outward*(guide.Lateral(r.Width,guide.Count-1)+8);
                        var bankZone=new Grid.Clearance(inside,outside,16);
                        if(!bankZone.Overlaps(-corner,corner))continue;
                        Add(g,bankZone,corner);
                    }
                }
                if(r.Code=="KTTS"){
                    var origin=(a+b)*.5f;
                    var across=new Vector2(axis.y,-axis.x);
                    void Strip(float x0,float x1,float z0,float z1,bool allowsBeds=false){
                        var mid=origin+across*((x0+x1)*.5f);
                        Add(g,new Grid.Clearance(mid+axis*z0,mid+axis*z1,x1-x0,allowsBeds),corner);
                    }
                    float end=(float)r.Length*.5f+930;
                    Strip(-90,90,-end,end);
                    Strip(-465,-290,15,180,true);
                    Strip(-720,-90,2040,2770,true);
                    for(int part=4;part<ShuttleLanding.TaxiCount;part++){
                        ShuttleLanding.TaxiPart(part,(float)r.Length,r.Width,out var pt,out var size,out var yaw);
                        var mid=origin+across*pt.x+axis*pt.z;
                        var v=(axis*Mathf.Cos(yaw*Mathf.Deg2Rad)+across*Mathf.Sin(yaw*Mathf.Deg2Rad))*(size.z*.5f+5);
                        Add(g,new Grid.Clearance(mid-v,mid+v,size.x+10),corner);
                    }
                    continue;
                }
                if(!terminals.TryGetValue(r,out int side))continue;
                var right=new Vector2(axis.y,-axis.x)*side;
                var centre=(a+b)*.5f+right*216;
                Add(g,new Grid.Clearance(centre-axis*225,centre+axis*225,242),corner);
                Add(g,new Grid.Clearance(a+right*105,b+right*105,36),corner);
                if(r.Code=="ZSPD"){
                    // The T1 survey follows 35R toward 17L independently of
                    // the simulated departure side. Exclude the gallery and
                    // stand strips separately from the shorter landside hall.
                    var north=r.Low=="17L"?-axis:axis;
                    var east=new Vector2(north.y,-north.x);
                    var gallery=(a+b)*.5f+east*AirfieldArt.PudongX+north*AirfieldArt.PudongZ;
                    void Mask(float low,float high,float min,float max){
                        var mid=gallery+east*((low+high)*.5f);
                        Add(g,new Grid.Clearance(mid+north*min,mid+north*max,high-low),corner);
                    }
                    Mask(-198,35,-712,712);
                    Mask(35,255,-210,210);
                    Mask(35,133,370,712);
                    Mask(35,133,-712,-370);
                }
            }
        }
        // At reduced precision a camera at a gate can be too far from the
        // runway midpoint. Measure to the nearest point on the gallery too.
        static double PudongRange2(Runway r,double lat,double lon){
            double east=Runway.Delta(lon-r.Lon)*111195*Math.Cos(r.Lat*Math.PI/180);
            double north=(lat-r.Lat)*111195;
            double angle=r.Bearing(r.Low=="17L")*Math.PI/180;
            double sin=Math.Sin(angle),cos=Math.Cos(angle);
            double across=east*cos-north*sin-AirfieldArt.PudongX;
            double along=Math.Max(0,Math.Abs(east*sin+north*cos-AirfieldArt.PudongZ)-AirfieldArt.PudongHalf);
            return across*across+along*along;
        }
        static void Add(Grid g,Grid.Clearance zone,Vector2 corner){
            if(!zone.Overlaps(-corner,corner))return;
            if(g.Clearances==null)g.Clearances=new List<Grid.Clearance>();
            g.Clearances.Add(zone);
            if(g.RouteExclusions==null)g.RouteExclusions=new List<Grid.Clearance>();
            g.RouteExclusions.Add(zone);
        }
        // Guard the approximate concourse envelope against other surveyed centre lines.
        bool Clear(Runway row,int side){
            double h=row.Heading*Math.PI/180;
            foreach(var other in scratch){
                if(row==other)continue;
                double x=Runway.Delta(other.Lon-row.Lon)*111195*Math.Cos(row.Lat*Math.PI/180)-side*260*Math.Cos(h);
                double z=(other.Lat-row.Lat)*111195+side*260*Math.Sin(h);
                double a=other.Heading*Math.PI/180,s=Math.Sin(a),c=Math.Cos(a);
                if(Math.Abs(x*c-z*s)<255+other.Width/2 && Math.Abs(x*s+z*c)<other.Length/2+240)return false;
            }
            return true;
        }
        internal static Runway.Profile Datum(CelestialBody body,Runway r){
            var samples=new double[13];
            for(int i=0;i<samples.Length;i++){
                r.At(i/12.0,out double lat,out double lon);
                samples[i]=body.TerrainAltitude(lat,lon,true);
            }
            double rise=0;
            if(r.Code=="KSEA" && AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,r.Width,
                r.LowOffset,r.HighOffset,r.Concrete)==AirfieldArt.Layout.Seattle)
                rise=AirfieldArt.SeattleRise(r.Low);
            var profile=r.Fit(body.Radius,samples,rise);
            if(rise==0)return profile;
            // A coarse DEM can miss the west embankment or clip a deck
            // edge between samples. Check both edges around the highest
            // interior residual only, with six bounded extra calls at fit.
            double gap=double.NegativeInfinity;
            int crest=1;
            for(int i=1;i<12;i++){
                r.At(i/12.0,out double lat,out double lon);
                double d=samples[i]-r.DeckAltitude(body.Radius,profile,lat,lon);
                if(d>gap){gap=d;crest=i;}
            }
            // All three surveyed KSEA axes run true north to south.
            double dx=r.Width*.5/(111195*Math.Cos(r.Lat*Math.PI/180));
            for(int j=-1;j<=1;j++){
                r.At(crest/12.0+j*32/r.Length,out double lat,out double lon);
                for(int side=-1;side<=1;side+=2){
                    double x=lon+side*dx;
                    double h=body.TerrainAltitude(lat,x,true);
                    double lift=h+.24-r.DeckAltitude(body.Radius,profile,lat,x);
                    if(lift>0 && lift<8)profile.Height+=lift;
                }
            }
            return profile;
        }
        float nextSurvey;
        bool FitApproach(Strip item,CelestialBody body){
            if(Time.unscaledTime<nextSurvey ||
               (TimeWarp.CurrentRate>1f && TimeWarp.WarpMode==TimeWarp.Modes.HIGH))return false;
            nextSurvey=Time.unscaledTime+.08f;
            return item.Ground.Advance(body.Radius,body,(b,lat,lon)=>b.TerrainAltitude(lat,lon,true));
        }
        void Model(Strip item,Material material,bool detail){
            var r=item.Row;
            var art=new Batch();
            // Turning the whole model moves the concourse without reflecting text or triangle winding.
            // Swap end labels so both survey thresholds retain their original designators.
            bool terminal=terminals.ContainsKey(r);
            item.Mapped=terminal && surveyed!=null && surveyed.Mapped(r.Code);
            string low=item.Reversed?r.High:r.Low,high=item.Reversed?r.Low:r.High;
            var from=lights?.Find(r.Code,low)??default;
            var to=lights?.Find(r.Code,high)??default;
            if(r.Code=="KSEA" && item.Alt.Slope!=0){
                double slope=item.Alt.Slope*(item.Reversed?-1:1);
                from=AirfieldArt.SeattleOnPlane(low,from,r.Lit,slope);
                to=AirfieldArt.SeattleOnPlane(high,to,r.Lit,-slope);
            }
            AirfieldArt.BuildLayout(art,(float)r.Length,r.Width,low,high,
                r.Lit,terminal,detail,r.Code,
                item.Reversed?r.HighOffset:r.LowOffset,item.Reversed?r.LowOffset:r.HighOffset,r.Concrete,item.Mapped,
                from,to,r.ApronAlong,item.Ground?.ArrestorRise??0);
            // Keep one eligibility check for every surveyed approach. A missing
            // guide is a supported result and does not touch the wheel surface.
            if(item.Ground==null)item.Ground=ApproachGround.Create(r,item.Alt,item.Reversed,art);
            item.Ground?.Apply(art);
            string key="apron/"+r.Code+"/"+r.Low;
            var sections=art.BuildingStart<0?null:new FacilitySections(art,key,88,art.BuildingStart);
            Mesh next=art.Upload("ReCivil "+r.Code+" "+r.Low);
            if(item.Mesh)Object.Destroy(item.Mesh);
            item.Mesh=next;
            item.Root.GetComponent<MeshFilter>().sharedMesh=next;
            item.Root.GetComponent<MeshRenderer>().sharedMaterial=material;
            item.Contact.Bind(damage,key,item.Root,sections);
            item.Detail=detail;
        }
        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,bool surfaces,bool taxi,VegetationBridge.Site ksc,float precision=1,bool render=true,bool contacts=false){
            if(!active){if(!inactive)Dispose();return;}
            inactive=false;
            bool updateTerminals=render || contacts;
            if(!updateTerminals && !terminalsHidden){
                surveyed?.Hide();
                terminalsHidden=true;
            }
            if(!updateTerminals && !surfaces){
                if(parked)return;
                foreach(var item in live){
                    Area.ShowSurface(item.Root,false,ref item.MapHidden);
                    if(item.Deck.enabled)item.Deck.enabled=false;
                    item.Taxi(false);
                }
                parked=true;
                return;
            }
            // A vessel or launch site may have changed while scans were asleep.
            if(parked || updateTerminals && terminalsHidden)scan=0;
            parked=false;
            if(updateTerminals)terminalsHidden=false;
            if(!stock.Same(ksc) || Time.unscaledTime>=scan || Math.Abs(lat-lastLat)>.025 || Math.Abs(Runway.Delta(lon-lastLon))>.025){
                lastLat=lat;lastLon=lon;
                scan=Time.unscaledTime+.65f;
                stock=ksc;
                if(updateTerminals)surveyed?.Scan(index,lat,lon,lite,precision,ksc);
                nearby.Clear();
                int limit=lite?5:12;
                double radius=lite?6500:12500;
                index.Query(lat,lon,radius,nearby);
                // Use the stored scan origin so sleeping frames need no captured arguments.
                if(stock.Measured)nearby.RemoveAll(r=>Conflicts(stock,r));
                nearby.Sort((a,b)=>a.Range2(lastLat,lastLon).CompareTo(b.Range2(lastLat,lastLon)));
                if(nearby.Count>limit)nearby.RemoveRange(limit,nearby.Count-limit);
                for(int i=live.Count-1;i>=0;i--)if(!nearby.Contains(live[i].Row)){
                    live[i].Release();live.RemoveAt(i);
                }
            }
            // Hidden building contacts need live coordinates even without a runway deck.
            if(!render && !surfaces){
                foreach(var item in live){
                    Area.ShowSurface(item.Root,false,ref item.MapHidden);
                    if(item.Deck.enabled)item.Deck.enabled=false;
                    item.Taxi(false);
                    // Bare strips have no hidden work once their decks are off.
                    // Surveyed terminal roots follow the body separately.
                    if(item.Contact.Registered)item.Rebase(earth);
                }
                surveyed?.Tick(earth,material,false,false);
                return;
            }
            // Bound mesh construction and terrain reads to one strip per frame.
            bool built=false;
            foreach(var r in nearby){
                Strip item=null;
                foreach(var s in live)if(s.Row==r){item=s;break;}
                if(item==null){
                    // A coarse warp-time point query must not become the
                    // permanent runway collider datum after returning to 1x.
                    if(built || (TimeWarp.CurrentRate>1f && TimeWarp.WarpMode==TimeWarp.Modes.HIGH))continue;
                    item=new Strip{Row=r,Alt=Datum(earth,r),Root=new GameObject("ReCivil "+r.Code+" "+r.Low,typeof(MeshFilter),typeof(MeshRenderer))};
                    // Colliders can be created in map view before the first visible mesh.
                    item.Reversed=terminals.TryGetValue(r,out int side) && side<0;
                    live.Add(item);
                    if(!render)built=true;
                    item.Root.layer=15;
                    item.Deck=item.Root.AddComponent<BoxCollider>();
                    float span=(float)r.Length,centre=0;
                    // Only 07C/25C has rollout pavement beyond both survey ends.
                    // Match the painted edges in the model frame, even before the first mesh.
                    if(r.Code=="VHHH" && (r.Low=="07C" || r.Low=="25C") && r.Width==60 &&
                       AirfieldArt.LayoutFor(r.Code,r.Low,r.High,span,r.Width,r.LowOffset,r.HighOffset,r.Concrete)==AirfieldArt.Layout.HongKong){
                        float a=AirfieldArt.HongKongPad(r.Low,r.LowOffset);
                        float b=AirfieldArt.HongKongPad(r.High,r.HighOffset);
                        span+=a+b;
                        centre=(b-a)*(item.Reversed?-.5f:.5f);
                    }
                    item.Deck.size=new Vector3(r.Width,.45f,span);
                    item.Deck.center=new Vector3(0,-.225f,centre);
                }
                if(render && !built && !item.Contact.Busy){
                    double d=r.Range2(lat,lon);
                    double cutoff=((lite?1900:4100)+(item.Detail?550:0))*(.18+.82*precision);
                    bool detail=d<cutoff*cutoff;
                    if(!detail && r.Code=="ZSPD" && terminals.ContainsKey(r))
                        detail=PudongRange2(r,lat,lon)<cutoff*cutoff;
                    // The first model is immediate. Only replace it once on
                    // completion, and only if a buried station needs lifting.
                    bool fit=item.Ground!=null && !item.Ground.Ready && FitApproach(item,earth);
                    if(fit || !item.Mesh || item.Detail!=detail || item.Mapped && !surveyed.Mapped(r.Code)){
                        Model(item,material,detail);built=true;
                    }
                }
                Area.ShowSurface(item.Root,render,ref item.MapHidden);
                if(item.Deck.enabled!=surfaces)item.Deck.enabled=surfaces;
                item.Taxi(surfaces && taxi && r.Primary && terminals.ContainsKey(r));
                item.Rebase(earth);
            }
            if(updateTerminals)surveyed?.Tick(earth,material,built,render);
        }
        public void Dispose(){
            surveyed?.Dispose();
            foreach(var item in live)item.Release();
            live.Clear();nearby.Clear();scan=0;
            parked=terminalsHidden=false;inactive=true;
        }
    }
    public sealed partial class Flight {
        Airfields fields;
        internal bool ApronPreview(string airport,out double latitude,out double longitude,out double heading,out int radius){
            latitude=longitude=heading=0;radius=0;
            var local=fields?.PrimaryFor(airport);
            if(local==null || local.ApronObstructed || !fields.Terminal(local,out int side))return false;
            heading=local.ApronSpawn(side,out latitude,out longitude);
            radius=fields.SurveyRadius(local);
            return true;
        }
        internal Runway AirfieldSurface(Collider hit,out bool taxiway){
            taxiway=false;
            return fields==null?null:fields.Surface(hit,out taxiway);
        }
        readonly Starbase starbase=new Starbase();
        bool airVisible,airDeck,taxiDeck,starbaseVab;
        bool airMenu=>page==7;
        void StartFields(){
            airVisible=Read("airfields",1)!=0;
            airDeck=Read("runwayContact",0)!=0;
            taxiDeck=Read("taxiContact",0)!=0;
            enabledPads=LaunchSettings.Pads();
            enabledAirports=LaunchSettings.Airports();
            starbaseVab=enabledPads.Contains(LaunchSettings.Starbase);
            try{fields=new Airfields(Folder);fields.LoadTerminalArt(Folder);}
            catch(Exception e){Debug.LogWarning("[ReCivil] Airport data unavailable: "+e.Message);}
        }
        void OpenDeparture(double lat,double lon,double heading,double height,bool descend){
            SetCoords(lat,lon);
            positionInitialized=true;
            headingText=heading.ToString("0.##",Inv);
            heightText=Math.Ceiling(height).ToString(Inv);
            pitchText=descend?"0":"90";easeDown=descend;
            ShowCoordinateForm();
        }
        void Departure(Runway r,bool reverse,int apronSide=0){
            double lat,lon,bearing;
            if(apronSide!=0)bearing=r.ApronSpawn(apronSide,out lat,out lon);
            else{r.Spawn(reverse,out lat,out lon);bearing=r.Bearing(reverse);}
            double height=18;
            if(airVisible && airDeck){
                double deck=r.DeckAltitude(earth.Radius,Airfields.Datum(earth,r),lat,lon);
                height+=Math.Max(0,deck-Math.Max(0,earth.TerrainAltitude(lat,lon,true)));
            }
            OpenDeparture(lat,lon,bearing,height,true);
        }
        void Departures(){
            if(GUILayout.Button(Texts.T("launch.title")+"  ›")){
                ShowLaunchSites();GUI.FocusControl(null);
            }
        }
    }
}
