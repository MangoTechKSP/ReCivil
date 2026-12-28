"""Build sparse coastal scanlines for the offline flight event.

Supply geoBoundaries gbOpen JPN ADM0 (boundary ID JPN-ADM0-22093344)
and Natural Earth v5.1.2 ne_10m_admin_0_countries. See docs/flight-region.md.
"""
import argparse
from collections import defaultdict
import gzip
import hashlib
import json
import math
from pathlib import Path
import struct

from shapely.geometry import shape, box

ROOT = Path(__file__).resolve().parents[1]
STEP = 500


def shapes(path, digest):
    raw = path.read_bytes()
    if hashlib.sha256(raw).hexdigest() != digest:
        raise ValueError("Unexpected geography source. Review changes before rebuilding.")
    return json.loads(raw)["features"]


def intervals(polygon, rows):
    cuts = defaultdict(list)
    for ring in [polygon.exterior, *polygon.interiors]:
        coords = ring.coords
        for (x1, y1), (x2, y2) in zip(coords, coords[1:]):
            if y1 == y2:
                continue
            if y2 < y1:
                x1, y1, x2, y2 = x2, y2, x1, y1
            a, b = (y1-20)*STEP, (y2-20)*STEP
            for y in range(math.ceil(a-.5), math.ceil(b-.5)):
                x = x1 + (x2-x1)*((y+.5-a)/(b-a))
                cuts[y].append((x-120)*STEP)
    for y, values in cuts.items():
        if len(values) % 2:
            raise ValueError("Odd scanline")
        values.sort()
        for start, stop in zip(values[::2], values[1::2]):
            rows[y].append((math.floor(start), math.floor(stop)))


def generate(japan, world):
    source = shapes(japan, "8da994e4c3301fa3f2e51dcbc23025d61225e6c15ed9c85e4a063ebc1cd11af8")
    other = shapes(world, "239eec57ac17f100a11e2536cffc56752c318b50ae765b0918ff7aab4ce8f255")
    # Keep only the land on the matching side of the de facto regional
    # boundary at the northern straits. The two sources differ there.
    coast = shape(source[0]["geometry"])
    north = next(shape(f["geometry"]) for f in other if f["properties"]["ADM0_A3"] == "RUS")
    coast = coast.difference(north.intersection(box(143, 42, 152, 46)).buffer(.022))
    rows = defaultdict(list)
    for part in coast.geoms:
        # Cover coastal approaches, including offshore aircraft whose nearest
        # scene object is on land. The 3-D test still uses the exact radius.
        intervals(part.buffer(.0038, quad_segs=2), rows)
    raw = bytearray()
    for y, pairs in sorted(rows.items()):
        joined = []
        for a, b in sorted(pairs):
            if not joined or a > joined[-1][1]+1:
                joined.append([a, b])
            else:
                joined[-1][1] = max(b, joined[-1][1])
        for a, b in joined:
            raw.extend(struct.pack("<HHH", y, a, b))
    print(len(raw)//6, "spans")
    return gzip.compress(bytes(raw), compresslevel=9, mtime=0)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("japan", type=Path)
    parser.add_argument("world", type=Path)
    args = parser.parse_args()
    packed = generate(args.japan, args.world)
    print(len(packed), "compressed bytes")
    (ROOT / "src/Places/Japan.bin.gz").write_bytes(packed)
