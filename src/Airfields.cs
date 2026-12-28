using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ReCivil {
    internal sealed class Airfields : IDisposable {
        sealed class Strip {
            internal Runway Row;
            internal double Alt;
            internal GameObject Root;
            internal Mesh Mesh;
            internal bool Detail,Reversed;
            internal BoxCollider Deck;
            BoxCollider[] taxi;
            internal void Taxi(bool enabled){
                if(enabled && taxi==null){
                    taxi=new BoxCollider[4];
                    for(int i=0;i<taxi.Length;i++){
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
                Root.transform.SetPositionAndRotation(body.GetWorldSurfacePosition(Row.Lat,Row.Lon,Alt),
                    Quaternion.LookRotation(north,up)*Quaternion.Euler(0,(float)Row.Heading+(Reversed?180:0),0));
            }
            internal void Release(){
                if(Root){Root.SetActive(false);Object.Destroy(Root);}
                if(Mesh)Object.Destroy(Mesh);
            }
        }
        readonly List<Strip> live=new List<Strip>();
        readonly List<Runway> nearby=new List<Runway>();
        internal readonly List<Runway> Rows;
        readonly RunwayIndex index;
        readonly List<Runway> scratch=new List<Runway>();
        readonly Dictionary<Runway,int> terminals=new Dictionary<Runway,int>();
        float scan;
        double lastLat,lastLon;
        public Airfields(string folder){
            Rows=Runway.Read(Path.Combine(folder,"airports.tsv"));
            index=new RunwayIndex(Rows);
            foreach(var r in Rows)if(r.Primary){
                index.Query(r.Lat,r.Lon,5000,scratch);
                int side=Clear(r,1)?1:Clear(r,-1)?-1:0;
                if(side!=0)terminals.Add(r,side);
            }
        }
        public bool Terminal(Runway r,out int side)=>terminals.TryGetValue(r,out side);
        public void Protect(Grid g){
            index.Query(g.Lat,g.Lon,g.Size*.72+3800,scratch);
            var corner=Vector2.one*(g.Size*.5f);
            foreach(var r in scratch){
                var a=g.Local(r.A,r.B);var b=g.Local(r.C,r.D);
                var axis=(b-a).normalized;
                Add(g,new Grid.Clearance(a-axis*45,b+axis*45,r.Width+34),corner);
                if(!terminals.TryGetValue(r,out int side))continue;
                var right=new Vector2(axis.y,-axis.x)*side;
                var centre=(a+b)*.5f+right*216;
                Add(g,new Grid.Clearance(centre-axis*225,centre+axis*225,242),corner);
                Add(g,new Grid.Clearance(a+right*105,b+right*105,36),corner);
            }
        }
        static void Add(Grid g,Grid.Clearance zone,Vector2 corner){
            if(!zone.Overlaps(-corner,corner))return;
            if(g.Clearances==null)g.Clearances=new List<Grid.Clearance>();
            g.Clearances.Add(zone);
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
        internal static double Datum(CelestialBody body,Runway r){
            double height=0;
            // One level physical surface shared by the paint, the wheel collider and the spawn point.
            for(int i=0;i<=12;i++){
                r.At(i/12.0,out double lat,out double lon);
                double y=body.TerrainAltitude(lat,lon,true);
                if(!(y>=-12000 && y<20000))throw new InvalidDataException("Terrain unavailable at "+r.Code);
                height=Math.Max(height,y);
            }
            return height+.24;
        }
        void Model(Strip item,Material material,bool detail){
            var r=item.Row;
            var art=new Batch();
            // Turning the whole model moves the concourse without reflecting text or triangle winding.
            // Swap end labels so both survey thresholds retain their original designators.
            bool terminal=terminals.TryGetValue(r,out int side);
            item.Reversed=side<0;
            AirfieldArt.Build(art,(float)r.Length,r.Width,item.Reversed?r.High:r.Low,
                item.Reversed?r.Low:r.High,r.Lit,terminal,detail,r.Code,
                item.Reversed?r.HighOffset:r.LowOffset,item.Reversed?r.LowOffset:r.HighOffset,r.Concrete);
            Mesh next=art.Upload("ReCivil "+r.Code+" "+r.Low);
            if(item.Mesh)Object.Destroy(item.Mesh);
            item.Mesh=next;
            item.Root.GetComponent<MeshFilter>().sharedMesh=next;
            item.Root.GetComponent<MeshRenderer>().sharedMaterial=material;
            item.Detail=detail;
        }
        public void Tick(CelestialBody earth,Material material,double lat,double lon,bool active,bool lite,bool surfaces,bool taxi){
            if(!active){Dispose();return;}
            if(Time.unscaledTime>=scan || Math.Abs(lat-lastLat)>.025 || Math.Abs(Runway.Delta(lon-lastLon))>.025){
                lastLat=lat;lastLon=lon;
                scan=Time.unscaledTime+.65f;
                nearby.Clear();
                int limit=lite?5:12;
                double radius=lite?6500:12500;
                index.Query(lat,lon,radius,nearby);
                nearby.Sort((a,b)=>a.Range2(lat,lon).CompareTo(b.Range2(lat,lon)));
                if(nearby.Count>limit)nearby.RemoveRange(limit,nearby.Count-limit);
                for(int i=live.Count-1;i>=0;i--)if(!nearby.Contains(live[i].Row)){
                    live[i].Release();live.RemoveAt(i);
                }
            }
            // Bound mesh construction and terrain reads to one strip per frame.
            bool built=false;
            foreach(var r in nearby){
                Strip item=null;
                foreach(var s in live)if(s.Row==r){item=s;break;}
                double d=r.Range2(lat,lon);
                double cutoff=(lite?1900:4100)+(item!=null && item.Detail?550:0);
                bool detail=d<cutoff*cutoff;
                if(item==null){
                    if(built)continue;
                    item=new Strip{Row=r,Alt=Datum(earth,r),Root=new GameObject("ReCivil "+r.Code+" "+r.Low,typeof(MeshFilter),typeof(MeshRenderer))};
                    live.Add(item);
                    item.Root.layer=15;
                    item.Deck=item.Root.AddComponent<BoxCollider>();
                    item.Deck.size=new Vector3(r.Width,.45f,(float)r.Length);
                    item.Deck.center=new Vector3(0,-.225f,0);
                }
                if(!built && (!item.Mesh || item.Detail!=detail)){Model(item,material,detail);built=true;}
                item.Deck.enabled=surfaces;
                item.Taxi(surfaces && taxi && r.Primary && terminals.ContainsKey(r));
                item.Rebase(earth);
            }
        }
        public void Dispose(){
            foreach(var item in live)item.Release();
            live.Clear();nearby.Clear();scan=0;
        }
    }
    public sealed partial class Flight {
        Airfields fields;
        readonly Starbase starbase=new Starbase();
        bool airVisible,airDeck,taxiDeck,airMenu,stockDepartures,starbaseVab;
        readonly Dictionary<string,string> ends=new Dictionary<string,string>();
        string airQuery="";
        int airPage;
        readonly List<Runway> matches=new List<Runway>();
        readonly HashSet<string> launch=new HashSet<string>(StringComparer.Ordinal);
        void StartFields(){
            airVisible=Read("airfields",1)!=0;
            stockDepartures=Read("sph",0)!=0;
            starbaseVab=Read("starbaseVab",0)!=0;
            airDeck=Read("runwayContact",0)!=0;
            taxiDeck=Read("taxiContact",0)!=0;
            foreach(string key in PlayerPrefs.GetString(Preference+"departures","").Split(','))
                if(key.Length>0){
                    launch.Add(key);ends[key]=PlayerPrefs.GetString(Preference+"end."+key,"");
                }
            try{fields=new Airfields(Folder);FindFields();}
            catch(Exception e){Debug.LogWarning("[ReCivil] Airport data unavailable: "+e.Message);}
        }
        void FindFields(){
            matches.Clear();airPage=0;
            string query=airQuery.Trim();
            int exact=0;
            foreach(var row in fields.Rows){
                if(query.Length==0){
                    if(launch.Contains(row.Code))matches.Add(row);
                    continue;
                }
                int rank=row.SearchRank(query);
                if(rank==0)matches.Insert(exact++,row);
                else if(rank>0)matches.Add(row);
            }
        }
        void Departure(Runway r,bool reverse,int apronSide=0){
            double lat,lon,bearing;
            if(apronSide!=0)bearing=r.ApronSpawn(apronSide,out lat,out lon);
            else{r.Spawn(reverse,out lat,out lon);bearing=r.Bearing(reverse);}
            SetCoords(lat,lon);
            headingText=bearing.ToString("0.##",Inv);
            double height=18;
            if(airVisible && airDeck){
                height+=Math.Max(0,Airfields.Datum(earth,r)-Math.Max(0,earth.TerrainAltitude(lat,lon,true)));
            }
            heightText=Math.Ceiling(height).ToString(Inv);pitchText="0";easeDown=true;
            airMenu=false;scroll=Vector2.zero;
        }
        void Departures(){
            if(fields==null)return;
            if(GUILayout.Button((airMenu?"−  ":"+  ")+Texts.T("air.departures")+"  ·  "+launch.Count))airMenu=!airMenu;
            if(!airMenu)return;
            bool stock=GUILayout.Toggle(stockDepartures,Texts.T("air.sph"));
            if(stock!=stockDepartures){
                stockDepartures=stock;
                PlayerPrefs.SetInt(Preference+"sph",stock?1:0);
                PlayerPrefs.Save();
            }
            bool vab=GUILayout.Toggle(starbaseVab,Texts.T("star.vab"));
            if(vab!=starbaseVab){
                starbaseVab=vab;PlayerPrefs.SetInt(Preference+"starbaseVab",vab?1:0);PlayerPrefs.Save();Reload();
            }
            GUILayout.Label(Texts.T("air.find"),dim);
            GUI.SetNextControlName("recivil-place-airport");
            string next=GUILayout.TextField(airQuery,64);
            if(next!=airQuery){airQuery=next;FindFields();}
            const int pageSize=8;
            if(matches.Count>pageSize){
                int pages=(matches.Count+pageSize-1)/pageSize;
                GUILayout.BeginHorizontal();
                if(GUILayout.Button("◀",GUILayout.Width(62)))airPage=(airPage+pages-1)%pages;
                GUILayout.FlexibleSpace();GUILayout.Label((airPage+1)+" / "+pages);GUILayout.FlexibleSpace();
                if(GUILayout.Button("▶",GUILayout.Width(62)))airPage=(airPage+1)%pages;
                GUILayout.EndHorizontal();
            }
            for(int i=airPage*pageSize;i<matches.Count && i<(airPage+1)*pageSize;i++){
                var r=matches[i];
                GUILayout.BeginHorizontal();
                bool selected=launch.Contains(r.Code);
                bool flip=GUILayout.Button(selected?"★":"☆",GUILayout.Width(36));
                GUILayout.Label(r.Code+(r.Iata.Length==0?"":" / "+r.Iata)+" · "+r.Name+"  ·  "+Math.Round(r.Length)+" m",caption,GUILayout.ExpandWidth(true));
                if(GUILayout.Button(r.Low,GUILayout.Width(55)))Departure(r,false);
                if(GUILayout.Button(r.High,GUILayout.Width(55)))Departure(r,true);
                GUILayout.EndHorizontal();
                if(flip){
                    if(selected){
                        launch.Remove(r.Code);ends.Remove(r.Code);PlayerPrefs.DeleteKey(Preference+"end."+r.Code);
                    }else{launch.Add(r.Code);ends[r.Code]="";}
                    PlayerPrefs.SetString(Preference+"departures",string.Join(",",launch));
                    PlayerPrefs.Save();FindFields();break;
                }
                int apronSide=0;
                bool apron=airVisible && airDeck && taxiDeck && fields.Terminal(r,out apronSide);
                if(apron && GUILayout.Button(Texts.T("air.apron")+"  ·  "+r.Code))Departure(r,false,apronSide);
                if(selected && stockDepartures){
                    string choice=ends[r.Code];
                    bool match=r.IsChoice(choice,out bool reversed) || (choice.Length==0 && r.Primary);
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(Texts.T("air.end"),dim,GUILayout.ExpandWidth(true));
                    if(apron && GUILayout.Button((choice==Runway.ApronChoice?"● ":"○ ")+Texts.T("air.apronShort"))){
                        ends[r.Code]=Runway.ApronChoice;
                        PlayerPrefs.SetString(Preference+"end."+r.Code,Runway.ApronChoice);PlayerPrefs.Save();
                    }
                    for(int j=0;j<2;j++){
                        bool reverse=j==1;
                        if(GUILayout.Button((match && reversed==reverse?"● ":"○ ")+(reverse?r.High:r.Low),GUILayout.Width(71))){
                            ends[r.Code]=r.Choice(reverse);
                            PlayerPrefs.SetString(Preference+"end."+r.Code,ends[r.Code]);PlayerPrefs.Save();
                        }
                    }
                    GUILayout.EndHorizontal();
                    if(!apron && r.Primary && choice==Runway.ApronChoice)GUILayout.Label(Texts.T("air.apronOff"),dim);
                }
            }
            if(GUILayout.Button("Starbase  ·  "+Texts.T("star.title"))){
                SetCoords(Starbase.Lat,Starbase.Lon);heightText="220";headingText="0";pitchText="90";easeDown=false;
                airMenu=false;scroll=Vector2.zero;
            }
        }
    }
}
