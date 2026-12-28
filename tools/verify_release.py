"""Compare the full ZIP with the local build and sign off a set of split archives."""
import argparse
import csv
import re
from zipfile import ZipFile
from stage_release import ROOT, digest, inventory

WORK = ROOT / ".work"


def verify(version):
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        raise ValueError("Expected a three-part release number")
    full = WORK / f"ReCivil-Sol-{version}.zip"
    packages = sorted(WORK.glob(f"ReCivil-*-{version}.zip"))
    if len(packages) != 9 or not full.is_file():
        raise ValueError("Run the release build and the city pack splitter first")
    combined = {}
    for item in packages:
        if item != full:
            entries = inventory(item)
            if combined.keys() & entries.keys():
                raise ValueError(f"Duplicate content in {item.name}")
            combined.update(entries)
    if inventory(full) != combined:
        raise ValueError("Split files do not restore the complete installation")
    prefix = "GameData/ReCivil/"
    with ZipFile(full) as source:
        files = source.namelist()
        aliases = {prefix + "README.md": ROOT / "README.md",
                   prefix + "Plugins/ReCivil.dll": ROOT / "bin/Release/net472/ReCivil.dll"}
        if any(name not in files for name in aliases):
            raise ValueError("Missing executable plugin or README")
        if sum(n.endswith(".rcz") for n in files) != 734 or sum(n.endswith(".rcm") for n in files) != 190:
            raise ValueError("Tile or model inventory is incomplete")
        for name in files:
            if "/Cache/" in name or name.endswith((".exe", ".tmp", ".pdb")):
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
        if len({row["id"] for row in csv.DictReader(inventory_csv.splitlines())}) != 190:
            raise ValueError("Landmark inventory mismatch")
    summary = "".join(f"{digest(item)}  {item.name}\n" for item in packages)
    for suffix in ("", "-" + version):
        (WORK / f"SHA256SUMS{suffix}.txt").write_bytes(summary.encode("ascii"))
    print(f"Checked {len(files)} full build files and all nine archives")
    print(summary.splitlines()[-1])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version")
    verify(parser.parse_args().version)
