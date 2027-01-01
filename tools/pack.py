"""Build redistributable local z14 extracts. The plug-in also reads unmodified live tiles."""
import argparse, concurrent.futures, gzip, math, pathlib, time
import mapbox_vector_tile as mvt
from mapbox_vector_tile.Mapbox.vector_tile_pb2 import tile
from shapely.geometry import shape, box
from shapely.ops import transform
import requests
from requests.adapters import HTTPAdapter
from urllib3.util.retry import Retry

root = pathlib.Path(__file__).resolve().parents[1]
out = root / 'GameData/ReCivil/PluginData/Atlas'
work = root / '.work'
places = {
    'Brooklyn':(40.685493,-73.977743,1), 'EastRiver':(40.7061,-73.9969,1),
    'BeijingNorth':(39.9518,116.393,1),
    'BeijingNest':(39.9929,116.3965,1), 'Wembley':(51.556,-.2795,1),
    'Allianz':(48.2188,11.6247,1), 'Bernabeu':(40.4531,-3.6883,1),
    'Maracana':(-22.9122,-43.2302,1), 'FNB':(-26.2348,27.9825,1),
    'CapeStadium':(-33.9035,18.4112,1), 'JapanStadium':(35.6781,139.7145,1),
    'Sail':(25.1412,55.1853,1), 'DubaiFrame':(25.2355,55.3004,1),
    'Skytree':(35.7101,139.8107,1), 'Chicago':(41.8789,-87.6359,1),
    'Hancock':(41.8988,-87.623,1), 'Lotte':(37.5126,127.1025,1),
    'SanFrancisco':(37.7952,-122.4028,1), 'Osaka':(34.7053,135.4902,1),
    'Merdeka':(3.1418,101.7006,1), 'Melbourne':(-37.8216,144.9645,1),
    'StLouis':(38.6247,-90.1848,1), 'Eye':(51.5033,-.1195,1),
    'Auckland':(-36.8485,174.7622,1), 'Louvre':(48.8606,2.3358,1),
    'Brussels':(50.895,4.3415,1), 'Berlin':(52.5208,13.4094,1),
    'Bund':(31.2347,121.489,2), 'Seoul':(37.5665,126.978,1),
    'Madrid':(40.4168,-3.7038,1), 'Munich':(48.1374,11.5755,1),
    'LosAngeles':(34.0506,-118.255,1), 'SaoPaulo':(-23.55,-46.633,1),
    'Bangkok':(13.746,100.534,1), 'Wuhan':(30.546,114.3,1),
    'Chongqing':(29.56,106.577,1), 'Chengdu':(30.657,104.065,1),
    'Nanjing':(32.045,118.786,1), 'Hangzhou':(30.249,120.21,1),
    'Cupertino': (37.33486,-122.009,1),
    'Cape': (28.53207, -80.66051, 1), 'VAB': (28.585, -80.651, 1),
    'Midtown': (40.74844, -73.98566, 1), 'Downtown': (40.71274, -74.01337, 1),
    'Shanghai': (31.236, 121.50, 1), 'Paris': (48.85826, 2.29449, 1),
    'Dubai': (25.1972, 55.2744, 1), 'Tokyo': (35.65858, 139.74543, 1),
    'Wenchang': (19.614, 110.951, 1), 'Beijing': (39.909, 116.397, 1),
    'HongKong': (22.285, 114.157, 1), 'London': (51.505, -0.088, 1),
    'Westminster': (51.5007,-0.1246,1), 'Giza': (29.975,31.133,1),
    'Washington': (38.895,-77.0365,1), 'KualaLumpur': (3.1579,101.711,1),
    'Toronto':(43.6426,-79.387,1), 'Taipei':(25.034,121.5645,1),
    'Seattle':(47.6205,-122.3493,1), 'Guangzhou':(23.1065,113.3245,1),
    'Shenzhen':(22.536,114.051,1), 'Singapore':(1.283,103.86,1),
    'Sydney':(-33.857,151.215,1), 'Rome':(41.8902,12.4922,1),
    'Agra':(27.1751,78.0421,1), 'Moscow':(55.752,37.623,1)
}
N = 16384
def xy(lon, lat):
    return (lon+180)/360*N, (1-math.asinh(math.tan(math.radians(lat)))/math.pi)/2*N
def ll(x,y):
    return x/N*360-180, math.degrees(math.atan(math.sinh(math.pi*(1-2*y/N))))
def request(url, **params):
    with requests.Session() as s:
        s.headers.update({'User-Agent':'ReCivil-KSP/0.1 (city scenery data builder)'})
        s.mount('https://',HTTPAdapter(max_retries=Retry(total=3,backoff_factor=1,status_forcelist=[429,500,502,503,504])))
        r = s.get(url,params=params,timeout=55)
        r.raise_for_status()
        return r
def city(x,y):
    w,n = ll(x,y)
    e,s = ll(x+1,y+1)
    path = work / f'nyc-{x}-{y}.json.gz'
    if not path.exists():
        r = request('https://data.cityofnewyork.us/resource/5zhs-2jue.geojson', **{
            '$where':f'intersects(the_geom, \'POLYGON (({w} {s},{e} {s},{e} {n},{w} {n},{w} {s}))\')',
            '$select':'the_geom,height_roof,construction_year,doitt_id,last_status_type',
            '$limit':50000, '$order':'doitt_id'})
        path.write_bytes(gzip.compress(r.content))
    import json
    rows = json.loads(gzip.decompress(path.read_bytes()))['features']
    assert 0 < len(rows) < 50000
    features = []
    measured = 0
    def project(a,b,z=None):
        i,j = xy(a,b)
        return (i-x)*16384,(j-y)*16384
    for f in rows:
        p = f['properties']
        if not f['geometry'] or 'demoli' in (p.get('last_status_type') or '').lower(): continue
        obj = shape(f['geometry'])
        if not obj.is_valid: obj = obj.buffer(0)
        obj = obj.intersection(box(w,s,e,n))
        if obj.is_empty or obj.area < 1e-10 or obj.geom_type not in ('MultiPolygon','Polygon'): continue
        height = round(float(p.get('height_roof') or 0)*0.3048, 2)
        if height > 0: measured += 1
        features.append(dict(geometry=transform(project,obj), id=int(p['doitt_id']),
            properties=dict(render_height=height,year=int(p.get('construction_year') or 0),survey=True)))
    data = mvt.encode({'name':'building','features':features},default_options={'extents':16384,'y_coord_down':True})
    print(f'NYC {x}/{y}: {len(features)} footprints, {measured} with roof height',flush=True)
    return tile.FromString(data).layers[0]
def build(job):
    x,y,nyc = job
    p = work / f'{x}-{y}.pbf'
    if not p.exists():
        r = request(template.format(z=14,x=x,y=y))
        p.write_bytes(r.content)
        time.sleep(.12)
    raw = tile.FromString(p.read_bytes())
    result = tile()
    for layer in raw.layers:
        if layer.name in ['transportation','landcover','landuse','water','park'] or (not nyc and layer.name=='building'):
            result.layers.add().CopyFrom(layer)
    if nyc: result.layers.add().CopyFrom(city(x,y))
    (out/f'{x}-{y}.rcz').write_bytes(gzip.compress(result.SerializeToString(),mtime=0))
if __name__ == '__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--center',nargs=2,type=float,metavar=('LAT','LON'))
    ap.add_argument('--radius',type=int,default=1)
    ap.add_argument('--missing',action='store_true')
    a=ap.parse_args()
    out.mkdir(parents=True, exist_ok=True)
    work.mkdir(exist_ok=True)
    template = request('https://tiles.openfreemap.org/planet').json()['tiles'][0]
    jobs=set()
    for lat,lon,r in ([(*a.center,a.radius)] if a.center else places.values()):
        x,y = map(int,xy(lon,lat))
        jobs.update((i,j, (i,j) in [(4825,6156),(4824,6156),(4824,6161),(4825,6161),(4824,6157),(4825,6157),(4824,6158),(4823,6160),(4824,6160)])
            for i in range(x-r,x+r+1) for j in range(y-r,y+r+1))
    if not a.center:
        # Include the waterfront and islands on either side of central Helsinki.
        jobs.update((x,y,False) for x in range(9324,9330) for y in range(4739,4746))
    if a.missing:jobs={j for j in jobs if not (out/f'{j[0]}-{j[1]}.rcz').exists()}
    with concurrent.futures.ThreadPoolExecutor(4) as pool:
        for f in concurrent.futures.as_completed([pool.submit(build,j) for j in sorted(jobs,key=lambda j:not j[2])]):
            f.result()
    print(len(jobs),'tiles',template)
