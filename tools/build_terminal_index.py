"""Compile the verified OSM extracts into independently compressed airport records."""
import argparse
from collections import defaultdict
import gzip
from hashlib import sha256
from io import BytesIO
import math
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "tools/airport-data"
TARGET = ROOT / "GameData/ReCivil/PluginData/airports.rtm"
DEG = 111195.0


def label(value):
    raw = value.encode('ascii')
    if not 0 < len(raw) < 32:
        raise ValueError(value)
    return bytes([len(raw)]) + raw


def read(name):
    with gzip.open(SOURCE / (name + ".tsv.gz"), "rt", encoding="utf-8") as stream:
        for line in stream:
            yield line.rstrip("\n").split("\t")


def vertices(s):
    return [tuple(map(int, v.split(','))) for v in s.split()]


def hull(points):
    # Monotone chain in integer decimetres. No GIS library on the build host.
    points = sorted(set(points))
    def half(seq):
        h = []
        for x, y in seq:
            while len(h) > 1:
                (a,b),(c,d) = h[-2:]
                if (c-a)*(y-b) > (d-b)*(x-a):
                    break
                h.pop()
            h.append((x,y))
        return h[:-1]
    return half(points) + half(reversed(points))


def envelope(lat, lon, outer):
    # Compute the minimum-area rectangle from the hull, not the airport's
    # runway bearing. This keeps long diagonal concourses out of nearby streets.
    h = hull(outer)
    best = math.inf
    for (x,y),(a,b) in zip(h,h[1:]+h[:1]):
        length = math.hypot(a-x,b-y)
        u,v = (a-x)/length, (b-y)/length
        along = [i*u+j*v for i,j in h]
        across = [-i*v+j*u for i,j in h]
        lo,hi = min(along),max(along)
        start,end = min(across),max(across)
        area = (hi-lo)*(end-start)
        if area >= best:
            continue
        best = area
        mid = (start+end)*.5
        x0,z0 = lo*u-mid*v,lo*v+mid*u
        x1,z1 = hi*u-mid*v,hi*v+mid*u
        rect = tuple(round(n) for n in (x0,z0,x1,z1)) + (math.ceil(end-start),)
    return best,struct.pack("<iihhhhH",round(lat*1e7),round(lon*1e7),*rect)


def count(n, short="H"):
    # A zero count was invalid in the original format. Use it as an
    # escape code for large rings, paths and roof index streams.
    if n <= 0:
        raise ValueError("Empty terminal record")
    if n < (256 if short == "B" else 65536):
        return struct.pack("<"+short,n)
    return struct.pack("<"+short+"i",0,n)


def encode(points):
    return count(len(points))+b''.join(struct.pack("<hh",x,z) for x,z in points)


def encode_roof(facets):
    if len(facets) % 3 or min(facets) < 0:
        raise ValueError("Invalid terminal roof")
    if len(facets) > 65535 or max(facets) > 65535:
        return struct.pack("<Hi",0,len(facets))+struct.pack("<%di"%len(facets),*facets)
    return count(len(facets))+struct.pack("<%dH"%len(facets),*facets)


def compile_index():
    buildings,paths = defaultdict(list),defaultdict(list)
    for row in read("terminals"):
        buildings[row[0]].append(row)
    for row in read("bridges"):
        if row[0] not in buildings:
            raise ValueError("Bridge without airport")
        paths[row[0]].append(row)
    directory = BytesIO()
    out = BytesIO()
    for code,rows in sorted(buildings.items()):
        block = BytesIO()
        bounds = BytesIO()
        block.write(struct.pack("<HH",len(rows),len(paths[code])))
        largest = -1
        for _,uid,la,lo,h,levels,_,kind,shape,roof in rows:
            lat,lon = float(la),float(lo)
            rings = list(map(vertices,shape.split('|')))
            facets = list(map(int,roof.split()))
            area,rect = envelope(lat,lon,rings[0])
            if area > largest and kind != 'B':
                largest = area
                anchor = (lat,lon)
            bounds.write(rect)
            block.write(label(uid))
            block.write(struct.pack("<ddffB",lat,lon,float(h),float(levels),ord(kind))+count(len(rings),"B"))
            for ring in rings:
                block.write(encode(ring))
            block.write(encode_roof(facets))
        for _,uid,owner,la,lo,width,points in paths[code]:
            block.write(label(uid)+label(owner))
            block.write(struct.pack("<ddf",float(la),float(lo),float(width)))
            block.write(encode(vertices(points)))
        data = gzip.compress(block.getvalue(),compresslevel=9,mtime=0)
        directory.write(label(code)+struct.pack("<iiHdd",out.tell(),len(data),len(rows),*anchor))
        directory.write(bounds.getvalue())
        out.write(data)
    return struct.pack("<4sii",b"RTM1",len(buildings),directory.tell())+directory.getvalue()+out.getvalue()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check",action="store_true")
    args = parser.parse_args()
    blob = compile_index()
    if args.check:
        if TARGET.read_bytes() != blob:
            raise SystemExit("Airport index differs from the two source tables")
    else:
        TARGET.write_bytes(blob)
    print(f"{TARGET.name}   {len(blob):,} bytes   {sha256(blob).hexdigest()}")
