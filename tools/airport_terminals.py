"""Build ReCivil's version 1 airport terminal table. All processing is offline.

Python 3.10+, Shapely 2.1+ with GEOS 3.10+. Read TERMINALS.md for the
pinned input versions, source attribution, orientation and field units.
"""
import argparse
import collections
import csv
import gzip
import hashlib
import json
import math
from pathlib import Path
import re
import unicodedata

import shapely as geom
from shapely.geometry import LineString, Polygon, Point
from shapely.ops import linemerge, polygonize

ROOT = Path(__file__).resolve().parent
METRES = 111195.0
MIN_AREA = {"T": 30, "P": 18, "B": 5}
OA_HASH = "115a32cefaf35dbd15b2820aa994e779c154f19272b15593c627f783ffaac8d3"
# Reviewed buildings with an unambiguous terminal name, airport building
# classification or a mapped terminal point inside the building. The code
# is a cross-check on the regular geographic assignment, never an override.
SUPPLEMENT = {
    136363305: "NTMN", 377227008: "CYQH", 301915050: "KLAF",
    802915496: "VRMT", 338711478: "YCCY", 68043749: "NWWV",
    452863199: "OICK", 1529992552: "UUYY",
}
CONTAINS_NODE = {
    198935129: ("PADU", 12289452065), 1065197441: ("PAGA", 7818589908),
    550761058: ("PAPG", 3930055218), 129585314: ("YBCV", 2230763828),
    475264907: ("YELD", 8836847887), 840979543: ("AYMD", 7247654185),
    840979544: ("AYMD", 1567334843), 840979547: ("AYMD", 13644762142),
    333130764: ("NVVW", 12633237068), 1011215834: ("OIZC", 8664389756),
}
EXCLUDED = {
    "w87360005",   # UHHH closed domestic terminal
    "w1195019318", # OIFM administrative offices
}

def delta(x):
    return (x+180) % 360-180

def scale(lat):
    return METRES*math.cos(math.radians(lat))

def text(t):
    s = t.get("name:en") or t.get("name") or t.get("ref") or "-"
    s = "".join(" " if c=="|" or unicodedata.category(c)[0]=="C" else c for c in s)
    return " ".join(s.split())[:180].strip() or "-"

def height(t):
    raw = t.get("height","").strip().lower().replace(",",".")
    m = re.fullmatch(r"(\d+(?:\.\d+)?)\s*(m|metres?|meters?|ft|feet|'|′)?",raw)
    if not m:
        return 0
    n = float(m[1])*(.3048 if m[2] in ("ft","feet","'","′") else 1)
    return round(n,1) if 2.0<=n<=180 else 0

def levels(t):
    s=t.get("building:levels","").strip()
    return int(s) if s.isascii() and s.isdigit() and len(s)<=2 and 1<=int(s)<=45 else 0

class Airport:
    def __init__(self,code,lat,lon,iata):
        self.id=code
        self.lat=lat
        self.lon=lon
        self.iata=iata
        self.s=scale(lat)
        self.strips=[]

    def xy(self,lat,lon):
        return delta(lon-self.lon)*self.s,(lat-self.lat)*METRES

    def runway(self,fields):
        a=self.xy(float(fields[7]),float(fields[8]))
        b=self.xy(float(fields[10]),float(fields[11]))
        self.strips.append((LineString((a,b)),float(fields[12])))

class Catalog:
    def __init__(self,catalog,world):
        self.catalog={}
        self.index=collections.defaultdict(list)
        self.boundaries={}
        for line in catalog.read_text(encoding="ascii").splitlines():
            if not line.strip():
                continue
            f=line.split("\t")
            a=self.catalog.setdefault(f[0],Airport(f[0],float(f[3]),float(f[4]),f[14]))
            a.runway(f)
        if hashlib.sha256(world.read_bytes()).hexdigest()!=OA_HASH:
            raise ValueError("Pass airports.csv from the pinned OurAirports revision")
        seen=set()
        with world.open(encoding="utf-8-sig",newline="") as f:
            for row in csv.DictReader(f):
                code=row["ident"]
                if row["type"] not in ("large_airport","medium_airport","small_airport"):
                    continue
                lat,lon=float(row["latitude_deg"]),float(row["longitude_deg"])
                if code in self.catalog:
                    seen.add(code)
                    a=self.catalog[code]
                    if math.hypot(*a.xy(lat,lon))>2:
                        raise ValueError("Catalogue position mismatch at "+code)
                self.index[self.cell(lat,lon)].append((code,lat,lon))
        if seen!=set(self.catalog):
            raise ValueError("Missing catalog identifiers in airports.csv")

    @staticmethod
    def cell(lat,lon):
        return math.floor(lat),math.floor(delta(lon))

    def assign(self,lat,lon,t):
        # Compare to ALL active land airports. A nearer unscheduled airfield
        # must not donate its terminal to a neighboring catalog airport.
        near=[]
        south,west=self.cell(lat,lon)
        extent=math.ceil(7200/max(1,scale(lat)))
        for y in range(south-1,south+2):
            for x in range(west-extent,west+extent+1):
                for code,a,b in self.index.get((y,delta(x)),()):
                    d=math.hypot((a-lat)*METRES,delta(b-lon)*scale(lat))
                    if d<7200:
                        near.append((d,code))
        near.sort()
        if not near:
            return None,"off_catalog"
        distance,code=near[0]
        ambiguous=len(near)>1 and near[1][0]<distance*1.18+120
        if code not in self.catalog or ambiguous:
            # Some scheduled airports abut another field. Resolve only
            # against a unique OSM aerodrome polygon with an exact ICAO.
            inside=[(d,c) for d,c in near if c in self.boundaries and
                    self.boundaries[c].covers(Point(self.catalog[c].xy(lat,lon)))]
            if len(inside)!=1:
                return None,"ambiguous" if code in self.catalog else "off_catalog"
            distance,code=inside[0]
        a=self.catalog[code]
        if t.get("icao") and t["icao"]!=code:
            return None,"icao_mismatch"
        if t.get("iata") and a.iata!="-" and t["iata"]!=a.iata:
            return None,"iata_mismatch"
        p=Point(a.xy(lat,lon))
        longest=max(line.length for line,w in a.strips)
        if distance>max(2800,1.55*longest):
            return None,"far_reference"
        if min(line.distance(p) for line,w in a.strips)>max(1350,.73*longest):
            return None,"far_runway"
        return a,""

def pos(p):
    return p["lat"],p["lon"]

def get_parts(s):
    if s.is_empty:
        return
    if s.geom_type=="Polygon":
        yield s
    elif s.geom_type in {"GeometryCollection","MultiPolygon"}:
        for p in s.geoms:
            yield from get_parts(p)

def make_polygons(paths):
    # In OSM a multipolygon can have dozens of individual open members.
    # Join only exact shared coordinates and never invent a closing chord.
    closed=[]
    open_ways=[]
    for path in paths:
        if len(path)<2:
            continue
        if path[0]==path[-1] and len(path)>=4:
            p=Polygon(path)
            closed.extend(get_parts(p if p.is_valid else geom.make_valid(p)))
        elif path[0]!=path[-1]:
            open_ways.append(LineString(path))
    if open_ways:
        closed.extend(polygonize(linemerge(open_ways)))
    return [p for p in closed if p.area>0]

def features(w):
    if w["type"]=="way":
        yield "outer",w.get("geometry",[])
    elif w["type"]=="relation":
        for m in w.get("members",[]):
            if m["type"]!="way":
                continue
            role=m.get("role") or "outer"
            if role in ("outer","outline","inner"):
                yield role,m.get("geometry",[])

def make_shape(paths):
    outer=make_polygons([path for role,path in paths if role!="inner"])
    holes=make_polygons([path for role,path in paths if role=="inner"])
    shape=geom.union_all(outer)
    if holes:
        shape=shape.difference(geom.union_all(holes))
    return shape

def add_boundaries(catalog,source):
    for w in source:
        tags=w.get("tags",{})
        code=tags.get("icao")
        a=catalog.catalog.get(code)
        if not a or tags.get("aeroway")!="aerodrome":
            continue
        if code in catalog.boundaries and w["type"]!="relation":
            continue
        paths=[(role,[a.xy(*pos(p)) for p in points])
               for role,points in features(w) if points and all(points)]
        shape=make_shape(paths)
        if not shape.is_empty and shape.is_valid:
            catalog.boundaries[code]=shape

def parse(w,catalog,reason):
    t=w.get("tags",{})
    typ=w["type"][0]+str(w["id"])
    if (typ in EXCLUDED or t.get("building") in {"no","construction","demolished","ruins"}
            or t.get("disused")=="yes" or t.get("disused:aeroway")=="terminal"
            or t.get("aeroway") in {"construction","hangar"}):
        reason["inactive"]+=1
        return
    paths=[(k,[pos(p) for p in points]) for k,points in features(w) if points and all(points)]
    allpts=[p for _,ring in paths for p in ring]
    if not allpts:
        reason["no_geometry"]+=1
        return
    v,u=zip(*allpts)
    unwrapped=[delta(lon-u[0]) for lon in u]
    lat=(min(v)+max(v))*.5
    lon=delta(u[0]+(min(unwrapped)+max(unwrapped))*.5)
    airport,why=catalog.assign(lat,lon,t)
    if not airport:
        reason[why]+=1
        return
    if w.get("expected_code",airport.id)!=airport.id:
        reason["supplement_mismatch"]+=1
        return
    if t.get("aeroway") in {"jet_bridge","passenger_loading_bridge"}:
        kind="B"
    elif t.get("building:part","no")!="no" or t.get("aeroway") in {"gate","baggage_claim"}:
        kind="P"
    else:
        kind="T"
    if (kind=="T" and t.get("aeroway")!="terminal" and t.get("building")!="airport_terminal"
            and not w.get("expected_code")):
        reason["unconfirmed"]+=1
        return
    paths=[(role,[airport.xy(*p) for p in points]) for role,points in paths]
    shape=make_shape(paths)
    if shape.is_empty:
        reason["open"]+=1
        return
    for p in get_parts(shape):
        if "terminal_node" in w and not p.contains(Point(airport.xy(*pos(w["terminal_node"])))):
            reason["outside_building"]+=1
            continue
        if not (MIN_AREA[kind]<=p.area<=1900000):
            reason["area"]+=1
            continue
        if any(line.distance(p)<w*.5+28 for line,w in airport.strips):
            reason["runway_overlap"]+=1
            continue
        yield airport.id,typ,kind,t,p

def clockwise(points):
    return sum(x*v-z*u for (x,z),(u,v) in zip(points,points[1:]+points[:1]))<0

def canonical(points,outer):
    if clockwise(points)!=outer:
        points.reverse()
    start=points.index(min(points))
    return points[start:]+points[:start]

def quantize(a,poly):
    x0,z0,x1,z1=poly.bounds
    x=(x0+x1)*.5
    z=(z0+z1)*.5
    lat=round(a.lat+z/METRES,7)
    lon=round(delta(a.lon+x/a.s),7)
    x,z=a.xy(lat,lon)
    sx=10*scale(lat)/a.s
    def ring(coords,outer):
        pts=[(round((u-x)*sx),round((v-z)*10)) for u,v in coords[:-1]]
        if len(set(pts))<3:
            raise ValueError("collapsed ring")
        return canonical(pts,outer)
    for tol in (.35,.7,1.2,2.0,3.2,.1,0):
        s=poly.simplify(tol,preserve_topology=True)
        try:
            rings=[ring(s.exterior.coords,True)]+sorted(ring(r.coords,False) for r in s.interiors)
        except ValueError:
            continue
        if any(len(set(r))!=len(r) for r in rings):
            continue
        q=Polygon(rings[0],rings[1:])
        if q.is_valid and abs(q.area/(poly.area*sx*10)-1)<.018:
            return lat,lon,rings,q,tol
    return None

def roof(rings,polygon):
    lookup={p:i for i,p in enumerate(p for r in rings for p in r)}
    indices=[]
    area=0
    for tri in geom.constrained_delaunay_triangles(polygon).geoms:
        xyz=[tuple(map(int,c)) for c in tri.exterior.coords[:-1]]
        if not clockwise(xyz):
            xyz.reverse()
        ids=[lookup[p] for p in xyz]
        j=ids.index(min(ids))
        indices.append(tuple(ids[j:]+ids[:j]))
        area+=tri.area
    if area!=polygon.area or not indices:
        raise ValueError("roof does not cover footprint")
    return " ".join(str(v) for face in sorted(indices) for v in face)

def encode(a,id,kind,t,p):
    data=quantize(a,p)
    if data is None:
        return None
    lat,lon,rings,q,tol=data
    plan="|".join(" ".join(f"{x},{z}" for x,z in r) for r in rings)
    faces=roof(rings,q)
    columns=[a.id,id,f"{lat:.7f}",f"{lon:.7f}",str(height(t)),str(levels(t)),text(t),kind,plan,faces]
    return "\t".join(columns),sum(map(len,rings)),len(rings)-1,round(p.area,1),tol


def read_cache(cache,key):
    source=cache/(key+".json.gz")
    manifest=json.loads((cache/(key+".meta.json")).read_text(encoding="utf-8"))
    if hashlib.sha256(source.read_bytes()).hexdigest()!=manifest["sha256"]:
        raise ValueError("Source checksum failed at "+key)
    with gzip.open(source,"rb") as f:
        raw=f.read()
    if hashlib.sha256(raw).hexdigest()!=manifest["raw_sha256"]:
        raise ValueError("Extract checksum failed at "+key)
    data=json.loads(raw)
    if data.get("remark") or len(data.get("elements",[]))!=manifest["elements"]:
        raise ValueError("Incomplete response at "+key)
    return data["elements"]

def read_sources(cache,catalog):
    add_boundaries(catalog,read_cache(cache,"boundaries"))
    raw={}
    for key in ("terminal","ancillary"):
        for w in read_cache(cache,key):
            raw.setdefault((w["type"],w["id"]),w)
    nodes={w["id"]:w for w in read_cache(cache,"terminal-nodes")
           if w.get("tags",{}).get("aeroway")=="terminal"}
    for key in ("missing-facilities","node-buildings"):
        for w in read_cache(cache,key):
            if w["type"]!="way" or not w.get("tags",{}).get("building"):
                continue
            i=w["id"]
            if i in CONTAINS_NODE:
                code,n=CONTAINS_NODE[i]
                if n not in nodes:
                    continue
                w["terminal_node"]=nodes[n]
                w["expected_code"]=code
                for tag in ("name:en","name","ref"):
                    if tag in nodes[n]["tags"]:
                        w["tags"].setdefault(tag,nodes[n]["tags"][tag])
            elif i in SUPPLEMENT:
                w["expected_code"]=SUPPLEMENT[i]
            else:
                continue
            if raw.get(("way",i),{}).get("tags",{}).get("aeroway")!="terminal":
                raw[("way",i)]=w
    return raw.values()

def build(catalog,raw,out,logs):
    reason=collections.Counter()
    by_airport=collections.defaultdict(list)
    for w in raw:
        for code,typ,kind,t,shape in parse(w,catalog,reason):
            by_airport[code].append((typ,kind,t,shape))
    lines=[]
    profile=[]
    coverage=set()
    for code,records in sorted(by_airport.items()):
        a=catalog.catalog[code]
        claimed=Polygon()
        buildings=None
        counts=collections.Counter()
        # A relation and its tagged outer way can represent one building.
        # Prefer the relation so that interior rings remain empty. Clip
        # overlapping ground-level subparts before assigning stable suffixes.
        order=lambda r: ("TPB".index(r[1]),r[0][0]!="r",-r[3].area,r[0],r[3].bounds)
        for ident,kind,t,original in sorted(records,key=order):
            if kind=="B":
                if buildings is None:
                    buildings=claimed
                if buildings.is_empty or original.distance(buildings)>65:
                    reason["detached_bridge"]+=1
                    continue
            visible=original
            if visible.intersects(claimed):
                visible=visible.difference(claimed)
                if visible.area<max(MIN_AREA[kind],original.area*.02):
                    reason["covered_duplicate"]+=1
                    continue
            for p in sorted(get_parts(visible),key=lambda v:(-v.area,v.bounds)):
                if p.area<MIN_AREA[kind]:
                    reason["tiny_piece"]+=1
                    continue
                uid=ident+("."+str(counts[ident]) if counts[ident] else "")
                item=encode(a,uid,kind,t,p)
                if item is None:
                    reason["invalid_quantized_outline"]+=1
                    continue
                line,n,holes,area,tol=item
                counts[ident]+=1
                claimed=claimed.union(p)
                lines.append((code,kind,uid,line))
                triangles=2*n+len(line.rsplit("\t",1)[1].split())//3
                profile.append((code,uid,kind,n,holes,triangles,area,tol))
                if kind!="B":
                    coverage.add(code)
    lines=[line for code,kind,uid,line in sorted(lines) if code in coverage]
    raw=("\n".join(lines)+"\n").encode("utf-8")
    out.parent.mkdir(parents=True,exist_ok=True)
    with out.open("wb") as f:
        with gzip.GzipFile(filename="",mode="wb",fileobj=f,mtime=0,compresslevel=9) as gz:
            gz.write(raw)
    print("Airports",len(coverage),"/",len(catalog.catalog),"rows",len(lines),"bytes",len(raw),"gzip",out.stat().st_size)
    print("Sources not emitted",dict(sorted(reason.items())))
    print("Uncompressed SHA256",hashlib.sha256(raw).hexdigest())
    if logs:
        logs.mkdir(exist_ok=True,parents=True)
        (logs/"cost.tsv").write_text("airport\tid\tkind\tpoints\tholes\ttriangles\tarea\ttolerance\n"+"".join(
            "\t".join(map(str,r))+"\n" for r in sorted(profile) if r[0] in coverage),encoding="utf-8",newline="\n")
        (logs/"missing.tsv").write_text("".join(f"{id}\t{catalog.catalog[id].lat}\t{catalog.catalog[id].lon}\n"
            for id in sorted(set(catalog.catalog)-coverage)),encoding="utf-8",newline="\n")

def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--catalog",type=Path,default=Path("GameData/ReCivil/PluginData/airports.tsv"))
    ap.add_argument("--world",type=Path,required=True,help="OurAirports airports.csv at the pinned revision")
    ap.add_argument("--cache",type=Path,required=True,help="Directory of local, checksummed Overpass extracts")
    ap.add_argument("--output",type=Path,default=Path("terminals.tsv.gz"))
    ap.add_argument("--logs",type=Path)
    args=ap.parse_args()
    index=Catalog(args.catalog,args.world)
    build(index,read_sources(args.cache,index),args.output,args.logs)

if __name__=="__main__":
    main()
