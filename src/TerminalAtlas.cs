using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

namespace ReCivil {
    // RTM1 keeps only the spatial directory in memory. Each airport has its
    // own gzip member so a distant airport never triggers a world-wide decode.
    internal sealed class TerminalAtlas {
        internal struct Envelope {
            internal double Lat,Lon;
            internal Vector2 A,B;
            internal float Width;
        }
        internal struct Datum {
            internal readonly string Id;
            internal readonly Vector2 Centre;
            internal readonly Vector3 Origin;
            // The coordinate origin can lie in an empty courtyard. Sample on
            // the actual structure without translating its surveyed position.
            internal Datum(string id,Vector2 origin,Vector2 probeOffset=default){
                Id=id;
                Origin=new Vector3(origin.x,0,origin.y);
                Centre=origin+probeOffset;
            }
        }
        internal sealed class Entry {
            internal string Code;
            internal double Lat,Lon;
            internal int Start,Length;
            internal Envelope[] Zones;
            // A separate hall or control tower can stand well away from any
            // indexed passenger building. Its anchor drives both LOD and grade.
            internal Datum[] Outlying=Array.Empty<Datum>();
            internal Vector2 Local(double lat,double lon){
                return new Vector2((float)(Runway.Delta(lon-Lon)*111195*Math.Cos(Lat*Math.PI/180)),
                    (float)((lat-Lat)*111195));
            }
            internal double Distance2(double lat,double lon){
                var focus=Local(lat,lon);
                double best=focus.sqrMagnitude;
                foreach(var site in Outlying)best=Math.Min(best,(focus-site.Centre).sqrMagnitude);
                foreach(var zone in Zones){
                    Vector2 p=focus-Local(zone.Lat,zone.Lon)-zone.A;
                    Vector2 line=zone.B-zone.A;
                    float u=Mathf.Clamp01(Vector2.Dot(p,line)/Mathf.Max(.01f,line.sqrMagnitude));
                    float d=Mathf.Max(0,(p-line*u).magnitude-zone.Width*.5f);
                    best=Math.Min(best,d*d);
                }
                return best;
            }
        }
        internal sealed class Footprint {
            internal string Id;
            internal char Kind;
            internal float Height,Levels;
            internal Vector2[] Points;
            internal int[] Ends;
            internal int[] Roof;
        }
        internal sealed class Bridge {
            internal string Id,Owner;
            internal float Width;
            internal Vector2[] Path;
        }
        internal sealed class Site {
            internal Entry Field;
            internal Footprint[] Buildings;
            internal Bridge[] Bridges;
        }

        static InvalidDataException Bad()=>new InvalidDataException("Invalid airport survey index");
        static string Key(BinaryReader r) {
            int length=r.ReadByte();
            if(length<1 || length>31)throw Bad();
            var bytes=r.ReadBytes(length);
            if(bytes.Length!=length)throw Bad();
            return Encoding.ASCII.GetString(bytes);
        }
        static Vector2 Point(BinaryReader r)=>new Vector2(r.ReadInt16()*.1f,r.ReadInt16()*.1f);
        static bool Valid(double lat,double lon)=>Math.Abs(lat)<=90 && Math.Abs(lon)<=180;
        readonly string file;
        internal readonly Dictionary<string,Entry> Fields=new Dictionary<string,Entry>(StringComparer.Ordinal);
        internal TerminalAtlas(string folder){
            file=Path.Combine(folder,"airports.rtm");
            using(var input=File.OpenRead(file))
            using(var r=new BinaryReader(input)){
                if(r.ReadInt32()!=0x314d5452)throw Bad();
                int count=r.ReadInt32(),header=r.ReadInt32();
                if(count<=0 || header<0 || header>input.Length-12 || input.Length>int.MaxValue || count>header/28)throw Bad();
                int start=12+header,cursor=start;
                for(int i=0;i<count;i++){
                    var e=new Entry{Code=Key(r),Start=start+r.ReadInt32(),Length=r.ReadInt32()};
                    int n=r.ReadUInt16();
                    e.Lat=r.ReadDouble();e.Lon=r.ReadDouble();
                    if(n<1 || !Valid(e.Lat,e.Lon) || e.Start!=cursor || e.Length<18 ||
                        e.Length>input.Length-cursor || n*18>start-input.Position)throw Bad();
                    cursor+=e.Length;
                    e.Zones=new Envelope[n];
                    for(int j=0;j<n;j++){
                        var z=new Envelope{Lat=r.ReadInt32()*1e-7,Lon=r.ReadInt32()*1e-7,
                            A=Point(r),B=Point(r),Width=r.ReadUInt16()*.1f};
                        if(!Valid(z.Lat,z.Lon) || z.Width<=0 || z.A==z.B)throw Bad();
                        e.Zones[j]=z;
                    }
                    TerminalMesh.SetDatum(e);
                    Fields.Add(e.Code,e);
                }
                if(input.Position!=start || input.Length!=cursor)throw Bad();
            }
        }

        static Vector2 Origin(BinaryReader r,Entry e){
            double lat=r.ReadDouble(),lon=r.ReadDouble();
            if(!Valid(lat,lon))throw Bad();
            var p=e.Local(lat,lon);
            if(p.sqrMagnitude>16000*16000)throw Bad();
            return p;
        }
        // Neighbouring tiles and the visible terminal can share an immutable
        // decode. Keep weak references only, so departing an airport frees
        // its entire survey, even during a long transcontinental flight.
        readonly Dictionary<Entry,WeakReference<Site>> recent=new Dictionary<Entry,WeakReference<Site>>();
        internal Site Read(Entry e){
            lock(recent){
                if(recent.TryGetValue(e,out var handle) && handle.TryGetTarget(out var cached))return cached;
            }
            var site=Decode(e);
            lock(recent)recent[e]=new WeakReference<Site>(site);
            return site;
        }
        internal void Floors(Entry field,Vector2 origin,Vector2 corner,List<RoadFloor> floors){
            Site site;
            try{site=Read(field);}
            catch(IOException){return;}
            catch(InvalidDataException){return;}
            for(int i=0;i<site.Buildings.Length;i++){
                var b=site.Buildings[i];
                if(b.Kind=='B')continue; // Raised galleries retain the road below.
                var zone=field.Zones[i];
                var mid=origin+field.Local(zone.Lat,zone.Lon);
                var half=Vector2.one*(zone.Width*.5f+3);
                var lo=mid+Vector2.Min(zone.A,zone.B)-half;
                var hi=mid+Vector2.Max(zone.A,zone.B)+half;
                if(lo.x>corner.x || lo.y>corner.y || hi.x< -corner.x || hi.y< -corner.y)continue;
                if(field.Code=="ZSPD" && b.Id=="w39023151")
                    floors.Add(TerminalZSPD.GroundFloor(origin));
                else if(field.Code=="VIDP" && b.Id=="w1429256812")
                    floors.Add(TerminalVIDP.OneFloor(origin));
                else if(field.Code=="HECA" && b.Id=="w53579962")
                    floors.Add(TerminalHECA.GroundFloor(origin,0));
                else if(field.Code=="HECA" && b.Id=="w377221372")
                    floors.Add(TerminalHECA.GroundFloor(origin,1));
                else if(field.Code=="HECA" && b.Id=="w377221373")
                    floors.Add(TerminalHECA.GroundFloor(origin,2));
                else if(field.Code=="HECA" && b.Id=="w371191482")
                    floors.Add(TerminalHECA.GroundFloor(origin,3));
                else if(field.Code=="HECA" && b.Id=="w24724766")
                    floors.Add(TerminalHECA.GroundFloor(origin,4));
                else if(field.Code=="LEBL" && b.Id=="r8472002")
                    floors.Add(TerminalLEBL.TwoFloor(origin,field.Outlying[0].Origin,b.Points,b.Roof));
                else if(field.Code=="FACT" && b.Id=="r8083063")
                    floors.Add(TerminalFACT.GroundFloor(origin));
                else if(field.Code=="NZAA" && b.Id=="r11818752")
                    floors.Add(TerminalNZAA.GroundFloor(origin));
                else if(field.Code=="NZAA" && b.Id=="r14258543")
                    floors.Add(TerminalNZAA.DomesticFloor(origin));
                else if(field.Code=="VABB" && b.Id=="w315613914")
                    floors.Add(TerminalVABB.InternationalFloor(origin));
                else floors.Add(new RoadFloor(origin,b.Points,b.Roof));
            }
        }
        // The compressed length bounds expansion without imposing a face
        // count on a model. Every non-empty DEFLATE match consumes bits.
        static int Size(BinaryReader input,int value,long available){
            if(value==0)value=input.ReadInt32();
            if(value<=0 || value>available)throw Bad();
            return value;
        }
        Site Decode(Entry e){
            var bytes=new byte[e.Length];
            using(var stream=File.OpenRead(file)){
                stream.Position=e.Start;
                int n=0,read;
                while(n<bytes.Length && (read=stream.Read(bytes,n,bytes.Length-n))>0)n+=read;
                if(n<bytes.Length)throw new EndOfStreamException();
            }
            using(var memory=new MemoryStream(bytes,false))
            using(var gzip=new GZipStream(memory,CompressionMode.Decompress))
            using(var r=new BinaryReader(gzip)){
                int buildings=r.ReadUInt16(),bridges=r.ReadUInt16();
                if(buildings!=e.Zones.Length)throw Bad();
                long available=bytes.LongLength*1032;
                var data=new Site{Field=e,Buildings=new Footprint[buildings],Bridges=new Bridge[bridges]};
                var points=new List<Vector2>();
                for(int i=0;i<buildings;i++){
                    var part=new Footprint{Id=Key(r)};
                    Vector2 origin=Origin(r,e);
                    part.Height=r.ReadSingle();part.Levels=r.ReadSingle();part.Kind=(char)r.ReadByte();
                    int rings=Size(r,r.ReadByte(),available/12);
                    if(!(part.Height>=0 && part.Height<256 && part.Levels>=0 && part.Levels<64) ||
                       "TPB".IndexOf(part.Kind)<0)throw Bad();
                    // The operator's terminal tag includes the open canopy
                    // above the T1 curb. Its footprint is not a road barrier.
                    if(e.Code=="LEBL" && part.Id=="w443975050")part.Kind='B';
                    part.Ends=new int[rings];
                    points.Clear();
                    for(int j=0;j<rings;j++){
                        int n=Size(r,r.ReadUInt16(),available/4);
                        if(n<3 || n>int.MaxValue-points.Count)throw Bad();
                        available-=4L*n;
                        for(int k=0;k<n;k++)points.Add(origin+Point(r));
                        part.Ends[j]=points.Count;
                    }
                    part.Points=points.ToArray();
                    int compact=r.ReadUInt16();
                    bool wide=compact==0;
                    int indices=Size(r,compact,available/(wide?4:2));
                    if(indices%3!=0 || indices>3L*(points.Count+2L*rings))throw Bad();
                    available-=(wide?4L:2L)*indices;
                    part.Roof=new int[indices];
                    for(int j=0;j<indices;j++){
                        int ix=wide?r.ReadInt32():r.ReadUInt16();
                        if(ix<0 || ix>=points.Count)throw Bad();
                        part.Roof[j]=ix;
                    }
                    data.Buildings[i]=part;
                }
                for(int i=0;i<bridges;i++){
                    var path=new Bridge{Id=Key(r),Owner=Key(r)};
                    Vector2 origin=Origin(r,e);
                    path.Width=r.ReadSingle();
                    int n=Size(r,r.ReadUInt16(),available/4);
                    if(n<2 || !(path.Width>=0 && path.Width<20))throw Bad();
                    available-=4L*n;
                    path.Path=new Vector2[n];
                    for(int j=0;j<n;j++)path.Path[j]=origin+Point(r);
                    data.Bridges[i]=path;
                }
                if(gzip.ReadByte()!=-1)throw Bad();
                return data;
            }
        }
    }
}
