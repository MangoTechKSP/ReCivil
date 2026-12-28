"""Fuse Microsoft Global ML Building Footprints with the offline street tiles.
Keep the derivative MVTs separate. Entries are roofs absent from the local street map."""
import csv,requests,gzip,math,sys,collections,json,concurrent.futures,os
from pack import out,work,xy,request,mvt,shape,box,transform
from shapely.strtree import STRtree
from shapely.geometry import Polygon
import shapely
dest=out.parent/'Vision'
dest.mkdir(exist_ok=True)
folder=work/'building-ml'
folder.mkdir(exist_ok=True)
index=work/'dataset-links.csv'
if not index.exists():index.write_bytes(request('https://bfppub.blob.core.windows.net/%24web/2026-11-12/dataset-links.csv').content)
groups=collections.defaultdict(set)
for p in out.glob('*.rcz'):
    x,y=map(int,p.stem.split('-'))
    groups[''.join(str((x>>i&1)+2*(y>>i&1)) for i in range(13,4,-1))].add((x,y))
def process(row):
    k=row['QuadKey']
    f=folder/(row['Location']+'-'+k+'.gz')
    if not f.exists():
        with requests.get(row['Url'],stream=True,timeout=(10,70)) as r:
            r.raise_for_status()
            with f.with_suffix('.part').open('wb') as dst:
                for data in r.iter_content(512*1024):dst.write(data)
        f.with_suffix('.part').replace(f)
    parts=collections.defaultdict(list)
    with gzip.open(f) as lines:
        for line in lines:
            try:
                pair=line.split(b'[[[',1)[1].split(b']',1)[0]
                lon,lat=map(float,pair.split(b','))
                i,j=xy(lon,lat)
            except Exception:continue
            x,y=int(i),int(j)
            if (x,y) not in groups[k]:continue
            obj=json.loads(line)
            if obj['geometry']['type']!='Polygon':continue
            props=obj['properties']
            if 0<(props.get('confidence') or -1)<.81:continue
            def proj(a,b):
                u,v=xy(a,b)
                return (u-x)*4096,(v-y)*4096
            b=Polygon([proj(*pair) for pair in obj['geometry']['coordinates'][0]])
            if not b.is_valid or not box(1,1,4095,4095).contains(b):continue
            size=b.area*(2443*math.cos(math.radians(lat))/4096)**2
            if not (38<size<2800):continue
            h=props.get('height') or 0
            parts[x,y].append((b,h if 2.7<h<150 else 0))
    count=0
    for (x,y),arr in parts.items():
        name=str(x)+'-'+str(y)
        d=mvt.decode(gzip.decompress((out/(name+'.rcz')).read_bytes()),default_options={'y_coord_down':True})
        obstacles=[]
        for key in ('building','transportation','water'):
            layer=d.get(key)
            if not layer:continue
            scale=4096/layer['extent']
            for item in layer['features']:
                a=shape(item['geometry'])
                if a.is_empty:continue
                if scale!=1:a=shapely.affinity.scale(a,xfact=scale,yfact=scale,origin=(0,0))
                if key=='transportation':a=a.buffer(4)
                obstacles.append(a)
        index=STRtree(obstacles)
        additions=[]
        for b,h in arr:
            if len(index.query(b.buffer(3),predicate='intersects')):continue
            additions.append(dict(geometry=b,properties={'render_height':h,'image':True}))
        if not additions:continue
        payload=mvt.encode({'name':'building','features':additions},default_options={'extents':4096,'y_coord_down':True})
        (dest/(name+'.vision')).write_bytes(gzip.compress(payload,mtime=0))
        count+=len(additions)
    print(row['Location'],k,'new footprints',count,'tiles',len(parts),flush=True)
def selected(r):
    if r['QuadKey'] not in groups or not r['Size'].endswith('MB'):return False
    if sys.argv[1:]:return r['Location'] in sys.argv[1:]
    return float(r['Size'][:-2])<42 and r['Location'] not in ['Indonesia','Malaysia']
with concurrent.futures.ThreadPoolExecutor(4) as pool:
    for f in concurrent.futures.as_completed([pool.submit(process,r) for r in csv.DictReader(index.open()) if selected(r)]):
        try:f.result()
        except Exception as ex:print('Failed',ex,flush=True)
