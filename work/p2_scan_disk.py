"""Scan bundles that exist on disk but are missing from the catalog scan.

The catalog lists 19,493 bundles; the hot manifest lists 19,500 and the APK
adds a few more that never appear in the catalog (e.g. assets/shaders.ab, whose
5557 shader variants were extracted but had no bundle row).
"""
import sys, os, json, sqlite3, time
from concurrent.futures import ProcessPoolExecutor

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
SCAN = os.path.join(ROOT, 'out', 'p2', 'scan')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')

from p2_scan import scan_one, _init  # noqa: E402


def disk_bundles():
    out = []
    for src, base in (('hot', HOT), ('apk', APK)):
        for dp, dn, fn in os.walk(base):
            for f in fn:
                if f.endswith('.ab'):
                    p = os.path.join(dp, f)
                    rel = os.path.relpath(p, base).replace(os.sep, '/')
                    out.append((rel, (src, p)))
    return out


def main():
    have = {r[0] for r in sqlite3.connect(DB).execute('SELECT path FROM bundle')}
    disk = disk_bundles()
    print('disk bundles', len(disk), 'in db', len(have))
    missing = [j for j in disk if j[0] not in have]
    print('missing', len(missing))
    for m in missing[:12]:
        print('  ', m[0], m[1][0])
    if not missing:
        return
    t0 = time.time()
    with ProcessPoolExecutor(max_workers=6, initializer=_init) as ex:
        recs = list(ex.map(scan_one, missing, chunksize=4))
    fp = os.path.join(SCAN, 'disk_0.jsonl')
    with open(fp, 'w', encoding='utf-8') as f:
        for r in recs:
            f.write(json.dumps(r, ensure_ascii=False) + '\n')
    ok = sum(r.get('ok', 0) for r in recs)
    print(f'scanned {len(recs)} (ok {ok}) in {time.time()-t0:.0f}s -> {fp}')
    for r in recs:
        if not r.get('ok'):
            print('  FAIL', r['b'], r.get('err'))


if __name__ == '__main__':
    main()
