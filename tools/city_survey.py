"""Compile a licensed building outline layer into the shared Unity/KSP catalogue.

Use --download to populate missing Overpass snapshots, then rerun without network.
The generated database is ODbL 1.0, copyright OpenStreetMap contributors.
"""
import argparse
import csv
import json
import math
import pathlib
import re
import subprocess
import time
from collections import Counter

from shapely import Polygon, constrained_delaunay_triangles, maximum_inscribed_circle
from shapely.geometry.polygon import orient

ROOT = pathlib.Path(__file__).resolve().parents[1]
directory = ROOT / ".work/swarm/osm"
# Area centres and radii in kilometres. These do not imply complete city coverage.
places="""London|51.513|-0.091|2.3
Paris|48.890|2.242|2.8
Chicago|41.885|-87.630|2.1
Toronto|43.648|-79.382|1.9
Hong Kong|22.284|114.160|2.2
Singapore|1.285|103.851|2.0
Dubai|25.205|55.276|3.4
Tokyo|35.685|139.762|2.9
Seattle|47.61|-122.334|1.8
Sydney|-33.87|151.207|1.8
New York|40.755|-73.98|2.0
Berlin|52.513|13.393|3.4
Madrid|40.443|-3.689|4.6
Moscow|55.748|37.541|3.1
San Francisco|37.791|-122.4|1.9
Los Angeles|34.05|-118.255|1.9
Kuala Lumpur|3.157|101.707|2.9
Bangkok|13.735|100.542|3.4
Taipei|25.039|121.558|3.0
Seoul|37.563|126.982|2.8
Vancouver|49.284|-123.118|1.9
Boston|42.355|-71.061|1.6
Miami|25.772|-80.19|2.4
Melbourne|-37.815|144.964|1.9
Frankfurt|50.112|8.666|2.3
Warsaw|52.232|21|2.6
Amsterdam|52.342|4.881|3.2
Jakarta|-6.211|106.82|3.4
Rio de Janeiro|-22.906|-43.18|2.2
Shenzhen|22.54|114.058|3.1
Guangzhou|23.124|113.322|3.2
Mumbai|18.997|72.826|3.9
Houston|29.756|-95.367|2.1
Dallas|32.783|-96.8|2.1
Atlanta|33.759|-84.39|2.5
Philadelphia|39.952|-75.165|2.1
Montreal|45.501|-73.57|2.7
Brisbane|-27.47|153.026|1.8
Auckland|-36.849|174.764|2.1
Doha|25.323|51.524|2.6
Abu Dhabi|24.49|54.37|3.7
Istanbul|41.075|29.011|3.1
Panama City|8.98|-79.517|3.2
Santiago|-33.415|-70.604|3.1
Buenos Aires|-34.601|-58.37|3.1
Manila|14.555|121.025|3.5
Johannesburg|-26.202|28.05|2.5""".splitlines()


def download(line):
    name, lat, lon, radius = line.split("|")
    path = directory / (name + ".json")
    if path.exists():
        return
    directory.mkdir(exist_ok=True, parents=True)
    loc = f"(around:{int(float(radius)*1000)},{lat},{lon})"
    q = '[out:json][timeout:58];('
    for cond in ['["height"]', '["building:levels"~"^([6-9]|[1-9][0-9]+)$"]']:
        q += 'way["building"]["name"]' + cond + loc + ';'
    q += ');out geom;'
    temp = path.with_suffix(".download")
    subprocess.run(["curl", "-fsSL", "-A", "ReCivil/1.4 (https://github.com/MangoTechKSP/ReCivil)",
                    "--max-time", "240", "-G", "https://overpass-api.de/api/interpreter",
                    "--data-urlencode", "data=" + q, "-o", str(temp)], check=True)
    response = json.loads(temp.read_bytes())
    if response.get("remark") or not response.get("elements"):
        raise ValueError(f"Incomplete response for {name}")
    temp.replace(path)
    time.sleep(4)


def number(text):
    m = re.fullmatch(r"\s*(\d+(?:[.,]\d+)?)\s*(m|ft|')?\s*", text or "")
    return float(m[1].replace(",", ".")) * (.3048 if m[2] in ("ft", "'") else 1) if m else 0


def title(tags):
    for key in ("name:en", "int_name", "name", "name:fr", "name:es", "name:de", "name:pt",
                "name:ja-Latn", "name:zh-Latn", "name:ko-Latn", "name:ru-Latn", "brand:en"):
        name = " ".join(tags.get(key, "").split())
        if re.search(r"[a-zA-Z]{2}", name) and not re.search(r"[\u0400-\u06ff\u0900-\uffff]", name):
            if 3 < len(name) < 82 and name.lower() not in {"hotel", "apartments", "office", "building", "tower"}:
                return name


def candidate(element, known):
    tags = element["tags"]
    english = {
        34869670: "Na Begovoy", 35543227: "North Tower", 45335081: "Europa Building",
        46353950: "Sibir Business Centre", 51550806: "Japan House", 52520573: "Tower 2000",
        52929377: "Imperia Tower", 108880195: "Federal Service for Intellectual Property",
        146515662: "Na Zvenigorodke Business Centre", 210470817: "Smolensky Passage",
        243542014: "Tower A", 243542015: "Tower D", 292180531: "Smolensky Passage 2",
        294550885: "Barrin House", 315745538: "Tropicano Business Centre", 335226161: "Tower C",
        358226403: "Tower B", 372759707: "Novaya Presnya", 437649028: "Plaza Garden Club Wing",
        437649041: "Plaza Garden Business Wing", 809610199: "OKO II", 1008144604: "Beregovoy 2, Tower 1",
    }
    name = english.get(element["id"]) or title(tags)
    if element["id"] in english:
        tags.setdefault("name:ru", tags["name"])
    kind = tags["building"]
    if (not name or kind in {"cathedral","church","mosque","construction","ruins","stadium",
                             "temple","parking","roof","bridge","industrial","warehouse","train_station","retail"}
            or tags.get("demolished") or tags.get("min_height") or tags.get("building:min_level")
            or tags.get("roof:shape", "flat") not in {"flat","terrace"}
            or element["nodes"][0] != element["nodes"][-1]):
        return
    h, levels = number(tags.get("height")), int(number(tags.get("building:levels")))
    residential = kind in {"apartments", "residential", "dormitory", "hotel", "condominium"}
    storey = 3.13 if residential else 3.83
    height = round(h or (levels * storey + 2.7), 2)
    floors = levels or round((height - 2.7) / storey)
    if not (14 <= height <= 420 and 4 <= floors <= 118 and 2.28 <= height/floors <= 6.5):
        return
    points = [(p["lon"], p["lat"]) for p in element["geometry"]]
    outline = Polygon(points)
    if not outline.is_valid or outline.is_empty:
        return
    lon, lat = outline.centroid.coords[0]
    scale = 111195 * math.cos(math.radians(lat))
    local = Polygon([((x-lon)*scale, (y-lat)*111195) for x,y in points])
    if not (220 <= local.area <= 12500 and 63 < local.length < 610):
        return
    before = local.area
    # Quantise the surveyed plan first. Simplify only when the centimetre
    # representation introduces touches, repeated points or slivers.
    for tolerance in (0, .08, .16, .32, .55, .78, 1.12, 1.55):
        outline_local = local if not tolerance else local.simplify(tolerance)
        ring = [(round(x,2),round(y,2)) for x,y in outline_local.exterior.coords[:-1]]
        if len(ring) < 4 or len(set(ring)) != len(ring):
            continue
        simple = orient(Polygon(ring), sign=-1)
        if (simple.is_valid and abs(simple.area/before-1) <= .026 and simple.minimum_clearance >= .15
                and simple.area/simple.convex_hull.area >= .56):
            break
    else:
        return
    radius = max(math.hypot(*p) for p in ring)
    if any(math.hypot((lon-x)*scale, (lat-y)*111195) < radius+margin for x,y,margin in known):
        return
    glass = tags.get("building:material") in ("glass", "glass;steel", "steel", "mirror")
    masonry = tags.get("building:material") in ("brick","stone","sandstone","limestone")
    classical = number(tags.get("start_date")) in range(1400,1950)
    material = "Brick" if masonry or classical else "Residential" if residential else \
               "Curtain" if glass or height > 115 else "Office"
    score = (21*bool(h) + 15*bool(levels) + 8*bool(tags.get("building:material")) +
             8*bool(tags.get("wikidata")) + 7*bool(tags.get("roof:shape")) + 4*(kind!="yes")
             + min(height/11,16) + min(len(ring),16)*.8 - 7*max(0,4*math.pi*simple.area/simple.length**2-.89))
    colour = tags.get("building:colour","")
    tint = int(colour[1:],16) if re.fullmatch("#[0-9A-Fa-f]{6}", colour) else 0
    return dict(name=name, ident="OSM"+str(element["id"]), tags=tags, lon=lon, lat=lat, radius=radius,
                poly=simple, geo=outline, source=h, raw=levels, height=height, floors=floors, delta=simple.area/before-1,
                material=material, tint=tint, score=round(score,2))


# Architectural dimensions checked against the project citations in docs/.
REFERENCE = {
    "OSM27087018": (374.0,75),
    "OSM42293714": (178.54,52),
    "OSM64388609": (346.,83), "OSM1021580375": (314.4,66),
    "OSM30775735": (128.9,29), "OSM460247061": (135.,30),
    "OSM181375555": (120.,36), "OSM30988647": (110.,26),
    "OSM1229035013": (42.,5),
}


def encode(b, city):
    poly = b["poly"]
    points = list(poly.exterior.coords)[:-1]
    tris = []
    lookup = {point: i for i, point in enumerate(points)}
    for f in constrained_delaunay_triangles(poly).geoms:
        tris.extend(lookup[p] for p in list(orient(f,sign=-1).exterior.coords)[:3])
    assert len(tris) == 3*(len(points)-2)
    centre = maximum_inscribed_circle(poly,tolerance=.15)
    x,z = centre.coords[0]
    assert centre.length > 1
    shape = ",".join(str(round(c*100)) for p in points for c in p)
    cap = ",".join(map(str,tris))
    kind = "byte" if max(tris) < 256 else "int"
    return (f'                new SurveyMark("{b["ident"]}",{json.dumps(b["name"])},{json.dumps(city)},{b["lat"]:.8f},'
            f'{b["lon"]:.8f},{b["radius"]+.5:.2f}f,{b["height"]:.2f}f,{b["floors"]},'
            f'Skin.{b["material"]},0x{b["tint"]:06x},{x:.2f}f,{z:.2f}f,{centre.length:.2f}f,'
            f'new short[]{{{shape}}},new {kind}[]{{{cap}}}),')


def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--download",action="store_true")
    ap.add_argument("--audit",action="store_true",help="Only report coverage, allow partial input.")
    args=ap.parse_args()
    with (ROOT/"Checks/landmarks.csv").open(encoding="utf-8-sig") as source:
        known=[(float(r["longitude"]),float(r["latitude"]),177 if r["id"]=="Sands" else min(177,max(63,float(r["height"])*.16)))
               for r in csv.DictReader(source) if not r["id"].startswith("OSM")]
    rows,methods,factories,labels=[],[],[],[]
    for line in places:
        city=line.split("|")[0]
        if args.download:
            download(line)
        path=directory/(city+".json")
        if not path.exists() and args.audit:
            continue
        data=json.loads(path.read_bytes())
        candidates=[b for el in data["elements"] if (b:=candidate(el,known))]
        selected=[]
        for b in sorted(candidates, key=lambda b:(-b["score"],b["ident"])):
            if any(b["name"].casefold()==c["name"].casefold() or b["geo"].distance(c["geo"])<.000068 or
                   b["geo"].intersects(c["geo"]) for c in selected):
                continue
            selected.append(b)
            if len(selected)==24:
                break
        print(city,len(selected),len(candidates),sum(bool(b["source"]) for b in selected),flush=True)
        if args.audit:
            continue
        if len(selected)<20:
            raise ValueError("Too few named outlines for "+city)
        method=city.replace(" ","")
        methods.append(f"            output.AddRange({method}());")
        models=[]
        for b in selected:
            # This way represents the retail podium, not either office tower.
            if b["ident"]=="OSM171999293":
                b["name"]="One Raffles Place retail podium"
            reference = REFERENCE.get(b["ident"])
            if reference:
                b["height"], b["floors"] = reference
            models.append(encode(b, city))
            rows.append([city,b["ident"],b["name"],round(b["lat"],8),round(b["lon"],8),b["height"],
                         "architectural" if reference else "mapped" if b["source"] else "estimated",b["floors"],
                         "architectural" if reference else "mapped" if b["raw"] else "estimated",
                         b["material"],len(b["poly"].exterior.coords)-1,round(b["delta"]*100,3),
                         data["osm3s"]["timestamp_osm_base"],"https://www.openstreetmap.org/way/"+b["ident"][3:]])
            t=b["tags"]
            names=[]
            for lang in ["zh-Hans","en","zh-Hant","ja","ru","es","fr","de","it","pt"]:
                name=t.get("name:"+lang) or (t.get("name:zh") if lang.startswith("zh") else None)
                if lang=="en" or not name:
                    name=b["name"]
                names.append(" ".join(name.split()))
            labels.append("\t".join([b["ident"]]+names))
        factories.append("        static SurveyMark[] "+method+"(){\n            return new[]{\n"+"\n".join(models)+"\n            };\n        }")
    if args.audit:
        return
    assert len(rows)==len(set(r[1] for r in rows))==len(labels)
    generated="""// Generated by tools/city_survey.py. Data copyright OpenStreetMap contributors.
// ODbL 1.0, https://www.openstreetmap.org/copyright. See Checks/buildings.csv.
using System.Collections.Generic;

namespace ReCivil {
    static class SurveyData {
        internal static void Register(List<Mark> output){
"""+"\n".join(methods)+"\n        }\n"+"\n".join(factories)+"\n    }\n}\n"
    (ROOT/"Unity/Assets/City/SurveyData.cs").write_text(generated,encoding="utf8")
    with (ROOT/"Checks/buildings.csv").open("w",encoding="utf-8-sig",newline="") as f:
        w=csv.writer(f,lineterminator="\n")
        w.writerow("city,id,name,latitude,longitude,height_m,height_source,floors,floor_source,facade,vertices,area_error_percent,osm_date,source".split(","))
        w.writerows(rows)
    path=ROOT/"GameData/ReCivil/PluginData/Names.tsv"
    # Keep the reviewed city-guide labels for these five modelled towers
    # across survey refreshes. Unselected ways still drop out as usual.
    reviewed={"OSM42293714","OSM27087018","OSM148554945","OSM636861359","OSM413056165"}
    previous=path.read_text(encoding="utf-8").splitlines()
    curated={v[0]:s for s in previous if len(v:=s.split("\t"))==11 and v[0] in reviewed and all(v)}
    labels=[curated.get(s.partition("\t")[0],s) for s in labels]
    current=[s for s in previous if not re.match(r"OSM\d+\t",s)]
    path.write_text("\n".join(current+labels)+"\n",encoding="utf8")
    print(len(rows),"buildings",Counter(r[6] for r in rows))


if __name__=="__main__":
    main()
