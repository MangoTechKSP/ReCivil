"""Rebuild Wikidata landmark records for ReCivil. Python 3.10+, requests."""
from pathlib import Path
import json, time, sys, requests, math
BASE=Path(__file__).resolve().parent
CACHE=BASE/'cache'
CACHE.mkdir(exist_ok=True)
CITIES={
'Tokyo':('JP',35.679,139.746,14),
'Beijing':('CN',39.916,116.396,23),
'Shanghai':('CN',31.231,121.484,27),
'Hong Kong':('HK',22.305,114.162,31),
'Singapore':('SG',1.296,103.85,23),
'Dubai':('AE',25.165,55.258,27),
'London':('GB',51.51,-.127,14),
'Paris':('FR',48.858,2.343,16),
'Rome':('IT',41.894,12.49,11),
'Moscow':('RU',55.752,37.616,15),
'New York':('US',40.744,-73.983,16),
'Los Angeles':('US',34.063,-118.321,26),
'Rio de Janeiro':('BR',-22.929,-43.189,26),
'Sydney':('AU',-33.869,151.209,24),
'Istanbul':('TR',41.032,28.978,21),
'Cairo':('EG',30.045,31.236,23),
}
SESSION=requests.Session()
SESSION.headers['User-Agent']='ReCivilGeo/1.0 (https://github.com/MangoTechKSP/ReCivil)'
def fetch(url,params):
    for attempt in range(4):
        try:
            r=SESSION.get(url,params=params,timeout=65)
            if r.status_code==429:
                time.sleep(2+int(r.headers.get('Retry-After','60')))
                continue
            r.raise_for_status()
            return r.json()
        except (requests.RequestException,ValueError) as e:
            if attempt==3: raise
            print(str(e)[:85],flush=True)
            time.sleep(4*(attempt+1))
    raise RuntimeError('retry later')
def candidates(city):
    target=CACHE/(city+'.txt')
    if target.exists():return
    _,lat,lon,r=CITIES[city]
    query="""SELECT ?item ?itemLabel ?links ?loc WHERE {
 { SELECT DISTINCT ?item ?links ?loc WHERE {
 SERVICE wikibase:around { ?item wdt:P625 ?loc . bd:serviceParam wikibase:center "Point(%s %s)"^^geo:wktLiteral . bd:serviceParam wikibase:radius "%s". }
 ?item wikibase:sitelinks ?links . FILTER(?links>=3)
 } ORDER BY DESC(?links) LIMIT 480 }
 SERVICE wikibase:label {bd:serviceParam wikibase:language "en,zh".}
} ORDER BY DESC(?links)"""%(lon,lat,r)
    data=fetch('https://query.wikidata.org/sparql',{'format':'json','query':query})
    places={}
    for row in data['results']['bindings']:
        ident=row['item']['value'].split('/')[-1]
        name=row['itemLabel']['value']
        places[ident]=name
    print(city,len(places),flush=True)
    target.write_text('\n'.join(f'{qid} {name}' for qid,name in places.items()),encoding='utf8')
if __name__=='__main__' and (len(sys.argv)<2 or sys.argv[1] not in ('discover','fetch','build') or (sys.argv[1]=='build' and len(sys.argv)!=3)):
    raise SystemExit('Usage: catalog.py discover | fetch | build <ReCivil landmarks.csv>')
if __name__=='__main__' and sys.argv[1]=='discover':
    for city in CITIES:
        try:candidates(city)
        except Exception as e:print(city,str(e)[:90],flush=True)
        time.sleep(1.7)


def selection():
    for row in (BASE/'selection.txt').read_text(encoding='utf8').splitlines():
        city,ids=row.split('|')
        yield city,ids.split()
LANGS='en zh zh-cn zh-hans zh-hant zh-hk zh-tw ja ru de es fr it pt ko pl ar tr id nl th vi uk hi sv cs hu fi'.split()
def labels(city,ids):
    cache=CACHE/(city+'.json')
    data=json.loads(cache.read_text(encoding='utf8')) if cache.exists() else {}
    missing=[ident for ident in ids if ident not in data]
    if not missing:return data
    query="""SELECT ?item ?position ?label WHERE {
 VALUES ?item { %s }
 ?item wdt:P625 ?position . ?item rdfs:label ?label .
 FILTER(LANG(?label) IN (%s))
}"""%(' '.join('wd:'+k for k in missing),', '.join('"'+s+'"' for s in LANGS))
    rows=fetch('https://query.wikidata.org/sparql',{'format':'json','query':query})['results']['bindings']
    for r in rows:
        k=r['item']['value'].split('/')[-1]
        item=data.setdefault(k,{'points':[], 'labels':{}})
        point=r['position']['value']
        if point not in item['points']:item['points'].append(point)
        item['labels'][r['label']['xml:lang']]=r['label']['value']
    print(city,len(data),'of',len(ids),flush=True)
    cache.write_text(json.dumps(data,ensure_ascii=False),encoding='utf8')
    time.sleep(.7)
    return data
if __name__=='__main__' and sys.argv[1]=='fetch':
    for city,ids in selection():
        try:labels(city,ids)
        except Exception as e:print(city,str(e)[:100],flush=True)


# Separate anchors within a complex need not correspond to separate
# Wikidata items. Source their coordinates and Chinese names from the same
# manifest as the geometry, without inventing IDs for the Wikidata query.
LOCAL_MODELS={
 'Singapore': {'SupertreeGrove': ('Supertree Grove', 'Supertrees|Gardens by the Bay Supertrees')},
 'London': {'Fenchurch20': ('20 Fenchurch Street', 'Walkie Talkie|20 Fenchurch'), 'Leadenhall122': ('The Leadenhall Building', '122 Leadenhall Street|Cheesegrater'), 'LloydsLondon': ('Lloyd’s Building', "Lloyd's Building|Lloyds of London")},
 'New York': {'GraceNY': ('W. R. Grace Building', 'WR Grace Building|Grace Building'), 'Madison550': ('550 Madison Avenue', 'AT&T Building|Sony Tower')},

 'Beijing':{
    'BellTower':('Beijing Bell Tower','Bell Tower of Beijing|Zhonglou|钟楼'),
    'Duanmen':('Duanmen Gate','Duanmen|故宫端门'),
    'InnerCourt':('Forbidden City Inner Court','Inner Court|Inner Palace|故宫内廷|内廷|后三宫|乾清宫|Palace of Heavenly Purity'),
    'Qianmen':('Zhengyangmen Archery Tower',"Qianmen Archery Tower|Zhengyangmen Arrow Tower|Qianmen Arrow Tower|前门箭楼|正阳门箭楼"),
    'GuomaoB':('China World Trade Center Tower 3B','China World Tower B|China World Trade Center 3B|CWTC 3B|Guomao B|国贸三期B座|国贸三期B|国贸B座|国贸3B'),
    'Yintai':('Beijing Yintai Centre','Beijing Yintai Center|Yintai Centre|Yintai Center|银泰中心|北京柏悦酒店|Park Hyatt Beijing'),
    'JingGuang':('Jing Guang Centre','Jing Guang Center|Jingguang Tower|北京京广中心'),
    'Fortune':('Beijing Fortune Financial Center','Fortune Financial Center|Fortune Finance Center|FFC|北京财富金融中心|财富金融中心|财富中心三期')
 }
}
CITY_COLLECTION=('Fenchurch20', 'Leadenhall122', 'LloydsLondon', 'Orsay', 'NotreDameParis', 'PantheonParis', 'ArtScience', 'SingaporeFlyer', 'SupertreeGrove', 'TokyoMetroGov', 'Sensoji', 'ShinjukuPark', 'Seagram', 'GraceNY', 'Madison550', 'QVBSydney', 'SydneyTower', 'SydneyHall')
ALIASES={
 'Q244877':'水立方|Water Cube','Q133525':"鸟巢|Bird’s Nest|Bird's Nest",
 'Q80290':'紫禁城|故宫博物院|Palace Museum|故宫三大殿|三大殿|太和殿|Three Great Halls|Hall of Supreme Harmony',
 'Q754321':'CCTV Headquarters|央视大楼|央视总部|央视总部大楼|中央电视台总部|大裤衩',
 'Q197833':'CITIC Tower|中信大厦|北京中信大厦','Q204853':'羽田机场|Haneda Airport',
 'Q83973':"Tiananmen Gate|Tian'anmen Gate|天安门城楼",'Q125445':'祈年殿|Hall of Prayer for Good Harvests',
 'Q536955':'Monument to the Peoples Heroes|人民英雄纪念碑',
 'Q1074318':'国家博物馆|国博','Q1154819':'Chairman Mao Memorial Hall|Mao Mausoleum|毛泽东纪念堂',
 'Q197703':'正阳门|前门|前门城楼|Zhengyangmen Gate Tower|Qianmen Gate',
 'Q860188':'NCPA|National Center for the Performing Arts|The Egg|北京国家大剧院',
 'Q1140102':'午门|Wumen Gate','Q2741116':'北京鼓楼和钟楼|鼓楼|Gulou|Drum Tower of Beijing',
 'Q2006129':'中国国际贸易中心3期|China World Tower A|China World Trade Center 3A|CWTC 3A|Guomao A|国贸三期A座|国贸三期A|国贸A座|国贸3A|国贸三期',
 'Q223207':'东方明珠|东方明珠电视塔','Q80852':'SWFC','Q548679':'Marina Bay Sands|滨海湾金沙',
 'Q12495':'迪拜塔|杜拜塔|Burj Dubai','Q62939':'Burj Al Arab|帆船酒店',
 'Q41225':'Elizabeth Tower|伊丽莎白塔','Q191161':'The Gherkin|小黄瓜',
 'Q13397':'Louvre|Musée du Louvre|卢浮宫博物馆|羅浮宮','Q243':'铁塔|巴黎铁塔',
 'Q11245':'1 WTC|One WTC|Freedom Tower|世贸一号楼|新世贸中心|自由塔',
 'Q11259':'时代广场|时报广场','Q2001751':'Oculus|World Trade Center Transportation Hub',
 'Q7013887':'New York Public Library|纽约公共图书馆','Q2550491':'Washington Square Park|华盛顿广场',
 'Q2631268':'Steinway Tower|施坦威大厦','Q274916':'New York by Gehry',
 'Q15961661':'The Shed','Q9188':'ESB|NYC ESB|New York ESB|纽约帝国大厦','Q9202':'Lady Liberty|自由女神',
 'Q11208':'Arlington Pentagon|Washington DC Pentagon|美国五角大楼|华盛顿五角大楼|五角大厦|ペンタゴンビル|البنتاغون الأمريكي',
 'Q80541':'Blue Mosque|蓝色清真寺','Q12506':'圣索菲亚大教堂',
 'Q37200':'Great Pyramid|吉萨金字塔','Q208358':'哈夫拉金字塔',
 'Q54495':'悉尼港湾大桥|雪梨港灣大橋',
 'Q79961':'里约基督像|基督救世主雕像','Q210722':'糖面包山','Q798826':'Great Wall of China|万里长城',
}
def mapping(file):
    return dict(t.split(' ',1) for t in (BASE/file).read_text(encoding='utf8').splitlines())
def build():
    import csv
    from opencc import OpenCC
    simp=OpenCC('t2s').convert
    trad=OpenCC('s2t').convert
    names=mapping('chinese.txt')
    modelids={v:k for k,v in mapping('models.txt').items()}
    models={r['id']:r for r in csv.DictReader(Path(sys.argv[2]).read_text(encoding='utf-8-sig').splitlines())}
    # Make the exact names shown in the landmark browser searchable too.
    # Keep Wikidata aliases for users of the earlier combined destinations.
    ui_file=BASE.parents[2]/'GameData'/'ReCivil'/'PluginData'/'Names.tsv'
    ui_tags='zh-cn en zh-tw ja ru es fr de it pt'.split()
    ui_names={}
    for row in csv.reader(ui_file.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
        if not row or row[0].startswith('#'):continue
        assert len(row)==len(ui_tags)+1,row[0]
        ui_names[row[0]]=dict(zip(ui_tags,row[1:]))
    # ReCivil 1.1.1 predates this model. Prefer its published coordinates once available.
    models.setdefault('Pentagon',dict(name='五角大楼',latitude='38.871000',longitude='-77.055962'))
    out=[]
    seen_ids=set()
    used=set()
    coords=set()
    def record(ident,entry,cc,city='',model='',fallback='',synonyms=''):
        assert ident not in seen_ids,ident
        seen_ids.add(ident)
        aliases=entry.get('labels',{})
        alias=aliases.get('en',fallback)
        if model:
            r=models[model]
            lat,lon=r['latitude'],r['longitude']
            used.add(model)
        else:
            point=sorted(entry['points'])[0]
            # Select the current museum site, Bukit Timah and the Saqqara entrance.
            preferred={'Q1074292':'Point(116.39244 40.005)',
                       'Q385725':'Point(103.778 1.35278)',
                       'Q2341403':'Point(31.224722222 29.869444444)'}
            point=preferred.get(ident,point)
            lon,lat=[format(float(a),'.6f').rstrip('0').rstrip('.') for a in point[6:-1].split()]
        if city:
            _,y,x,radius=CITIES[city]
            distance=111*math.hypot(float(lat)-y,(float(lon)-x)*math.cos(math.radians(y)))
            assert distance < max(radius+5,65 if city=='Beijing' else 35), (city,alias,distance)
        xy=float(lat),float(lon)
        assert -90<=xy[0]<=90 and -180<=xy[1]<=180 and xy not in coords,(lat,lon,ident,alias)
        coords.add(xy)
        zh=(ui_names[model]['zh-cn'] if model in CITY_COLLECTION else '') or names.get(ident) or aliases.get('zh-cn') or aliases.get('zh-hans') or aliases.get('zh') or (r['name'] if model else '')
        assert zh and alias,(ident,alias)
        zh=simp(zh)
        tw=aliases.get('zh-tw') or aliases.get('zh-hant') or trad(zh)
        if ident in names:tw=trad(zh)
        if model in CITY_COLLECTION:tw=ui_names[model]['zh-tw']
        if ident=='Q1244204':aliases['ar']='كوين إليزابيث 2'
        if ident=='Q623517':aliases['ar']='برج الألفية'
        if ident=='Q2001751':alias='World Trade Center Transportation Hub'
        if ident=='Q754321':alias='CCTV Headquarters'
        if ident=='Q13397':alias='Louvre Pyramid'
        if ident=='Q2741116':alias='Beijing Drum Tower'
        if ident=='Q2006129':alias='China World Trade Center Tower 3A'
        fields=[lat,lon,cc,alias,'zh-cn='+zh,'zh-tw='+tw]
        seen={zh,tw,alias}
        def append(tag,v):
            if v and v not in seen:
                fields.append(tag+'='+v)
                seen.add(v)
        if fallback:append('',fallback)
        localized=ui_names[model] if model and (city=='Beijing' or model in CITY_COLLECTION) else {}
        for tag,value in localized.items():
            append('' if tag in ('en','zh-tw') else tag,value)
        for tag in LANGS:
            append('' if tag.startswith('zh') or tag=='en' or tag in localized else tag,aliases.get(tag))
        if model:append('',r['name'])
        for extra in ALIASES.get(ident,synonyms).split('|'):
            append('',extra)
            append('',trad(extra))
        if city:fields.append('@='+city)
        assert not any('\t' in f or '\n' in f for f in fields)
        out.append('\t'.join(fields))
    for city,ids in selection():
        data=labels(city,ids)
        local=LOCAL_MODELS.get(city,{})
        assert 50<=len(ids)+len(local)<=100
        for ident in ids:
            cc=CITIES[city][0]
            if city=='Rome' and data[ident]['labels']['en'] in ('St. Peter’s Basilica',"St. Peter's Basilica",'Sistine Chapel',"Saint Peter's Square",'Vatican Museums','Apostolic Palace','Gardens of Vatican City'):cc='VA'
            record(ident,data[ident],cc,city,modelids.get(ident))
        for model,(title,synonyms) in local.items():
            record('model:'+model,{},CITIES[city][0],city,model,title,synonyms)
    others=[t.split(' ',3) for t in (BASE/'other.txt').read_text(encoding='utf8').splitlines()]
    data=labels('other',[r[2] for r in others if r[2]!='-'])
    for model,cc,ident,title in others:
        record(ident,data.get(ident,{}),cc,'',model,title)
    assert set(models)==used,set(models)-used
    path=BASE.parent.parent.parent/'src'/'Places'/'Sights.tsv'
    path.parent.mkdir(exist_ok=True)
    path.write_bytes(('\n'.join(out)+'\n').encode('utf8'))
    print(len(out),'landmarks',len(used),'ReCivil models',path.stat().st_size,'bytes')
if __name__=='__main__' and sys.argv[1]=='build':build()
