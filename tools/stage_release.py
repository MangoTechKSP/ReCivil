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


def validate_version(version):
    if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+(?:-beta\.[1-9][0-9]*)?", version):
        raise ValueError("Expected a release number with an optional numbered beta suffix")


def stage(version):
    validate_version(version)
    work = ROOT / ".work"
    out = ROOT / "Releases" / version
    out.parent.mkdir(exist_ok=True)
    if out.exists():
        raise FileExistsError(out)
    manifest = work / f"SHA256SUMS-{version}.txt"
    full = f"ReCivil-Sol-{version}.zip"
    entry = manifest.read_text(encoding="utf-8-sig").strip().split("  ")
    if len(entry) != 2 or entry[1] != full or not re.fullmatch(r"[0-9a-f]{64}",entry[0]):
        raise ValueError("Expected the whole Earth distribution and a single digest")
    with TemporaryDirectory(dir=out.parent) as tmp:
        folder = Path(tmp) / version
        folder.mkdir()
        target = folder / full
        shutil.copyfile(work / full, target)
        if digest(target) != entry[0]:
            raise ValueError("Full release checksum mismatch")
        merged = inventory(target)
        with ZipFile(folder / full) as archive:
            for name in archive.namelist():
                if name.endswith((".md", "/docs/CDLA-Permissive-2.0.txt", "/docs/Canopy-sources.txt", "/docs/aprons.tsv")):
                    target = folder / Path(name).relative_to("GameData/ReCivil")
                    target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_bytes(archive.read(name))
        shutil.copyfile(manifest, folder / "SHA256SUMS.txt")
        shutil.copyfile(work / ("release" + version.replace(".", "") + ".md"),
                        folder / "Release-notes.md")
        summary = (f"ReCivil {version}\n\n"
                   f"One complete installation, {len(merged):,} files. SHA-256 verified.\n"
                   "All entries passed ZIP integrity and path checks.\n"
                   "No in-game or GPU tests were performed.\n")
        (folder / "Verification.txt").write_bytes(summary.encode("utf-8"))
        folder.rename(out)
        print(f"{out} | 1 verified ZIP file | {len(merged)} unique files")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("versions", nargs="+")
    for release in parser.parse_args().versions:
        stage(release)
