"""Independent validation of ReCivil footprint and jet bridge tables (Shapely >=2.1)."""
import argparse
import collections
import gzip
import hashlib
import json
import math
from pathlib import Path
import re
import unicodedata
import shapely
from shapely.geometry import LineString, Polygon

M=111195.
HUBS="LEMD OTHH VTBS KIAD ZSPD VHHH ZBAA KLAX EDDF RKSI LTFM KJFK WSSS YSSY KDEN RJTT OMDB ZBAD LFPG EGLL KATL KORD KDFW EHAM ZGGG ZSSS ZGSZ RJAA WIII SBGR FAOR YBBN".split()

def ring(s):
    points=[tuple(map(int,item.split(","))) for item in s.split(" ")]
    assert all(len(p)==2 for p in points)
    return points

def twice(v):
    return sum(a*d-b*c for (a,b),(c,d) in zip(v,v[1:]+v[:1]))

def xy(lat,lon,ref):
    a,b=ref
    return ((lon-b+180)%360-180)*M*math.cos(math.radians(a)),(lat-a)*M

def table(path,n):
    blob=path.read_bytes()
    raw=gzip.decompress(blob)
    assert b"\r" not in raw and raw.endswith(b"\n")
    rows=[line.split("\t") for line in raw.decode("utf-8").splitlines()]
    assert all(len(row)==n for row in rows)
    print(path.name,len(rows),"gzip",len(blob),"raw",len(raw),"SHA256",hashlib.sha256(blob).hexdigest())
    return rows

def verify(catalog,terminals,bridges=None):
    refs={}
    strips=collections.defaultdict(list)
    total=collections.Counter()
    kind=collections.Counter()
    extras=collections.Counter()
    rings=collections.Counter()
    for line in catalog.read_text(encoding="ascii").splitlines():
        f=line.split("\t")
        ref=refs.setdefault(f[0],(float(f[3]),float(f[4])))
        a,b=(xy(float(f[i]),float(f[i+1]),ref) for i in (7,10))
        strips[f[0]].append((LineString((a,b)),float(f[12])/2))
    rows=table(terminals,10)
    assert rows==sorted(rows,key=lambda r:(r[0],r[7],r[1]))
    uid={}
    clearance=(float('inf'),)
    furthest=(0.,)
    building={}
    for code,i,la,lo,h,l,name,k,outline,indices in rows:
        assert code in refs and i not in uid and re.fullmatch(r"[wr]\d+(\.\d+)?",i)
        assert k in "TPB" and name and "|" not in name and not any(unicodedata.category(c)[0]=="C" for c in name)
        assert all(len(val.partition(".")[2])==7 for val in (la,lo))
        lat,lon=float(la),float(lo)
        assert -90<lat<90 and -180<=lon<=180 and 0<=float(h)<=180 and 0<=int(l)<=45
        loops=[ring(r) for r in outline.split("|")]
        assert all(len(r)==len(set(r))>=3 for r in loops)
        assert twice(loops[0])<0 and all(twice(r)>0 for r in loops[1:])
        verts=[p for r in loops for p in r]
        poly=Polygon(loops[0],loops[1:])
        assert poly.is_valid and 3<=len(verts)
        ids=list(map(int,indices.split(" ")))
        assert len(ids)%3==0 and min(ids)>=0 and max(ids)<len(verts)
        triangles=[[verts[t] for t in ids[j:j+3]] for j in range(0,len(ids),3)]
        areas=[twice(tri) for tri in triangles]
        assert max(areas)<0 and -sum(areas)==2*poly.area
        roof=shapely.coverage_union_all(shapely.polygons(triangles))
        assert roof.is_valid and roof.equals(poly),(code,i)
        x,y=xy(lat,lon,refs[code])
        scale=math.cos(math.radians(refs[code][0]))/math.cos(math.radians(lat))
        g=Polygon([(x+u*.1*scale,y+v*.1) for u,v in loops[0]])
        edge=min(g.distance(seg)-width for seg,width in strips[code])
        assert edge>=27,(code,i,edge)
        clearance=min(clearance,(edge,code,i))
        furthest=max(furthest,(math.hypot(x,y),code,i))
        uid[i]=code
        building[i]=g
        kind[k]+=1
        total[code]+=2*len(verts)+len(triangles)
        rings[code]+=len(loops)-1
        extras["points"]+=len(verts)
        extras["max points"]=max(extras["max points"],len(verts))
        extras["reported heights"]+=float(h)>0
        extras["reported levels"]+=int(l)>0
        extras["named"]+=name!="-"
        extras["additional pieces"]+="." in i
        extras["roof triangles"]+=len(triangles)
    assert not set(HUBS)-set(total)
    assert uid["w41128791"]=="ZSPD"
    print("Verified",len(total),"/",len(refs),"airports,",dict(kind),len(HUBS),"hubs")
    print(dict(extras),"holes",sum(rings.values()))
    print("Closest runway edge (m)",clearance,"furthest reference (m)",furthest)
    print("Most triangles",total.most_common(5))
    if not bridges:
        return
    rows=table(bridges,7)
    assert rows==sorted(rows,key=lambda r:(r[0],r[1]))
    seen=set()
    maxgap=(0.,)
    counts=collections.Counter()
    for code,i,owner,la,lo,w,path in rows:
        assert i not in seen and i not in uid and re.fullmatch(r"w\d+",i)
        assert uid[owner]==code and 0<=float(w)<=12
        a,b=float(la),float(lo)
        x,y=xy(a,b,refs[code])
        scale=math.cos(math.radians(refs[code][0]))/math.cos(math.radians(a))
        pts=ring(path)
        assert len(pts)>=2 and pts[0]==(0,0) and pts[0]!=pts[-1]
        line=LineString([(x+u*.1*scale,y+v*.1) for u,v in pts])
        assert line.is_valid and line.is_simple and 1<=line.length<=240
        assert all(line.distance(seg)-width>27 for seg,width in strips[code])
        base,tip=line.boundary.geoms
        gap=base.distance(building[owner])
        maxgap=max(maxgap,(gap,code,i))
        assert gap<=101 and gap<=tip.distance(building[owner])+.25
        seen.add(i)
        counts[code]+=1
    print("Verified bridges at",len(counts),"airports. Most",counts.most_common(7),"max root gap (m)",maxgap)

if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--catalog",type=Path,default=Path("GameData/ReCivil/PluginData/airports.tsv"))
    ap.add_argument("--terminals",type=Path,default=Path("terminals.tsv.gz"))
    ap.add_argument("--bridges",type=Path)
    a=ap.parse_args()
    verify(a.catalog,a.terminals,a.bridges)
