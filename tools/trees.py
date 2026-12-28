"""Point archives in municipal source coordinates. Tree height zero indicates unknown."""
import struct,gzip,math,json,concurrent.futures
from collections import defaultdict
from pack import request,xy,ll,work,out,places
dest=out.parent/'Trees'
dest.mkdir(exist_ok=True)

def paris():
    url='https://opendata.paris.fr/api/explore/v2.1/catalog/datasets/les-arbres/exports/json'
    rows=request(url,select='genre,geo_point_2d,hauteurenm',where="within_distance(geo_point_2d, geom'POINT(2.29449 48.85826)', 4400m)").json()
    for row in rows:
        p=row['geo_point_2d']
        if p:yield p['lon'],p['lat'],row.get('genre'),row.get('hauteurenm')
def nyc():
    url='https://data.cityofnewyork.us/resource/uvpi-gqnh.json'
    q={'$select':'latitude,longitude,spc_latin,tree_dbh', '$where':"status='Alive' AND latitude between '40.66' and '40.795' AND longitude between '-74.059' and '-73.925'",'$limit':35000,'$order':'tree_id'}
    for i in range(6):
        q['$offset']=i*35000
        rows=request(url,**q).json()
        for row in rows:
            yield float(row['longitude']),float(row['latitude']),row.get('spc_latin'),0
        if len(rows)<35000:break
def dc():
    url='https://maps2.dcgis.dc.gov/dcgis/rest/services/DCGIS_DATA/Urban_Tree_Canopy/MapServer/23/query'
    lat,lon,_=places['Washington']
    x,y=map(int,xy(lon,lat))
    w,n=ll(x-1,y-1)
    e,s=ll(x+2,y+2)
    for i in range(60):
        batch=request(url,f='json',where='RETIREDDT IS NULL',geometry=f'{w},{s},{e},{n}',geometryType='esriGeometryEnvelope',inSR=4326,outSR=4326,spatialRel='esriSpatialRelIntersects',outFields='GENUS_NAME,CONDITION,OBJECTID',resultOffset=i*1000,resultRecordCount=1000,orderByFields='OBJECTID').json()
        if 'error' in batch:raise ValueError(batch['error'])
        rows=batch['features']
        for row in rows:
            props=row['attributes']
            p=row.get('geometry')
            if not p or (props.get('CONDITION') or '').lower() in ['dead','stump','vacant']:continue
            yield p['x'],p['y'],props.get('GENUS_NAME'),0
        if not batch.get('exceededTransferLimit') or len(rows)==0:break
def build(provider):
    cache=work/('trees-'+provider.__name__+'.json.gz')
    if not cache.exists():
        records=list(provider())
        assert len(records)>100
        cache.write_bytes(gzip.compress(json.dumps(records).encode()))
    result=defaultdict(dict)
    for lon,lat,g,h in json.loads(gzip.decompress(cache.read_bytes())):
        x,y=xy(lon,lat)
        tile=f'{int(x)}-{int(y)}'
        if not (out/(tile+'.rcz')).exists():continue
        genus=(g or 'unknown').lower().split()
        genus=genus[0] if genus else ''
        typ=1 if genus in 'pinus picea cupressus cedrus abies thuja sequoia tsuga metasequoia pseudotsuga juniperus taxus chamaecyparis'.split() else 2 if genus in 'phoenix washingtonia butia trachycarpus chamaerops'.split() else 0
        point=(int(x%1*65536),65535-int(y%1*65536))
        result[tile][point]=(typ,round(h*5) if h and 2<=h<=43 else 0)
    for name,group in result.items():
        data=b''.join(struct.pack('<HHBB',x,y,k,h) for (x,y),(k,h) in sorted(group.items()))
        (dest/(name+'.pts')).write_bytes(gzip.compress(data,mtime=0))
    print(provider.__name__,len(result),sum(len(a) for a in result.values()),flush=True)
with concurrent.futures.ThreadPoolExecutor(3) as pool:
    for f in concurrent.futures.as_completed([pool.submit(build,fn) for fn in [paris,nyc,dc]]):
        f.result()
