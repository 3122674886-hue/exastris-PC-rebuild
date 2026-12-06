"""Compare two fit reports by how much garbage they decode into real bytes.

For every class that both reports call solved, decode its samples with the
report's own tree and count values that cannot be real:
    bad_float  -- non-finite, |v| > 1e6, or a denormal-sized non-zero float
    bad_bool   -- a bool byte that is neither 0 nor 1
    bad_pptr   -- a PPtr whose pid is not an object of the file it points into
    bad_end    -- the layout does not land exactly on the object end

Usage:  python work/tt_quality.py <report_a.json> <report_b.json>
"""
import sys, os, json, collections

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')):
    if p not in sys.path:
        sys.path.insert(0, p)

import tt_sem
import tt_fit6 as F


def tree_to_fields(tree):
    """The report stores dumped nodes; reuse the shared field builder."""
    from tt_tree import TypeNode

    def build(d):
        n = TypeNode(d['name'], d['kind'], d.get('size') or 0, d.get('align') or 1,
                     cls=d.get('cls'))
        n.elem = build(d['elem']) if d.get('elem') else None
        n.children = [build(c) for c in (d.get('children') or [])]
        return n

    return [build(d) for d in tree]


def measure(report, samples, pids, ext):
    counts = collections.Counter()
    per_class = {}
    for key, rec in report.items():
        if rec.get('status') not in ('ok', 'weak', 'poor'):
            continue
        tree = rec.get('tree')
        if not tree:
            continue
        rows = samples.get(key) or []
        if not rows:
            continue
        fields = tree_to_fields(tree)
        bad = collections.Counter()
        for blob, bundle, _pid in rows:
            start, hdr_bad, _ = F.decode_header(blob, None)
            if start is None or hdr_bad:
                continue
            resolve = ext.resolver(bundle) if bundle else None
            c_of = ext.class_of(bundle) if bundle else None
            pos = start
            for f in fields:
                pos = tt_sem.align_up(pos, f.align)
                p, h, s, v = tt_sem.decode(f, blob, pos, {
                    'pids': pids(bundle) if bundle else set(),
                    'pptr_target': resolve, 'class_of': c_of}) if resolve else \
                    tt_sem.decode(f, blob, pos, {'pids': pids(bundle) if bundle else set()})
                name = (f.cls or '').strip()
                if f.kind == 'pptr' and h:
                    bad['bad_pptr'] += 1
                elif name in ('float', 'double') and (h or s):
                    bad['bad_float'] += 1
                elif name == 'bool' and (h or s):
                    bad['bad_bool'] += 1
                elif h and f.kind != 'pptr':
                    bad['bad_other'] += 1
                pos = p
                if pos > len(blob):
                    break
            if tt_sem.align_up(pos, 4) != len(blob):
                bad['bad_end'] += 1
        if sum(bad.values()):
            per_class[key] = dict(bad)
            counts.update(bad)
    return counts, per_class


def main():
    a = json.load(open(sys.argv[1], encoding='utf-8'))
    b = json.load(open(sys.argv[2], encoding='utf-8'))
    samples = collections.defaultdict(list)
    for line in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8'):
        r = json.loads(line)
        key = (r['ns'] + '.' + r['cls']).lstrip('.')
        samples[key].append((bytes.fromhex(r['hex']), r.get('b'), r.get('pid')))
    pids = F.Pids()
    ext = F.Externals(pids)
    for label, rep in (('A ' + os.path.basename(sys.argv[1]), a), ('B ' + os.path.basename(sys.argv[2]), b)):
        counts, per_class = measure(rep, samples, pids, ext)
        objs = sum(1 for k in rep if rep[k].get('status') == 'ok')
        print(f'{label}: solved classes {objs}, garbage {dict(counts) or 0}, worst:')
        for key, c in sorted(per_class.items(), key=lambda kv: -sum(kv[1].values()))[:5]:
            print('   ', key, c)


if __name__ == '__main__':
    main()
