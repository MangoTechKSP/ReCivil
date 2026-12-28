"""Add image-derived context in Beijing. Keep mapped buildings and streets authoritative.

Input: Zhang, Zhao and Long, CMAB, Figshare 27992417 v2 (CC BY 4.0),
Beijing 2023-07-01 extract. See docs/beijing.md for source and licence.
Output: optional, offline Vision layer. No downloads or inference during flight.
"""
from pathlib import Path
import argparse
import gzip
import hashlib
import math
import struct

import mapbox_vector_tile as mvt
import numpy as np
import shapefile
import shapely as shp
from shapely.affinity import translate, scale
from shapely.geometry import shape, box
from pack import out, work, N, ll, request

SUMS = {
    'shp':'6204e8e03b53d244308d227ef61f9a7687139acdcccb20a05d2a1308e82025bc',
    'shx':'c4cf50ad153b1a2e0c3f03a61881d93ea92dabe3109fb23384e688b55abfef57',
    'dbf':'d4e43c89e8aeb9b0120c37be66525177613c526b5d4b640c86ad0a9309496086',
}
SOURCE='https://huggingface.co/datasets/DannHiroaki/China-Building-Footprints-CMAB-Mirror/resolve/main/beijing/processed_beijing20230701_all.'
WIDTH = {'motorway':12, 'trunk':11, 'primary':12, 'secondary':10, 'tertiary':8,
         'minor':6.5, 'service':4, 'track':3, 'path':2, 'rail':4}
WORLD = 2*math.pi*6378137
TILE = WORLD/N
DEST=out.parent/'Vision'

def survey(folder):
    folder.mkdir(parents=True,exist_ok=True)
    for ext,digest in SUMS.items():
        path=folder/('cmab.'+ext)
        if not path.exists():
            raw=request(SOURCE+ext+'?download=true').content
            if hashlib.sha256(raw).hexdigest()!=digest:raise ValueError(path)
            path.write_bytes(raw)
        if hashlib.sha256(path.read_bytes()).hexdigest()!=digest:raise ValueError(path)
    # Read the Web Mercator AABB index once. Only decode individual records in the atlas.
    data=np.memmap(folder/'cmab.shp',mode='r',dtype='u1')
    entries=np.memmap(folder/'cmab.shx',mode='r',dtype='>i4',offset=100).reshape(-1,2)
    bounds=np.array([struct.unpack_from('<4d',data,int(pos)*2+12) for pos in entries[:,0]])
    return shapefile.Reader(str(folder/'cmab')),bounds

def context(x,y,cos):
    raw=mvt.decode(gzip.decompress((out/f'{x}-{y}.rcz').read_bytes()))
    roofs,exclusion=[],[]
    for layer in ('transportation','water','park','landuse','landcover','building'):
        if layer not in raw:continue
        k=cos*TILE/raw[layer]['extent']
        for feature in raw[layer]['features']:
            props=feature['properties']
            kind=props.get('class')
            if layer=='transportation':
                if kind not in WIDTH or props.get('brunnel')=='tunnel':continue
            elif layer not in ['park','water','building'] and kind not in (
                'park','garden','pitch','parking','forest','wood','grass','meadow','cemetery','village_green'):continue
            g=scale(shape(feature['geometry']),k,k,origin=(0,0))
            if layer=='transportation':
                exclusion.append(g.buffer(WIDTH[kind]/2+.85,quad_segs=2))
                continue
            if not g.is_valid:g=g.buffer(0)
            if layer=='building':
                roofs.extend(shp.get_parts(g))
            else:exclusion.append(g)
    return np.array(roofs,dtype=object),np.array(exclusion,dtype=object)

def shift(observed,known):
    # Robust translation from many matching, similarly sized outlines.
    # Large dispersions should never cause a whole tile to be shifted.
    if len(known)<10 or len(observed)<10:return (0.,0.),0
    def candidates(polys):
        rect=shp.bounds(polys)
        dims=rect[:,2:]-rect[:,:2]
        good=(dims.min(axis=1)>9)&(dims.max(axis=1)<105)
        return dims[good],(rect[good,:2]+rect[good,2:])*.5
    a,p=candidates(observed);b,q=candidates(known)
    i,j=shp.STRtree(shp.points(q)).query(shp.points(p),predicate='dwithin',distance=22)
    good=(np.abs(a[i]-b[j])/(a[i]+b[j])).max(axis=1)<.136
    offsets=q[j[good]]-p[i[good]]
    if len(offsets)<12:return (0.,0.),0
    med=np.median(offsets,axis=0)
    close=offsets[np.linalg.norm(offsets-med,axis=1)<6.5]
    if len(close)<10 or len(close)<.32*len(offsets):return (0.,0.),0
    return np.round(np.median(close,axis=0),1),len(close)

def derive(x,y,survey,bounds):
    name=f'{x}-{y}'
    lon,lat=ll(x+.5,y+.5)
    cos=math.cos(math.radians(lat))
    size=TILE*cos
    west=x*TILE-WORLD/2
    south=WORLD/2-(y+1)*TILE
    # Discard partial roofs on the tile seam instead of creating duplicate lots.
    selected=np.flatnonzero((bounds[:,0]>west)&(bounds[:,1]>south)&
                            (bounds[:,2]<west+TILE)&(bounds[:,3]<south+TILE))
    entries=[]
    for index in selected:
        rec=survey.shapeRecord(int(index))
        if len(rec.shape.parts)!=1:continue
        poly=shp.Polygon((np.asarray(rec.shape.points)-[west,south])*cos)
        if not poly.is_valid:poly=poly.buffer(0)
        if poly.geom_type!='Polygon' or not 35<poly.area<4500:continue
        rect=poly.minimum_rotated_rectangle
        if rect.area<.01 or poly.area/rect.area<.45:continue
        # Smooth pixelated outlines but preserve wings and open courtyards.
        poly=rect if poly.area/rect.area>.86 else poly.simplify(1.05)
        if len(poly.exterior.coords)>28:continue
        entries.append((poly,rec.record.Height))
    if not entries:return
    buildings,forbidden=context(x,y,cos)
    geom=np.array([v for v,h in entries],dtype=object)
    delta,controls=shift(geom,buildings)
    geom=np.array([translate(p,*delta) for p in geom],dtype=object)
    valid=shp.within(geom,box(.5,.5,size-.5,size-.5))
    for test,margin in [(buildings,2.5),(forbidden,.75)]:
        if len(test):
            ids,_=shp.STRtree(test).query(geom,predicate='dwithin',distance=margin)
            valid[ids]=False
    candidates=shp.STRtree(geom)
    keep=np.zeros(len(geom),dtype=bool)
    tile=[]
    for i in np.flatnonzero(valid):
        poly=geom[i]
        if keep[candidates.query(poly,predicate='dwithin',distance=.75)].any():continue
        a,b=poly.centroid.coords[0]
        lng,latitude=ll(x+a/size,y+1-b/size)
        # Leave the imperial precinct, its gardens and the square to the authored meshes.
        if 116.379<lng<116.402 and 39.897<latitude<39.926:continue
        height=entries[i][1] or 0
        if not 2.5<height<140:continue
        if 116.354<lng<116.425 and 39.89<latitude<39.948:
            # The model overestimates the height of small tiled residences.
            if poly.area<510:height=min(7,height)
            elif poly.area<950:height=min(11,height)
        keep[i]=True
        tile.append(dict(geometry=poly, properties={'render_height':round(height,1)}))
    if tile:
        raw=mvt.encode({'name':'building','features':tile},default_options={'extents':8192,
                       'quantize_bounds':(0,0,size,size)})
        (DEST/(name+'.vision')).write_bytes(gzip.compress(raw,mtime=0))
    print(name,len(entries),len(tile),'matched',controls,'correction',*delta,flush=True)

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source',type=Path,default=work/'beijing')
    args=parser.parse_args()
    inputs=survey(args.source)
    DEST.mkdir(parents=True,exist_ok=True)
    for x in range(13488,13494):
        for y in range(6202,6210):
            if (out/f'{x}-{y}.rcz').exists():derive(x,y,*inputs)
