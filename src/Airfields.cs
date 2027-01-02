using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {

    internal sealed partial class Destruction {
        // In the local deck frame, rollout and takeoff are not impacts.
        // A downward crash or explicit blast still reaches the paved bays.
        internal static bool RoutineDeckPass(Area area,Lot lot,Vector3 velocity){
            return velocity.y>-7 && area.DamageKey.StartsWith("facility/deck/",StringComparison.Ordinal)
                && (lot.Top<.4f || lot.Shell.Name.IndexOf("/0/",StringComparison.Ordinal)>=0);
        }
        static bool LostFacilityHit(Hit h)=>h!=null && h.Capacity>0 && h.Health.Spent>=h.Capacity;

        // Reuse the flight record even when the destination is not streamed.
        // Match Housing.AddLandmark's stable name hash, not a runtime lot id.
        internal bool DeckFailure(string key,int lane,int station){
            if(!changed.TryGetValue("facility/"+key,out var page))return false;
            int stamp=131;
            foreach(char c in key+"/"+lane+"/"+station)stamp=unchecked(stamp*31+c);
            if(page.First.Stamp==stamp)return LostFacilityHit(page.First);
            return page.Others!=null && page.Others.TryGetValue(stamp,out var h) && LostFacilityHit(h);
        }
        internal bool FacilityFailed(string key){
            if(!changed.TryGetValue("facility/"+key,out var page))return false;
            if(LostFacilityHit(page.First))return true;
            if(page.Others!=null)foreach(var hit in page.Others.Values)if(LostFacilityHit(hit))return true;
            return false;
        }
        internal bool PadFailed(RocketPad pad){
            if(pad.Family!=PadFamily.Starship)return FacilityFailed(pad.Id) || FacilityFailed(pad.Id+"/access");
            return FacilityFailed("Starbase/Tower") || FacilityFailed("Starbase/Hoist") ||
                   FacilityFailed("Starbase/Left arm") || FacilityFailed("Starbase/Right arm") ||
                   FacilityFailed("Starbase/Disconnect") || FacilityFailed("Starbase/Plate") ||
                   FacilityFailed("Starbase/Crown sheaves") || FacilityFailed("Starbase/Hoist ropes");
        }
    }

    internal sealed class Airfields : IDisposable {
        static string DeckKey(Runway r)=>"deck/"+r.Code+"/"+r.Low;
        internal bool Closed(Runway r,bool apron){
            if(damage==null || damage.Total==0)return false;
            string key=DeckKey(r);
            if(!damage.FacilityFailed(key))return false;
            int n=Mathf.CeilToInt((float)(r.Length*.5+650)/Batch.DeckSpan);
            for(int i=-n;i<=n;i++)if(damage.DeckFailure(key,0,i) || apron && damage.DeckFailure(key,1,i))return true;
            return false;
        }
        sealed class Strip {
            internal readonly FacilitySurface Contact=new FacilitySurface();
            internal Runway Row;
            internal Runway.Profile Alt;
            internal readonly DeckSurvey Survey=new DeckSurvey();
            internal ApproachGround Ground;
            internal GameObject Root;
            internal Mesh Mesh;
            internal bool Detail,Reversed,Mapped,MapHidden,RefreshGround;
            internal TaxiPlan Plan;
            internal BoxCollider Deck;
            BoxCollider[] taxi;
            internal readonly FacilitySurface Skin=new FacilitySurface();
            internal bool Busy=>Contact.Busy || Skin.Busy;
            internal bool Registered=>Contact.Registered || Skin.Registered;
            internal GameObject Concourse;
            internal Mesh Terminal;
            List<BoxCollider> intact;
            bool split,taxiClosed;
            int revision=-1;
            internal bool Owns(Collider hit)=>Deck==hit || (intact!=null && hit is BoxCollider part && intact.Contains(part));

            // On an intact strip, use the original single box. Only after a
            // loss create boxes for the contiguous runs still carrying wheels.
            void Recut(Destruction damage){
                if(intact!=null)foreach(var c in intact)if(c.enabled)c.enabled=false;
                split=taxiClosed=false;
                if(damage==null || damage.Total==0 || !damage.FacilityFailed(DeckKey(Row)))return;
                float start=Deck.center.z-Deck.size.z*.5f,end=start+Deck.size.z;
                string key=DeckKey(Row);
                int index=0;
                void Keep(float a,float b){
                    if(b-a<.01f)return;
                    if(intact==null)intact=new List<BoxCollider>();
                    if(index==intact.Count)intact.Add(Root.AddComponent<BoxCollider>());
                    var c=intact[index++];
                    c.size=new Vector3(Deck.size.x,Deck.size.y,b-a);
                    c.center=new Vector3(Deck.center.x,Deck.center.y,(a+b)*.5f);
                }
                float next=start;
                for(int i=Mathf.FloorToInt(start/Batch.DeckSpan);i*Batch.DeckSpan<end;i++){
                    if(!taxiClosed && (Plan.Count!=0 || Row.Code=="KTTS"))taxiClosed=damage.DeckFailure(key,1,i);
                    if(!damage.DeckFailure(key,0,i))continue;
                    split=true;
                    Keep(next,i*Batch.DeckSpan);
                    next=(i+1)*Batch.DeckSpan;
                }
                if(split)Keep(next,end);
                pieces=index;
            }
            int pieces;
            internal void Wheels(Destruction damage,bool enabled,bool taxiOn){
                int stamp=damage?.MeshRevision??0;
                if(revision!=stamp){
                    pieces=0;Recut(damage);revision=stamp;
                }
                bool whole=enabled && !split;
                if(Deck.enabled!=whole)Deck.enabled=whole;
                for(int i=0;i<pieces;i++)if(intact[i].enabled!=enabled)intact[i].enabled=enabled;
                Taxi(enabled && taxiOn && !taxiClosed);
            }

            internal bool IsTaxi(Collider hit){
                if(taxi!=null)foreach(var surface in taxi)if(surface==hit)return true;
                return false;
            }
            internal void Taxi(bool enabled){
                if(enabled && taxi==null){
                    taxi=new BoxCollider[Row.Code=="KTTS"?ShuttleLanding.TaxiCount:Plan.Count];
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
                        Plan.Rectangle(i,out float x,out float z,out float w,out float len);
                        var c=Root.AddComponent<BoxCollider>();
                        c.size=new Vector3(w,.45f,len);
                        c.center=new Vector3(x,-.225f,z);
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
                Skin.Dispose();Contact.Dispose();
                if(Terminal)Object.Destroy(Terminal);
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
            if(surveyed!=null)PlanParallel();
        }
        readonly List<Strip> live=new List<Strip>();
        internal Runway Surface(Collider hit,out bool taxiway){
            taxiway=false;
            // Only live decks count. Several unrelated colliders share layer 15,
            // and the apron can be a second collider on the runway GameObject.
            foreach(var strip in live){
                if(strip.Owns(hit))return strip.Row;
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
            if(!g.Distant){
                // Read nearby runway records before scenery and launch-site filters.
                index.Query(g.Lat,g.Lon,g.Size*.72+10500,scratch);
                foreach(var runway in scratch){
                    var start=g.Local(runway.A,runway.B);var stop=g.Local(runway.C,runway.D);
                    var axis=(stop-start).normalized;
                    float half=Mathf.Clamp(runway.Width*3.5f,96,210);
                    g.ExcludeTraffic(new Grid.Clearance(start-axis*100,stop+axis*100,half*2));
                    var across=new Vector2(axis.y,-axis.x);
                    if(terminals.TryGetValue(runway,out int apronSide)){
                        var centre=(start+stop)*.5f+across*(apronSide*216);
                        g.ExcludeTraffic(new Grid.Clearance(centre-axis*250,centre+axis*250,310));
                    }
                    if(runway.Primary){
                        surveyed?.ProtectTraffic(g,runway.Code);
                        // Sparse vectors can omit the aerodrome boundary. Keep
                        // the common infield between parallel strips quiet,
                        // without converting a whole city tile to no traffic.
                        foreach(var other in scratch){
                            if(other==runway || other.Code!=runway.Code)continue;
                            var c=g.Local(other.A,other.B);var d=g.Local(other.C,other.D);
                            if(Mathf.Abs(Vector2.Dot((d-c).normalized,axis))<.985f)continue;
                            float x=Vector2.Dot(((c+d)-(start+stop))*.5f,across);
                            float a0=Vector2.Dot(c-start,axis),a1=Vector2.Dot(d-start,axis);
                            float lo=Mathf.Max(0,Mathf.Min(a0,a1));
                            float hi=Mathf.Min((stop-start).magnitude,Mathf.Max(a0,a1));
                            if(hi-lo<20 || Mathf.Abs(x)<half)continue;
                            var mid=start+across*(x*.5f);
                            g.ExcludeTraffic(new Grid.Clearance(mid+axis*lo,mid+axis*hi,Mathf.Abs(x)+30));
                        }
                    }
                }
            }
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
                bool terminal=terminals.TryGetValue(r,out int side);
                if(!terminal && !parallel.TryGetValue(r,out side))continue;
                var right=new Vector2(axis.y,-axis.x)*side;
                var centre=(a+b)*.5f+right*216;
                if(terminal)Add(g,new Grid.Clearance(centre-axis*225,centre+axis*225,242),corner);
                Add(g,new Grid.Clearance(a+right*105,b+right*105,36),corner);
                // Fill the gap between the runway and parallel reservations.
                var plan=new TaxiPlan((float)r.Length,r.Width,1,terminal,r.Lit);
                for(int i=1;i<=2;i++){
                    plan.Rectangle(i,out float x,out float z,out float w,out float depth);
                    var link=(a+b)*.5f+axis*z+right*x;
                    var leg=right*(w*.5f);
                    Add(g,new Grid.Clearance(link-leg,link+leg,depth+10),corner);
                }
                if(terminal && r.Code=="ZSPD"){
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
        // A secondary parallel lane is an optional local turnaround. Never
        // connect the independently graded decks of two different runways.
        // Reserve the whole envelope, including both end links, before drawing.
        readonly Dictionary<Runway,int> parallel=new Dictionary<Runway,int>();
        void PlanParallel(){
            parallel.Clear();
            foreach(var row in Rows){
                if(terminals.ContainsKey(row) || row.Length<400 || row.Width>100 ||
                   row.Code=="KTTS" || row.Code=="KVBG" || row.Code=="KXMR")continue;
                index.Query(row.Lat,row.Lon,13000,scratch);
                int side=ClearParallel(row,1)?1:ClearParallel(row,-1)?-1:0;
                if(side!=0)parallel.Add(row,side);
            }
        }
        static Vector2 Course(Runway r){
            double h=r.Heading*Math.PI/180;
            return new Vector2((float)Math.Sin(h),(float)Math.Cos(h));
        }
        bool ClearParallel(Runway row,int side){
            var axis=Course(row);
            var right=new Vector2(axis.y,-axis.x)*side;
            var reach=axis*(float)(row.Length*.5-40);
            float edge=row.Width*.5f;
            var mid=right*((117+edge)*.5f);
            var route=new Grid.Clearance(mid-reach,mid+reach,117-edge+12);
            double scale=111195*Math.Cos(row.Lat*Math.PI/180);
            Vector2 Local(double lat,double lon)=>new Vector2((float)(Runway.Delta(lon-row.Lon)*scale),(float)((lat-row.Lat)*111195));
            foreach(var other in scratch){
                if(other.Primary && surveyed.TryEnvelope(other.Code,out var survey)){
                    // Leave room for bridges beyond the RTM envelopes. No
                    // terminal meshes, files or ground samples are needed here.
                    foreach(var envelope in survey.Zones){
                        var at=Local(envelope.Lat,envelope.Lon);
                        if(route.Cut(at+envelope.A,at+envelope.B,envelope.Width*.5f+120,out _,out _))return false;
                    }
                    var origin=Local(survey.Lat,survey.Lon);
                    foreach(var anchor in survey.Outlying)
                        if(route.Contains(origin+anchor.Centre,120))return false;
                }
                if(other==row)continue;
                var p=Local(other.Lat,other.Lon);
                var up=Course(other);
                var outboard=new Vector2(up.y,-up.x);
                var half=up*(float)(other.Length*.5);
                // Adjacent decks, overrun pads and previously accepted lanes.
                var fence=half+up*300;
                if(route.Cut(p-fence,p+fence,other.Width*.5f+25,out _,out _))return false;
                bool terminal=terminals.TryGetValue(other,out int wing);
                if(terminal || parallel.TryGetValue(other,out wing)){
                    var lane=p+outboard*(105*wing);
                    if(route.Cut(lane-half,lane+half,30,out _,out _))return false;
                    // Don't cross either of the short links on that lane.
                    var link=up*(float)(other.Length*.5-53);
                    if(route.Cut(p-link,lane-link,24,out _,out _) ||
                       route.Cut(p+link,lane+link,24,out _,out _))return false;
                    var apron=p+outboard*(216*wing);
                    if(terminal && route.Cut(apron-up*225,apron+up*225,142,out _,out _))return false;
                }
            }
            return true;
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
        // Only 07C/25C has wheel support beyond both survey ends.
        static void Extensions(Runway r,out float low,out float high){
            low=high=0;
            if(r.Code!="VHHH" || (r.Low!="07C" && r.Low!="25C") || r.Width!=60 ||
               AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,r.Width,r.LowOffset,r.HighOffset,r.Concrete)!=AirfieldArt.Layout.HongKong)return;
            low=AirfieldArt.HongKongPad(r.Low,r.LowOffset);
            high=AirfieldArt.HongKongPad(r.High,r.HighOffset);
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
            var basis=r.Fit(body.Radius,samples,rise);
            var profile=basis;
            // Registration, flight preview and the first collider must agree.
            // Fill the gaps along the centre and check both pavement edges,
            // leaving the measured grade independent of any lateral relief.
            void Probe(double x,double z){
                r.DeckPoint(body.Radius,basis,x,z,out double lat,out double lon);
                r.ClearTerrain(body.Radius,ref profile,lat,lon,body.TerrainAltitude(lat,lon,true));
            }
            void Edges(double z){Probe(-r.Width*.5,z);Probe(r.Width*.5,z);}
            double step=r.Length/12;
            for(int i=-6;i<=6;i++){
                Edges(i*step);
                if(i<6)Probe(0,(i+.5)*step);
            }
            // Displaced thresholds put the two wheel starts between stations.
            for(int i=0;i<2;i++){
                r.Spawn(i!=0,out double lat,out double lon);
                r.ClearTerrain(body.Radius,ref profile,lat,lon,body.TerrainAltitude(lat,lon,true));
            }
            Extensions(r,out float low,out float high);
            if(low>0){double z=-r.Length*.5-low;Edges(z);Probe(0,z);}
            if(high>0){double z=r.Length*.5+high;Edges(z);Probe(0,z);}
            if(rise==0)return profile;
            // Retain the closer Seattle taps around the interior crest.
            double gap=double.NegativeInfinity;
            int crest=1;
            for(int i=1;i<12;i++){
                r.At(i/12.0,out double lat,out double lon);
                double d=samples[i]-r.DeckAltitude(body.Radius,basis,lat,lon);
                if(d>gap){gap=d;crest=i;}
            }
            Edges((crest-6)*step-32);Edges((crest-6)*step+32);
            return profile;
        }
        internal Runway.Profile DepartureDatum(CelestialBody body,Runway r){
            // The departure directory owns a separate catalogue of rows.
            foreach(var strip in live)
                if(strip.Row.Code==r.Code && strip.Row.Low==r.Low && strip.Row.High==r.High)return strip.Alt;
            return Datum(body,r);
        }
        // PQS may stream a different triangle mesh after the analytic survey.
        // Recheck the actual wheel rectangle, including any rollout extensions.
        sealed class DeckSurvey {
            internal float Next;
            int row;
            float peak;
            Vector3 station;
            bool warned;
            static float Lift(CelestialBody body,Vector3 point,Vector3 up,RaycastHit[] hits){
                const float above=64;
                int count=Physics.RaycastNonAlloc(point+up*above,-up,hits,above+1,1<<15,QueryTriggerInteraction.Ignore);
                float lift=0;
                for(int i=0;i<count;i++){
                    // Layer 15 also carries our own pavement, vehicles and buildings.
                    var hit=hits[i];
                    if(!(hit.collider is MeshCollider mesh) || !mesh || mesh.attachedRigidbody)continue;
                    var quad=mesh.GetComponentInParent<PQ>();
                    if(quad && quad.sphereRoot==body.pqsController && quad.meshCollider==mesh)
                        lift=Math.Max(lift,above-hit.distance+(float)Runway.Clearance);
                }
                return lift;
            }
            static bool Occupied(CelestialBody body,Strip item,float lift){
                bool Near(Vessel v){
                    if(!v || v.mainBody!=body)return false;
                    var p=item.Root.transform.InverseTransformPoint((Vector3)v.CoMD);
                    // Include the parallel taxiway, apron and Shuttle parking.
                    return Math.Abs(p.x)<500 && Math.Abs(p.z-item.Deck.center.z)<item.Deck.size.z*.5+150 &&
                        p.y>=-60 && p.y<lift+60;
                }
                if(Near(FlightGlobals.ActiveVessel))return true;
                var loaded=FlightGlobals.VesselsLoaded;
                if(loaded!=null)foreach(var v in loaded)if(Near(v))return true;
                return false;
            }
            internal void Advance(CelestialBody body,Strip item,bool physical,RaycastHit[] hits){
                float length=item.Deck.size.z;
                int last=(int)Math.Ceiling(length/60);
                var root=item.Root.transform;
                // Translate along the midpoint normal, even for a pitched strip.
                Vector3 up=body.GetSurfaceNVector(item.Row.Lat,item.Row.Lon);
                if(row<=last){
                    int stop=Math.Min(last+1,row+4);
                    for(;row<stop;row++){
                        float z=item.Deck.center.z+length*((float)row/last-.5f);
                        for(int i=-1;i<=1;i++){
                            var p=new Vector3(i*item.Row.Width*.5f,0,z);
                            float lift=Lift(body,root.TransformPoint(p),up,hits);
                            if(lift>peak){peak=lift;station=p;}
                        }
                    }
                    return;
                }
                row=0;Next=Time.unscaledTime+2;
                float required=peak;peak=0;
                // Confirm the crest in a later floating-origin frame. Leave
                // small numerical noise alone and never lower a live surface.
                if(required<.04f)return;
                required=Math.Min(required,Lift(body,root.TransformPoint(station),up,hits));
                if(required<.04f)return;
                if(physical && Occupied(body,item,required)){
                    if(!warned)Debug.LogWarning("[ReCivil] "+item.Row.Code+" "+item.Row.Low+
                        " terrain correction deferred while the wheel deck is occupied.");
                    warned=true;return;
                }
                item.Alt.Height+=required;
                item.Rebase(body);
                if(item.Ground!=null){item.Ground=null;item.RefreshGround=true;}
                Debug.Log("[ReCivil] "+item.Row.Code+" "+item.Row.Low+" raised to clear live terrain by "+
                    required.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" m.");
            }
        }
        readonly RaycastHit[] terrainHits=new RaycastHit[16];
        float nextDeckCheck;
        int deckCursor;
        void ReconcileTerrain(CelestialBody body,double lat,double lon,bool physical){
            if(Time.unscaledTime<nextDeckCheck || (TimeWarp.CurrentRate>1f && TimeWarp.WarpMode==TimeWarp.Modes.HIGH))return;
            nextDeckCheck=Time.unscaledTime+.04f;
            for(int i=0;i<live.Count;i++){
                if(deckCursor>=live.Count)deckCursor=0;
                var item=live[deckCursor++];
                double range=item.Deck.size.z*.5+3500;
                if(Time.unscaledTime<item.Survey.Next || item.Row.Range2(lat,lon)>range*range || item.Busy)continue;
                item.Survey.Advance(body,item,physical,terrainHits);
                break;
            }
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
                from,to,r.ApronAlong,item.Ground?.ArrestorRise??0,item.Plan);
            // Keep one eligibility check for every surveyed approach. A missing
            // guide is a supported result and does not touch the wheel surface.
            if(item.Ground==null)item.Ground=ApproachGround.Create(r,item.Alt,item.Reversed,art);
            item.Ground?.Apply(art);
            string key="apron/"+r.Code+"/"+r.Low;
            var skin=art.FlightSurface(out var buildings);
            var sections=buildings==null?null:new FacilitySections(buildings,key);
            var deckKey=DeckKey(r);
            var pavement=new FacilitySections(skin,deckKey,Batch.DeckSpan,deckWidth:r.Width,
                start:item.Deck.center.z-item.Deck.size.z*.5f,end:item.Deck.center.z+item.Deck.size.z*.5f,taxiSide:item.Plan.Side);
            Mesh next=skin.Upload("ReCivil "+r.Code+" "+r.Low);
            if(item.Mesh)Object.Destroy(item.Mesh);
            item.Mesh=next;
            item.Root.GetComponent<MeshFilter>().sharedMesh=next;
            item.Root.GetComponent<MeshRenderer>().sharedMaterial=material;
            item.Skin.Bind(damage,deckKey,item.Root,pavement,false);
            item.Contact.Dispose();
            if(item.Terminal)Object.Destroy(item.Terminal);
            if(buildings!=null){
                if(!item.Concourse){
                    item.Concourse=new GameObject("Airport structures",typeof(MeshFilter),typeof(MeshRenderer)){layer=15};
                    item.Concourse.transform.SetParent(item.Root.transform,false);
                }
                item.Concourse.SetActive(true);
                item.Terminal=buildings.Upload(key);
                item.Concourse.GetComponent<MeshFilter>().sharedMesh=item.Terminal;
                item.Concourse.GetComponent<MeshRenderer>().sharedMaterial=material;
                item.Contact.Bind(damage,key,item.Concourse,sections);
            }else if(item.Concourse)item.Concourse.SetActive(false);
            item.Detail=detail;item.RefreshGround=false;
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
                    item.Wheels(damage,false,false);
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
                    item.Wheels(damage,false,false);
                    // Bare strips have no hidden work once their decks are off.
                    // Surveyed terminal roots follow the body separately.
                    if(item.Registered)item.Rebase(earth);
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
                    if(side!=0){
                        if(r.Code!="KTTS")item.Plan=new TaxiPlan((float)r.Length,r.Width,1,true,r.Lit,r.ApronAlong);
                    }else if(parallel.TryGetValue(r,out int direction)){
                        var axis=Course(r);
                        var reach=axis*(float)(r.Length*.5);
                        var off=new Vector2(axis.y,-axis.x)*(direction*60);
                        if(!Intersects(stock,r.Lat,r.Lon,off-reach,off+reach,62))
                            item.Plan=new TaxiPlan((float)r.Length,r.Width,direction,false,r.Lit);
                    }
                    live.Add(item);
                    if(!render)built=true;
                    item.Root.layer=15;
                    item.Deck=item.Root.AddComponent<BoxCollider>();
                    // Match the painted edges in the model frame, even before the first mesh.
                    Extensions(r,out float a,out float b);
                    float span=(float)r.Length+(a+b),centre=(b-a)*(item.Reversed?-.5f:.5f);
                    item.Deck.size=new Vector3(r.Width,.45f,span);
                    item.Deck.center=new Vector3(0,-.225f,centre);
                }
                if(render && !built && !item.Busy){
                    double d=r.Range2(lat,lon);
                    double cutoff=((lite?1900:4100)+(item.Detail?550:0))*(.18+.82*precision);
                    bool detail=d<cutoff*cutoff;
                    if(!detail && r.Code=="ZSPD" && terminals.ContainsKey(r))
                        detail=PudongRange2(r,lat,lon)<cutoff*cutoff;
                    // A live deck correction also invalidates approach heights.
                    bool fit=item.Ground!=null && !item.Ground.Ready && FitApproach(item,earth);
                    if(fit || !item.Mesh || item.RefreshGround || item.Detail!=detail || item.Mapped && !surveyed.Mapped(r.Code)){
                        Model(item,material,detail);built=true;
                    }
                }
                Area.ShowSurface(item.Root,render,ref item.MapHidden);
                item.Wheels(damage,surfaces,taxi && (item.Plan.Count!=0 || r.Code=="KTTS"));
                item.Rebase(earth);
            }
            if(!built)ReconcileTerrain(earth,lat,lon,surfaces);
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
            if(local==null || local.ApronObstructed || fields.Closed(local,true) || !fields.Terminal(local,out int side))return false;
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
            airDeck=LaunchSettings.RunwayContact;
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
            if(fields!=null && fields.Closed(r,apronSide!=0))return;
            double lat,lon,bearing;
            if(apronSide!=0)bearing=r.ApronSpawn(apronSide,out lat,out lon);
            else{r.Spawn(reverse,out lat,out lon);bearing=r.Bearing(reverse);}
            double height=18;
            if(airVisible && airDeck){
                var plane=fields?.DepartureDatum(earth,r)??Airfields.Datum(earth,r);
                double deck=r.DeckAltitude(earth.Radius,plane,lat,lon);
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
