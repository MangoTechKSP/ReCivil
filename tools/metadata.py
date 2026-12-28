"""Validate a ReCivil release ZIP and write a standalone CKAN descriptor.

Run after build.ps1. Pass a local copy of KSP-CKAN/CKAN's CKAN.schema.
"""
from pathlib import Path
from zipfile import ZipFile
from hashlib import sha256
import argparse
import csv
import json
import re
import xml.etree.ElementTree as ET
import yaml
import jsonschema

root=Path(__file__).resolve().parents[1]
project=ET.parse(root/'ReCivil.csproj')
version=project.findtext('.//Version')
tag_version=project.findtext('.//InformationalVersion') or version
assert tag_version==version or tag_version.startswith(version+'-')
pkg=root/'.work'/f'ReCivil-Sol-{version}.zip'
meta=yaml.safe_load((root/'Distribution/ReCivil.netkan').read_text(encoding='utf-8'))
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('schema',type=Path)
args=parser.parse_args()
pattern=meta.pop('$kref').split('/asset_match/')[1]
# Numbered previews must stay out of the stable CKAN stream.
if "-beta." in version:
    assert not re.fullmatch(pattern,pkg.name), 'Beta must not match the stable asset filter'
    assert re.fullmatch(pattern,pkg.name.replace(version,version.split("-")[0]))
else:
    assert re.fullmatch(pattern,pkg.name), 'NetKAN release filename filter'
with ZipFile(pkg) as z:
    names=z.namelist()
    assert len(names)==len({n.casefold() for n in names})
    assert z.testzip() is None
    for path in names:
        assert '..' not in path.split('/') and '\\' not in path
        assert sum(path.startswith(d['file']+'/') for d in meta['install'])==1, path
        assert '/Cache/' not in path and not path.endswith(('.pdb','.exe','.tmp'))
    for path in ['GameData/ReCivil/Plugins/ReCivil.dll','GameData/ReCivil/LICENSE',
                 'GameData/ReCivil/PluginData/recivil.bundle','GameData/ReCivil/PluginData/canopy.rct','GameData/ReCivil/PluginData/climate.rcc','GameData/ReCivil/PluginData/airports.tsv']:
        assert z.getinfo(path).file_size>0
    def tiles(ext):
        return {Path(n).stem for n in names if n.endswith(ext)}
    assert len(tiles('.rcz'))==734 and tiles('.rcz')==tiles('.wc')
    payload='GameData/ReCivil/PluginData/'
    marks=list(csv.DictReader(z.read(payload+'landmarks.csv').decode('utf-8-sig').splitlines()))
    translated={line.split('\t')[0] for line in z.read(payload+'Names.tsv').decode('utf-8-sig').splitlines()}
    assert len(marks)==len({row['id'] for row in marks})==len(tiles(".rcm"))>=926
    assert all(row['id'] in translated for row in marks)
    assert {'Sol-Configs','ReAtmo'} <= {entry['name'] for entry in meta['depends']}
    print(len(names),'files checked')
digest=sha256(pkg.read_bytes()).hexdigest()
meta.update(spec_version='v1.34',version=tag_version,download_size=pkg.stat().st_size,
            download_hash={'sha256':digest.upper()},download_content_type='application/zip',
            download=f"https://github.com/MangoTechKSP/ReCivil/releases/download/v{tag_version}/{pkg.name}")
schema=json.loads(args.schema.read_text(encoding='utf-8-sig'))
jsonschema.Draft4Validator(schema).validate(meta)
dest=root/'.work'/f'ReCivil-{tag_version}.ckan'
dest.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
print(dest, digest)
