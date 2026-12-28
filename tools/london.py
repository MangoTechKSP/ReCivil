"""Build a 2 m AGL surface from the UK's 2022 Composite LiDAR. Keep it separate from OSM."""
import concurrent.futures, gzip, io, zipfile, math
from pack import work,out,xy,ll,places,request
import numpy as np
import rasterio
from rasterio.io import MemoryFile
from pyproj import Transformer

def fetch(pair):
    product,ref=pair
    uri=f'https://environment.data.gov.uk/tiles/collections/survey/lidar_composite_{product}/2022/2/{ref}'
    p=work/f'{product}-{ref}.zip'
    if not p.exists():
        r=request(uri)
        z=zipfile.ZipFile(io.BytesIO(r.content))
        assert z.testzip() is None
        p.write_bytes(r.content)
        print(product,ref,len(r.content),flush=True)
    return p

def read(path):
    with zipfile.ZipFile(path) as z:
        tifs=[n for n in z.namelist() if n.lower().endswith('.tif')]
        assert len(tifs)==1
        with MemoryFile(z.read(tifs[0])) as src,src.open() as ds:
            assert ds.width==ds.height==2500 and ds.crs.to_epsg()==27700
            return ds.read(1).astype('float32'),ds.transform

if __name__=='__main__':
    work.mkdir(exist_ok=True)
    refs=['TQ3080','TQ2580','TQ3075','TQ2575']
    with concurrent.futures.ThreadPoolExecutor(3) as pool:
        for task in [pool.submit(fetch,(kind,ref)) for ref in refs for kind in ['dtm','last_return_dsm']]:
            try: task.result()
            except Exception as e: print(e)
    mosaic=np.zeros((5000,5000),dtype=np.float32)
    for ref in refs:
        if not all((work/f'{kind}-{ref}.zip').exists() for kind in ['dtm','last_return_dsm']):
            print('No matched pair for',ref)
            continue
        surface,t=read(fetch(('last_return_dsm',ref)))
        ground,u=read(fetch(('dtm',ref)))
        assert t==u
        i,j=round((185000-t.f)/2),round((t.c-525000)/2)
        delta=surface-ground
        delta[~np.isfinite(delta)|(delta<1)|(delta>355)]=0
        mosaic[i:i+2500,j:j+2500]=delta
    project=Transformer.from_crs(4326,27700,always_xy=True)
    tiles=set()
    for city in ('Westminster','London'):
        lat,lon,_=places[city]
        a,b=map(int,xy(lon,lat))
        tiles.update((a+i,b+j) for i in range(-1,2) for j in range(-1,2))
    folder=out.parent/'LiDAR'
    folder.mkdir(exist_ok=True)
    for x,y in tiles:
        n=768
        lon=(x+(np.arange(n)+.5)/n)/16384*360-180
        lat=np.degrees(np.arctan(np.sinh(math.pi*(1-2*(y+1-(np.arange(n)+.5)/n)/16384))))
        east,north=project.transform(*np.meshgrid(lon,lat))
        ii,jj=((185000-north)/2).astype('i4'),((east-525000)/2).astype('i4')
        ok=(ii>=0)&(ii<5000)&(jj>=0)&(jj<5000)
        h=np.zeros_like(ii,dtype='uint8')
        h[ok]=np.rint(np.clip(mosaic[ii[ok],jj[ok]],0,254))
        if h.any():
            (folder/f'{x}-{y}.agl').write_bytes(gzip.compress(h.tobytes(),compresslevel=5,mtime=0))
            print(x,y,np.count_nonzero(h),h.max())
