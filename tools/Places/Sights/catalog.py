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
 'Tokyo': {
  'JPOmokado': ('Tokyu Plaza Omotesando Omokado', 'Omokado|オモカド|Tokyu Plaza Omotesando Harajuku|東急プラザ表参道原宿|东急广场表参道原宿|東急廣場表參道原宿|Omohara Forest|おもはらの森'),
 },
 'Dubai': {
  'EmiratesBoulevard': ('The Boulevard at Emirates Towers', 'The Boulevard|Emirates Towers|阿联酋双塔|阿聯酋雙塔|迪拜双塔|杜拜雙塔|أبراج الإمارات|EmiratesBoulevard|Emirates Towers Boulevard'),
 },
 'Shanghai': {
  'SHOneITC': ('One ITC, Shanghai', 'One ITC|OneITC Shanghai|One ITC Tower A|One ITC Tower B|ITC Phase 1|ITC一期|上海徐家汇中心一期|上海徐家匯中心一期|国贸汇一期|國貿匯一期|华山路1901号|華山路1901號|Guomaohui One|Huashan Road ITC'),
  'SHTwoITC': ('Two ITC, Shanghai', 'Two ITC|TwoITC Shanghai|ITC Phase 2|ITC二期|上海徐家汇中心二期|上海徐家匯中心二期|国贸汇二期|國貿匯二期|恭城路160号|恭城路160號|Guomaohui Two|Gongcheng Road ITC'),
  'SHITCB': ('Three ITC Tower B', 'Xujiahui Center Tower B|Three International Trade Center Tower B|Xujiahui ITC|徐家汇中心|徐家匯中心|徐家汇国贸中心|徐家匯國貿中心|ITC T2|上海ITC|上海国贸中心|浦西第一高楼'),
  'SHITCA': ('Three ITC Tower A', 'Xujiahui Center Tower A|Three International Trade Center Tower A|ITC T1|上海ITC A座'),
  'SHITCAndaz': ('Andaz Shanghai ITC', '安达仕酒店|安達仕酒店|Andaz Xujiahui'),
  'SHITCMall': ('ITC Maison, Shanghai', 'ITC Maison|Three ITC Mall|上海ITC商场|徐家汇中心商场|徐家匯中心商場|上海国贸中心商场'),
  'SHMetroCity': ('Metro City, Xujiahui', 'Metro City|Metro-City|Mei Luo Cheng|Meiluocheng|Metro City Shanghai|上海美罗城|上海美羅城|徐家汇美罗城|徐家匯美羅城|美罗城水晶球|美罗城大球|美罗城商场|美羅城商場|肇嘉浜路1111号|美罗城球幕|美罗城玻璃球'),
  'SHMetroTower': ('Metro Tower, Xujiahui', 'Metro Tower|Shanghai Metro Tower|Metro Tower Shanghai|美罗大厦|美羅大廈|上海美罗大厦|上海美羅大廈|Meiluo Dasha|Mei Luo Da Sha|天钥桥路30号'),
  'SHGateway1': ('Grand Gateway 66 Tower 1', 'Grand Gateway Plaza I|Grand Gateway Office Tower I|港汇中心一座|港汇恒隆广场1座'),
  'SHGateway2': ('Grand Gateway 66 Tower 2', 'Grand Gateway Plaza II|Grand Gateway Office Tower II|港汇中心二座|港汇恒隆广场2座'),
  'SHAppleJingan': ('Apple Jing’an', "Apple Jing'an|Apple Jingan|Apple Store Jing'an|Apple Shanghai Jingan|静安苹果店|上海静安苹果旗舰店|静安寺苹果店|靜安蘋果店|上海靜安蘋果旗艦店|靜安寺蘋果店|Apple静安|Apple靜安|Apple静安店|Apple靜安店|南京西路1699号|南京西路1699號|1699 Nanjing West Road"),
  'SHGateway66': ('Grand Gateway 66', 'Grand Gateway Shanghai|Grand Gateway|港汇广场|港匯廣場|港汇恒隆广场购物中心|港汇66'),
 },
 'Singapore': {
  'IONOrchard': ('ION Orchard', 'ION Orchard Singapore|ION Sky|Orchard Turn|The Orchard Residences|2 Orchard Turn|ION 乌节|ION 烏節|爱雍乌节|愛雍烏節|爱雍乌节购物中心|愛雍烏節購物中心|乌节公寓|烏節公寓|乌节路爱雍|烏節路愛雍|乌节购物中心|烏節購物中心|オーチャード・レジデンス'),
  'SandsExpo': ('Sands Expo and Convention Centre', 'SandsExpo|Sands Expo|MBS Expo|Marina Bay Sands Expo|金沙会展|金沙會展'),
  'SandsCasino': ('Marina Bay Sands Casino', 'SandsCasino|MBS Casino|Sands Casino|滨海湾金沙赌场|濱海灣金沙賭場|金沙赌场|金沙賭場'),
  'SandsTheatre': ('Sands Theatre', 'SandsTheatre|Sands Theater|MBS Theatre|MBS Theater|金沙剧场|金沙劇場'),
  'SandsShoppes': ('The Shoppes at Marina Bay Sands', 'SandsShoppes|The Shoppes|MBS Shoppes|金沙购物中心|金沙購物中心|滨海湾金沙购物中心|濱海灣金沙購物中心'),
  'BayCrystal': ('Crystal Pavilion North', 'BayCrystal|North Crystal Pavilion|Crystal Pavilion|Louis Vuitton Island Maison|水晶亭|路易威登水晶阁|路易威登水晶閣'),
  'AppleBay': ('Apple Marina Bay Sands', 'AppleBay|Apple Store Marina Bay Sands|Apple MBS|Apple Store Singapore|滨海湾金沙苹果店|濱海灣金沙蘋果店|苹果金沙|蘋果金沙'),
  'SupertreeGrove': ('Supertree Grove', 'Supertrees|Gardens by the Bay Supertrees')},
 'London': {'Fenchurch20': ('20 Fenchurch Street', 'Walkie Talkie|20 Fenchurch'), 'Leadenhall122': ('The Leadenhall Building', '122 Leadenhall Street|Cheesegrater'), 'LloydsLondon': ('Lloyd’s Building', "Lloyd's Building|Lloyds of London")},
 'Hong Kong': {
  'HKMusea': ('K11 MUSEA', 'K11 Musea Hong Kong|Victoria Dockside|维港文化汇|維港文化匯|K11 ARTUS|K11 寓馆|K11 寓館|K11 博物馆|K11 博物館|尖沙咀K11 MUSEA|尖沙咀维港文化汇|尖沙咀維港文化匯|K11ミュゼア'),
  'OSM148554945': ('One International Finance Centre', 'OSM148554945|One IFC|IFC One|1 IFC|IFC 1|One International Finance Center|Hong Kong One IFC|香港国际金融中心一期|香港國際金融中心一期|国际金融中心一座|國際金融中心一座|国金一期|國金一期|IFC一期'),
 },
 'New York': {
  'NYApple': ('Apple Fifth Avenue', 'NYApple|Apple Store Fifth Avenue|Apple Store 5th Avenue|Fifth Avenue Apple Store|Apple Store New York|Apple Glass Cube|Apple Cube|第五大道苹果店|第五大道蘋果店|纽约苹果旗舰店|紐約蘋果旗艦店|苹果玻璃立方体|蘋果玻璃立方體|ニューヨーク五番街のApple Store|Apple Store на Пятой авеню'),
  'NYGM': ('General Motors Building', 'NYGM|GM Building|General Motors Building New York|767 Fifth Avenue|767 5th Avenue|纽约通用汽车大厦|紐約通用汽車大廈|通用汽车大楼|通用汽車大樓|第五大道767号|第五大道767號|GMビル'),
  'NYColumbus': ('Deutsche Bank Center', 'The Shops at Columbus Circle|Shops at Columbus Circle|Columbus Circle Mall|Columbus Circle|Time Warner Center|Time Warner Centre|10 Columbus Circle|One Columbus Circle|Jazz at Lincoln Center|时代华纳中心|時代華納中心|哥伦布圆环|哥倫布圓環|哥伦布环岛|哥倫布環島|タイム・ワーナー・センター|Тайм Уорнер Центр'),
  'OSM636861359': ('One Manhattan West', 'OSM636861359|1 Manhattan West|1MW|Manhattan West One|Manhattan West 1|曼哈顿西一号|曼哈頓西一號|曼哈顿西区一号|曼哈頓西區一號|曼哈顿西区1号楼|曼哈頓西區1號大樓|纽约曼哈顿西区一号楼|紐約曼哈頓西區一號大樓|ワン・マンハッタン・ウェスト'),
  'OSM413056165': ('Two Manhattan West', 'OSM413056165|2 Manhattan West|2MW|Manhattan West Two|Manhattan West 2|曼哈顿西二号|曼哈頓西二號|曼哈顿西区二号|曼哈頓西區二號|曼哈顿西区2号楼|曼哈頓西區2號大樓|纽约曼哈顿西区二号楼|紐約曼哈頓西區二號大樓|ツー・マンハッタン・ウェスト'),
  'GraceNY': ('W. R. Grace Building', 'WR Grace Building|Grace Building'), 'Madison550': ('550 Madison Avenue', 'AT&T Building|Sony Tower')},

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
REVIEWED_TITLES=('MilanDuomo','BOC', 'OSM27087018', 'OSM42293714', 'OSM148554945', 'OSM636861359', 'OSM413056165',
 'Burj', 'Sail', 'EmiratesOffice', 'EmiratesHotel', 'EmiratesBoulevard')
CITY_COLLECTION=REVIEWED_TITLES+('Sands','SandsExpo','SandsCasino','SandsTheatre','SandsShoppes','BayCrystal',
 'Apple','JobsPavilion','HKMusea','JPOmokado','NYApple','NYGM','NYColumbus','IONOrchard','AppleBay',
 'SHOneITC','SHTwoITC','SHITCB','SHITCA','SHITCAndaz','SHITCMall',
 'SHMetroCity','SHMetroTower',
 'SHGateway1','SHGateway2','SHAppleJingan','SHGateway66',
 'Fenchurch20', 'Leadenhall122', 'LloydsLondon', 'Orsay', 'NotreDameParis', 'PantheonParis', 'ArtScience', 'SingaporeFlyer', 'SupertreeGrove', 'TokyoMetroGov', 'Sensoji', 'ShinjukuPark', 'Seagram', 'GraceNY', 'Madison550', 'QVBSydney', 'SydneyTower', 'SydneyHall')
ALIASES={
 'Q22041180':'Apple|Cupertino|Spaceship|Apple headquarters|Apple Campus 2|Apple Campus II|Apple公司总部|苹果总部|蘋果總部|苹果园区|蘋果園區|库比蒂诺|庫比蒂諾|クパチーノ|Купертино',
 'Q48835074':'JobsPavilion|Steve Jobs Theatre|Jobs Theater|Apple Park Theater|Jobs Theatre|乔布斯剧院|賈伯斯劇院|喬布斯劇院|乔布斯剧场|賈伯斯劇場|スティーブジョブズシアター|Театр Джобса',
 'Q810953':'Battersea A|Battersea B|Battersea Power Station London|Lift 109|巴特西电站|巴特西電站',
 'Q214855':'Bank of China Tower|中银大厦|中銀大廈|中国銀行タワー|Башня Банка Китая|tour de la Bank de Chine|香港中银大厦|BOC|BOC Tower|BOC Tower Hong Kong|Hong Kong Bank of China Tower|中銀大樓|中国银行大厦|中國銀行大廈|香港中国银行大厦|香港中國銀行大廈',
 'Q112640':'OSM27087018|Hong Kong Central Plaza|Central Plaza Hong Kong|香港中环广场|香港中環廣場|湾仔中环广场|灣仔中環廣場',
 'Q6130456':'OSM42293714|Hong Kong Jardine House|Connaught Centre|Connaught Center|康乐大厦|康樂大廈|香港怡和大厦|香港怡和大廈',
 'Q1066448':'EmiratesMall|Mall of Emirates|MOE Dubai|Dubai Ski Dome|阿联酋购物中心与迪拜滑雪场|阿聯酋購物中心與杜拜滑雪場',
 'Q12495':'哈利法塔|哈里發塔|ブルジュ・ハリーファ|迪拜塔|杜拜塔|Burj Dubai|Burj|迪拜哈利法塔|杜拜哈里發塔',
 'Q62939':'Jumeirah Burj Al Arab|迪拜帆船酒店|阿拉伯塔|Бурдж аль-Араб|Burj al Arab|Burj-Al-Arab|Burj al-Arab|帆船酒店|Sail|Burj Al Arab Jumeirah|帆船飯店|杜拜帆船酒店|迪拜帆船饭店',
 'Q845182':'Emirates Towers Office|阿联酋办公塔|阿聯酋辦公塔|EmiratesOffice|阿联酋双塔办公楼|阿聯酋雙塔辦公樓',
 'Q1049027':'Jumeirah Emirates Towers|朱美拉阿联酋双塔酒店|朱美拉阿聯酋雙塔酒店|EmiratesHotel',
 'Q244877':'水立方|Water Cube','Q133525':"鸟巢|Bird’s Nest|Bird's Nest",
 'Q80290':'紫禁城|故宫博物院|Palace Museum|故宫三大殿|三大殿|太和殿|Three Great Halls|Hall of Supreme Harmony',
 'Q754321':'CCTV Headquarters|央视大楼|央视总部|央视总部大楼|中央电视台总部|大裤衩',
 'Q197833':'CITIC Tower|中信大厦|北京中信大厦|CITIC','Q204853':'羽田机场|Haneda Airport',
 'Q83973':"Tiananmen Gate|Tian'anmen Gate|天安门城楼",'Q125445':'祈年殿|Hall of Prayer for Good Harvests',
 'Q536955':'Monument to the Peoples Heroes|人民英雄纪念碑',
 'Q1074318':'国家博物馆|国博','Q1154819':'Chairman Mao Memorial Hall|Mao Mausoleum|毛泽东纪念堂',
 'Q197703':'正阳门|前门|前门城楼|Zhengyangmen Gate Tower|Qianmen Gate',
 'Q860188':'NCPA|National Center for the Performing Arts|The Egg|北京国家大剧院',
 'Q1140102':'午门|Wumen Gate','Q2741116':'北京鼓楼和钟楼|鼓楼|Gulou|Drum Tower of Beijing',
 'Q2006129':'中国国际贸易中心3期|China World Tower A|China World Trade Center 3A|CWTC 3A|Guomao A|国贸三期A座|国贸三期A|国贸A座|国贸3A|国贸三期',
 'Q223207':'东方明珠|东方明珠电视塔','Q80852':'SWFC','Q548679':'Marina Bay Sands|滨海湾金沙',


 'Q41225':'Elizabeth Tower|伊丽莎白塔','Q191161':'The Gherkin|小黄瓜',
 'Q13397':'Louvre|Musée du Louvre|卢浮宫博物馆|羅浮宮','Q243':'铁塔|巴黎铁塔',
 'Q11245':'1 WTC|One WTC|Freedom Tower|世贸一号楼|新世贸中心|自由塔',
 'Q836051':'Times Square Hong Kong|Causeway Bay Times Square|香港时代广场|香港時代廣場|铜锣湾时代广场|銅鑼灣時代廣場|Tower One Times Square|Tower Two Times Square|Shell Tower|NatWest Tower',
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
def helsinki_rows(table, models, ui_names):
    """Model-only entries. Keep repeated translations tagged for Place.Display."""
    import csv
    import re

    with table.open(encoding="utf-8-sig", newline="") as stream:
        items = list(csv.DictReader(stream, delimiter="\t"))
    if len(items) != 50 or len({row["id"] for row in items}) != 50:
        raise ValueError("Expected 50 distinct Helsinki IDs")
    for row in items:
        key = row["id"]
        if not re.fullmatch("HEL[A-Za-z]+", key) or key not in models or key not in ui_names:
            raise ValueError("Missing Helsinki model or translation for " + key)
        model, names = models[key], ui_names[key]
        lat, lon = model["latitude"], model["longitude"]
        synonyms = row["aliases"].split("|")
        text = [model["name"], *names.values(), row["fi"], row["sv"], *synonyms]
        if (len(names) != 10 or any(not v or v.strip() != v or re.search(r"[\t\r\n=]", v) for v in text)
                or not all(re.fullmatch(r"[0-9]+(?:\.[0-9]+)?", v) for v in (lat, lon))
                or not (60 < float(lat) < 61 and 24 < float(lon) < 26)):
            raise ValueError("Invalid Helsinki record " + key)
        fields = [lat, lon, "FI", names["en"]]
        fields.extend(tag + "=" + label for tag, label in names.items() if tag != "en")
        fields.extend(("fi=" + row["fi"], "sv=" + row["sv"]))
        seen = {*names.values(), row["fi"], row["sv"]}
        # A prefix is already searchable. Keep "Parliament House" exact for Sydney.
        title = model["name"]
        if names["en"].startswith(title + " "):
            seen.add(title)
        for value in (key, title, *synonyms):
            if value not in seen:
                fields.append("=" + value)
                seen.add(value)
        fields.append("@=Helsinki")
        yield key, fields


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
        if ident=='Q22041180':aliases['ar']='آبل بارك'
        if ident=='Q1244204':aliases['ar']='كوين إليزابيث 2'
        if ident=='Q623517':aliases['ar']='برج الألفية'
        if ident=='Q2001751':alias='World Trade Center Transportation Hub'
        if ident=='Q754321':alias='CCTV Headquarters'
        if ident=='Q13397':alias='Louvre Pyramid'
        if ident=='Q2741116':alias='Beijing Drum Tower'
        if ident=='Q2006129':alias='China World Trade Center Tower 3A'
        if model in REVIEWED_TITLES:alias=ui_names[model]['en']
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
        # These two sites belong to cities outside the batch query table.
        host={'MilanDuomo':'Milan','Sagrada':'Barcelona'}.get(model,city)
        if host:fields.append('@='+host)
        assert not any('\t' in f or '\n' in f for f in fields)
        out.append('\t'.join(fields))
    for city,ids in selection():
        data=labels(city,ids)
        local=LOCAL_MODELS.get(city,{})
        assert 50<=len(ids)+len(local)
        for ident in ids:
            cc=CITIES[city][0]
            if city=='Rome' and data[ident]['labels']['en'] in ('St. Peter’s Basilica',"St. Peter's Basilica",'Sistine Chapel',"Saint Peter's Square",'Vatican Museums','Apostolic Palace','Gardens of Vatican City'):cc='VA'
            record(ident,data[ident],cc,city,modelids.get(ident))
        for model,(title,synonyms) in local.items():
            record('model:'+model,{},CITIES[city][0],city,model,title,synonyms)
    others=[t.split(' ',3) for t in (BASE/'other.txt').read_text(encoding='utf8').splitlines()]
    data=labels('other',[r[2] for r in others if r[2]!='-'])
    for model,cc,ident,title in others:
        names_extra={
            'Sagrada':'Sagrada Familia|Basílica de la Sagrada Família|Gaudí Barcelona|Gaudi Barcelona|巴塞罗那圣家堂|圣家族大教堂|圣家大教堂|高迪圣家堂|サグラダファミリア|Basilique de la Sagrada Família',
            'MilanDuomo':'Duomo di Milano|Santa Maria Nascente|Cattedrale Metropolitana della Natività della Beata Vergine Maria|Piazza del Duomo Milano|米兰主教座堂|밀라노 대성당'
        }
        record('model:'+model if ident=='-' else ident,data.get(ident,{}),cc,'',model,title,names_extra.get(model,''))
    # Landmark.All and the site labels form a second, model-specific
    # in-game index. The independent city list is deliberately a subset.
    linked=set(modelids.values())|{id for group in LOCAL_MODELS.values() for id in group}
    linked.update(row[0] for row in others)
    # The Helsinki and Moscow cathedrals share their Finnish and Swedish names.
    # Keep Helsinki first for these local spellings, retaining both results.
    pos=next(i for i,s in enumerate(out) if s.endswith('\t@=Moscow'))
    helsinki=[]
    for model,fields in helsinki_rows(BASE/'helsinki.tsv',models,ui_names):
        xy=float(fields[0]),float(fields[1])
        if model in linked or xy in coords:raise ValueError("Duplicate Helsinki sight "+model)
        coords.add(xy)
        used.add(model)
        linked.add(model)
        helsinki.append('\t'.join(fields))
    out[pos:pos]=helsinki
    assert used==linked,(linked-used,used-linked)
    path=BASE.parent.parent.parent/'src'/'Places'/'Sights.tsv'
    path.parent.mkdir(exist_ok=True)
    path.write_bytes(('\n'.join(out)+'\n').encode('utf8'))
    print(len(out),'landmarks',len(used),'ReCivil models',path.stat().st_size,'bytes')
if __name__=='__main__' and sys.argv[1]=='build':build()
