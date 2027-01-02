using System;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;
using UnityEngine;

namespace ReCivil
{
    public sealed class Grid
    {
        public struct PlantRule {
            public double Lat,Lon;
            public float Radius;
            public byte Flag;
        }
        public PlantRule[] Rules;
        public string ModelDirectory;
        // Oriented footprints in the same local metre frame as mapped parcels.
        public struct Clearance {
            public readonly Vector2 Centre,Along,Right;
            public readonly float HalfLength,HalfWidth;
            // An architectural envelope may extend beyond the pavement.
            // Only pre-surveyed garden beds can use that extra space.
            public readonly bool AllowsBeds;
            public Clearance(Vector2 a,Vector2 b,float width,bool allowsBeds=false){
                AllowsBeds=allowsBeds;
                Centre=(a+b)*.5f;Along=(b-a).normalized;
                Right=new Vector2(Along.y,-Along.x);
                HalfLength=(b-a).magnitude*.5f;HalfWidth=width*.5f;
            }
            public Clearance Offset(Vector2 delta,float margin){
                Vector2 axis=Along*(HalfLength+margin),p=Centre+delta;
                return new Clearance(p-axis,p+axis,2*(HalfWidth+margin),AllowsBeds);
            }
            public bool Contains(Vector2 point,float margin){
                var d=point-Centre;
                return Mathf.Abs(Vector2.Dot(d,Along))<=HalfLength+margin &&
                    Mathf.Abs(Vector2.Dot(d,Right))<=HalfWidth+margin;
            }
            // Intersect a segment in the measured local frame. A path may
            // completely cross a strip with neither endpoint on the pavement.
            public bool Cut(Vector2 a,Vector2 b,float extra,out float enter,out float exit){
                enter=0;exit=1;
                var d=b-a;
                Vector2 p=a-Centre;
                return Axis(Vector2.Dot(p,Along),Vector2.Dot(d,Along),HalfLength+extra,ref enter,ref exit) &&
                       Axis(Vector2.Dot(p,Right),Vector2.Dot(d,Right),HalfWidth+extra,ref enter,ref exit);
            }
            static bool Axis(float p,float d,float half,ref float lo,ref float hi){
                if(Mathf.Abs(d)<1e-6f)return Mathf.Abs(p)<=half;
                float a=(-half-p)/d,b=(half-p)/d;
                lo=Mathf.Max(lo,Mathf.Min(a,b));hi=Mathf.Min(hi,Mathf.Max(a,b));
                return lo<hi;
            }
            public bool Overlaps(Vector2 min,Vector2 max){
                var half=(max-min)*.5f;
                var delta=(max+min)*.5f-Centre;
                float u=Mathf.Abs(Along.x),v=Mathf.Abs(Along.y);
                return Mathf.Abs(delta.x)<=half.x+HalfLength*u+HalfWidth*v &&
                    Mathf.Abs(delta.y)<=half.y+HalfLength*v+HalfWidth*u &&
                    Mathf.Abs(Vector2.Dot(delta,Along))<=HalfLength+half.x*u+half.y*v &&
                    Mathf.Abs(Vector2.Dot(delta,Right))<=HalfWidth+half.x*v+half.y*u;
            }
            public List<Vector2> Ring(){
                var along=HalfLength*Along;var across=HalfWidth*Right;
                return new List<Vector2>{Centre-along-across,Centre+along-across,Centre+along+across,Centre-along+across};
            }
        }
        public List<Clearance> Clearances;
        // Vehicle routing has its own reservations. Never feed these into
        // road art, street lighting, pedestrian paths or terrain clearing.
        internal sealed class TrafficArea {
            internal readonly TrafficArea Next;
            readonly Clearance box;
            readonly Vector2[][] rings;
            readonly Vector2 lo,hi;
            internal TrafficArea(TrafficArea next,Clearance bounds){
                Next=next;box=bounds;
                var d=new Vector2(Mathf.Abs(box.Along.x)*box.HalfLength+Mathf.Abs(box.Right.x)*box.HalfWidth,
                                  Mathf.Abs(box.Along.y)*box.HalfLength+Mathf.Abs(box.Right.y)*box.HalfWidth);
                lo=box.Centre-d;hi=box.Centre+d;
            }
            TrafficArea(TrafficArea next,List<List<Vector2>> paths){
                Next=next;
                rings=new Vector2[paths.Count][];
                lo=Vector2.one*float.PositiveInfinity;hi=Vector2.one*float.NegativeInfinity;
                for(int j=0;j<paths.Count;j++){
                    var ring=rings[j]=paths[j].ToArray();
                    foreach(var p in ring){lo=Vector2.Min(lo,p);hi=Vector2.Max(hi,p);}
                }
            }
            internal static TrafficArea Snapshot(Grid g,List<Feature> data){
                // Read a single immutable head. Do not retain a mutable feature,
                // live site, active airport set, or any catalogue scratch list.
                var result=g.trafficArea;
                foreach(var f in data)if((f.Class=="aerodrome" || f.Class=="apron" || f.Class=="runway" || f.Class=="taxiway") && f.Type==3 && f.Paths.Count>0)
                    result=new TrafficArea(result,f.Paths);
                return result;
            }
            bool Near(Vector2 a,Vector2 b,float m){
                return Mathf.Max(a.x,b.x)>=lo.x-m && Mathf.Min(a.x,b.x)<=hi.x+m &&
                       Mathf.Max(a.y,b.y)>=lo.y-m && Mathf.Min(a.y,b.y)<=hi.y+m;
            }
            bool Inside(Vector2 p,float m){
                if(!Near(p,p,m))return false;
                if(rings==null)return box.Contains(p,m);
                bool inside=false;
                foreach(var ring in rings){
                    if(ring.Length<3)continue;
                    var a=ring[ring.Length-1];
                    foreach(var b in ring){
                        if((b.y>p.y)!=(a.y>p.y) && p.x<(a.x-b.x)*(p.y-b.y)/(a.y-b.y)+b.x)inside=!inside;
                        if(m>0){
                            var d=b-a;
                            var q=a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.000001f,d.sqrMagnitude));
                            if((p-q).sqrMagnitude<=m*m)return true;
                        }
                        a=b;
                    }
                }
                return inside;
            }
            internal bool Contains(Vector2 p,float m){
                for(var z=this;z!=null;z=z.Next)if(z.Inside(p,m))return true;
                return false;
            }
            internal bool Crosses(Vector2 a,Vector2 b,float m){
                for(var z=this;z!=null;z=z.Next)
                    if(z.Near(a,b,m) && z.rings==null && z.box.Cut(a,b,m,out _,out _))return true;
                return false;
            }
            static double Cross(Vector2 a,Vector2 b)=>a.x*(double)b.y-a.y*(double)b.x;
            // Return the excluded parameter intervals on the ORIGINAL line.
            // This retains the approach grade, direction and exterior stubs.
            internal void Cuts(Vector2 a,Vector2 b,float m,List<Vector2> cuts,List<float> crossings){
                cuts.Clear();
                for(var z=this;z!=null;z=z.Next){
                    if(!z.Near(a,b,m))continue;
                    if(z.rings==null){
                        if(z.box.Cut(a,b,m,out float start,out float end))cuts.Add(new Vector2(start,end));
                        continue;
                    }
                    var d=b-a;
                    float extra=m/Mathf.Max(.001f,d.magnitude);
                    crossings.Clear();crossings.Add(0);crossings.Add(1);
                    foreach(var ring in z.rings){
                        if(ring.Length<3)continue;
                        var u=ring[ring.Length-1];
                        foreach(var v in ring){
                            var side=v-u;
                            double k=Cross(d,side);
                            if(Math.Abs(k)>1e-9){
                                double t=Cross(u-a,side)/k, s=Cross(u-a,d)/k;
                                if(t>0 && t<1 && s>=0 && s<=1)crossings.Add((float)t);
                            }
                            u=v;
                        }
                    }
                    crossings.Sort();
                    for(int j=1;j<crossings.Count;j++){
                        float u=crossings[j-1],v=crossings[j];
                        if(v>u && z.Inside(a+d*((u+v)*.5f),0))
                            cuts.Add(new Vector2(Mathf.Max(0,u-extra),Mathf.Min(1,v+extra)));
                    }
                }
                if(cuts.Count>1)cuts.Sort((x,y)=>x.x.CompareTo(y.x));
            }
        }
        TrafficArea trafficArea;
        public void ExcludeTraffic(Clearance zone){
            if(Distant || !(zone.HalfLength>.01f && zone.HalfWidth>0))return;
            var reach=Vector2.one*(Size*.5f+24);
            if(zone.Overlaps(-reach,reach))trafficArea=new TrafficArea(trafficArea,zone);
        }
        public bool TrafficExcluded(Vector2 point,float margin=0)=>trafficArea!=null && trafficArea.Contains(point,margin);
        public bool TrafficExcluded(Vector2 a,Vector2 b,float margin)=>trafficArea!=null && trafficArea.Crosses(a,b,margin);
        // Stock flight surfaces and dedicated apron and pad geometry clip traffic.
        public List<Clearance> RouteExclusions;
        // Read survey polygons only on the tile worker, after the transport
        // layer is known. Buildings and traffic use different exclusions.
        public List<Action<List<RoadFloor>>> FloorSources;
        public List<Func<RoadFloor>> BridgeSources;
        // A deck can extend outside the tile containing its reference point.
        // Keep the survey coordinates until the main thread has sampled them.
        public sealed class DeckDatum {
            public readonly Vector2 Origin;
            public readonly double Lat,Lon;
            public float Height=float.NaN;
            public DeckDatum(Vector2 origin,double lat,double lon){Origin=origin;Lat=lat;Lon=lon;}
            public void SetHeight(double altitude,double radius){
                if(altitude>=-12000 && altitude<20000 && radius>1000)
                    Height=(float)(Math.Max(0,altitude)-Origin.sqrMagnitude/(2*radius));
            }
        }
        public List<DeckDatum> DeckDatums;
        internal bool DeckHeight(Vector2 origin,out float h){
            if(DeckDatums!=null)foreach(var sample in DeckDatums){
                if(!sample.Origin.Equals(origin) || float.IsNaN(sample.Height))continue;
                h=sample.Height;
                return true;
            }
            h=H(origin);
            return Mathf.Abs(origin.x)<=Size*.5f && Mathf.Abs(origin.y)<=Size*.5f;
        }
        public List<Func<Vector2,bool>> TerminalPlots;
        public List<Gardens.Bed> Beds;
        public PlacedSite[] Sites;
        public bool SatelliteChecked;
        public const int N=16384, Steps=48;
        public const double R=6371010, Rad=Math.PI/180;
        public readonly int X,Y;
        public readonly double Lat,Lon,Cos;
        public readonly float Size;
        public readonly float[] Heights=new float[(Steps+1)*(Steps+1)];
        public const int LidarSize=768;
        public byte[] Lidar,Cover,TreePoints,Ortho,Vision,Lanes;
        public bool Historic;
        // Set by the scheduler before reading any data. A promoted tile uses a fresh Grid.
        public bool Distant,ForestBackdrop,Parking;
        public int Complexity=2;
        public byte Climate;
        internal Lazy<TreeCoverMap> TreeCover;
        internal TreeCoverMap.Window DensityWindow;
        internal bool MixedForest;
        public bool SparseHabitat;
        public bool Imagery=true;
        static byte[] Layer(string path,int limit,int multiple) {
            if(!File.Exists(path))return null;
            using(var stream=new GZipStream(File.OpenRead(path),CompressionMode.Decompress))
            using(var data=new MemoryStream()){
                byte[] scratch=new byte[8192];int n;
                while((n=stream.Read(scratch,0,scratch.Length))!=0){
                    if(data.Length+n>limit)throw new InvalidDataException(path);
                    data.Write(scratch,0,n);
                }
                if(data.Length==0 || data.Length%multiple!=0)throw new InvalidDataException(path);
                return data.ToArray();
            }
        }
        // A truncated optional classification must not discard the vector
        // roads, water, buildings or registered trees from the same district.
        static byte[] SurfaceMask(string path,int size){
            try{return Layer(path,size,size);}
            catch(InvalidDataException){return null;}
            catch(IOException){return null;}
            catch(UnauthorizedAccessException){return null;}
        }
        public void ReadCover(string folder){
            Cover=SurfaceMask(Path.Combine(folder,"Cover",Id+".wc"),65536);
        }
        string deferredOrtho;
        internal byte[] DeferredRoads;
        internal void ReadRoofConstraints(bool required){
            if(required && deferredOrtho!=null)Ortho=SurfaceMask(deferredOrtho,1048576);
            deferredOrtho=null;
        }
        public void ReadLidar(string folder) {
            if(Imagery){
                string pathOrtho=Path.Combine(folder,"Ortho",Id+".ort");
                if(Distant)deferredOrtho=pathOrtho;
                else Ortho=SurfaceMask(pathOrtho,1048576);
                Vision=Layer(Path.Combine(folder,"Vision",Id+".vision"),12000000,1);
                Lanes=Layer(Path.Combine(folder,"Ortho",Id+".lanes"),4000000,1);
            }
            ReadCover(folder);
            if(!Distant)TreePoints=Layer(Path.Combine(folder,"Trees",Id+".pts"),600000,6);
            string path=Path.Combine(folder,"LiDAR",Id+".agl");
            if(!File.Exists(path))return;
            var data=new byte[LidarSize*LidarSize];
            using(var reader=new GZipStream(File.OpenRead(path),CompressionMode.Decompress)){
                int offset=0,n;
                while(offset<data.Length && (n=reader.Read(data,offset,data.Length-offset))>0)offset+=n;
                if(offset!=data.Length)throw new InvalidDataException("LiDAR height grid truncated");
            }
            Lidar=data;
        }
        public string Id => X+"-"+Y;
        public static double TileX(double lon) => (lon+180)/360*N;
        public static double TileY(double lat) => (1-Math.Log(Math.Tan(Math.PI/4+lat*Rad/2))/Math.PI)*N/2;
        public static double Latitude(double y) => Math.Atan(Math.Sinh(Math.PI*(1-2*y/N)))/Rad;
        public readonly bool NearBridge;
        readonly Vector2 bridgeCentre,bridgeAxis;
        public bool BrooklynPoint(Vector2 p,out float x,out float z){
            if(!NearBridge){x=z=0;return false;}
            Vector2 d=p-bridgeCentre;
            x=d.x*bridgeAxis.x+d.y*bridgeAxis.y;z=d.y*bridgeAxis.x-d.x*bridgeAxis.y;
            return Math.Abs(x)<780 && Math.Abs(z)<26;
        }
        public float Deck(Vector2 p,float rawHeight){
            if(!BrooklynPoint(p,out var x,out var z))return rawHeight;
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(527,763,Math.Abs(x)));
            return Mathf.Lerp(Landmark.BrooklynRoad(Mathf.Clamp(x,-526.6182f,526.6182f)),rawHeight,blend);
        }
        public Grid(int x,int y) {
            X=(x%N+N)%N; Y=y;
            Lon=(X+.5)*360/N-180; Lat=Latitude(y+.5); Cos=Math.Cos(Lat*Rad);
            Size=(float)(Cos*2*Math.PI*R/N);
            NearBridge=Math.Abs(Lat-40.7057)<.025 && Math.Abs(Lon+73.99635)<.026;
            if(NearBridge){
                var site=Landmark.Brooklyn;
                bridgeCentre=Local(site.Lat,site.Lon);
                bridgeAxis=new Vector2(Mathf.Cos(site.Angle),Mathf.Sin(site.Angle));
            }
        }
        public Vector2 Local(double lat,double lon) {
            double dx=(TileX(lon)-X-.5);
            dx-=Math.Round(dx/N)*N;
            return new Vector2((float)(dx*Size),(float)((Y+.5-TileY(lat))*Size));
        }
        public float H(Vector2 p) {
            float x=Mathf.Clamp((p.x/Size+.5f)*Steps,0,Steps), y=Mathf.Clamp((p.y/Size+.5f)*Steps,0,Steps);
            int a=Math.Min((int)x,Steps-1),b=Math.Min((int)y,Steps-1), i=b*(Steps+1)+a,j=i+Steps+1;
            return Mathf.Lerp(Mathf.Lerp(Heights[i],Heights[i+1],x-a),Mathf.Lerp(Heights[j],Heights[j+1],x-a),y-b);
        }
    }

    public sealed class Feature
    {
        public string Layer,Class="",Sub="",Bridge="";
        public float H,Min;
        public int Type,Year,Level,Oneway;
        public bool Survey,Hide,FromImage,StreamedRoof;
        public List<List<Vector2>> Paths=new List<List<Vector2>>();
        internal Dictionary<List<Vector2>,BridgeGrade[]> Grades;
        internal Feature WithGrades(){
            var copy=(Feature)MemberwiseClone();
            copy.Grades=new Dictionary<List<Vector2>,BridgeGrade[]>();
            return copy;
        }
        internal BridgeGrade Grade(List<Vector2> path,int j){
            return Grades!=null && Grades.TryGetValue(path,out var values)?values[j]:null;
        }
        public void Set(string key,object v) {
            switch(key) {
                case "class": Class=v as string;break;
                case "subclass": Sub=v as string;break;
                case "brunnel": Bridge=v as string;break;
                case "bridge":
                    // Raw vector layers keep the structural subtype on some
                    // viaducts instead of the generic transport feature flag.
                    if(v as string=="yes" || v as string=="viaduct" || v as string=="movable" ||
                       v is bool && (bool)v)Bridge="bridge";
                    break;
                case "building:part": if(v is string && Sub=="")Sub=(string)v;break;
                case "oneway": Oneway=v is double ? Math.Sign((double)v) : v as string=="-1"?-1:v as string=="yes"?1:0;break;
                case "layer":
                    if(v is double)Level=(int)(double)v;
                    else if(v is string && int.TryParse((string)v,System.Globalization.NumberStyles.Integer,
                        System.Globalization.CultureInfo.InvariantCulture,out int parsed))Level=parsed;
                    break;
                case "render_height": if(v is double)H=(float)(double)v;break;
                case "render_min_height": if(v is double)Min=(float)(double)v;break;
                case "height": if(H==0 && v is double)H=(float)(double)v;break;
                case "min_height": if(Min==0 && v is double)Min=(float)(double)v;break;
                case "year": if(v is double)Year=(int)(double)v;break;
                case "survey": Survey=true;break;
                case "hide_3d": Hide=v is bool && (bool)v;break;
            }
        }
    }

    // A bounded, schema-specific protobuf reader. Never follow URLs embedded in tile data.
    public static class Map
    {
        struct Reader
        {
            readonly byte[] bytes;
            int pos,end;
            public Reader(byte[] raw) {bytes=raw;pos=0;end=raw.Length;}
            public bool More => pos<end;
            public int Remaining => end-pos;
            void Check(int n) { if(n<0 || n>end-pos)throw new InvalidDataException("MVT length"); }
            public ulong Var() {
                ulong v=0;
                for(int s=0;s<64;s+=7) {
                    Check(1);byte b=bytes[pos++];v|=(ulong)(b&127)<<s;
                    if(b<128)return v;
                }
                throw new InvalidDataException("MVT varint");
            }
            public int Int() => checked((int)Var());
            public int Delta() { int a=unchecked((int)Var()); return (int)((uint)a>>1)^-(a&1); }
            public Reader Block() {
                int n=Int();Check(n); Reader r=this;r.end=pos+n;pos+=n;return r;
            }
            public string String() { Reader b=Block();return Encoding.UTF8.GetString(bytes,b.pos,b.end-b.pos); }
            public void Skip(int tag) {
                switch(tag&7) {
                    case 0: Var();break;
                    case 1: Check(8);pos+=8;break;
                    case 2: Block();break;
                    case 5: Check(4);pos+=4;break;
                    default: throw new InvalidDataException("MVT field");
                }
            }
            public object Value() {
                if(!More)return null;
                switch(Int()) {
                    case 10:return String();
                    case 21:Check(4);return (double)BitConverter.ToSingle(bytes,pos);
                    case 25:Check(8);return BitConverter.ToDouble(bytes,pos);
                    case 32:return (double)(long)Var();
                    case 40:return (double)Var();
                    case 48:return (double)Delta();
                    case 56:return Var()!=0;
                    default:return null;
                }
            }
        }
        public static List<Feature> Read(byte[] data,Grid g) {
            // The cache may append detected roofs after Read returns. Avoid decoding
            // road polylines on every distant tile just in case a roof cache exists.
            bool defer=g.Distant && g.Vision==null;
            var features=Decode(data,g,defer?Layers.Parcels:Layers.All);
            g.DeferredRoads=defer && g.Imagery?data:null;
            if(g.Vision!=null)foreach(var f in Decode(g.Vision,g))if(f.Layer=="building"){
                f.FromImage=true;features.Add(f);
            }
            g.Vision=null;
            if(!defer)AppendLanes(g,features);
            return features;
        }
        static void AppendLanes(Grid g,List<Feature> features){
            if(g.Lanes==null)return;
            foreach(var f in Decode(g.Lanes,g))if(f.Layer=="transportation"){
                f.FromImage=true;features.Add(f);
            }
            g.Lanes=null;
        }
        internal static void ResolveExclusions(Grid g,List<Feature> features,bool required){
            var raw=g.DeferredRoads;
            g.DeferredRoads=null;
            g.ReadRoofConstraints(required);
            if(!required){g.Lanes=null;return;}
            if(raw!=null)features.AddRange(Decode(raw,g,Layers.Exclusions));
            AppendLanes(g,features);
        }
        enum Layers { All,Parcels,Exclusions }
        static List<Feature> Decode(byte[] data,Grid g,Layers pass=Layers.All) {
            if(data.Length>2 && data[0]==31 && data[1]==139) {
                using(var z=new GZipStream(new MemoryStream(data),CompressionMode.Decompress))
                using(var stream=new MemoryStream()) {
                    var tmp=new byte[32768];int n;
                    while((n=z.Read(tmp,0,tmp.Length))>0) {
                        stream.Write(tmp,0,n);
                        if(stream.Length>24000000)throw new InvalidDataException("Large tile");
                    }
                    data=stream.ToArray();
                }
            }
            var result=new List<Feature>();var tile=new Reader(data);
            while(tile.More) {
                int t=tile.Int(); if(t!=26){tile.Skip(t);continue;}
                var r=tile.Block();string layer="";int extent=4096;
                var keys=new List<string>();var values=new List<object>();var features=new List<Reader>();
                while(r.More) {
                    int a=r.Int();
                    if(a==10){
                        layer=r.String();
                        if(pass!=Layers.All){
                            bool exclusion=layer=="transportation" || layer=="water";
                            if(exclusion!=(pass==Layers.Exclusions)){layer="";break;}
                        }
                    }
                    else if(a==18)features.Add(r.Block());
                    else if(a==26)keys.Add(r.String());
                    else if(a==34)values.Add(r.Block().Value());
                    else if(a==40)extent=r.Int();
                    else r.Skip(a);
                    if(features.Count>80000 || keys.Count+values.Count>120000)throw new InvalidDataException("Too many features");
                }
                if(layer!="building" && layer!="transportation" && layer!="landcover" && layer!="water" && layer!="landuse" && layer!="park")continue;
                if(extent<1 || extent>1000000)throw new InvalidDataException("Extent");
                foreach(var f0 in features) {
                    Reader f=f0,geom=default(Reader);
                    var obj=new Feature{Layer=layer};
                    while(f.More) {
                        int b=f.Int();
                        if(b==18) {
                            var tags=f.Block();
                            while(tags.More) {int k=tags.Int(),v=tags.Int();obj.Set(keys[k],values[v]);}
                        } else if(b==24)obj.Type=f.Int();
                        else if(b==34)geom=f.Block();
                        else f.Skip(b);
                    }
                    if(obj.Hide || (layer=="transportation"?obj.Type!=2:obj.Type!=3))continue;
                    int x=0,y=0,minimum=obj.Type==2?2:3;
                    List<Vector2> path=null;
                    while(geom.More) {
                        int cmd=geom.Int();int op=cmd&7,count=cmd>>3;
                        // Only lines and polygons reach this point. A MoveTo
                        // starts one path and a ClosePath closes one ring.
                        if(op==1 || op==7){
                            if(count!=1)throw new InvalidDataException("Geometry command count");
                            if(path!=null && path.Count>=minimum){obj.Paths.Add(path);path=null;}
                            // Clipping can leave an isolated corner. Keep the
                            // delta cursor and reuse its list for the next path.
                            else if(path!=null)path.Clear();
                            if(op==7)continue;
                            if(path==null)path=new List<Vector2>();
                        }else if(op!=2 || path==null || path.Count==0)
                            throw new InvalidDataException("Geometry command");
                        // Each point needs at least two varints in this geometry field.
                        if(count==0 || count>geom.Remaining/2)throw new InvalidDataException("Geometry");
                        for(int j=0;j<count;j++) {
                            x=checked(x+geom.Delta());y=checked(y+geom.Delta());
                            if(Math.Abs((long)x)>4L*extent || Math.Abs((long)y)>4L*extent)throw new InvalidDataException("Vertex");
                            path.Add(new Vector2(((float)x/extent-.5f)*g.Size,(.5f-(float)y/extent)*g.Size));
                        }
                    }
                    if(path!=null && path.Count>=minimum)obj.Paths.Add(path);
                    if(obj.Paths.Count>0)result.Add(obj);
                }
            }
            return result;
        }
    }
}
