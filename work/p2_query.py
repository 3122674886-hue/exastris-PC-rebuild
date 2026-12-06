"""Query the P2 identity database (out/p2/exastris.sqlite).

Usage (plain python 3.9+, no UniTyPy needed):
  python work/p2_query.py asset m_hero_01_hair_sp0
  python work/p2_query.py guid 3f2b...
  python work/p2_query.py file artres/characters/animal/al_1002/al_1002_idle
  python work/p2_query.py bundle assets/artres/characters/animal/al_1002/ac_al_1002.controller.ab
  python work/p2_query.py stats
"""
import sqlite3, sys, os, json

DB = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                  'out', 'p2', 'exastris.sqlite')


def con():
    c = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    c.row_factory = sqlite3.Row
    return c


def show(rows, limit=40):
    rows = list(rows)
    for r in rows[:limit]:
        print('  ' + ' | '.join(f'{k}={r[k]}' for k in r.keys() if r[k] not in (None, '')))
    if len(rows) > limit:
        print(f'  ... {len(rows)-limit} more')


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return
    cmd = sys.argv[1]
    arg = ' '.join(sys.argv[2:])
    c = con()
    if cmd == 'asset':
        q = "SELECT asset_path, guid, bundle, class_name, file FROM asset WHERE asset_path LIKE ? LIMIT 200"
        show(c.execute(q, (f'%{arg}%',)))
    elif cmd == 'guid':
        for t in ('asset', 'object'):
            q = f"SELECT * FROM {t} WHERE guid LIKE ?" if t == 'asset' else None
            if q:
                show(c.execute(q, (f'{arg}%',)))
    elif cmd == 'file':
        show(c.execute("SELECT path, bundle, path_id, ext, size, md5, dup_of FROM file WHERE path LIKE ? LIMIT 200",
                       (f'%{arg}%',)))
    elif cmd == 'bundle':
        r = c.execute('SELECT * FROM bundle WHERE path=?', (arg,)).fetchone()
        if not r:
            r = c.execute('SELECT * FROM bundle WHERE path LIKE ? LIMIT 1', (f'%{arg}%',)).fetchone()
        if r:
            for k in r.keys():
                print(f'{k:8s} {r[k]}')
            print('-- objects')
            show(c.execute('SELECT path_id, class_name FROM object WHERE bundle=? LIMIT 20', (r['path'],)))
            print('-- depends on')
            show(c.execute('SELECT dep_cab, dep_bundle FROM dep WHERE bundle=? LIMIT 20', (r['path'],)))
            print('-- referenced by')
            show(c.execute('SELECT bundle FROM dep WHERE dep_bundle=? LIMIT 20', (r['path'],)))
        else:
            print('not found')
    elif cmd == 'stats':
        q = c.execute
        print('bundles', q('SELECT COUNT(*) FROM bundle').fetchone()[0])
        print('objects', q('SELECT COUNT(*) FROM object').fetchone()[0])
        print('assets ', q('SELECT COUNT(*) FROM asset').fetchone()[0])
        print('files  ', q('SELECT COUNT(*) FROM file').fetchone()[0])
        print('dups   ', q('SELECT COUNT(*) FROM file WHERE dup_of IS NOT NULL AND dup_of<>path').fetchone()[0])
        for r in q('SELECT class_name, COUNT(*) c FROM object GROUP BY class_name ORDER BY c DESC LIMIT 10'):
            print(f'  {r[0]:24s} {r[1]}')
    else:
        print(__doc__)


if __name__ == '__main__':
    main()
