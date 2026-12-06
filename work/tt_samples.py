"""Collect a few real payload samples for every MonoBehaviour class.

The layouts have to be fitted against actual bytes, so this pass walks the
bundles once and keeps up to N payloads per class:
    out/p2/tt/samples.jsonl  {"cls","ns","size","hex"}

Run:  python work/tt_samples.py [per_class]
"""
import sys, os, json, sqlite3, binascii, time
from concurrent.futures import ProcessPoolExecutor

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
OUT = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')

_U = None


def _init():
    global _U
    if _U is None:
        import exa_ab
        exa_ab.install()
        import UnityPy
        _U = UnityPy


def work(job):
    """job = (rel, path, [(class, ns, pid), ...]) -> [(cls, ns, size, hex)]"""
    rel, path, wanted = job
    want = {pid: (cls, ns) for cls, ns, pid in wanted}
    out = []
    try:
        env = _U.load(path)
    except Exception:
        return out
    for o in env.objects:
        if o.class_id != 114:
            continue
        info = want.get(o.path_id)
        if not info:
            continue
        try:
            d = o.get_raw_data()
        except Exception:
            continue
        out.append((info[0], info[1], len(d), binascii.hexlify(d).decode(), rel, o.path_id))
    return out


def main():
    per_class = int(sys.argv[1]) if len(sys.argv) > 1 else 3
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    rows = con.execute("""SELECT bundle, path_id, cls, COALESCE(ns,'') FROM mb
                          WHERE cls IS NOT NULL""").fetchall()
    by_class = {}
    for bundle, pid, cls, ns in rows:
        by_class.setdefault((cls, ns), []).append((bundle, pid))
    need = {}
    by_bundle = {}
    for key, lst in by_class.items():
        # Spread the picks over the whole list: taking the first rows would
        # sample only the bundles that happen to come first, and a class can
        # look completely different in a scene chunk than in a prefab.
        stride = max(1, len(lst) // per_class)
        picked = 0
        for i in range(0, len(lst), stride):
            bundle, pid = lst[i]
            by_bundle.setdefault(bundle, []).append((key[0], key[1], pid))
            picked += 1
            if picked >= per_class:
                break
        need[key] = picked

    print('classes', len(need), 'bundles', len(by_bundle), 'payloads wanted', sum(need.values()))

    jobs = []
    for src, base in (('hot', HOT), ('apk', APK)):
        for bundle, wanted in by_bundle.items():
            p = os.path.join(base, bundle)
            if os.path.exists(p):
                jobs.append((bundle, p, wanted))
    print('resolved bundles', len(jobs))

    t0 = time.time()
    got = 0
    with open(OUT, 'w', encoding='utf-8') as f, ProcessPoolExecutor(max_workers=6, initializer=_init) as ex:
        for k, res in enumerate(ex.map(work, jobs, chunksize=8)):
            for cls, ns, size, hx, bundle, pid in res:
                f.write(json.dumps({'cls': cls, 'ns': ns, 'size': size, 'hex': hx,
                                    'b': bundle, 'pid': pid}) + '\n')
                got += 1
            if (k + 1) % 500 == 0:
                print(f'  {k+1}/{len(jobs)} bundles, {got} payloads, {time.time()-t0:.0f}s', flush=True)
    print('wrote', got, 'payloads in', round(time.time() - t0), 's')

    # Keep up to `per_size` payloads per distinct size: sizes constrain the
    # layout, but values constrain *which* layout -- a field that decodes to a
    # random-looking float in one instance and to 1.0 in the next is misplaced,
    # and one instance alone cannot show that.
    keep = int(sys.argv[2]) if len(sys.argv) > 2 else 6
    per_size = int(sys.argv[3]) if len(sys.argv) > 3 else 2
    best = {}
    order = []
    for line in open(OUT, encoding='utf-8'):
        r = json.loads(line)
        key = (r['cls'], r['ns'])
        cap = best.setdefault(key, {})
        if len(cap) >= keep:
            continue
        bucket = cap.setdefault(r['size'], [])
        if len(bucket) >= per_size:
            continue
        bucket.append(line)
        order.append(key)
    with open(OUT, 'w', encoding='utf-8') as f:
        for key in dict.fromkeys(order):
            for bucket in best[key].values():
                for line in bucket:
                    f.write(line)
    print('kept', sum(len(v) for b in best.values() for v in b.values()), 'payloads across',
          len(best), 'classes (max', keep, 'sizes x', per_size, 'each)')


if __name__ == '__main__':
    main()
