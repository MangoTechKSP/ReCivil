"""Build ReCivil's offline city index with Python 3.9+ and the standard library."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import unicodedata
from urllib.request import urlopen


SOURCE = ('https://raw.githubusercontent.com/nvkelso/natural-earth-vector/'
          'v5.1.2/geojson/ne_10m_populated_places.geojson')
SHA256 = '9b8e3de09048ef00dfc70357dbb9fa324493f214b5e0ae4daf1aa79a8d10116b'
OUTPUT = Path(__file__).resolve().parents[2] / 'src/Places/Places.tsv'
LANGS = 'zh-cn zh-tw ja ru de es fr it pt ko pl ar bn el hi hu id nl sv tr vi fa he uk ur'.split()
COLUMNS = {lang: 'NAME_' + {'zh-cn': 'ZH', 'zh-tw': 'ZHT'}.get(lang, lang.upper())
           for lang in LANGS}

# City reference points from Wikidata P625, in initial browse order.
# Store the item and revision alongside the coordinates to keep builds reproducible.
FEATURED = {
    # item      revision    display name       latitude    longitude
    'Q8686': (2588335818, 'Shanghai',          31.232500,  121.469167),
    'Q956':  (2584660991, 'Beijing',           39.904030,  116.407526),
    'Q8646': (2588501267, 'Hong Kong',         22.278333,  114.158611),
    'Q1490': (2588543970, 'Tokyo',             35.689444,  139.691667),
    'Q60':   (2583334587, 'New York',          40.712778,  -74.006111),
    'Q84':   (2588324407, 'London',            51.507222,   -0.127500),
    'Q90':   (2588324441, 'Paris',             48.856667,    2.352222),
    'Q612':  (2588666875, 'Dubai',             25.269722,   55.309444),
    'Q334':  (2588326833, 'Singapore',          1.300000,  103.800000),
    'Q65':   (2588528632, 'Los Angeles',       34.052230, -118.243680),
    'Q220':  (2588500142, 'Rome',              41.893056,   12.482778),
    'Q649':  (2588328180, 'Moscow',            55.750556,   37.617500),
    'Q406':  (2588327316, 'Istanbul',          41.010000,   28.960278),
    'Q85':   (2584440028, 'Cairo',             30.044444,   31.235833),
    'Q8678': (2588608219, 'Rio de Janeiro',   -22.911111,  -43.205556),
    'Q3130': (2589106430, 'Sydney',           -33.867778,  151.210000),
}

# Wikidata city coordinates and labels supplemented with local spellings, in LANGS order.
# These point to towns, not spaceport pads, airfields, or building entrances.
ADDITIONS = [
    ('Q997767', 2550164140, 'CN', 'Wenchang', 19.616667, 110.750000,
     '文昌|文昌|文昌市|Вэньчан|Wenchang|Wenchang|Wenchang|Wenchang|Wenchang|원창시|Wenchang|'
     'وينشانغ|ওয়েনছাং|Γουεντσάνγκ|वेनचांग|Vencsang|Wenchang|Wenchang|Wenchang|Wenchang|Văn Xương|ون‌چانگ|ונצ׳אנג|Веньчан|وینچانگ'),
    ('Q533432', 2578572127, 'CN', 'Jiuquan', 39.736950, 98.504890,
     '酒泉|酒泉|酒泉市|Цзюцюань|Jiuquan|Jiuquan|Jiuquan|Jiuquan|Jiuquan|주취안시|Jiuquan|'
     'جيوغوان|চিউছুয়ান|Τζιουτσουάν|जिउकुआन|Csiucsüan|Jiuquan|Jiuquan|Jiuquan|Jiuquan|Tửu Tuyền|جیوچوان|ג׳יוצ׳ו׳אן|Цзюцюань|جیوچوان'),
    ('Q966657', 2575447121, 'US', 'Cape Canaveral', 28.388333, -80.603611,
     '卡纳维拉尔角|卡納維爾角|カナベラル岬|Кейп-Канаверал|Cape Canaveral|Cabo Cañaveral|Cape Canaveral|Cape Canaveral|Cabo Canaveral|케이프커내버럴|Cape Canaveral|'
     'كيب كانفرال|কেপ ক্যানাভেরাল|Κέιπ Κανάβεραλ|केप कैनावेरल|Cape Canaveral|Cape Canaveral|Cape Canaveral|Cape Canaveral|Cape Canaveral|Cape Canaveral|کیپ کاناورال|קייפ קנוורל|Кейп-Канаверал|کیپ کیناوریل'),
    ('Q189471', 2582801912, 'US', 'Cupertino', 37.317500, -122.041944,
     '库比蒂诺|庫比蒂諾|クパチーノ|Купертино|Cupertino|Cupertino|Cupertino|Cupertino|Cupertino|쿠퍼티노|Cupertino|'
     'كوبرتينو|কুপার্টিনো|Κουπερτίνο|कूपर्टीनो|Cupertino|Cupertino|Cupertino|Cupertino|Cupertino|Cupertino|کوپرتینو|קופרטינו|Купертіно|کوپرٹینو'),
]

# Smaller destinations that the scale and population filters would miss.
EXTRA = {
    'CN': 'Nantong|Foshan|Yichang|Kaifeng|Yancheng|Wuhu|Shaoxing|Weihai|Jiujiang|Yangzhou|Chengde|Xichang|Quzhou|Sanya|Dali|Yulin|Dunhuang|Lijiang',
    'MO': 'Macau',
    'TW': 'Keelung|Hsinchu',
    'US': 'Pasadena|Huntsville|Berkeley|Titusville|Flagstaff',
    'GB': 'Cardiff|Nottingham|Liverpool|Bristol|Edinburgh|Brighton|Belfast|Portsmouth|Oxford|Cambridge|Inverness',
    'FR': 'Nice|Toulouse|Bordeaux|Strasbourg|Nantes|Grenoble|Montpellier',
    'IT': 'Genoa|Bologna|Verona|Venice|Pisa',
    'DE': 'Nuremberg|Bremen|Bonn|Dresden|Dortmund|Leipzig|Heidelberg',
    'ES': 'Bilbao|Zaragoza|Málaga|Granada|Córdoba',
    'JP': 'Naha|Kagoshima|Kanazawa',
    'CH': 'Basel|Lausanne|Lucerne',
    'RU': 'Kaliningrad|Sochi',
    'TH': 'Chiang Mai|Phuket',
    'EG': 'Aswan',
    'NZ': 'Queenstown',
    'MX': 'Cancun',
    'KZ': 'Baikonur',
}

# Local names, colloquial names and common alternative transliterations.
ALIASES = {
    'Shanghai': '上海市|滬|沪|魔都|Shànghǎi|シャンハイ|상하이',
    'Beijing': '北京市|Peking|Běijīng|ペキン|베이징|ปักกิ่ง',
    'Hong Kong': '香港特別行政區|香港特别行政区|香港島|Hongkong|HK|香江|ホンコン|ฮ่องกง',
    'Tokyo': '東京|东京|Tōkyō|Tokio|とうきょう|도쿄|โตเกียว',
    'New York': 'New York City|NYC|New York, NY|纽约市|紐約市|紐約|ニューヨーク市|뉴욕시|นิวยอร์ก',
    'London': 'Londres|Londra|Londyn|ลอนดอน',
    'Paris': '巴黎市|ปารีส',
    'Dubai': '杜拜|دبي|ดูไบ',
    'Singapore': '新嘉坡|星加坡|狮城|獅城|சிங்கப்பூர்|Singapura|สิงคโปร์',
    'Los Angeles': 'LA|L.A.|洛杉矶市|洛杉磯市|ロス|ロサンジェルス|로스엔젤레스',
    'Rome': 'Roma|羅馬市|กรุงโรม',
    'Moscow': 'Moskva|Москва|มอสโก',
    'Istanbul': 'İstanbul|Constantinople|君士坦丁堡|伊斯坦布爾|Κωνσταντινούπολη',
    'Cairo': 'Al Qahirah|القاهرة|开罗市',
    'Rio de Janeiro': 'Rio|里约|里約|里約熱內盧|リオ',
    'Sydney': '雪梨|悉尼市|ซิดนีย์',
    'San Francisco': '三藩市|圣弗朗西斯科|舊金山|SF',
    'Washington': 'Washington DC|Washington, D.C.|Washington D.C.|华盛顿|華盛頓|华盛顿特区|華盛頓特區',
    'Cape Canaveral': '卡纳维拉尔|卡納維拉爾角|卡納維爾|卡纳维拉尔角市|мыс Канаверал',
    'Cupertino': '丘珀蒂诺|古柏蒂奴|庫比提諾',
    'Seoul': '汉城|漢城|서울|ソウル|서울시',
    'Guangzhou': 'Canton|羊城|廣州|广州',
    'Shenzhen': 'Shen Zhen|鹏城|鵬城',
    'Macau': 'Macao|澳門特別行政區|澳门特别行政区',
    'Taipei': '臺北|台北市|臺北市',
    "Xi'an": 'Xian|Xi’an|西安',
    'Bangkok': 'กรุงเทพมหานคร|กรุงเทพฯ|กรุงเทพ|Krung Thep',
    'Chiang Mai': 'เชียงใหม่',
    'Phuket': 'ภูเก็ต',
    'Mumbai': 'Bombay|मुंबई',
    'Bengaluru': 'Bangalore|ಬೆಂಗಳೂರು',
    'Chennai': 'Madras|சென்னை',
    'Kolkata': 'Calcutta|কলকাতা',
    'Ho Chi Minh City': 'Saigon|Sài Gòn|西贡|西貢|胡志明市',
    'Helsinki': 'Helsingfors',
    'Kyiv': 'Kiev|Київ|キーウ',
    'Kuala Lumpur': 'KL|吉隆坡市',
    'Mexico City': 'Ciudad de México|CDMX',
    'Saint Petersburg': 'St Petersburg|Санкт-Петербург|Leningrad|列宁格勒',
    'Athens': 'Athina|Αθήνα',
    'Lhasa': 'ལྷ་ས་',
    'Kathmandu': 'काठमाडौं',
    'Ulaanbaatar': 'Улаанбаатар',
    'Yerevan': 'Երևան',
    'Tbilisi': 'თბილისი',
    'Yangon': 'Rangoon|ရန်ကုန်',
    'Phnom Penh': 'ភ្នំពេញ',
    'Addis Ababa': 'አዲስ አበባ',
    'Vientiane': 'ວຽງຈັນ',
    'Hanoi': 'Hà Nội',
    'Osaka': 'Ōsaka|大阪市|오사카',
    'São Paulo': 'Sao Paulo|聖保羅市',
    'Auckland': '奥克兰|奧克蘭',
    'Wenchang': '文昌市|海南文昌',
    'Jiuquan': '酒泉市',
    'Baikonur': 'Baykonur|Байқоңыр|байконур',
}


def selected(p):
    if not p['WIKIDATAID'] or p['WIKIDATAID'] in {'Q51695', 'Q864885'}:
        return False
    return (p['SCALERANK'] <= 3 or p['ADM0CAP'] or p['WORLDCITY'] or p['POP_MAX'] >= 1_000_000
            or p['NAME_EN'] in EXTRA.get(p['ISO_A2'], '').split('|'))


def clean(name):
    return unicodedata.normalize('NFC', ' '.join(name.split()))


def row(lat, lon, cc, name, labels, aliases):
    if not (-90 <= lat <= 90 and -180 <= lon <= 180 and re.fullmatch('[A-Z]{2}', cc)):
        raise ValueError((lat, lon, cc, name))
    if len(labels) != len(LANGS) or not all(labels) or not name:
        raise ValueError('Incomplete names for ' + name)
    terms = [f'{lat:.6f}', f'{lon:.6f}', cc, name]
    terms += [key + '=' + clean(value) for key, value in zip(LANGS, labels)]
    seen = {clean(s).casefold() for s in [name, *labels]}
    variants = [*aliases, *ALIASES.get(name, '').split('|')]
    if cc in ('CN', 'TW'):
        for value in labels[:2]:
            if value and not value.endswith(('区', '區', '县', '縣')):
                variants.append(value[:-1] if value.endswith('市') else value + '市')
    for variant in variants:
        if not variant:
            continue
        value = clean(variant)
        if value and value.casefold() not in seen:
            terms.append('=' + value)
            seen.add(value.casefold())
    if any('\t' in field or '\n' in field or field.count('=') > 1 for field in terms):
        raise ValueError('Malformed field for ' + name)
    return '\t'.join(terms)


def generate(data):
    if hashlib.sha256(data).hexdigest() != SHA256:
        raise ValueError('Unexpected Natural Earth file. Expected v5.1.2 GeoJSON.')
    rows = {}
    for feature in json.loads(data)['features']:
        p = feature['properties']
        if not selected(p):
            continue
        item = p['WIKIDATAID']
        name, lat, lon = p['NAME_EN'], p['LATITUDE'], p['LONGITUDE']
        if item in FEATURED:
            _, name, lat, lon = FEATURED[item]
        cc = {'Q168652': 'SO', 'Q25270': 'XK'}.get(item, p['ISO_A2'])
        aliases = [p['NAME_EN'], p['NAME'], p['NAMEASCII']]
        if name in ('Suzhou', 'Yulin') and cc == 'CN':
            name += ', ' + p['ADM1NAME']
        labels = [p[COLUMNS[lang]] for lang in LANGS]
        if item in rows:
            raise ValueError('Duplicate place ' + item)
        rows[item] = row(lat, lon, cc, name, labels, aliases)
    for item, _, cc, name, lat, lon, labels in ADDITIONS:
        rows[item] = row(lat, lon, cc, name, labels.split('|'), [])
    # Keep the featured cities at the top, then browse alphabetically.
    result = [rows.pop(key) for key in FEATURED]
    result += sorted(rows.values(), key=lambda line: line.split('\t', 4)[3].casefold())
    return ('\n'.join(result) + '\n').encode('utf-8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, help='Optional local copy of the pinned GeoJSON')
    parser.add_argument('--check', action='store_true', help='Verify without changing the TSV')
    args = parser.parse_args()
    if args.source:
        data = args.source.read_bytes()
    else:
        with urlopen(SOURCE, timeout=60) as response:
            data = response.read()
    content = generate(data)
    if args.check:
        if OUTPUT.read_bytes().replace(b'\r\n', b'\n') != content:
            raise SystemExit('Places.tsv does not match the source data')
    else:
        OUTPUT.parent.mkdir(parents=True, exist_ok=True)
        OUTPUT.write_bytes(content)
    print(content.count(b'\n'), 'cities,', len(LANGS) + 1, 'label columns,', len(content), 'bytes')


if __name__ == '__main__':
    main()
