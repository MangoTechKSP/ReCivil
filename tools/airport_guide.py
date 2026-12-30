"""Build a self-contained offline guide from a verified local release."""
import argparse
import html
import json
from pathlib import Path
from zipfile import ZipFile

from stage_release import ROOT, digest, local_names


def publish(version):
    label, archive_name = local_names(version)
    folder = ROOT / "Releases" / label
    full = folder / archive_name
    manifest = dict(line.split("  ")[::-1] for line in (folder / "SHA256SUMS.txt").read_text().splitlines())
    if set(manifest) != {archive_name}:
        raise ValueError("The guide must reference exactly one full installation")
    with ZipFile(full) as source:
        text = source.read("GameData/ReCivil/PluginData/airports.tsv").decode("ascii")
        extras = "GameData/ReCivil/docs/aprons.tsv"
        parking = source.read(extras).decode("ascii") if extras in source.namelist() else ""
    groups = {}
    for row in text.splitlines():
        f = row.split("\t")
        if len(f) != 19:
            raise ValueError("This guide requires the displacement catalog introduced in 1.3.7")
        site = groups.setdefault(f[0], [f[0], f[14], f[1], f[15], f[2], []])
        site[-1].append([f[6], f[9], *map(float, [f[7], f[8], f[10], f[11], f[12], f[16], f[17]]),
                         f[18], int(f[13])])
    for row in parking.splitlines():
        code, side, lat, lon, heading = row.split("\t")
        if len(groups[code]) != 6 or side not in ("1", "-1"):
            raise ValueError("Invalid apron at " + code)
        groups[code].append([int(side), float(lat), float(lon), float(heading)])
    # Older archives still contain the original six apron positions.
    base, _, beta = version.partition("-beta.")
    current = tuple(map(int, base.split("."))) >= (1, 4, 0) and not (
        base == "1.4.0" and beta and int(beta) < 15)
    expected = 2655 if current else 2661
    if parking and sum(len(site) == 7 for site in groups.values()) != expected:
        raise ValueError("Apron catalog incomplete")
    links = []
    for name, sha in sorted(manifest.items()):
        package = folder / name
        if package.parent != folder or digest(package) != sha:
            raise ValueError(f"Check {name}")
        links.append(f'<a href="{html.escape(name)}" download>Full installation'
                     f'<small>{package.stat().st_size/1048576:.1f} MiB</small></a>')
    gallery = []
    for name in ("Canopies", "Details", "Cities", "Fieldwork", "Geometry"):
        if name == "Canopies" and version == "1.3.7":
            continue
        image = "ReCivil-" + name + ".png"
        (folder / image).write_bytes((ROOT / "Checks" / image).read_bytes())
        gallery.append(f'<a href="{image}"><img loading="lazy" src="{image}" alt="{name} mesh review"></a>')
    catalog = json.dumps(list(groups.values()), separators=(",", ":")).replace("<", r"\u003c")
    page = Path(__file__).with_name("airport_guide.html").read_text(encoding="utf-8")
    page = page.replace("@VERSION@", html.escape(version)).replace("@LINKS@", "".join(reversed(links)))
    page = page.replace("@GALLERY@", "".join(gallery)).replace("@DATA@", catalog)
    target = folder / "Start-here.html"
    target.write_bytes(page.encode("utf-8"))
    print(f"{target} | {len(groups)} airports | {len(text.splitlines())} strips")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version")
    version = parser.parse_args().version
    publish(version)
