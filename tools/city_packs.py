"""Split a complete ReCivil release into disjoint, independently installable ZIPs."""
import argparse
import csv
import hashlib
import math
import re
from collections import defaultdict
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

PREFIX = "GameData/ReCivil/PluginData/"
TILE = re.compile(r"(Atlas|LiDAR|Cover|Vision|Ortho|Trees)/(\d+-\d+)\.[a-z]+")
MODEL = re.compile(r"Models/(\d+-\d+)-([a-zA-Z0-9_-]+)\.rcm")
COUNT = 734


def models(source):
    data = source.read(PREFIX + "landmarks.csv").decode("utf-8-sig")
    expected = {}
    for row in csv.DictReader(data.splitlines()):
        lat, lon = float(row["latitude"]), float(row["longitude"])
        x = int((lon + 180) / 360 * 16384)
        y = int((1 - math.asinh(math.tan(math.radians(lat))) / math.pi) * 8192)
        expected[row["id"]] = f"{x}-{y}"
    if len(expected) != 190:
        raise ValueError("Incomplete model inventory")
    return expected


def region(tile):
    """Cluster this release's z14 tile centers without dividing any metro area."""
    x, y = map(int, tile.split("-"))
    lon = (x + .5) * 360 / 16384 - 180
    lat = math.degrees(math.atan(math.sinh(math.pi * (1 - 2 * (y + .5) / 16384))))
    if lon < -30:
        return "Americas"
    if lon > 125:
        return "Oceania" if lat < 0 else "Japan-Korea"
    if lon > 99 and lat > 18:
        return "China-Taiwan"
    if lon > 45:
        return "South-Asia-Gulf-SEA"
    return "Europe" if lat >= 37 else "Africa-Jordan"


def partition(source):
    groups = defaultdict(list)
    layers = defaultdict(set)
    seen = set()
    pending = models(source)
    for item in source.infolist():
        if item.is_dir():
            continue
        name = item.filename
        key = name.casefold()
        if key in seen or name.startswith("/") or ".." in name.split("/") or "\\" in name or ":" in name:
            raise ValueError(f"Duplicate or unsafe release path: {name}")
        seen.add(key)
        match = TILE.fullmatch(name.removeprefix(PREFIX)) if name.startswith(PREFIX) else None
        model = MODEL.fullmatch(name.removeprefix(PREFIX)) if name.startswith(PREFIX) else None
        if model:
            tile, site = model.groups()
            blob = source.read(item)
            if (pending.pop(site, None) != tile or not blob.startswith(b"RCM1" + bytes([len(site)]) + site.encode())
                    or hashlib.sha256(blob[:-32]).digest() != blob[-32:]):
                raise ValueError(f"Wrong or corrupt model: {name}")
            layers["Models"].add(tile)
            groups[region(tile)].append(name)
        elif name.startswith(PREFIX + "Models/"):
            raise ValueError(f"Unrecognized model file: {name}")
        elif match:
            layer, tile = match.groups()
            layers[layer].add(tile)
            groups[region(tile)].append(name)
        else:
            groups["Core"].append(name)
    if pending:
        raise ValueError(f"Missing models: {sorted(pending)}")
    atlas = layers["Atlas"]
    if len(atlas) != COUNT or atlas != layers["Cover"] or not all(s <= atlas for s in layers.values()):
        raise ValueError("Incomplete atlas, missing cover, or orphaned regional data")
    required = {"GameData/ReCivil/Plugins/ReCivil.dll", PREFIX + "recivil.bundle"}
    if hashlib.sha256(source.read(PREFIX + "climate.rcc")).hexdigest() != "4b31b99e87e94a97f3325dd8cbde789319dbcdbcaea75c74c1048a924f16e558":
        raise ValueError("Missing or corrupt offline climate data")
    if not required.issubset(groups["Core"]):
        raise ValueError("Missing plugin or Unity bundle")
    return groups


def split(path):
    version = re.fullmatch(r"ReCivil-Sol-(\d+\.\d+\.\d+)\.zip", path.name)
    if not version:
        raise ValueError("Expected ReCivil-Sol-X.Y.Z.zip")
    with ZipFile(path) as source, TemporaryDirectory(dir=path.parent) as temp:
        groups = partition(source)
        written = set()
        for key, names in sorted(groups.items()):
            label = "Core" if key == "Core" else "Cities-" + key
            output = Path(temp) / f"ReCivil-{label}-{version[1]}.zip"
            with ZipFile(output, "w") as dest:
                for name in sorted(names):
                    # Fixed DOS timestamp, permissions and ordering.
                    info = ZipInfo(name)
                    info.create_system = 3
                    info.external_attr = 0o100644 << 16
                    dest.writestr(info, source.read(name), ZIP_DEFLATED, compresslevel=6)
            with ZipFile(output) as check:
                for item in check.infolist():
                    name = item.filename
                    if name in written or check.read(item) != source.read(name):
                        raise ValueError(f"Repeated or modified file: {name}")
                    written.add(name)
            tiles = sum(n.startswith(PREFIX + "Atlas/") for n in names)
            count = sum(n.endswith(".rcm") for n in names)
            print(f"{output.name}: {tiles} tiles, {count} models, {len(names)} files")
        expected = {i.filename for i in source.infolist() if not i.is_dir()}
        if written != expected:
            raise ValueError("Recombined files differ from the complete release")
        for output in Path(temp).glob("*.zip"):
            output.replace(path.parent / output.name)
        print(f"Verified {len(written)} unique files against the complete release byte for byte.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("release", type=Path)
    split(parser.parse_args().release)
