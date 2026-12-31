"""Generate a complete review register without granting automated visual approval."""
import argparse
import csv
import hashlib
import re
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "GameData/ReCivil/PluginData"
CITY = ROOT / "Unity/Assets/City"
OUT = ROOT / ".work/review/review-register.tsv"
HEADER = "site status fingerprint evidence".split()


def fingerprint(*parts):
    h = hashlib.sha256()
    for part in parts:
        h.update(len(part).to_bytes(8, "little"))
        h.update(part)
    return h.hexdigest()


def files(*sources):
    return [p.read_bytes().replace(b"\r\n", b"\n") for p in sources]


def catalog():
    assets = ROOT / "Unity/Assets"
    shared = files(CITY / "Geometry.cs", assets / "City.shader", assets / "Glass.shader",
                   assets / "Probe.shader", CITY / "SkyHistory.cs", CITY / "StreetProbe.cs",
                   ROOT / "src/Area.cs", *sorted(assets.glob("*.cginc")))
    # RCM stores the near mesh. The far model is built by C# at runtime.
    # Hash source once so a change to a shared builder reopens old reviews
    # even when the distant triangle count happens to stay the same.
    builders = fingerprint(*shared, *files(*sorted(CITY.glob("*.cs")))).encode()
    models = {}
    for model in (DATA / "Models").glob("*.rcm"):
        key = model.stem.split("-", 2)[2]
        if key in models:
            raise ValueError("Duplicate packed model " + key)
        models[key] = model
    with (ROOT / "Checks/landmarks.csv").open(encoding="utf-8-sig") as source:
        for row in csv.DictReader(source):
            key = row["id"]
            model = models.pop(key, None)
            if model is None:
                raise ValueError("Missing packed model " + key)
            yield "landmark/" + key, fingerprint(builders, model.read_bytes(),
                                                "\t".join(row.values()).encode())
    if models:
        raise ValueError("Orphan model " + next(iter(models)))
    airport_files = files(CITY / "AirfieldArt.cs", CITY / "ApronJet.cs",
                          CITY / "Heathrow.cs", CITY / "Daxing.cs", CITY / "SfoLights.cs", CITY / "LosAngeles.cs", CITY / "Haneda.cs", CITY / "Kennedy.cs", CITY / "ChangiRunways.cs", CITY / "ParisRunways.cs", CITY / "SeattleRunways.cs", CITY / "FrankfurtRunways.cs", CITY / "IncheonRunways.cs", CITY / "SchipholRunways.cs", CITY / "PudongRunways.cs", CITY / "CapitalRunways.cs", CITY / "SydneyRunways.cs", CITY / "TorontoRunways.cs", CITY / "MadridRunways.cs", CITY / "TaoyuanRunways.cs", CITY / "AtlantaRunways.cs",
                          CITY / "HongKong.cs", ROOT / "src/ApproachGround.cs",
                          ROOT / "src/Airfields.cs", *sorted(CITY.glob("Terminal*.cs")),
                          *sorted((ROOT / "src").glob("Terminal*.cs")))
    areas = defaultdict(list)
    for line in (DATA / "airports.tsv").read_bytes().splitlines():
        areas[line.split(b"\t", 1)[0].decode("ascii")].append(line)
    airport_files.extend(files(DATA / "airports.rtm", DATA / "papi.tsv",
                               CITY / "Gardens.cs", CITY / "ShuttleLanding.cs",
                               CITY / "FacilitySections.cs", CITY / "RoadFloor.cs",
                               ROOT / "src/ApproachLights.cs", ROOT / "src/FacilitySurface.cs"))
    airport_key = fingerprint(*shared, *airport_files).encode()
    for code, rows in sorted(areas.items()):
        yield "airport/" + code, fingerprint(airport_key, *rows)
    pad_files = files(*sorted(CITY.glob("*Pad*.cs")),
                      *sorted((ROOT / "src").glob("Starbase*.cs")),
                      CITY / "CapeLaunch.cs", CITY / "CapeWorks.cs", CITY / "KennedyLauncher.cs",
                      CITY / "VandenbergWorks.cs", CITY / "FacilitySections.cs", CITY / "Gardens.cs",
                      ROOT / "src/CatchSupport.cs", ROOT / "src/FacilitySurface.cs",
                      ROOT / "src/CapeAccess.cs", ROOT / "src/SpaceportScene.cs", ROOT / "src/RocketPad.cs")
    for key in re.findall(r'new RocketPad\("([^"]+)"', pad_files[-1].decode("utf-8-sig")):
        yield "pad/" + key, fingerprint(*shared, *pad_files, key.encode())
    for name in ("Housing", "PhotoDistrict"):
        yield "family/" + name, fingerprint(*shared, *files(CITY / (name + ".cs")))


def register(source, evidence):
    rows = {}
    for site, current in source:
        if site in rows:
            raise ValueError("Duplicate site " + site)
        rows[site] = [site, "pending", current, ""]
    seen = set()
    for item in evidence:
        key = item["site"]
        if key not in rows or key in seen:
            raise ValueError("Repeated or missing reference " + key)
        seen.add(key)
        path = (ROOT / item["evidence"]).resolve()
        if not path.is_relative_to((ROOT / "docs").resolve()) or not path.is_file():
            raise ValueError("Missing review file for " + key)
        state, recorded = item["status"], item["fingerprint"]
        if state not in ("in-progress", "reviewed") or (state == "reviewed" or recorded) and not re.fullmatch("[0-9a-f]{64}", recorded):
            raise ValueError("Invalid review record " + key)
        if recorded and rows[key][2] != recorded:
            state = "changed"
        rows[key][1], rows[key][3] = state, item["evidence"]
    if not rows:
        raise ValueError("Empty review inventory")
    return rows.values()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--require-reviewed", action="store_true")
    args = parser.parse_args()
    with (ROOT / "Checks/architecture.tsv").open(encoding="utf-8-sig") as f:
        entries = csv.DictReader(f, delimiter="\t")
        if entries.fieldnames != HEADER:
            raise ValueError("Invalid review header")
        rows = list(register(catalog(), entries))
    OUT.parent.mkdir(parents=True, exist_ok=True)
    with OUT.open("w", encoding="utf-8", newline="") as f:
        writer = csv.writer(f, delimiter="\t", lineterminator="\n")
        writer.writerow(HEADER)
        writer.writerows(rows)
    print("Inventory", dict(Counter(row[0].split("/")[0] for row in rows)))
    print("Review status", dict(Counter(row[1] for row in rows)))
    if args.require_reviewed and any(row[1] != "reviewed" for row in rows):
        raise SystemExit("Visual review incomplete. See " + str(OUT))


if __name__ == "__main__":
    main()
