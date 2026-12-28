"""Extract OSM jet bridge centerlines, oriented from terminal to aircraft."""
from airport_terminals import Catalog, add_boundaries, read_cache, METRES, scale, pos, delta
from shapely.geometry import LineString, Polygon, Point
import argparse
import collections
import gzip
import hashlib
import math
from pathlib import Path
import re

def load_terminals(path,catalog):
    buildings=collections.defaultdict(list)
    closed=collections.defaultdict(list)
    with gzip.open(path,"rt",encoding="utf-8") as f:
        for line in f:
            code,uid,la,lo,_,_,_,kind,outline,_=line.rstrip("\n").split("\t")
            a=catalog.catalog[code]
            x,z=a.xy(float(la),float(lo))
            sx=.1*a.s/scale(float(la))
            def decode(r):
                return [(x+sx*u,z+.1*v) for u,v in
                        (map(int,p.split(",")) for p in r.split(" "))]
            rings=[decode(r) for r in outline.split("|")]
            p=Polygon(rings[0],rings[1:])
            if kind=="B":
                closed[code].append(p)
            else:
                buildings[code].append((uid,p))
    return buildings,closed

def width(t):
    m=re.fullmatch(r"(\d+(?:\.\d+)?)\s*m?",t.get("width","").strip().lower())
    if not m:
        return 0
    n=float(m[1])
    return round(n,1) if 1<=n<=12 else 0

def build(catalog,cache,terminals,output):
    add_boundaries(catalog,read_cache(cache,"boundaries"))
    buildings,closed=load_terminals(terminals,catalog)
    reasons=collections.Counter()
    rows=[]
    geometry=set()
    for w in read_cache(cache,"jet-bridges"):
        points=w.get("geometry",[])
        if len(points)<2 or not all(points) or points[0]==points[-1]:
            reasons["closed_or_empty"]+=1
            continue
        path=list(map(pos,points))
        t=w["tags"]
        if t.get("disused")=="yes" or t.get("construction")=="yes":
            reasons["inactive"]+=1
            continue
        a,why=catalog.assign(*path[len(path)//2],t)
        if a is None or a.id not in buildings:
            reasons[why or "no_terminal"]+=1
            continue
        line=LineString([a.xy(*p) for p in path])
        if not line.is_simple or not 2<=line.length<=160:
            reasons["invalid_length_or_shape"]+=1
            continue
        if any(seg.distance(line)<hw*.5+28 for seg,hw in a.strips):
            reasons["runway_overlap"]+=1
            continue
        if any(line.intersection(p).length>line.length*.40 for p in closed[a.id]):
            reasons["mapped_area"]+=1
            continue
        ends=line.boundary.geoms
        # A segment can be mapped independently of its fixed access corridor.
        # Keep the exact endpoints. Reject feature pairs where both endpoints
        # are inside a building, or the direction cannot be resolved.
        gap,owner,side=min((point.distance(poly),uid,s) for uid,poly in buildings[a.id]
                           for s,point in enumerate(ends))
        far=min(ends[1-side].distance(poly) for uid,poly in buildings[a.id])
        if gap>65 or far<gap+.5:
            reasons["detached_or_internal"]+=1
            continue
        if side:
            path.reverse()
        if tuple(path) in geometry:
            reasons["duplicate"]+=1
            continue
        geometry.add(tuple(path))
        lat,lon=path[0]
        sx=scale(lat)*10
        local=[]
        for y,x in path:
            pt=round(delta(x-lon)*sx),round((y-lat)*10*METRES)
            if not local or local[-1]!=pt:
                local.append(pt)
        if len(local)<2 or not LineString(local).is_simple or local[0]==local[-1]:
            reasons["quantized_shape"]+=1
            continue
        plan=" ".join(f"{x},{z}" for x,z in local)
        rows.append((a.id,"w"+str(w["id"]),owner,f"{lat:.7f}",f"{lon:.7f}",str(width(t)),plan))
    data="".join("\t".join(row)+"\n" for row in sorted(rows)).encode("utf-8")
    output.parent.mkdir(parents=True,exist_ok=True)
    with output.open("wb") as f:
        with gzip.GzipFile(filename="",mode="wb",fileobj=f,mtime=0,compresslevel=9) as gz:
            gz.write(data)
    counts=collections.Counter(row[0] for row in rows)
    print("Bridges",len(rows),"airports",len(counts),"bytes",len(data),"gzip",output.stat().st_size)
    print("Sources not emitted",dict(sorted(reasons.items())))
    print("Most paths",counts.most_common(8),"ZBAD",counts["ZBAD"],"ZSPD",counts["ZSPD"])
    print("Uncompressed SHA256",hashlib.sha256(data).hexdigest())

if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--catalog",type=Path,default=Path("GameData/ReCivil/PluginData/airports.tsv"))
    ap.add_argument("--world",type=Path,required=True)
    ap.add_argument("--cache",type=Path,required=True)
    ap.add_argument("--terminals",type=Path,default=Path("terminals.tsv.gz"))
    ap.add_argument("--output",type=Path,default=Path("bridges.tsv.gz"))
    args=ap.parse_args()
    build(Catalog(args.catalog,args.world),args.cache,args.terminals,args.output)
