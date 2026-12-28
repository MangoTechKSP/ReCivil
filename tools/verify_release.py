"""Verify the single complete distribution against the local build and model inventory."""
import argparse
import csv
import re
import hashlib
import math
import posixpath
from urllib.parse import unquote, urlsplit
import struct
from zipfile import ZipFile
from stage_release import ROOT, digest, inventory, validate_version

WORK = ROOT / ".work"


def verify_links(names, read):
    """Check local Markdown targets with the same case as the installation."""
    known = set(names)
    if "GameData/ReCivil/LICENSE" not in known:
        raise ValueError("Missing license")
    count = 0
    for page in known:
        if not page.endswith(".md"):
            continue
        for href in re.findall(r"\]\(([^()\s]+)\)", read(page).decode("utf-8-sig")):
            link = urlsplit(href)
            if link.scheme or link.netloc or not link.path:
                continue
            target = posixpath.normpath(posixpath.join(posixpath.dirname(page), unquote(link.path)))
            if target not in known:
                raise ValueError(f"Broken local link in {page} -> {target}")
            count += 1
    print(f"Checked {count} local documentation links")


def verify(version):
    validate_version(version)
    full = WORK / f"ReCivil-Sol-{version}.zip"
    packages = [full]
    inventory(full)
    prefix = "GameData/ReCivil/"
    with ZipFile(full) as source:
        files = source.namelist()
        verify_links(files, source.read)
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
        atlas = source.read(prefix + "PluginData/airports.rtm")
        magic, airports, directory = struct.unpack_from("<4sii", atlas)
        if magic != b"RTM1" or airports != 2605 or not (0 < directory < len(atlas) - 12):
            raise ValueError("Incorrect terminal index header")
        if hashlib.sha256(atlas).hexdigest() != "63fb943166056b57520829b9d90b9ba974787b027170d616b8a3f9983edebed0":
            raise ValueError("Terminal index differs from the reviewed map snapshot")
        credits = source.read(prefix + "docs/TERMINALS.md").decode("utf-8-sig")
        if "openstreetmap.org/copyright" not in credits or "opendatacommons.org/licenses/odbl/" not in credits:
            raise ValueError("Airport survey attribution missing")
        if any(n.endswith(("/terminals.tsv.gz", "/bridges.tsv.gz")) for n in files):
            raise ValueError("Developer source tables in game archive")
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
        canopy = source.read(prefix + "PluginData/canopy.rct")
        if hashlib.sha256(canopy).hexdigest() != "47ce7c8a3d466eed3c808c9e1e63e841cf036ce169c187703e605e88925fd980":
            raise ValueError("Unverified tree cover data")
        credit = source.read(prefix + "docs/Canopy-sources.txt")
        if b"Geospatial Information Authority of Japan, Chiba University and collaborating organizations" not in credit:
            raise ValueError("Missing canopy data credit")
        for required in ["great-wall.tsv","airport-names.tsv","climate.rcc","airports.tsv","papi.tsv","UI.tsv","Names.tsv"]:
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
