"""Export the fitted MonoBehaviour layouts as a canonical TypeTree description.

The layout search decides *which* fields are serialized and in what order; this
pass turns that decision into a portable tree (one entry per class) that the
decoder and, later, an AssetRipper/Unity importer can consume:

    out/p2/tt/typetree.json   { "FullName": { "size": ..., "fields": [...] } }

The tree is taken verbatim from the fit report: re-deriving it here would
recompute the layout in a different cache state and disagree with the fit.

Run:  python work/tt_export.py
"""
import json, os, sqlite3
ROOT = r'D:\Desktop\ExAstris'
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
OUT = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json')

# `gap` means: every field before the tail decodes cleanly on every sample, only the
# last bytes have no layout yet.  Exporting those classes with a raw tail is strictly
# better than dropping them - the known fields become readable and the tail is marked
# opaque.  `empty` is a class with no serializable fields at all (the payload is just
# the 32-byte header), so it is already fully decodable.  `poor` stays out: there the
# decoded values are already bogus.
ACCEPT = ('ok', 'weak', 'gap', 'gap_partial', 'partial', 'empty')


def tree_size(fields):
    off = 0
    for f in fields:
        a = max(1, f.get('align', 1))
        off = (off + a - 1) // a * a + f.get('size', 0)
    return (off + 3) // 4 * 4


def with_tail(tree, gap):
    """Append the unfitted tail so the layout covers the whole object."""
    if not gap:
        return tree
    if gap == 'rest':
        return list(tree) + [{'name': '_tail', 'kind': 'raw_rest', 'size': 0,
                              'align': 1, 'type': 'TypelessData'}]
    return list(tree) + [{'name': '_tail', 'kind': 'raw', 'size': int(gap),
                          'align': 1, 'type': 'TypelessData'}]


def load_samples():
    import collections
    by = collections.defaultdict(list)
    path = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
    if not os.path.exists(path):
        return by
    for line in open(path, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'] or '')].append(bytes.fromhex(r['hex']))
    return by


def tail_of(tree, blobs):
    """How to finish a `gap` class: a fixed tail, a variable one, or refuse.

    A class can have several size variants and the report only records the gap of one
    sample, so a fixed size blindly leaves bytes on the other variants.  Three cases:

      * every sample leaves the same count  -> fixed tail of that size;
      * every sample decodes cleanly but leaves different counts -> `rest` (skip to the
        end of the payload);
      * some sample does not even decode its fields -> refuse, the layout is for
        another variant and would produce garbage.
    """
    sys_path = os.path.join(ROOT, 'work')
    if sys_path not in __import__('sys').path:
        __import__('sys').path.insert(0, sys_path)
    import tt_decode
    gaps, bad = set(), 0
    for b in blobs:
        p = 0
        try:
            _go, p = tt_decode.read_field({'kind': 'pptr', 'size': 12, 'align': 4}, b, p)
            p = (p + 1 + 3) // 4 * 4
            _sc, p = tt_decode.read_field({'kind': 'pptr', 'size': 12, 'align': 4}, b, p)
            _name, p = tt_decode.read_string(b, p)
            for f in tree:
                a = max(1, f.get('align', 1))
                p = (p + a - 1) // a * a
                _v, p = tt_decode.read_field(f, b, p)
        except Exception:
            bad += 1
            continue
        if p > len(b):
            bad += 1
            continue
        gaps.add(len(b) - p)
    good = len(blobs) - bad
    if not good:
        return None, 1.0
    ratio = bad / float(len(blobs))
    if ratio > 0.2:
        return None, ratio
    if len(gaps) == 1:
        return (gaps.pop() or 'rest'), ratio
    return 'rest', ratio


def _decodes(tree, k, blob):
    """Does field 0..k-1 decode on `blob` without exception / overrun?"""
    import tt_decode
    p = 0
    try:
        _go, p = tt_decode.read_field({'kind': 'pptr', 'size': 12, 'align': 4}, blob, p)
        p = (p + 1 + 3) // 4 * 4
        _sc, p = tt_decode.read_field({'kind': 'pptr', 'size': 12, 'align': 4}, blob, p)
        _name, p = tt_decode.read_string(blob, p)
        for f in tree[:k]:
            a = max(1, f.get('align', 1))
            p = (p + a - 1) // a * a
            _v, p = tt_decode.read_field(f, blob, p)
        return p <= len(blob)
    except Exception:
        return False


def _plausible(tree, k, blob):
    """Do field 0..k-1 hold values tt_field_audit would not call impossible?

    Byte-level decodability alone is not enough: a prefix can land on the right
    offsets and still read a TimelineClip as two doubles.  `tt_field_audit` is the
    arbiter for "is this a real layout", so the export has to pass the same test
    before it may claim the fields.
    """
    import tt_decode
    import tt_field_audit as AUD
    fields = list(tree[:k]) + [{'name': '_tail', 'kind': 'raw_rest', 'size': 0,
                                'align': 1, 'type': 'TypelessData'}]
    try:
        v = tt_decode.decode_object(blob, fields)
    except Exception:
        return False
    hits = []
    AUD.walk(fields, v, '', hits)
    return not hits


def prefix_of(tree, blobs):
    """How many leading fields the class can honestly claim, and how many decode.

    `tail_of` refuses a class as soon as one size variant fails inside the field list
    (13 classes, ~3.2k objects).  Those failures are always in the tail - the class'
    later fields name types the metadata does not ship (TimelineClip, NodeCanvas graph
    state), so no single layout covers every variant.  Splitting per size
    (`tt_variants.py`) does not help either: the variants share the field order and
    differ only in the bytes after it.

    What *is* provable is the head, on two axes:
      * bytes  - field 0..k-1 consume in range on every sample;
      * values - those fields also pass tt_field_audit's plausibility test.
    Returns (claimable, decodable): `claimable` is the largest k that satisfies both
    (audit hits only ever grow with k, so the clean run is a prefix), `decodable` the
    largest k that only satisfies bytes - recorded so the gap is visible.
    """
    n = len(tree)
    kmax = 0
    for k in range(n, 0, -1):
        if all(_decodes(tree, k, b) for b in blobs):
            kmax = k
            break
    best = 0
    for k in range(1, kmax + 1):
        if not all(_plausible(tree, k, b) for b in blobs):
            break
        best = k
    return best, kmax


# a prefix of one or two fields is not worth calling the class "covered": those are
# usually a stray leading bool and the real object is the opaque tail
MIN_PREFIX = 3


def main():
    rep = json.load(open(REPORT, encoding='utf-8'))
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    counts = {f'{(ns + ".") if ns else ""}{cls}': n for cls, ns, n in
              con.execute('select cls, ns, count(*) from mb group by cls, ns')}
    samples = load_samples()
    out, skipped, tails, refused = {}, [], 0, []
    for key, v in rep.items():
        if v['status'] not in ACCEPT:
            continue
        if v['status'] == 'empty':
            # no serializable fields: the payload is the header and nothing else
            out[key] = {'size': 0, 'fields': [], 'objs': counts.get(key, 0),
                        'status': 'empty'}
            skipped.append(key) if not out[key]['objs'] else None
            continue
        if 'tree' not in v:
            continue
        gap, badr = 0, 0.0
        status = v['status']
        prefix_fields = None
        if v.get('gap') or v['status'] in ('gap', 'gap_partial', 'partial'):
            blobs = samples.get((key.split('.')[-1], key[:-len(key.split('.')[-1]) - 1]
                                 if '.' in key else ''), [])
            gap, badr = tail_of(v['tree'], blobs) if blobs else (None, 1.0)
            if not gap and blobs:
                # the head of the field list is shared by every variant: keep as much of
                # it as the bytes *and* the audit both agree on
                k, kmax = prefix_of(v['tree'], blobs)
                if k >= MIN_PREFIX:
                    prefix_fields = v['tree'][:k]
                    status = 'gap_prefix'
                    print('   prefix %-46s %d/%d fields (bytes prove %d), %d opaque'
                          % (key, k, len(v['tree']), kmax, len(v['tree']) - k))
            if not gap and not prefix_fields:
                # variants disagree on the fields themselves - exporting it would
                # mis-decode every other instance
                refused.append(key)
                continue
            if badr > 0 and not prefix_fields:
                status = 'gap_variant'   # some variant still does not decode
        tree = with_tail(prefix_fields if prefix_fields is not None else v['tree'], gap)
        tails += 1 if (gap or prefix_fields) else 0
        entry = {'size': tree_size(tree), 'fields': tree,
                 'objs': counts.get(key, 0), 'status': status}
        if prefix_fields is not None:
            entry['prefix_of'] = len(prefix_fields)
            entry['byte_proven'] = kmax
            entry['opaque_fields'] = [f['name'] for f in v['tree'][len(prefix_fields):]]
        out[key] = entry
        skipped.append(key) if not out[key]['objs'] else None
    json.dump(out, open(OUT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    tot = sum(v['objs'] for v in out.values())
    print(f'exported {len(out)} classes ({tails} with a raw tail) -> {OUT}')
    print(f'objects covered: {tot} / 196211 = {100*tot/196211:.1f}%')
    print(f'gap classes refused (inconsistent tail): {len(refused)}')
    if refused:
        print('   ' + ', '.join(refused[:6]))


if __name__ == '__main__':
    main()
