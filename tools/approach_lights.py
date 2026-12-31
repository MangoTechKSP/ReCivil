"""Extract visually matched PAPI ends for the flat ReCivil runway model.

Use the reviewed FAA VGSI snapshot or pass another local file and review all
differences before publishing. The reference point is a runway station, not
the location of a lamp. A match never determines an actual lateral offset.
"""
import argparse
from collections import Counter, defaultdict
import csv
import hashlib
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "GameData" / "ReCivil" / "PluginData"
URL = "https://aeronav.faa.gov/Upload_313-d/VGSI/vgsi_20261126.csv"
SHA256 = "12f525c04cbad517ee6ad5b128f5bd46d77b5c4261af4296df734794b3db368e"


def dms(fields, n):
    value = sum(float(fields[n+i]) / (60**i) for i in range(3))
    return -value if fields[n+3] in ("S", "W") else value


def extract(source):
    if hashlib.sha256(source.read_bytes()).hexdigest() != SHA256:
        raise ValueError("Update and review the FAA snapshot hash before importing")
    sensors = defaultdict(set)
    with source.open(encoding="utf-8-sig", newline="") as stream:
        for record in csv.DictReader(stream):
            row = list(record.values())
            sensors[row[0], row[1]].add(tuple(row))
    catalog = {}
    skipped = Counter()
    with (DATA / "airports.tsv").open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.reader(stream, delimiter="\t"):
            if row[2] not in {"US", "PR", "VI", "GU", "AS", "MP"}:
                continue
            code = row[0]
            ident = code[1:] if code.startswith("K") else row[14]
            for n, m, j in ((6, 9, 16), (9, 6, 17)):
                records = sensors[ident, row[n]]
                # KLAX's west ends omit the leading zero in airports.tsv.
                # Keep the existing station, geography and ambiguity checks.
                if not records and code=="KLAX" and row[n] in ("6L","6R","7L","7R"):
                    records = sensors[ident, "0"+row[n]]
                if not records:
                    continue
                lat, lon = map(float, row[n+1:n+3])
                lat2, lon2 = map(float, row[m+1:m+3])
                d = math.cos(math.radians(lat))*111195
                dx, dz = ((lon2-lon+180)%360-180)*d, (lat2-lat)*111195
                length = math.hypot(dx, dz)
                dx, dz = dx/length, dz/length
                choices = set()
                for r in sorted(records):
                    x = ((dms(r, 9)-lon+180)%360-180)*d
                    z = (dms(r, 5)-lat)*111195
                    offset = x*dz-z*dx
                    station = dx*x+dz*z-float(row[j])
                    angle = float(r[4])
                    along = float(r[14])*.3048
                    # A local identifier is not globally unique. Require a
                    # close match to this exact end, including displacement.
                    if abs(offset)>55 or abs(station-along)>60:
                        skipped["geography"] += 1
                        continue
                    if not (1.75 <= angle <= 9 and 35 <= along <= min(900, (length-float(row[16])-float(row[17]))*.45)):
                        skipped["range"] += 1
                        continue
                    key = r[2][5:] if r[2].startswith("PAPI-") else "other"
                    if key not in {"4L", "4R", "2L", "2R", "other"}:
                        raise ValueError(r)
                    choices.add((key, f"{angle:.3f}", f"{along:.2f}"))
                if len(choices)==1:
                    key = code, row[n]
                    if key in catalog:
                        raise ValueError("Ambiguous runway key "+str(key))
                    catalog[key] = choices.pop()
                elif choices:
                    skipped["conflict"] += 1
    # LVNL AIRAC 13/2026 EHAM AD 2.14. No PAPI on 18L or 36L.
    # The bilateral bank at 24 shares one flat-deck MEHT projection.
    for end, eye in (("04",50), ("22",48), ("06",70), ("24",70), ("09",64),
                     ("27",67), ("18C",68), ("36C",70), ("36R",70), ("18R",70)):
        angle = 3.1 if end=="22" else 3.0
        station = (eye*.3048-.72)/math.tan(math.radians(angle-1/6))
        catalog["EHAM",end] = ("4B" if end=="24" else "4L", f"{angle:.3f}", f"{station:.2f}")
    # Korea AIP RKSI AD 2.14, 23 December 2026. Use the lower
    # on-slope boundary and model lens height on a level runway.
    for end in ("15L","15R","33L","33R","16L","16R","34L","34R"):
        eye = 64.64 if end[:2] in ("15","33") else 67.14
        station = (eye*.3048-.72)/math.tan(math.radians(3-1/6))
        catalog["RKSI",end] = ("4L", "3.000", f"{station:.2f}")
    # DFS AD 2 EDDF 1-7, 7 Dec 2017, and Hesse DOP20. Convert
    # published MEHT to a nominal flat-deck station. No arrivals on 18/36.
    for end, side, eye in (("07L","L",61), ("25R","R",61), ("07C","L",67),
                           ("25C","L",67), ("07R","L",68), ("25L","L",68)):
        station = (eye*.3048-.72)/math.tan(math.radians(3-1/6))
        catalog["EDDF",end] = ("4"+side, "3.000", f"{station:.2f}")
    # France LFPG AD 2.14 and ADC 01. Derive the level-deck station
    # from the lower on-slope boundary, as for VHHH below.
    for end, side, eye in (("08L","R",66), ("26R","L",66), ("08R","R",63), ("26L","L",63),
                           ("09L","L",63), ("27R","R",63), ("09R","L",63), ("27L","R",66)):
        station = (eye*.3048-.72)/math.tan(math.radians(3-1/6))
        catalog["LFPG",end] = ("4"+side, "3.000", f"{station:.2f}")
    # WSSS AD 2.14 lists distances from the threshold. The Hong Kong
    # chart lists MEHT, so derive a flat-deck station from the lower edge
    # of the on-slope sector and the model's 0.72 m optical centre.
    for end, side, station in (("02L","B",422), ("20R","B",410), ("02C","B",418),
                               ("20C","L",418), ("02R","B",415), ("20L","B",415)):
        catalog["WSSS",end] = ("4"+side, "3.000", f"{station:.2f}")
    for end, side, angle, eye in (("07L","B",3,65.3), ("25R","B",3.1,65.3),
                                  ("07C","L",3,72.3), ("25C","B",3,72.3),
                                  ("07R","B",3,71.2), ("25L","B",3,77.4)):
        station = (eye*.3048-.72)/math.tan(math.radians(angle-1/6))
        catalog["VHHH",end] = ("4"+side, f"{angle:.3f}", f"{station:.2f}")
    # NATS UK AIP, AIRAC 13/2026, EGLL AD 2.14, threshold-relative metres.
    # Heathrow Aerodrome Manual 6.3.4 specifies a single four-unit bank on the left.
    for end, station in (("09L",417), ("27R",469), ("09R",420), ("27L",420)):
        catalog["EGLL",end] = ("4L", "3.000", f"{station:.2f}")
    # ENAIRE LEMD AD 2.14. Both banks and approximate stations from
    # orthophotos in the stored deck frame. Departure ends have no PAPI.
    for end, station in (("18R",422), ("18L",416), ("32L",381), ("32R",386)):
        catalog["LEMD",end] = ("4B", "3.000", f"{station:.2f}")
    # NAV CANADA CFS CYYZ, 24 Dec 2026. P3 all ends. Image stations in
    # the stored frame, with the right bank on 15R and nominal 3 degree slope.
    for end, station in (("05",492), ("23",393), ("06L",435), ("24R",483), ("06R",462),
                         ("24L",461), ("15L",453), ("33R",396), ("15R",493), ("33L",462)):
        catalog["CYYZ",end] = ("4R" if end=="15R" else "4L", "3.000", f"{station:.2f}")
    # ERSA YSSY. Both banks use 3 degrees. Approximate distances in the
    # stored frame, with the midpoint of the staggered 07 and 25 banks.
    for end, station in (("16R",415), ("34L",412), ("16L",350), ("34R",352), ("07",436), ("25",464)):
        catalog["YSSY",end] = ("4B", "3.000", f"{station:.2f}")
    # CAAC ZBAA AD 2.14. Runway 19 has the steeper 3.2 degree bank.
    for end, station in (("01",438), ("19",414), ("18L",423), ("36R",420), ("18R",420), ("36L",420)):
        catalog["ZBAA",end] = ("4L", "3.200" if end=="19" else "3.000", f"{station:.2f}")
    # CAAC ZSPD AD 2.14, AIRAC 01/27. Published distances inward from threshold.
    for end, station in (("16L",454), ("34R",455), ("16R",452), ("34L",452),
                         ("17L",464), ("35R",464), ("17R",452), ("35L",452)):
        catalog["ZSPD",end] = ("4L", "3.000", f"{station:.2f}")
    # AIP China ZBAD AD 2.14, effective 25 December 2025, metres from threshold.
    # 11L is departure-only with no PAPI. Daxing.cs suppresses the generic fallback.
    for end, station in (("01L",452), ("19R",463), ("17L",450), ("35R",449),
                         ("17R",450), ("35L",448), ("29R",455)):
        catalog["ZBAD",end] = ("4L", "3.000", f"{station:.2f}")
    # AIP Japan RJTT AD 2.14. Use the standard 3 degree bank only.
    # 16L/16R switch to separate 3.25 degree banks during designated RNP
    # procedures. 05 has no landing aid. Haneda.cs suppresses its fallback.
    for end, side, station in (("16L","L",412), ("34R","R",416), ("16R","L",434),
                               ("34L","L",449), ("04","L",369), ("22","L",438),
                               ("23","L",452)):
        catalog["RJTT",end] = ("4"+side, "3.000", f"{station:.2f}")
    print("Retained", Counter(v[0] for v in catalog.values()), "rejected", skipped)
    return "".join("\t".join(k+v)+"\n" for k,v in sorted(catalog.items()))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("file", type=Path, help="Downloaded primary source "+URL)
    parser.add_argument("--check", action="store_true")
    option = parser.parse_args()
    data = extract(option.file)
    target = DATA / "papi.tsv"
    if option.check:
        if target.read_text(encoding="ascii") != data:
            raise ValueError("PAPI data differs from the pinned snapshot")
    else:
        target.write_text(data, encoding="ascii", newline="\n")
