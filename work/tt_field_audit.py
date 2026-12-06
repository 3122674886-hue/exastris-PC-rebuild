r"""Field-level plausibility gate for the fitted TypeTree.

The fitter proves a layout *consumes* the right bytes; it does not prove the bytes are
assigned to the right field types.  A float field holding 1e-45 or an int field holding
10^9 where a float's bits were read is the signature of a swapped assignment, and that
is exactly what the AssetRipper export showed on `BezierSpline` / `NavMeshSurface`.

This walks every class we exported, decodes its real samples, and applies value-domain
rules per declared type.  It needs no AssetRipper run, so it can gate every change:

    python work/tt_field_audit.py                 # summary
    python work/tt_field_audit.py --classes 20    # worst offenders
    python work/tt_field_audit.py --class NAME    # one class in detail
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
import tt_decode as D  # noqa: E402

TT = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json')
SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')

# A layer mask really is 2^30-ish, so anything named like one is exempt.
MASK_HINT = ('mask', 'layer', 'Layer')


def walk(fields, value, path, out):
    for f in fields:
        name = f.get('name') or ''
        if name not in value:
            continue
        v = value[name]
        p = path + name
        kind = f.get('kind')
        if kind == 'prim':
            t = f.get('type')
            if t in ('float', 'double') and isinstance(v, (int, float)):
                if v != 0 and abs(v) < 1e-30:
                    out.append((p, 'denormal-float', v))
                elif isinstance(v, float) and (v != v or v in (float('inf'), float('-inf'))):
                    out.append((p, 'nonfinite-float', v))
            elif t in ('int', 'uint', 'long', 'ulong', 'short', 'ushort') and isinstance(v, int):
                if abs(v) > 10 ** 7 and not any(h in name for h in MASK_HINT):
                    out.append((p, 'huge-int', v))
        elif kind == 'struct':
            t = f.get('type') or ''
            if t.startswith('UnityEngine.') and isinstance(v, dict):
                for k2, v2 in v.items():
                    if isinstance(v2, (int, float)) and v2 != 0 and abs(v2) < 1e-30:
                        out.append((p + '.' + str(k2), 'denormal-component', v2))
        elif kind == 'array':
            elem = f.get('elem') or {}
            if isinstance(v, list) and elem.get('kind') == 'struct':
                for i, item in enumerate(v[:50]):
                    if isinstance(item, dict):
                        walk([dict(elem, name=k) for k in item], item, '%s[%d].' % (p, i), out)



def walk_hits(fields, blob):
    """Decode one blob with `fields` and return its implausible-value hits."""
    try:
        value = D.decode_object(blob, fields)
    except Exception:
        return [('<decode>', 'error', 0)]
    hits = []
    walk(fields, value, '', hits)
    return hits


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--classes', type=int, default=12)
    ap.add_argument('--class', dest='only')
    a = ap.parse_args()
    tt = json.load(open(TT, encoding='utf-8'))
    samples = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        samples[(r['cls'], r['ns'] or '')].append(bytes.fromhex(r['hex']))

    rows = []
    nskip = 0
    for key, v in tt.items():
        if a.only and key != a.only:
            continue
        fields = v.get('fields') or []
        variants = v.get('variants') or []
        if not fields and not variants:
            continue
        cls = key.split('.')[-1]
        ns = key[:-len(cls) - 1] if key.endswith('.' + cls) else ''
        blobs = samples.get((cls, ns), [])
        if not blobs:
            continue
        bad = 0
        skipped = 0
        examples = []
        for b in blobs:
            fl = fields
            if variants:
                fl = next((x['fields'] for x in variants if x['size'] == len(b)), [])
            try:
                val = D.decode_object(b, fl)
            except Exception:
                # a class the decoder cannot even walk was invisible to this gate
                # (every typeref class was, until tt_decode learned the marker): count
                # it so a decoder regression cannot look like a clean audit
                skipped += 1
                continue
            hits = []
            walk(fl, val, '', hits)
            if hits:
                bad += 1
                if len(examples) < 2:
                    examples.append(hits[0])
        rows.append((key, bad, len(blobs) - skipped, v.get('objs', 0), examples))
        nskip += skipped
    tot = sum(r[2] for r in rows)
    bad = sum(r[1] for r in rows)
    # Coverage is the other half of the story and it must come from the same file the
    # decoder uses, not from tt_export.py's own print: the two disagreed by 35 classes
    # once because the export counted a class before it dropped it.
    import sqlite3
    con = sqlite3.connect('file:%s?mode=ro' % os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite'),
                          uri=True)
    mb_total = con.execute('select count(*) from mb where cls is not null').fetchone()[0]
    covered = sum(v.get('objs', 0) for v in tt.values())
    print('objects covered by typetree.json: %d / %d = %.1f%%  (unfitted %.1f%%)'
          % (covered, mb_total, 100.0 * covered / mb_total,
             100.0 * (mb_total - covered) / mb_total))
    print('classes audited: %d, samples: %d, samples with an implausible value: %d (%.1f%%)'
          % (len(rows), tot, bad, 100.0 * bad / tot if tot else 0))
    if nskip:
        print('samples skipped because they do not decode: %d' % nskip)
    clean = sum(1 for r in rows if r[1] == 0)
    print('classes fully clean: %d / %d (%.1f%%)' % (clean, len(rows), 100.0 * clean / len(rows)))
    print()
    for key, b, n, objs, ex in sorted(rows, key=lambda r: -(r[1] / r[2]))[:a.classes]:
        if not b:
            continue
        detail = '; '.join('%s=%s' % (p, v) for p, _k, v in ex[:2])
        print('   %-54s %2d/%-3d samples  objs=%-5d %s' % (key, b, n, objs, detail))


if __name__ == '__main__':
    main()
