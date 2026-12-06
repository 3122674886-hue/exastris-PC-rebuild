"""Fit v8: accept a layout that explains *most* instances instead of all of them.

Every earlier pass (tt_fit2..tt_fit7) intersects the per-sample solution sets and gives
up ('no_common_layout') as soon as one instance disagrees.  One outlier - a variant with
an extra trailing array, a prefab override, a sample that is really a different class -
then costs the whole class, which is exactly the profile of the biggest unfitted ones
(UnityEngine.UI.Text 3,522 objects, GamePlayTool.SceneItemSpawnNode 3,096,
DialogueTreeController 2,198).

Here the layout is derived from a few *smallest* samples (fewest optional fields) and
then scored against every sample; a class counts as fitted when the best layout consumes
>=90% of its instances exactly.  The ratio is recorded, so a layout that only explains
half the objects is visible instead of silently absent.

    python work/tt_fit8.py --top 30 [--min-exact 0.9] [--out out/p2/tt/fit_report8.json]
"""
import argparse
import collections
import io
import json
import os
import sqlite3
import sys
import time

ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta                            # noqa: E402
from tt_tree import TreeBuilder                   # noqa: E402
from tt_fit import decode_header, score_layout     # noqa: E402
from tt_drop import search_perm                   # noqa: E402

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')


def load_samples(only=None):
    by = collections.defaultdict(list)
    for line in io.open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        if only and r['cls'] not in only:
            continue
        by[(r['cls'], r['ns'] or '')].append(bytes.fromhex(r['hex']))
    return by


def candidates(fields, blobs, budget=5, window=2, max_ooo=2, per_sample=120):
    seen = collections.Counter()
    for b in sorted(blobs, key=len)[:4]:
        st = decode_header(b, None)[0]
        if st is None:
            continue
        for _ooo, route in search_perm(fields, b, st, budget, window, max_ooo, limit=per_sample):
            seen[tuple(fi for fi, inc in route if inc)] += 1
    return [list(seq) for seq, _ in seen.most_common(80)]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--top', type=int, default=30)
    ap.add_argument('--classes', default='', help='comma separated class names')
    ap.add_argument('--min-exact', type=float, default=0.9)
    ap.add_argument('--out', default=os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report8.json'))
    a = ap.parse_args()

    tb = TreeBuilder(Meta())
    want = [c for c in a.classes.split(',') if c]
    samples = load_samples(set(want) if want else None)
    old = json.load(io.open(os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json'), encoding='utf-8'))
    con = sqlite3.connect('file:%s?mode=ro' % DB, uri=True)
    counts = {}
    for c, n, k in con.execute('SELECT cls, ns, COUNT(*) FROM mb WHERE cls IS NOT NULL GROUP BY cls, ns'):
        counts[(c, n or '')] = counts.get((c, n or ''), 0) + k

    if want:
        targets = [(counts.get(k, 0), k) for k in counts if k[0] in want]
    else:
        targets = []
        for key, n in counts.items():
            st = old.get(key[0])
            st = st.get('status') if isinstance(st, dict) else None
            if st in ('no_common_layout', 'empty_mismatch', 'weak', 'poor'):
                targets.append((n, key))
    targets.sort(reverse=True)
    targets = targets[:a.top]
    print('classes to try: %d' % len(targets))

    out = {}
    gained = gained_objs = 0
    t0 = time.time()
    for n, (cls, ns) in targets:
        blobs = samples.get((cls, ns)) or []
        td = tb.resolve(cls, ns) if hasattr(tb, 'resolve') else tb.by_name(cls)
        fields = tb.fields_of(td) if td >= 0 else []
        st_old = old.get(cls)
        row = {'cls': cls, 'ns': ns, 'objects': n, 'samples': len(blobs),
               'old': st_old.get('status') if isinstance(st_old, dict) else None}
        if not blobs or not fields:
            row['new'] = 'no_sample' if not blobs else 'no_metadata'
            out[cls] = row
            continue
        best = None
        for seq in candidates(fields, blobs):
            lay = [fields[i] for i in seq]
            bad, exact = score_layout(lay, blobs, None)
            key = (-exact, bad)
            if best is None or key < best[0]:
                best = (key, lay, exact, bad)
        if best is None:
            row['new'] = 'no_layout'
            out[cls] = row
            print('  %-44s obj=%-6d samples=%-3d old=%-18s new=no_layout' % (cls, n, len(blobs), row['old']))
            continue
        _k, lay, exact, bad = best
        ratio = exact / max(1, len(blobs))
        row.update(exact_ratio=round(ratio, 3), violations=bad, layout=[f.name for f in lay])
        row['new'] = ('ok' if ratio >= a.min_exact else 'good' if ratio >= 0.7 else
                      'weak' if ratio >= 0.3 else 'poor')
        out[cls] = row
        if row['new'] in ('ok', 'good'):
            gained += 1
            gained_objs += n
        print('  %-44s obj=%-6d samples=%-3d old=%-18s new=%-5s exact=%.2f bad=%d' %
              (cls, n, len(blobs), row['old'], row['new'], ratio, bad))
    io.open(a.out, 'w', encoding='utf-8').write(json.dumps(out, ensure_ascii=False, indent=1))
    print('\nv8 fitted %d classes / %d objects in %.1fs -> %s' %
          (gained, gained_objs, time.time() - t0, a.out))


if __name__ == '__main__':
    main()
