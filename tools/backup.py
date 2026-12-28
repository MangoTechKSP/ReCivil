"""Snapshot the project and original inputs outside the working tree, verifying every entry."""
import datetime, hashlib, pathlib, sys, zipfile
root = pathlib.Path(__file__).resolve().parents[1]
dest = pathlib.Path(sys.argv[1] if len(sys.argv)>1 else r'D:\ReCivil-Backups').resolve()
assert dest != root and root not in dest.parents
dest.mkdir(parents=True,exist_ok=True)
path = dest / ('ReCivil-'+datetime.datetime.now().strftime('%Y%m%d-%H%M%S')+'.zip')
files = {}
for directory, dirs, names in __import__('os').walk(root):
    here = pathlib.Path(directory)
    rel = here.relative_to(root).as_posix()
    dirs[:] = [d for d in dirs if d not in ['__pycache__','.git','obj','bin'] and
               not (rel=='Unity' and d in ['Library','Logs','Temp','Build']) and not rel=='.work']
    for name in names:
        if rel=='.work' and not name.endswith(('.pbf','.json.gz')): continue
        f = here/name
        files[f.relative_to(root).as_posix()] = f
def fingerprint():
    h=hashlib.sha256()
    for key, f in sorted(files.items()):
        h.update(key.encode('utf8')+b'\0'+hashlib.sha256(f.read_bytes()).digest())
    return h.hexdigest()
stamp=fingerprint()
last=dest/'last-verified.txt'
if last.exists() and last.read_text().splitlines()[0:1]==[stamp] and (dest/last.read_text().splitlines()[-1]).is_file():
    print('No project changes')
    sys.exit()
with zipfile.ZipFile(path, 'x', zipfile.ZIP_DEFLATED, compresslevel=4) as z:
    for key, f in sorted(files.items()): z.write(f, 'ReCivil/'+key)
with zipfile.ZipFile(path) as z:
    assert len(z.infolist())==len(files) and z.testzip() is None
    for key, f in files.items():
        if z.read('ReCivil/'+key) != f.read_bytes(): raise RuntimeError('Verification failed '+key)
digest=hashlib.sha256(path.read_bytes()).hexdigest()
path.with_suffix('.zip.sha256').write_text(digest+'  '+path.name+'\n',encoding='ascii')
last.write_text(stamp+'\n'+path.name,encoding='ascii')
print('Verified',len(files),'files,',path.stat().st_size,'bytes',path,digest)
