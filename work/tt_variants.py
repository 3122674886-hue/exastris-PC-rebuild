"""EXPERIMENTAL - did not converge on this data (see README.md section 5).

Fit one layout per size variant for the classes tt_export had to refuse.

A few classes serialize *different fields* depending on the variant (a track that
grows an array, a spawner with optional blocks).  No single field subset explains
every blob, so `tt_export.py` refuses them and they stay undecodable - about 1.1%
of the objects.  But every *size* is internally consistent, so a class can carry one
tree per size and the decoder picks by payload length.

    python work/tt_variants.py            # report only
    python work/tt_variants.py --apply    # merge into out/p2/tt/typetree.json
"""
import argparse
import collections
import json
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'),):
    if p not in sys.path:
        sys.path.insert(0, p)
import tt_decode as D            # noqa: E402
import tt_fit6 as F6             # noqa: E402

TT = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json')
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')
SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')

CTX = {}


def ctx():
    if not CTX:
        import sqlite3
        m = F6.Meta()
        tb = F6.TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
        pids = F6.Pids()
        CTX.update(tb=tb, pids=pids, ext=F6.Externals(pids),
                   con=sqlite3.connect(f'file:{DB}?mode=ro', uri=True))
        F6.set_resolver(F6.make_poly_resolver(tb))
    return CTX


def decode_ok(fields, blobs):
    for b in blobs:
        try:
            o = D.decode_object(b, fields)
        except Exception:
            return False
        if '_trailing' in o:
            return False
    return True


def fit_variants(key, blobs):
    c = ctx()
    cls = key.split('.')[-1]
    ns = key[:-len(cls) - 1] if key.endswith('.' + cls) else ''
    td = c['tb'].resolve(cls, ns)
    if td < 0:
        return None
    fields = c['tb'].fields_of(td)
    if not fields:
        return None
    groups = collections.defaultdict(list)
    for b in blobs:
        groups[len(b)].append(b)
    out = []
    for size, bs in sorted(groups.items()):
        st = F6.decode_header(bs[0], None)[0]
        if st is None:
            continue
        best = None
        for inc in sorted(F6.solve_stream(fields, bs[0], st, limit=4000, allow_gap=1))[:400]:
            lay = F6.layout_of(fields, inc)
            # These classes all need a gap: the typed fields are a prefix and the rest
            # of the payload is unexplained, so the variant tree ends in `raw_rest`.
            # Two blobs can share a size and still differ, so it only has to explain
            # the sample it was fitted from.
            full = list(lay) + [{'name': '_tail', 'kind': 'raw_rest', 'size': 0,
                                 'align': 1, 'type': 'TypelessData'}]
            if decode_ok(full, [bs[0]]):
                best = fulldeep = full
                break
        if best:
            out.append({'size': size, 'fields': [dict(f) for f in best]})
    return out or None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--apply', action='store_true')
    a = ap.parse_args()
    tt = json.load(open(TT, encoding='utf-8'))
    rep = json.load(open(REPORT, encoding='utf-8'))
    samples = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        samples[(r['cls'], r['ns'] or '')].append(bytes.fromhex(r['hex']))
    con = ctx()['con']
    counts = {f'{(ns + ".") if ns else ""}{cls}': n for cls, ns, n in
              con.execute('select cls, ns, count(*) from mb group by cls, ns')}
    todo = [k for k, v in rep.items()
            if k not in tt and 'tree' in v and v['status'] in ('gap', 'gap_partial', 'partial')]
    print('refused classes with a tree: %d' % len(todo))
    added = 0
    for key in sorted(todo, key=lambda k: -counts.get(k, 0)):
        cls = key.split('.')[-1]
        ns = key[:-len(cls) - 1] if key.endswith('.' + cls) else ''
        blobs = samples.get((cls, ns), [])
        if not blobs:
            continue
        vs = fit_variants(key, blobs)
        if not vs:
            print('   %-52s no per-size layout' % key)
            continue
        covered = sum(len([b for b in blobs if len(b) == v['size']]) for v in vs)
        add = counts.get(key, 0) * covered / float(len(blobs))
        added += add
        print('   %-52s variants=%-2d sizes=%s objs≈%.0f' %
              (key, len(vs), ','.join(str(v['size']) for v in vs[:6]), add))
        if a.apply:
            tt[key] = {'size': 0, 'fields': [], 'variants': vs,
                       'objs': counts.get(key, 0), 'status': 'variant'}
    print('objects gained ≈%.0f' % added)
    if a.apply:
        json.dump(tt, open(TT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        tot = sum(v['objs'] for v in tt.values())
        print('typetree now %d classes, %d objects = %.1f%%' % (len(tt), tot, 100 * tot / 196211))


if __name__ == '__main__':
    main()
