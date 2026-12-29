"""Stage already verified ZIPs locally. Never publish or overwrite an earlier build."""
import argparse
import hashlib
import re
import shutil
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
PAYLOAD = re.compile(
    r"GameData/ReCivil/(?:LICENSE|README\.md|ZZ_SolScatters\.cfg|Plugins/ReCivil\.dll|"
    r"docs/[^/]+\.(?:md|tsv|txt)|"
    r"PluginData/(?:(?:Atlas|Cover|LiDAR|Models|Ortho|Trees|Vision)/)?"
    r"[^/]+\.(?:agl|bundle|csv|ort|pts|rcc|rcm|rct|rcz|rtm|tsv|vision|wc))"
)


def digest(path):
    checksum = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            checksum.update(chunk)
    return checksum.hexdigest()


def validate_entries(archive):
    """Accept only regular files in the install tree, including its license."""
    seen = set()
    for item in archive.infolist():
        name = item.filename
        key = name.casefold()
        if (item.orig_filename != name or not PAYLOAD.fullmatch(name) or
                any(c in name for c in "\\:") or key in seen or
                (item.external_attr >> 16) & 0o170000 not in (0, 0o100000)):
            raise ValueError(f"Unexpected or duplicate distribution entry: {name}")
        seen.add(key)
    for required in ("GameData/ReCivil/LICENSE", "GameData/ReCivil/Plugins/ReCivil.dll"):
        if required.casefold() not in seen or not archive.getinfo(required).file_size:
            raise ValueError(f"Missing distribution file: {required}")


def inventory(path):
    with ZipFile(path) as archive:
        validate_entries(archive)
        return {item.filename.casefold(): (item.filename, hashlib.sha256(archive.read(item)).digest())
                for item in archive.infolist()}


def validate_version(version):
    if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+(?:-beta\.[1-9][0-9]*)?", version):
        raise ValueError("Expected a release number with an optional numbered beta suffix")


def local_names(version):
    """Keep Git tags and build manifests in SemVer while numbering the local betas."""
    validate_version(version)
    base, _, number = version.partition("-beta.")
    if not number:
        return version, f"ReCivil-Sol-{version}.zip"
    label = f"Beta-{int(number):02d}"
    return label, f"ReCivil-Sol-{base}-{label}.zip"


def stage(version):
    label, archive_name = local_names(version)
    work = ROOT / ".work"
    out = ROOT / "Releases" / label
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
        target = folder / archive_name
        shutil.copyfile(work / full, target)
        if digest(target) != entry[0]:
            raise ValueError("Full release checksum mismatch")
        merged = inventory(target)
        with ZipFile(folder / archive_name) as archive:
            for name in archive.namelist():
                if name.endswith((".md", "/LICENSE", "/docs/CDLA-Permissive-2.0.txt", "/docs/Canopy-sources.txt", "/docs/aprons.tsv")):
                    target = folder / Path(name).relative_to("GameData/ReCivil")
                    target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_bytes(archive.read(name))
        (folder / "SHA256SUMS.txt").write_bytes(f"{entry[0]}  {archive_name}\n".encode("ascii"))
        notes = work / ("release" + version.replace(".", "") + ".md")
        published = ROOT / "Distribution" / f"Release-{version}.md"
        if published.is_file():
            notes = published
        (folder / "Release-notes.md").write_bytes(notes.read_bytes().replace(full.encode(), archive_name.encode()))
        if label != version:
            readme = folder / "README.md"
            readme.write_bytes(readme.read_bytes().replace(
                f"**{full}** from the beta release".encode(),
                f"**{archive_name}** from this directory".encode()))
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
