"""Build the optional standalone photo helper in PhotoTool/."""
import importlib.metadata as md
from pathlib import Path
import subprocess
import sys
import shutil

root=Path(__file__).resolve().parents[1]
work=root/'.work'
dest=root/'PhotoTool'
tmp=work/'photo-build'
tmp.mkdir(parents=True,exist_ok=True)
subprocess.run([sys.executable,str(root/'tools/photo_index.py')],cwd=root,check=True)
cmd=[sys.executable,'-m','PyInstaller','--noconfirm','--onedir','--noupx','--noconsole',
     '--name','ReCivilPhoto','--distpath',str(tmp/'dist'),'--workpath',str(tmp/'work'),
     '--specpath',str(tmp),'--exclude-module','tkinter','--exclude-module','matplotlib',
     '--exclude-module','onnxruntime.tools','--exclude-module','scipy',
     '--exclude-module','pytest','--exclude-module','cv2','--exclude-module','tokenizers',
     '--exclude-module','huggingface_hub',str(root/'tools/photo.py')]
subprocess.run(cmd,cwd=root,check=True)
shutil.copytree(tmp/'dist'/'ReCivilPhoto',dest,dirs_exist_ok=True)
lic=dest/'Licenses'
lic.mkdir(exist_ok=True)
shutil.copyfile(Path(sys.base_prefix)/'LICENSE.txt',lic/'python.txt')
for name in ['pillow','numpy','onnxruntime','pyinstaller','flatbuffers','packaging']:
    pkg=md.distribution(name)
    for entry in pkg.files:
        if any(k in entry.name.lower() for k in ['license','licence','thirdpartynotice','copying','copyright','bootloader-exception']):
            path=pkg.locate_file(entry)
            if path.is_file() and path.suffix.lower() in ('','.txt','.md','.rst'):
                (lic/name).mkdir(exist_ok=True)
                final=lic/name/entry.name
                if final.is_file() and final.read_bytes()!=path.read_bytes():
                    final=lic/name/(entry.parent.name+'-'+entry.name)
                shutil.copyfile(path,final)
print('ReCivilPhoto assembled in',dest)
