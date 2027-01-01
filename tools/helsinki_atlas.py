"""Build only central Helsinki into a specified staging directory.

This uses the same project tools and public data as the rest of the atlas.
A later vector release can differ in byte size, counts or map content.
"""
import argparse
from pathlib import Path
import runpy
import sys


def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('stage', type=Path, help='working directory for cache and PluginData')
    ap.add_argument('--snapshot', default='20261227_080001_pt', help='OpenFreeMap snapshot identifier or current')
    args = ap.parse_args()
    tools = next(parent/'tools' for parent in Path(__file__).resolve().parents if (parent/'tools/pack.py').is_file())
    sys.path.insert(0, str(tools))
    import pack
    pack.work = args.stage.resolve() / 'cache'
    pack.out = args.stage.resolve() / 'PluginData' / 'Atlas'
    pack.work.mkdir(parents=True, exist_ok=True)
    pack.out.mkdir(parents=True, exist_ok=True)
    if args.snapshot == 'current':
        pack.template = pack.request('https://tiles.openfreemap.org/planet').json()['tiles'][0]
    else:
        if not args.snapshot.replace('_','').isalnum():
            raise ValueError('Invalid OpenFreeMap snapshot ID')
        pack.template = 'https://tiles.openfreemap.org/planet/' + args.snapshot + '/{z}/{x}/{y}.pbf'
    stamp = pack.work / 'helsinki-source.txt'
    if stamp.exists() and stamp.read_text(encoding='utf-8') != pack.template:
        raise ValueError('Use a separate staging directory for each vector snapshot')
    stamp.write_text(pack.template, encoding='utf-8')
    keys = {f'{x}-{y}' for x in range(9324, 9330) for y in range(4739, 4746)}
    if any(p.stem not in keys for p in pack.out.glob('*.rcz')):
        raise ValueError('Expected a separate Helsinki staging directory')
    for key in sorted(keys):
        x, y = map(int, key.split('-'))
        if not (pack.out / (key + '.rcz')).is_file():
            pack.build((x,y,False))
    runpy.run_path(str(tools / 'cover.py'), run_name='__main__')
    masks = {p.stem for p in (pack.out.parent/'Cover').glob('*.wc')}
    if masks != keys:
        raise ValueError(f'Mismatched cover files {masks ^ keys}')
    print('Built 42 Helsinki pairs under', pack.out.parent)


if __name__=='__main__':
    main()
