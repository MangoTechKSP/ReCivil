"""Verify the single complete distribution against the local build and model inventory."""
import argparse
import csv
import re
import hashlib
import math
from zipfile import ZipFile
from stage_release import ROOT, digest, inventory

WORK = ROOT / ".work"


def verify(version):
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        raise ValueError("Expected a three-part release number")
    full = WORK / f"ReCivil-Sol-{version}.zip"
    packages = [full]
    inventory(full)
    prefix = "GameData/ReCivil/"
    with ZipFile(full) as source:
        files = source.namelist()
        aliases = {prefix + "README.md": ROOT / "README.md",
                   prefix + "Plugins/ReCivil.dll": ROOT / "bin/Release/net472/ReCivil.dll"}
        if any(name not in files for name in aliases):
            raise ValueError("Missing executable plugin or README")
        if sum(n.endswith(".rcz") for n in files) != 734 or sum(n.endswith(".rcm") for n in files) < 926:
            raise ValueError("Tile or model inventory is incomplete")
        for name in files:
            if not name.startswith(prefix) or "/Cache/" in name or name.lower().endswith((".exe", ".tmp", ".pdb", ".msi", ".bat", ".cmd", ".ps1")):
                raise ValueError(name)
            if name.endswith(".dll") and name not in aliases:
                raise ValueError(name)
            data = source.read(name)
            if (ROOT / name).read_bytes() != data or (name in aliases and aliases[name].read_bytes() != data):
                raise ValueError(f"Stale packaged file {name}")
            if name.endswith(".md") and re.search(r"[\u4e00-\u9fff]", data.decode("utf-8-sig")):
                raise ValueError(f"Check English documentation in {name}")
        readme = source.read(prefix + "README.md").decode("utf-8-sig")
        if readme.splitlines()[0] != "# ReCivil " + version:
            raise ValueError("Incorrect README version")
        inventory_csv = source.read(prefix + "PluginData/landmarks.csv").decode("utf-8-sig")
        models = list(csv.DictReader(inventory_csv.splitlines()))
        expected = set()
        for row in models:
            lat, lon = float(row["latitude"]), float(row["longitude"])
            x = int((lon + 180) / 360 * 16384)
            y = int((1 - math.asinh(math.tan(math.radians(lat))) / math.pi) * 8192)
            name = prefix + f'PluginData/Models/{x}-{y}-{row["id"]}.rcm'
            blob = source.read(name)
            ident = row["id"].encode("ascii")
            if (not blob.startswith(b"RCM1" + bytes([len(ident)]) + ident)
                    or hashlib.sha256(blob[:-32]).digest() != blob[-32:]):
                raise ValueError(f"Wrong or corrupt model {name}")
            expected.add(name)
        if (expected != {n for n in files if n.endswith(".rcm")} or len(models)!=len(expected)
                or len({row["id"] for row in models})!=len(expected)):
            raise ValueError("Landmark inventory mismatch")
        unique = {"BeijingNest","Wembley","Allianz","Bernabeu","Maracana"}
        if len({r["near"] for r in models if r["id"] in unique}) != len(unique):
            raise ValueError("Missing or repeated stadium geometry")
        override = source.read(prefix+"ZZ_SolScatters.cfg").decode("utf-8-sig")
        if "!Body[Earth],*" not in override or "@ParallaxScatters" not in override or "ParallaxTerrain" in override:
            raise ValueError("Incorrect Earth scatter override")
        for bundle in ["recivil", "recivil-macos", "recivil-linux"]:
            if not source.read(prefix + "PluginData/" + bundle + ".bundle").startswith(b"UnityFS"):
                raise ValueError(f"Invalid platform bundle {bundle}")
        for required in ["great-wall.tsv","airport-names.tsv","climate.rcc","airports.tsv","UI.tsv","Names.tsv"]:
            if source.getinfo(prefix+"PluginData/"+required).file_size < 1000:
                raise ValueError(f"Unexpected {required} size")
        layers = {name.rsplit("/",1)[-1][:-4] for name in files if name.endswith(".rcz")}
        if layers != {name.rsplit("/",1)[-1][:-3] for name in files if name.endswith(".wc")}:
            raise ValueError("Land cover and atlas tile IDs differ")
    summary = "".join(f"{digest(item)}  {item.name}\n" for item in packages)
    for suffix in ("", "-" + version):
        (WORK / f"SHA256SUMS{suffix}.txt").write_bytes(summary.encode("ascii"))
    print(f"Checked {len(files)} files in one complete archive")
    print(summary.splitlines()[-1])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version")
    verify(parser.parse_args().version)
