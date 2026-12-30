"""Build the ReCivil runway catalog from two local OurAirports CSV files."""
import argparse
import csv
import math
import re
import unicodedata
from pathlib import Path


def records(path):
    with path.open(encoding="utf-8-sig", newline="") as source:
        yield from csv.DictReader(source)


def coords(row, prefix=""):
    lat, lon = (float(row[prefix + axis + "_deg"]) for axis in ("latitude", "longitude"))
    if not (-90 <= lat <= 90 and -180 <= lon <= 180):
        raise ValueError("Coordinate out of range")
    return lat, lon


def distance(a, b):
    lat1, lon1, lat2, lon2 = map(math.radians, (*a, *b))
    h = math.sin((lat2 - lat1) / 2)**2
    h += math.cos(lat1) * math.cos(lat2) * math.sin((lon2 - lon1) / 2)**2
    return 12742000 * math.asin(math.sqrt(min(h, 1)))


def name_ascii(name):
    replacements = str.maketrans({"ø": "o", "Ø": "O", "Ł": "L", "ł": "l",
                                  "ı": "i", "đ": "d", "Đ": "D", "ß": "ss",
                                  "’": "'", "–": "-", "æ": "ae", "Æ": "AE"})
    plain = unicodedata.normalize("NFKD", name.translate(replacements))
    return " ".join(plain.encode("ascii", "ignore").decode().split())


# Unscheduled paved strips with a spaceflight role. Preserve their FAA
# identifiers even when no separate passenger IATA code is assigned.
SUPPORT = {"KTTS", "KVBG", "KXMR"}


def build(source, output):
    airports = {a["ident"]: a for a in records(source / "airports.csv")
                if a["type"] in ("large_airport", "medium_airport")
                and (a["scheduled_service"] == "yes" or a["ident"] in SUPPORT)}
    strips = {}
    for r in records(source / "runways.csv"):
        code = r["airport_ident"]
        if code not in airports or r["closed"] != "0":
            continue
        if not r["surface"].upper().startswith(("ASP", "CON", "BIT", "PEM", "TAR", "PAV")):
            continue
        a = airports[code]
        low, high = r["le_ident"], r["he_ident"]
        if not all(re.fullmatch(r"(?:0?[1-9]|[12]\d|3[0-6])[LRC]?", s) for s in (low, high)):
            continue
        try:
            center, le, he = coords(a), coords(r, "le_"), coords(r, "he_")
            elevation = float(a["elevation_ft"]) * 0.3048
            length = float(r["length_ft"]) * 0.3048
            width = float(r["width_ft"]) * 0.3048
        except ValueError:
            continue
        # More precise end positions for the two hand-modelled bases.
        if code == "KTTS" and (low, high) == ("15", "33"):
            le, he = (28.63275250, -80.70606155), (28.59702605, -80.68268030)
        if code == "KVBG" and (low, high) == ("12", "30"):
            elevation = 368 * .3048
            le, he = (34.7522766, -120.6014596), (34.7223575, -120.5671338)
        measured = distance(le, he)
        if not (800 <= measured <= 6500 and 15 <= width <= 100 and
                -500 <= elevation <= 5000 and 0.8 * length <= measured <= 1.2 * length and
                max(distance(center, le), distance(center, he)) <= 12000):
            continue
        if r["lighted"] not in ("0", "1"):
            continue
        offsets = [float(r[end + "_displaced_threshold_ft"] or 0) * .3048 for end in ("le", "he")]
        # LVNL EHAM AD 2.12, AIRAC 13/2026. Project the two thresholds
        # onto the retained deck in the runtime tangent frame. At 24 the
        # last 49.16 m are backing pavement, not a displaced threshold.
        if code == "EHAM" and (low, high) == ("06", "24"):
            if distance(le, (52.2878990, 4.7340202)) > .1 or distance(he, (52.3045998, 4.7775202)) > .1:
                raise ValueError("Recheck EHAM 06/24 threshold projections for the new deck")
            offsets = [255.83, 49.16]
        # Hong Kong eAIP AD 2.13. Use published displacements instead
        # of the absent or rounded figures in the base runway snapshot.
        if code=="VHHH":
            th={"07L":174,"25R":174,"07C":171,"25C":171,"07R":160,"25L":0}
            offsets=[th[low],th[high]]
            # CAD VHHH AD 2.12 and 2.13, ADC-1. The two 171 m offsets
            # start at separate TORA origins. Project both published THRs
            # onto the existing deck, retaining its ends and launch IDs.
            if (low,high)==("07C","25C"):
                def station(centre,opposite,threshold):
                    scale=math.cos(math.radians((centre[0]+opposite[0])*.5))
                    x=(opposite[1]-centre[1])*scale
                    y=opposite[0]-centre[0]
                    u=(threshold[1]-centre[1])*scale
                    v=threshold[0]-centre[0]
                    if abs(u*y-v*x)*measured/(x*x+y*y)>20:
                        raise ValueError("Check VHHH centreline against the CAD thresholds")
                    return measured*(u*x+v*y)/(x*x+y*y)
                offsets=[station(le,he,(22.3112722222,113.8990666667)),
                         station(he,le,(22.3202361111,113.9268833333))]
        if not (min(offsets) >= 0 and max(offsets) < measured / 2 and measured - sum(offsets) >= 400):
            raise ValueError(f"Check threshold positions at {code} {low}/{high}")
        name = name_ascii(a["name"]) or code
        row = (code, name, a["iso_country"], *center, f"{elevation:.1f}",
               low, *le, high, *he, f"{width:.1f}", r["lighted"],
               a["iata_code"] if re.fullmatch("[A-Z]{3}", a["iata_code"]) else "-",
               name_ascii(a["municipality"]) or "-",
               *(f"{offset:.2f}" for offset in offsets),
               "CON" if r["surface"].upper().startswith("CON") else "PAV")
        fields = [f"{v:.7f}" if isinstance(v, float) else v for v in row]
        exported_length = distance(tuple(map(float, fields[7:9])), tuple(map(float, fields[10:12])))
        strips[code, low, high] = (code, -exported_length, "\t".join(fields))
    codes = {s[0] for s in strips}
    if not {"EGLL", "ZBAA", "KJFK", "YSSY", "FAOR", "SBGR"} <= codes:
        raise ValueError("Missing reference airports. Check both CSV files.")
    catalog = "".join(line + "\n" for _, _, line in sorted(strips.values()))
    output.write_bytes(catalog.encode("ascii"))
    countries = {airports[c]["iso_country"] for c in codes}
    print(f"{len(codes)} airports, {len(strips)} runways, {len(countries)} country/territory codes")
    for size in ("large_airport", "medium_airport"):
        scheduled = {c for c, a in airports.items() if a["type"] == size and a["scheduled_service"] == "yes"}
        print(f"{size}: {len(codes & scheduled)} of {len(scheduled)} scheduled airports")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path, help="Directory with airports.csv and runways.csv")
    parser.add_argument("output", type=Path, help="Destination airports.tsv")
    args = parser.parse_args()
    build(args.source, args.output)
