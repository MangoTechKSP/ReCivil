"""Extract the original ESA land classes via HTTP COG windows for each offline z14 tile."""
import os, gzip, concurrent.futures, certifi
from pack import out, work, ll, N
import rasterio, numpy as np
from rasterio.windows import Window
from collections import defaultdict
os.environ['CURL_CA_BUNDLE']=certifi.where()
dest=out.parent/'Cover'
dest.mkdir(exist_ok=True)
jobs=defaultdict(list)
tiles={}
for p in out.glob('*.rcz'):
    path=dest/(p.stem+'.wc')
    if path.exists():continue
    x,y=map(int,p.stem.split('-'))
    u=(np.arange(256)+.5)/256
    lon=(x+u)*360/N-180
    lat=np.degrees(np.arctan(np.sinh(np.pi*(1-2*(y+1-u)/N))))
    west=np.floor(lon/3).astype(int)*3
    south=np.floor(lat/3).astype(int)*3
    tiles[path]=np.zeros((256,256),dtype=np.uint8)
    for w in np.unique(west):
        for s in np.unique(south):
            a=np.where(west==w)[0]
            b=np.where(south==s)[0]
            cx=np.floor((lon[a]-w)*12000).astype(int)
            cy=np.floor((s+3-lat[b])*12000).astype(int)
            jobs[w,s].append((path,a,b,cx,cy))

def fetch(key):
    w,s=key
    tag=f'{"N" if s>=0 else "S"}{abs(s):02d}{"E" if w>=0 else "W"}{abs(w):03d}'
    url=f'https://esa-worldcover.s3.eu-central-1.amazonaws.com/v200/2021/map/ESA_WorldCover_10m_2021_v200_{tag}_Map.tif'
    with rasterio.Env(GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR',GDAL_HTTP_TIMEOUT='22',GDAL_HTTP_MAX_RETRY='2'):
        with rasterio.open('/vsicurl/'+url) as ds:
            assert ds.width==36000 and ds.height==36000 and ds.crs.to_epsg()==4326
            for path,a,b,cx,cy in jobs[key]:
                lo,top=cx.min(),cy.min()
                data=ds.read(1,window=Window(lo,top,cx.max()-lo+1,cy.max()-top+1))
                tiles[path][np.ix_(b,a)]=data[np.ix_(cy-top,cx-lo)]
    print(tag,len(jobs[key]),flush=True)

with concurrent.futures.ThreadPoolExecutor(6) as pool:
    for f in concurrent.futures.as_completed([pool.submit(fetch,k) for k in jobs]):
        try:f.result()
        except Exception as ex:print('Failed:',ex,flush=True)
for path,tile in tiles.items():
    if tile.min()==0:print('Incomplete',path.name)
    else:path.write_bytes(gzip.compress(tile.tobytes(),mtime=0))
print('WorldCover:',len(list(dest.glob('*.wc'))),flush=True)
