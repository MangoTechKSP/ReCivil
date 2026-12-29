"""Audit the completed-tower target against the baked model register."""
import argparse
import csv
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def rows(name, sep):
    with (ROOT / 'Checks' / name).open(encoding='utf-8-sig', newline='') as src:
        return list(csv.DictReader(src, delimiter=sep))


def check():
    targets = rows('tallest.tsv', '\t')
    inventory = {row['id']: row for row in rows('landmarks.csv', ',')}
    if len(targets) != 50 or len({(r['city'], r['tower']) for r in targets}) != 50:
        raise ValueError('Expected 50 distinct towers')
    linked, pending = set(), []
    previous = 0
    for slot, row in enumerate(targets, 1):
        rank = int(row['place'])
        if rank not in (previous, slot) or rank < 1:
            raise ValueError('Bad rank at ' + row['tower'])
        previous = rank
        key, component = row['model'], row['component']
        if key == '-':
            pending.append(row['tower'])
            continue
        if key not in inventory or int(inventory[key]['near']) == 0:
            raise ValueError('No baked geometry for ' + key)
        if component != '-' and (key != 'Petronas' or component not in ('1', '2')):
            raise ValueError('Unverified compound model ' + key)
        if (key, component) in linked:
            raise ValueError('Duplicate geometry ' + key)
        linked.add((key, component))
    print(f'{len(linked)} tower links across {len({k for k, _ in linked})} sites, '
          f'{len(pending)} unlinked. A link is not visual approval.')
    if pending:
        print('Missing: ' + ', '.join(pending))
    return pending


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--require-all', action='store_true')
    args = parser.parse_args()
    if check() and args.require_all:
        raise SystemExit(1)
