"""Pull specific instances of one class and try to tile each record exactly.

If a class has several distinct record sizes, a size that *does* tile with the
full field list tells us what the other sizes are missing, which is far more
informative than staring at one unlucky instance.

    python work/tt_one.py SceneItemSpawnNode [limit]
"""
import sys
import os
import json
import sqlite3
import binascii

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab
exa_ab.install()
import UnityPy

from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import decode_header
from tt_stream import consume, solve_stream
from tt_tile import tile

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')


def bundle_path(rel):
    for base in (HOT, APK):
        p = os.path.join(base, rel)
        if os.path.exists(p):
            return p
    return None


def main():
    cls = sys.argv[1]
    limit = int(sys.argv[2]) if len(sys.argv) > 2 else 12
    ns = sys.argv[3] if len(sys.argv) > 3 else ''
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    td = tb.resolve(cls, ns)
    fields = tb.fields_of(td)
    print(f'{cls}: {len(fields)} fields')

    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    rows = con.execute(
        "select bundle, path_id, size from mb where cls=? and ns is ? "
        "group by size, bundle order by size", (cls, ns or None)).fetchall()
    seen_size = {}
    for bundle, pid, size in rows:
        if seen_size.get(size, 0) >= 2 or len(seen_size) > 4:
            continue
        p = bundle_path(bundle)
        if not p:
            continue
        try:
            env = UnityPy.load(p)
        except Exception:
            continue
        for o in env.objects:
            if o.path_id != pid:
                continue
            blob = o.get_raw_data()
            start = decode_header(blob, None)[0]
            sols, left = tile(fields, blob, start, len(blob))
            ok = len(set(range(len(fields))) - set()) and sols
            print(f'  {bundle[-46:]} size={len(blob)} start={start} solutions={len(sols)} budget_left={left}')
            if sols:
                for i, a, b in sols[0]:
                    print(f'     {fields[i].name:34s} {a:4d}..{b:4d}')
            seen_size[size] = seen_size.get(size, 0) + 1
            break
        if sum(seen_size.values()) >= limit:
            break


if __name__ == '__main__':
    main()
