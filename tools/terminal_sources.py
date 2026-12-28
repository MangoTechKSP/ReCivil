"""Fetch the pinned OurAirports file and cache the listed live Overpass queries.

Prefer the archived snapshot for exact reproduction. A network refresh will
contain later edits. All cache paths are explicit and existing files are checked.
"""
import argparse
from datetime import datetime, timezone
import gzip
import hashlib
import json
import os
from pathlib import Path
import subprocess
import time

MANIFEST=Path(__file__).with_suffix(".json")
AGENT="ReCivil/1.4 (https://github.com/MangoTechKSP/ReCivil)"
CURL="curl.exe" if os.name=="nt" else "curl"

def curl(url,part,query=None):
    cmd=[CURL,"-fsSL","--compressed","--connect-timeout","15","--max-time","300",
         "--max-filesize","60000000","-A",AGENT,"-o",str(part),url]
    if query:
        cmd+=["-G","--data-urlencode","data="+query]
    subprocess.run(cmd,check=True)
    return part.read_bytes()

def check(path,digest):
    if hashlib.sha256(path.read_bytes()).hexdigest()!=digest:
        raise ValueError("Checksum mismatch for "+str(path))

def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--cache",type=Path,required=True)
    ap.add_argument("--live",action="store_true",help="Allow missing OpenStreetMap files to be refreshed")
    args=ap.parse_args()
    args.cache.mkdir(parents=True,exist_ok=True)
    info=json.loads(MANIFEST.read_text(encoding="utf-8"))
    world=info["ourairports"]
    target=args.cache/"airports.csv"
    if not target.exists():
        part=target.with_suffix(".part")
        curl(world["url"],part)
        check(part,world["sha256"])
        part.replace(target)
    check(target,world["sha256"])
    requested=False
    for name,item in info["overpass"].items():
        source=args.cache/(name+".json.gz")
        manifest=args.cache/(name+".meta.json")
        if source.is_file() and manifest.is_file():
            current=json.loads(manifest.read_text(encoding="utf-8"))
            if current["query"]!=item["query"]:
                raise ValueError("Wrong cached query for "+name)
            check(source,current["sha256"])
            if not args.live:
                check(source,item["sha256"])
            print(name,"cached",current["elements"])
            continue
        if not args.live:
            ap.error("Unpack the source archive in --cache or pass --live for a fresh query.")
        if requested:
            time.sleep(8)
        requested=True
        part=source.with_suffix(".part")
        raw=curl(item["endpoint"],part,item["query"])
        data=json.loads(raw)
        if data.get("remark") or not data.get("elements"):
            raise ValueError(data.get("remark") or "Empty response at "+name)
        block=gzip.compress(raw,compresslevel=5,mtime=0)
        current={"endpoint":item["endpoint"],"query":item["query"],
                 "downloaded_utc":datetime.now(timezone.utc).isoformat(),
                 "database_utc":data["osm3s"]["timestamp_osm_base"],"elements":len(data["elements"]),
                 "sha256":hashlib.sha256(block).hexdigest(),"raw_sha256":hashlib.sha256(raw).hexdigest()}
        source.write_bytes(block)
        part.unlink()
        manifest.write_text(json.dumps(current,ensure_ascii=False,indent=2)+"\n",encoding="utf-8",newline="\n")
        print(name,current["elements"],"elements",len(block),"bytes",current["database_utc"])

if __name__=="__main__":
    main()
