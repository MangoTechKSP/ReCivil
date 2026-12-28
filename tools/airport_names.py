"""Rebuild multilingual SPH search data from public-domain Wikidata labels.

Run from the repository root. The cache allows interruptible refreshes and
offline regeneration. Only the generated UTF-8 TSV is needed by ReCivil.
"""
import argparse
from collections import defaultdict
import csv
import gzip
import json
import math
from pathlib import Path
from opencc import OpenCC
import unicodedata
import re
import time
import urllib.parse
import urllib.request

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / 'GameData/ReCivil/PluginData'
QUERY = '''PREFIX wdt: <http://www.wikidata.org/prop/direct/>
PREFIX rdfs: <http://www.w3.org/2000/01/rdf-schema#>
SELECT ?code ?item ?gps ?iata ?city ?name ?airport WHERE {
VALUES ?code { CODES }
?item wdt:P239 ?code ; wdt:P625 ?gps .
OPTIONAL { ?item wdt:P238 ?iata }
{ ?item rdfs:label ?name . BIND("1" AS ?airport) } UNION { ?item wdt:P931 ?city . ?city rdfs:label ?name . BIND("0" AS ?airport) }
FILTER(LANG(?name) IN ("zh","zh-cn","zh-tw","zh-hans","zh-hant","ja","ru","de","it","es","fr","pt","en","ko","ar","hi","th","tr","nl","id","pl"))
}'''


def rows(cache, codes, download):
    import hashlib
    query = QUERY.replace('CODES', ' '.join(json.dumps(code) for code in codes))
    path = cache / (hashlib.sha256(query.encode()).hexdigest() + '.json.gz')
    if not path.exists():
        if not download:
            raise SystemExit(f'Missing {path}. Use --download first.')
        url = 'https://wikidata.demo.openlinksw.com/sparql?' + urllib.parse.urlencode({'query': query, 'format':'json'})
        req = urllib.request.Request(url, headers={
            'User-Agent': 'ReCivil-Airports/1.0 (https://github.com/MangoTechKSP/ReCivil)',
            'Accept': 'application/sparql-results+json', 'Accept-Encoding': 'gzip'})
        for retry in range(5):
            try:
                with urllib.request.urlopen(req, timeout=90) as response:
                    data = response.read()
                if data[:2] == b'\x1f\x8b':
                    data = gzip.decompress(data)
                result = json.loads(data)['results']['bindings']
                if not result:
                    raise ValueError('No labels returned')
                path.write_bytes(gzip.compress(data, mtime=0))
                time.sleep(5)
                break
            except (OSError, ValueError, KeyError) as exc:
                if retry == 4:
                    raise
                delay = 60 if getattr(exc, 'code', None) == 429 else 2**(retry+1)
                print('Retry', exc, 'after', delay, 'seconds', flush=True)
                time.sleep(delay)
    return json.loads(gzip.decompress(path.read_bytes()))['results']['bindings']


def collect(cache, download, source):
    with (DATA/'airports.tsv').open(encoding='utf-8-sig') as f:
        airports = {r[0]: r for r in csv.reader(f, delimiter='\t')}
    with source.open(encoding='utf-8-sig') as f:
        originals = {r['ident']: r for r in csv.DictReader(f) if r['ident'] in airports}
    alternate = {a['icao_code']: code for code, a in originals.items()
                 if a['icao_code'] and code != a['icao_code']}
    codes = sorted(airports)
    cache.mkdir(parents=True, exist_ok=True)
    by_code = defaultdict(lambda: defaultdict(set))
    batches = [codes[i:i+240] for i in range(0, len(codes), 240)]
    if alternate:
        batches.append(sorted(alternate))
    for batch in batches:
        print('Processing', batch[0], batch[-1], flush=True)
        for entry in rows(cache, batch, download):
            code = entry['code']['value']
            code = alternate.get(code, code)
            row = airports[code]
            # Protect against reused ICAO identifiers and records for obsolete aerodromes.
            gps = re.fullmatch(r'POINT\(([-0-9.]+) ([-0-9.]+)\)', entry['gps']['value'].upper().replace('POINT (','POINT('))
            if not gps:
                continue
            lon, lat = map(float, gps.groups())
            dx = (lon - float(row[4]) + 180) % 360 - 180
            if math.hypot(dx*math.cos(math.radians(lat)), lat-float(row[3]))*111195 > 12000:
                continue
            if 'iata' in entry and row[14] != '-' and entry['iata']['value'] != row[14]:
                continue
            kind = 'A' if entry['airport']['value']=='1' else 'C'
            qid = entry['item' if kind=='A' else 'city']['value'].split('/')[-1]
            lang = entry['name']['xml:lang']
            name = ' '.join(entry['name']['value'].split())
            if name and not any(c in name for c in '<>\t'):
                by_code[code][kind, qid].add((lang, name))
    return by_code, airports, originals


def key(value):
    return ''.join(c for c in unicodedata.normalize('NFKD', value.casefold()) if c.isalnum())


def generate(found, airports, source):
    simp, trad = OpenCC('t2s'), OpenCC('s2t')
    places = defaultdict(list)
    for line in (ROOT/'src/Places/Places.tsv').read_text(encoding='utf-8-sig').splitlines():
        fields = line.split('\t')
        places[fields[2], key(fields[3])].append(fields)
    overrides = {line.split('\t', 1)[0]: line for line in
                 (ROOT/'tools/spaceport-names.tsv').read_text(encoding='utf-8').splitlines()}
    output = []
    translated = chinese = city_count = 0
    for code, airport in sorted(airports.items()):
        if code in overrides:
            output.append(overrides[code])
            continue
        entry = source[code]
        aliases = {entry['name'], entry['municipality'], *entry['keywords'].split(',')}
        for place in places[airport[2], key(airport[15])]:
            if math.hypot(float(place[0])-float(airport[3]), float(place[1])-float(airport[4])) < 1.25:
                aliases.update(field.split('=', 1)[-1] for field in place[4:])
        names = {}
        items = []
        for (kind, qid), labels in sorted(found.get(code, {}).items()):
            items.append(kind+qid)
            for lang, label in sorted(labels):
                if kind == 'A':
                    names.setdefault(lang, label)
                aliases.add(label)
        if any(tag.startswith('C') for tag in items):
            city_count += 1
        zh = names.get('zh') or names.get('zh-hans') or names.get('zh-hant') or names.get('zh-cn') or names.get('zh-tw', '')
        zh_cn = simp.convert(names.get('zh-cn') or names.get('zh-hans') or zh)
        zh_tw = names.get('zh-tw') or names.get('zh-hant') or trad.convert(zh)
        if zh_cn:
            chinese += 1
        if names:
            translated += 1
        labels = [zh_cn, '', zh_tw] + [names.get(lang, '') for lang in ('ja','ru','es','fr','de','it','pt')]
        for value in [v for v in labels[:3] if v] + [v for pairs in found.get(code, {}).values() for lang, v in pairs if lang.startswith('zh')]:
            if re.search('[\u3400-\u9fff]', value) and not re.search('[\u3040-\u30ff]', value):
                for spelling in (simp.convert(value), trad.convert(value)):
                    aliases.add(spelling)
                    aliases.add(spelling.replace('国际机场','机场').replace('國際機場','機場'))
        aliases = {' '.join(a.split()) for a in aliases if a and '<' not in a and '>' not in a}
        aliases.difference_update(['', airport[1], airport[15], code, airport[14], *labels])
        output.append('\t'.join([code, entry['icao_code'], ','.join(items), *labels, *sorted(aliases)]))
    print('Airport labels:', translated, 'Chinese:', chinese, 'served-city labels:', city_count)
    return ('\n'.join(output)+'\n').encode('utf-8')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--download', action='store_true')
    parser.add_argument('--cache', type=Path, default=ROOT/'.work/swarm/airdata')
    parser.add_argument('source', type=Path, help='Original OurAirports airports.csv')
    options = parser.parse_args()
    data = generate(*collect(options.cache, options.download, options.source))
    (DATA/'airport-names.tsv').write_bytes(data)
