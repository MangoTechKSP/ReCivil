"""Fetch missing offline map tiles for custom landmark collections."""
import concurrent.futures
import re
import pack

def missing():
    jobs=set()
    for source in (pack.root/'Unity/Assets/City').glob('*Set.cs'):
        for site,lat,lon in re.findall(r'new Mark\("([^"]+)","[^"]+",\s*([-\d.]+),\s*([-\d.]+)',source.read_text(encoding='utf-8-sig')):
            u,v=pack.xy(float(lon),float(lat))
            # Keep an approach corridor around the building, and a 3x3
            # neighborhood at the featured low-altitude flight locations.
            tour=site in {'Sagrada','Pisa','Bahrain','Kingdom','CCTV','USCapitol','LotusTemple','Kukulkan'}
            r=1 if tour else .22
            for x in range(int(u-r),int(u+r)+1):
                for y in range(int(v-r),int(v+r)+1):
                    if not (pack.out/f'{x}-{y}.rcz').is_file():
                        jobs.add((x,y,False))
    return sorted(jobs)

if __name__=='__main__':
    pack.out.mkdir(parents=True,exist_ok=True)
    pack.work.mkdir(exist_ok=True)
    jobs=missing()
    if jobs:
        pack.template=pack.request('https://tiles.openfreemap.org/planet').json()['tiles'][0]
        with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
            list(pool.map(pack.build,jobs))
    print(len(jobs),'new atlas tiles')
