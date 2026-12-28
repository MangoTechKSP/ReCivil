"""Stage already verified ZIPs locally. Never publish or overwrite an earlier build."""
import argparse
import hashlib
import re
import shutil
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]


def digest(path):
    checksum = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            checksum.update(chunk)
    return checksum.hexdigest()


def inventory(path):
    entries = {}
    with ZipFile(path) as archive:
        for item in archive.infolist():
            name = item.filename
            key = name.casefold()
            if (not name.startswith("GameData/ReCivil/") or
                    set(name.split("/")) & {"", ".", ".."} or
                    any(c in name for c in "\\:") or key in entries or
                    (item.external_attr >> 16) & 0o170000 == 0o120000):
                raise ValueError(f"Unsafe or duplicate path {name} in {path.name}")
            entries[key] = name, hashlib.sha256(archive.read(item)).digest()
    return entries


def stage(version):
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        raise ValueError("Use an unprefixed release number")
    work = ROOT / ".work"
    out = ROOT / "Releases" / version
    out.parent.mkdir(exist_ok=True)
    if out.exists():
        raise FileExistsError(out)
    manifest = work / f"SHA256SUMS-{version}.txt"
    full = f"ReCivil-Sol-{version}.zip"
    core = f"ReCivil-Core-{version}.zip"
    packages = {}
    for line in manifest.read_text(encoding="utf-8-sig").splitlines():
        sha, name = line.split("  ")
        if (not re.fullmatch("[a-fA-F0-9]{64}", sha) or name in packages or
                not re.fullmatch(r"ReCivil-(?:Sol|Core|Cities-[A-Za-z-]+)-" +
                                 re.escape(version) + r"\.zip", name)):
            raise ValueError(f"Unexpected manifest line {line!r}")
        packages[name] = sha.lower()
    if len(packages) != 9 or core not in packages or full not in packages:
        raise ValueError("Expected a full build, core and seven region packs")
    with TemporaryDirectory(dir=out.parent) as tmp:
        folder = Path(tmp) / version
        folder.mkdir()
        merged = {}
        for name, sha in packages.items():
            target = folder / name
            shutil.copyfile(work / name, target)
            if digest(target) != sha:
                raise ValueError(f"Checksum mismatch in {name}")
            if name != full:
                contents = inventory(target)
                if merged.keys() & contents.keys():
                    raise ValueError(f"Overlapping pack {name}")
                merged.update(contents)
        if merged != inventory(folder / full):
            raise ValueError("Core plus the region packs differs from the full release")
        with ZipFile(folder / full) as archive:
            for name in archive.namelist():
                if name.endswith((".md", "/docs/CDLA-Permissive-2.0.txt", "/docs/aprons.tsv")):
                    target = folder / Path(name).relative_to("GameData/ReCivil")
                    target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_bytes(archive.read(name))
        shutil.copyfile(manifest, folder / "SHA256SUMS.txt")
        shutil.copyfile(work / ("release" + version.replace(".", "") + ".md"),
                        folder / "Release-notes.md")
        summary = (f"ReCivil {version}\n\n"
                   f"All nine ZIP files match SHA256SUMS.txt.\n"
                   f"Core and seven regional archives restore all {len(merged):,} files "
                   "of the full ZIP with identical paths and SHA-256 digests.\n"
                   "All entries passed ZIP integrity and path checks.\n"
                   "No in-game or GPU tests were performed.\n")
        (folder / "Verification.txt").write_bytes(summary.encode("utf-8"))
        folder.rename(out)
        print(f"{out} | 9 verified ZIP files | {len(merged)} unique files")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("versions", nargs="+")
    for release in parser.parse_args().versions:
        stage(release)
