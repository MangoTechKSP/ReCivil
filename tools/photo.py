"""ReCivil offline photo search, CPU only. The selected file never leaves this process."""
import argparse
import math
import os
from pathlib import Path
import sys
import tempfile
import warnings

FROZEN=bool(getattr(sys,'frozen',False))
HERE=Path(sys.executable).resolve().parent if FROZEN else Path(__file__).resolve().parents[1]/'PhotoTool'

# Low-resolution gradients provide an additional input for a familiar scene
# relit at night. No such boost is applied to unrelated views or small margins.
def edges(image):
    from PIL import Image
    import numpy as np
    data=np.asarray(image.convert('L').resize((320,200),Image.Resampling.LANCZOS),np.float32)
    data=np.log(1+data)
    gy,gx=np.gradient(data)
    amp=np.hypot(gy,gx)
    bins=np.floor((np.arctan2(gy,gx)/np.pi+.0625)%1*8)
    chunks=np.stack([(amp*(bins==i)).reshape(20,10,32,10).mean(axis=(1,3)) for i in range(8)],axis=2)
    chunks/=np.maximum(.006,np.linalg.norm(chunks,axis=2,keepdims=True))
    chunks=chunks.reshape(-1)
    chunks-=chunks.mean()
    return chunks/max(.001,np.linalg.norm(chunks))

class Matcher:
    def __init__(self):
        import numpy as np
        import onnxruntime as ort
        ort.disable_telemetry_events()
        self.np=np
        opts=ort.SessionOptions()
        opts.intra_op_num_threads=max(1,min(3,(os.cpu_count() or 4)//2))
        opts.inter_op_num_threads=1
        opts.add_session_config_entry('session.intra_op.allow_spinning','0')
        opts.log_severity_level=3
        self.session=ort.InferenceSession(str(HERE/'Models'/'vision.onnx'),sess_options=opts,providers=['CPUExecutionProvider'])
        with np.load(HERE/'Models'/'sites.npz',allow_pickle=False) as data:
            self.features=data['features']
            self.negatives=data['negatives']
            self.ids=data['ids'].tolist()
            self.names=data['names'].tolist()
            self.gallery=data['gallery']
            self.examples=data['examples'].tolist()
        if self.features.shape!=(len(self.ids),6,512) or len(self.names)!=len(self.ids):
            raise ValueError('识别目录与模型维度不一致。')
        self.mean=np.asarray([.48145466,.4578275,.40821073],np.float32)
        self.std=np.asarray([.26862954,.26130258,.27577711],np.float32)
    def prep(self,path):
        from PIL import Image,ImageOps
        np=self.np
        with warnings.catch_warnings():
            warnings.simplefilter('error',Image.DecompressionBombWarning)
            with Image.open(path,formats=['PNG','JPEG','BMP','WEBP','TIFF']) as im:
                w,h=im.size
                if min(w,h)<16 or max(w,h)>32768 or w*h>48000000:
                    raise ValueError('支持最短边至少 16 像素、最长边不超过 32768 像素、总计不超过 4800 万像素的图片。')
                im.draft('RGB',(1024,1024))
                im.thumbnail((1400,1400),Image.Resampling.LANCZOS)
                rgb=ImageOps.exif_transpose(im).convert('RGB')
        w,h=rgb.size
        thumb=np.asarray(rgb.convert('L').resize((128,128)),np.float32)
        darkness=float(thumb.mean())
        empty=thumb.std()<4.0 or thumb.max()<10
        crops=[ImageOps.fit(rgb,(224,224),method=Image.Resampling.BICUBIC)]
        weights=[.58]
        # Include both sides of a wide frame. Avoid padding large black borders.
        if max(w,h)/min(w,h)>1.15:
            patch=ImageOps.contain(rgb,(276,276),method=Image.Resampling.BICUBIC)
            if patch.width>patch.height:
                props=patch.crop(((patch.width-224)//2,0,(patch.width+224)//2,patch.height))
            else:
                props=patch.crop((0,(patch.height-224)//2,patch.width,(patch.height+224)//2))
            crops.append(props.resize((224,224),Image.Resampling.BICUBIC))
            weights.append(.24)
            crops.append(rgb.resize((224,224),Image.Resampling.BICUBIC))
            weights.append(.18)
        if darkness<67:
            power=max(.38,min(.88,.43+.006*darkness))
            lut=[round(255*pow(a/255,power)) for a in range(256)]
            crops.extend([x.point(lut*3) for x in list(crops)])
            weights.extend([w*1.42 for w in list(weights)])
        batch=np.asarray([np.asarray(x,dtype=np.float32) for x in crops])
        batch=np.ascontiguousarray(((batch/255-self.mean)/self.std).transpose(0,3,1,2))
        return batch, np.asarray(weights,dtype=np.float32),empty,edges(rgb)
    def predict(self,path):
        np=self.np
        batch,weights,empty,outline=self.prep(path)
        vectors=self.session.run(['image_embeds'],{'pixel_values':batch})[0]
        vectors/=np.maximum(1e-6,np.linalg.norm(vectors,axis=-1,keepdims=True))
        vector=np.average(vectors,axis=0,weights=weights)
        vector/=max(1e-6,np.linalg.norm(vector))
        sim=self.features@vector
        names=sim[:,:4].mean(axis=1)
        shape=sim[:,4:].mean(axis=1)
        logits=.64*names+.36*shape
        margins=self.gallery@outline
        strongest=np.argsort(-margins)
        if len(strongest)>1:
            j=strongest[0]
            margin=float(margins[j]-margins[strongest[1]])
            if margins[j]>.38 and margin>.09:
                index=self.ids.index(self.examples[j])
                logits[index]+=min(.108,(margins[j]-.37)*.53)*min(1,margin/.12)
        negative=float((self.negatives@vector).max())
        order=np.argsort(-logits)
        top=float(logits[order[0]])
        rel=np.exp((logits-top)*82)
        score=rel/rel.sum()
        weak=bool(empty or top<.205 or top+0.008<negative or score[order[0]]<.19 or score[order[0]]-score[order[1]]<.04)
        self.latest=(top,negative,weak)
        return [(self.ids[j],float(score[j]),('weak ' if weak else '')+self.names[j]) for j in order]

def write_results(dest,rows):
    dest=Path(dest)
    dest.parent.mkdir(parents=True,exist_ok=True)
    fd,path=tempfile.mkstemp(dir=dest.parent,prefix='.ReCivilPhoto-',suffix='.tmp')
    try:
        with os.fdopen(fd,'w',encoding='utf-8',newline='\n') as fp:
            for key,value,name in rows:
                if not math.isfinite(value) or value<0 or value>1:
                    raise ValueError('模型没有返回有效的候选。')
                fp.write(f'{key}\t{value:.9f}\t{name}\n')
            fp.flush()
            os.fsync(fp.fileno())
        os.replace(path,dest)
    finally:
        Path(path).unlink(missing_ok=True)

def pick(language):
    prompt={'en-us':'Choose a photo or screenshot','zh-cn':'选择照片或截图','zh-tw':'選擇照片或螢幕截圖',
            'ja':'写真またはスクリーンショットを選択','ru':'Выберите фото или снимок экрана',
            'es-es':'Elegir foto o captura','fr-fr':'Choisir une photo ou une capture',
            'de':'Foto oder Bildschirmfoto auswählen','it-it':'Seleziona foto o schermata',
            'pt-br':'Selecionar foto ou captura de tela'}.get(language,'Choose a photo or screenshot')
    import ctypes as c
    from ctypes.wintypes import DWORD,WORD,LPCWSTR,LPWSTR
    ptr=c.c_void_p
    class Dialog(c.Structure):
        _fields_=[('size',DWORD),('owner',ptr),('instance',ptr),('filters',LPCWSTR),
                  ('custom',LPWSTR),('customSize',DWORD),('index',DWORD),
                  ('file',LPWSTR),('maxFile',DWORD),('fileTitle',LPWSTR),('maxTitle',DWORD),
                  ('initialDir',LPCWSTR),('title',LPCWSTR),('flags',DWORD),
                  ('offset',WORD),('extension',WORD),('defaultExt',LPCWSTR),
                  ('customData',ptr),('hook',ptr),('template',LPCWSTR),
                  ('reserved',ptr),('reservedWord',DWORD),('flagsEx',DWORD)]
    name=c.create_unicode_buffer(32768)
    dialog=Dialog(size=c.sizeof(Dialog),filters=prompt+'\0*.png;*.jpg;*.jpeg;*.webp;*.bmp;*.tif;*.tiff\0\0',index=1,
                  file=c.cast(name,LPWSTR),maxFile=len(name),
                  title='ReCivil · '+prompt,flags=0x80000|0x1000|0x800|8|4)
    if c.windll.comdlg32.GetOpenFileNameW(c.byref(dialog)):
        return Path(name.value)
    if c.windll.comdlg32.CommDlgExtendedError():
        raise OSError('无法打开文件选择窗口。')
    return None

def alert(text,error=False):
    if sys.platform=='win32':
        import ctypes
        ctypes.windll.user32.MessageBoxW(0,text,'ReCivil · 本机照片识别',0x40000|(0x10 if error else 0x40))
    elif sys.stderr:
        print(text,file=sys.stderr)

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('path',type=Path,nargs='?')
    parser.add_argument('--language',default='en-us')
    parser.add_argument('--output',type=Path)
    parser.add_argument('--quiet',action='store_true')
    args=parser.parse_args()
    try:
        path=args.path or pick(args.language)
        if path is None:return 0
        dest=args.output or HERE.parent/'GameData'/'ReCivil'/'PluginData'/'PhotoResult.txt'
        if path.resolve()==dest.resolve():raise ValueError('请选择照片文件。')
        if not path.is_file():raise ValueError('未找到图片。')
        rows=Matcher().predict(path)
        write_results(dest,rows)
        if sys.stdout:
            for key,score,name in rows[:5]:print(f'{key}\t{score:.7f}\t{name}')
        if not args.quiet and args.output is None and args.path is None:
            hint=('结果不确定，请核对候选。\n' if rows[0][2].startswith('weak ') else '')
            summary='\n'.join(f'{i+1}. {name.removeprefix("weak ")}' for i,(_,_,name) in enumerate(rows[:3]))
            alert(hint+summary+'\n\n请回到 ReCivil 面板选择地点。')
        return 0
    except Exception as exc:
        if args.quiet:
            if sys.stderr:print(str(exc),file=sys.stderr)
        else:
            alert(f'无法完成识别。请确认选中了有效图片，工具旁的 Models 文件夹完整，且结果目录可写。\n\n{str(exc)[:230]}',True)
        return 2

if __name__=='__main__':
    raise SystemExit(main())
