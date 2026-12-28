"""Classify 8-bit RGB or RGB+NIR orthoimagery into ReCivil's south-origin surface mask.

Read local files with --source file.tif [file2.tif ...] or use --naip for
the public USDA National Agriculture Imagery Program COGs via Microsoft's
Planetary Computer. The game package only stores derived classes.
"""
import argparse
import concurrent.futures
import contextlib
import gzip
import math
import os
import time
from pathlib import Path
import certifi
import cv2
import mapbox_vector_tile as mvt
import numpy as np
import rasterio
from rasterio.enums import ColorInterp
from rasterio.windows import Window, from_bounds
from rasterio.warp import transform_bounds, reproject, Resampling
from rasterio.transform import Affine
from pack import ll, xy, request, out, work

os.environ.setdefault('CURL_CA_BUNDLE', certifi.where())
cv2.setNumThreads(1)
dest = out.parent / 'Ortho'
stage = work / 'ortho'
mpc = 'https://planetarycomputer.microsoft.com/api/'
size = 1024
# The final mask is one byte per pixel at z14.
def region(lat, lon, radius):
    x, y = map(int, xy(lon, lat))
    w, n = ll(x-radius, y-radius)
    e, s = ll(x+radius+1, y+radius+1)
    if not (-180 <= w < e <= 180 and -85 < s < n < 85):
        raise ValueError('Choose a region strictly within the Mercator bounds')
    return (w,s,e,n),[(i,j) for i in range(x-radius,x+radius+1) for j in range(y-radius,y+radius+1)]

def items(bounds,year):
    params=dict(collections='naip',bbox=','.join(map(str,bounds)),limit=100)
    if year:params['datetime']=str(year)+'-01-01/'+str(year)+'-12-31'
    # The last fields can include both capture and processing dates. Select
    # the most recent acquisition per state, quarter quadrangle and UTM zone.
    meta=request(mpc+'stac/v1/search',**params).json()
    latest={}
    for entry in sorted(meta['features'],key=lambda v:v['properties']['datetime'],reverse=True):
        key='_'.join(entry['id'].split('_')[:5])
        latest.setdefault(key,entry)
    if not latest:raise ValueError('No NAIP coverage')
    return list(latest.values())

def fetch(job):
    entry,bounds=job
    href=entry['assets']['image']['href']
    if not href.startswith('https://') or '.blob.core.windows.net/naip/' not in href:
        raise ValueError('Unexpected NAIP asset')
    key=entry['id']
    if not all(ch.isalnum() or ch in '_-.' for ch in key):
        raise ValueError('Unexpected NAIP id')
    path=stage/(key+'_'+'_'.join(f'{v:.5f}' for v in bounds)+'.npz')
    if path.exists():return path
    for attempt in range(3):
        try:
            signed=request(mpc+'sas/v1/sign',href=href).json()['href']
            gsd=float(entry['properties']['gsd'])
            options={'OVERVIEW_LEVEL':'1' if gsd<=.31 else '0'} if gsd<=0.65 else {}
            with rasterio.Env(GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR',GDAL_HTTP_TIMEOUT='35',
                               GDAL_HTTP_MAX_RETRY='2',GDAL_HTTP_RETRY_DELAY='1',GDAL_HTTP_MULTIRANGE='YES',
                               CPL_VSIL_CURL_CHUNK_SIZE='262144'):
                with rasterio.open('/vsicurl/'+signed,**options) as ds:
                    w,s,e,n=transform_bounds('EPSG:4326',ds.crs,*bounds)
                    sub=from_bounds(w,s,e,n,transform=ds.transform)
                    x0=max(0,math.floor(sub.col_off)-4);x1=min(ds.width,math.ceil(sub.col_off+sub.width)+4)
                    y0=max(0,math.floor(sub.row_off)-4);y1=min(ds.height,math.ceil(sub.row_off+sub.height)+4)
                    if x1<=x0 or y1<=y0:return None
                    window=Window(x0,y0,x1-x0,y1-y0)
                    raw=ds.read([1,2,3,4],window=window)
                    profile=np.asarray(tuple(ds.window_transform(window))[:6])
                    crs=ds.crs.to_string()
            with path.with_suffix('.tmp').open('wb') as stream:
                np.savez(stream,raw=raw,profile=profile,crs=crs)
            path.with_suffix('.tmp').replace(path)
            print('NAIP',key,raw.shape,'m/px',round(float(profile[0]),3),flush=True)
            return path
        except Exception as exc:
            # Do not print a signed URL on error.
            if attempt==2:raise RuntimeError('Unable to read NAIP '+key+' ('+type(exc).__name__+')') from None
            time.sleep(1+attempt)
    return None

def sources(args,bounds):
    if args.source:return [Path(p) for p in args.source]
    stage.mkdir(exist_ok=True,parents=True)
    with concurrent.futures.ThreadPoolExecutor(4) as pool:
        return [p for p in pool.map(fetch,[(entry,bounds) for entry in items(bounds,args.year)]) if p]

def dataset(stack,path):
    if path.suffix=='.npz':
        with np.load(path,allow_pickle=False) as src:
            data=src['raw']
            mem=stack.enter_context(rasterio.io.MemoryFile())
            with mem.open(driver='GTiff',width=data.shape[2],height=data.shape[1],count=4,
                          transform=Affine(*src['profile']),crs=str(src['crs']),dtype='uint8') as dst:
                dst.colorinterp=(ColorInterp.red,ColorInterp.green,ColorInterp.blue,ColorInterp.undefined)
                dst.write(data)
        return stack.enter_context(mem.open())
    ds=stack.enter_context(rasterio.open(path))
    if ds.count<3 or not ds.crs or any(v!='uint8' for v in ds.dtypes[:4]):
        raise ValueError('An 8-bit RGB or RGB + NIR georeferenced raster is required')
    return ds

def target(x,y):
    res=2*math.pi*6378137/(16384*size)
    return Affine(res,0,(x-8192)*size*res,0,-res,(8192-y)*size*res)

def mosaic(x,y,sources):
    # Reproject small destination windows, including for multi-gigabyte local TIFFs.
    image=np.zeros((4,size,size),np.uint8)
    remaining=np.ones((size,size),bool)
    for ds in sources:
        bands=4 if ds.count>=4 and ds.colorinterp[3]!=ColorInterp.alpha else 3
        tmp=np.zeros((bands,size,size),np.uint8)
        reproject(rasterio.band(ds,list(range(1,bands+1))),tmp,
                  dst_transform=target(x,y),dst_crs='EPSG:3857',
                  dst_nodata=0,resampling=Resampling.bilinear)
        active=remaining & np.any(tmp[:3]>0,axis=0)
        image[:bands,active]=tmp[:,active]
        remaining[active]=False
        if not remaining.any():break
    return image

def components(mask,minimum,min_span=0):
    _,idx,stats,_=cv2.connectedComponentsWithStats(mask.astype(np.uint8),connectivity=8)
    keep=(stats[:,4]>=minimum) & (np.maximum(stats[:,2],stats[:,3])>=min_span)
    keep[0]=False
    return keep[idx]

def classify(image):
    r,g,b,n=image.astype(np.float32)
    val=(r+g*2+b)*.25
    mean=cv2.blur(val,(5,5))
    sigma=np.sqrt(np.maximum(0,cv2.blur(val*val,(5,5))-mean*mean))
    ndvi=(n-r)/(n+r+1)
    # Near infrared discriminates live vegetation from green roofs and paint.
    # In RGB-only areas, demand a positive excess of green over both channels.
    # Some flights have a compressed NIR range. Require corroborating visible
    # colour before accepting the weaker signal.
    green=(g-r>6)&(g-b>8)
    veg=np.where(n>0,((ndvi>.22)|((ndvi>.15)&green))&(n>g*1.12)&(g>=.96*r)&(g>b*.91),
                      (g-r>8)&(g-b>7)&(2*g-r-b>24)) & (g>37)
    veg=components(veg,5)
    bright=(val>=82)&((g-b>=14)|((g-r>13)&(g-b>=5)))
    # A uniform lawn remains grass even at the edge of a sunlit footpath.
    smooth=veg & bright & (sigma<10)
    grass=components(smooth,24)
    grass=veg & bright & (cv2.dilate(grass.astype(np.uint8),np.ones((3,3),np.uint8))!=0)
    woody=veg & ~grass & ((val<90)|(sigma>11)) & ((n==0)|(ndvi>.26)|((ndvi>.18)&green))
    canopy=components(woody,5)
    # Broad, connected, neutral, low-NDVI patches suggest pavement. They are
    # only a scatter exclusion, never converted to a drivable surface directly.
    saturation=(np.max(image[:3],axis=0)-np.min(image[:3],axis=0))/(val+1)
    paved=((n==0)|((ndvi>-.18)&(ndvi<.105))) & (val>=65) & (val<=212) & (saturation<.19) & (sigma<33)
    closed=cv2.morphologyEx(paved.astype(np.uint8),cv2.MORPH_CLOSE,np.ones((3,3),np.uint8))
    paved=components((closed!=0)&~veg&(val>45)&(val<222),60,20)
    result=np.zeros(val.shape,np.uint8)
    result[canopy]=1
    result[paved]=2
    result[grass]=3
    return result

def write_product(path,raw):
    tmp=path.with_suffix(path.suffix+'.tmp')
    tmp.write_bytes(gzip.compress(raw,compresslevel=6,mtime=0))
    tmp.replace(path)

def linework(x,y):
    """Read trusted geometry from the bundled tiles, in north-origin pixels."""
    roads=np.zeros((size,size),np.uint8)
    blocked=np.zeros_like(roads)
    starts=[]
    for path in [out/f'{x}-{y}.rcz',out.parent/'Vision'/f'{x}-{y}.vision']:
        if not path.exists():continue
        layers=mvt.decode(gzip.decompress(path.read_bytes()),default_options={'y_coord_down':True})
        for name,layer in layers.items():
            if name not in ('transportation','water','building'):continue
            scale=size/layer['extent']
            for feature in layer['features']:
                geometry=feature['geometry']
                kind=geometry['type']
                props=feature['properties']
                coords=geometry['coordinates']
                if kind in ('MultiPolygon','Polygon'):
                    for polygon in ([coords] if kind=='Polygon' else coords):
                        rings=[np.floor(np.asarray(r)*scale).astype(np.int32) for r in polygon]
                        if rings:cv2.fillPoly(blocked,rings,1)
                if name!='transportation' or kind not in ('LineString','MultiLineString'):continue
                cls=props.get('class')
                for line in ([coords] if kind=='LineString' else coords):
                    points=np.asarray(line,np.float32)*scale
                    cv2.polylines(roads,[np.floor(points).astype(np.int32)],False,1,1)
                    if cls not in ('service','path','minor') or props.get('brunnel') or props.get('subclass')=='steps':
                        continue
                    if props.get('layer',0)!=0 or props.get('access') in ('no','private'):continue
                    for p in [points,points[::-1]]:
                        if np.any((p[0]<6)|(p[0]>size-6)):continue
                        for q in p[1:]:
                            v=p[0]-q
                            length=np.linalg.norm(v)
                            if length>=3:
                                starts.append((p[0],v/length,cls))
                                break
    return roads,blocked,starts

def infer_lanes(x,y,labels):
    """Connect aligned, independently mapped ends only across narrow paved gaps."""
    roads,blocked,starts=linework(x,y)
    if not starts:return []
    distance=cv2.distanceTransform(1-roads,cv2.DIST_L2,5)
    pos=np.asarray([s[0] for s in starts])
    direction=np.asarray([s[1] for s in starts])
    features=[]
    # A small spatial index keeps candidate checks local even in dense cities.
    bins={}
    for i,pt in enumerate(pos):
        bins.setdefault(tuple((pt//64).astype(int)),[]).append(i)
    for i,(a,v,cls) in enumerate(starts):
        bx,by=(a//64).astype(int)
        for dx in range(bx-1,bx+2):
            for dy in range(by-1,by+2):
                for j in bins.get((dx,dy),()):
                    if j<=i or starts[j][2]!=cls:continue
                    b=pos[j]
                    delta=b-a
                    length=np.linalg.norm(delta)
                    if not 8<length<64 or delta@v<length*.94 or delta@direction[j]>-length*.94:continue
                    normal=np.array([-delta[1],delta[0]])/length
                    samples=np.linspace(a,b,int(length)+1)
                    cross=samples[:,None,:]+np.arange(-4,5)[None,:,None]*normal
                    xx,yy=np.floor(cross).astype(int).transpose(2,0,1)
                    if np.any(distance[yy[3:-3,4],xx[3:-3,4]]<1.8):continue
                    if np.any(blocked[yy[:,3:6],xx[:,3:6]]):continue
                    strip=labels[yy,xx]
                    if np.any((strip[:,4]==1)|(strip[:,4]==3)):continue
                    if np.mean(strip[:,4]==2)<.90 or np.mean(strip[:,3:6]==2)<.70:continue
                    if np.mean(strip[:,[0,-1]]==2)>.48:continue
                    coords=np.rint(np.stack([a,b])*16).astype(int).tolist()
                    features.append(dict(geometry=dict(type='LineString',coordinates=coords),
                                         properties={'class':'path' if cls=='path' else 'service'}))
                    cv2.line(blocked,tuple(a.astype(int)),tuple(b.astype(int)),1,3)
    return features

def publish_lanes(x,y,labels):
    features=infer_lanes(x,y,labels)
    if not features:return
    raw=mvt.encode(dict(name='transportation',features=features),
                   default_options={'extents':size*16,'y_coord_down':True})
    write_product(dest/f'{x}-{y}.lanes',raw)
    print(x,y,'short paved gaps',len(features),flush=True)

def build(tiles,inputs,lanes=False):
    dest.mkdir(exist_ok=True,parents=True)
    with contextlib.ExitStack() as stack:
        sources=[dataset(stack,path) for path in inputs]
        for x,y in tiles:
            image=mosaic(x,y,sources)
            if not np.any(image):
                print('No coverage',x,y)
                continue
            result=classify(image)
            # EPSG:3857 uses north-up rasters. ReCivil's row zero is at the south.
            write_product(dest/f'{x}-{y}.ort',result[::-1].tobytes())
            if lanes:publish_lanes(x,y,result)
            print(x,y,'unknown / canopy / paved / grass %',
                  np.round(np.bincount(result.ravel(),minlength=4)*100/result.size,2),flush=True)

def cli():
    parser=argparse.ArgumentParser(description=__doc__)
    group=parser.add_mutually_exclusive_group(required=True)
    group.add_argument('--source',nargs='+',metavar='GEOTIFF',help='local georeferenced 8-bit RGB/RGB-NIR GeoTIFFs, in priority order')
    group.add_argument('--naip',action='store_true',help='obtain public USDA aerial imagery from Planetary Computer')
    parser.add_argument('--year',type=int,help='optional NAIP capture year')
    parser.add_argument('--center',nargs=2,type=float,metavar=('LAT','LON'),default=(37.33486,-122.00901))
    parser.add_argument('--radius',type=int,choices=range(4),default=1)
    parser.add_argument('--stage',action='store_true')
    parser.add_argument('--lanes',action='store_true',help='infer short gaps between mapped paths using the local Atlas')
    return parser.parse_args()
if __name__=='__main__':
    args=cli()
    bounds,tiles=region(*args.center,args.radius)
    inputs=sources(args,bounds)
    if not args.stage:build(tiles,inputs,args.lanes)

