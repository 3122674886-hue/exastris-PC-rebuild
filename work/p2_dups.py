"""Export duplicate file groups from the P2 database -> out/p2/dups.json.

A group is a set of files with identical content (md5). `keep` is the canonical
copy (shortest path); every other member is reclaimable if you hardlink or drop
it. Sizes are bytes on disk.
"""
import sqlite3, json, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
OUT = os.path.join(ROOT, 'out', 'p2', 'dups.json')


def main():
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    con.row_factory = sqlite3.Row
    groups = []
    total_waste = 0
    rows = con.execute('''SELECT md5, COUNT(*) c, SUM(size) s, MIN(size) one
                          FROM file WHERE md5 IS NOT NULL
                          GROUP BY md5 HAVING c > 1 ORDER BY (c-1)*one DESC''').fetchall()
    print('duplicate groups:', len(rows))
    for r in rows:
        members = [x[0] for x in con.execute(
            'SELECT path FROM file WHERE md5=? ORDER BY LENGTH(path), path', (r['md5'],))]
        keep, dups = members[0], members[1:]
        waste = len(dups) * r['one']
        total_waste += waste
        groups.append({'md5': r['md5'], 'size': r['one'], 'count': len(members),
                       'waste': waste, 'keep': keep, 'dups': dups})
    doc = {
        'generated_for': 'Ex Astris PC reconstruction / P2',
        'total_duplicate_groups': len(groups),
        'total_waste_bytes': total_waste,
        'total_waste_mb': round(total_waste / 1048576, 1),
        'groups': groups,
    }
    with open(OUT, 'w', encoding='utf-8') as f:
        json.dump(doc, f, ensure_ascii=False, indent=1)
    print(f'wrote {OUT}: {len(groups)} groups, {doc["total_waste_mb"]} MB reclaimable')
    for g in groups[:5]:
        print(f"  {g['count']}x {g['size']}B keep={g['keep']}")


if __name__ == '__main__':
    main()
