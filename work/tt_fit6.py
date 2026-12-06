"""Fit layouts with semantic validation.

Same search as tt_fit3 (streaming solver, intersection over samples), but the
ranking is (hard, soft, -exact, -dropped) instead of (bad, -exact, -dropped):
a layout that consumes the bytes exactly but decodes them into impossible
values loses to one that also makes sense as data.
"""
import sys, os, json, sqlite3, collections, time, math

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')):
    if p not in sys.path:
        sys.path.insert(0, p)

from mdata import Meta
from tt_tree import TreeBuilder, dump_node, TypeNode, layout
from tt_fit import decode_header
from tt_stream import solve_stream, layout_of, set_resolver, consume
import tt_sem

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
REPORT = os.path.join(ROOT, "out", "p2", "tt", "fit_report.json")
BACKUP = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report_nosem.json')


def load_samples():
    by = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'])].append((bytes.fromhex(r['hex']), r.get('b'), r.get('pid')))
    return by


class Pids:
    """path_ids present in a bundle, needed to judge PPtr plausibility."""

    def __init__(self):
        self.con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
        self.cache = {}

    def __call__(self, bundle):
        if bundle not in self.cache:
            rows = self.con.execute('SELECT path_id FROM object WHERE bundle=?', (bundle,)).fetchall()
            self.cache[bundle] = {r[0] for r in rows}
        return self.cache[bundle]

    def classes(self, bundle):
        key = ('cls', bundle)
        if key not in self.cache:
            rows = self.con.execute('SELECT path_id, class_name FROM object WHERE bundle=?', (bundle,)).fetchall()
            self.cache[key] = {r[0]: r[1] for r in rows}
        return self.cache[key]


class Externals:
    """Resolve PPtr fileID -> path_ids of the referenced file.

    A pointer with fileID != 0 addresses `externals[fileID - 1]`, whose CAB name
    maps back to a bundle through the dep table.  If the target set is known, a
    pid that is not in it cannot be a valid reference -- the strongest semantic
    check available, because it validates the pointer's target, not just its
    shape.
    """

    def __init__(self, pids_of):
        self.pids_of = pids_of
        self.ext = {}
        self.cab_bundle = {}
        self.con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
        scan = os.path.join(ROOT, 'out', 'p2', 'scan')
        for name in sorted(os.listdir(scan)):
            if not name.startswith('shard_'):
                continue
            for line in open(os.path.join(scan, name), encoding='utf-8'):
                r = json.loads(line)
                self.ext[r['b']] = r.get('ext') or []

    def resolver(self, bundle):
        exts = self.ext.get(bundle)
        if not exts:
            return None

        def resolve(fid):
            if fid < 1 or fid > len(exts):
                return set()          # out of range: no such external
            cab = exts[fid - 1]
            key = (bundle, cab)
            if key not in self.cab_bundle:
                row = self.con.execute('SELECT dep_bundle FROM dep WHERE bundle=? AND dep_cab=?',
                                       (bundle, cab)).fetchone()
                self.cab_bundle[key] = row[0] if row else ''
            target = self.cab_bundle[key]
            if not target:
                return None           # unknown target: no constraint either way
            return self.pids_of(target)

        return resolve

    def class_of(self, bundle):
        exts = self.ext.get(bundle) or []

        def resolve(fid, pid):
            target = bundle if fid == 0 else None
            if fid > 0:
                if fid > len(exts):
                    return None
                cab = exts[fid - 1]
                key = (bundle, cab)
                if key not in self.cab_bundle:
                    row = self.con.execute('SELECT dep_bundle FROM dep WHERE bundle=? AND dep_cab=?',
                                           (bundle, cab)).fetchone()
                    self.cab_bundle[key] = row[0] if row else ''
                target = self.cab_bundle[key] or None
            if not target:
                return None
            return self.pids_of.classes(target).get(pid)

        return resolve


def evaluate(lay, samples, pids_of, ext_of=None):
    hard = soft = exact = 0
    for blob, bundle, _pid in samples:
        start, bad, _ = decode_header(blob, None)
        if start is None or bad:
            hard += 3
            continue
        resolver = ext_of.resolver(bundle) if ext_of is not None and bundle else None
        c_of = ext_of.class_of(bundle) if ext_of is not None and bundle else None
        h, s, ex = tt_sem.score(lay, blob, start, pids_of(bundle) if bundle else set(), resolver, c_of)
        hard += h
        soft += s
        exact += 1 if (ex and h == 0) else 0
    return hard, soft, exact


def consume_field(field, blob, pos):
    from tt_tree import align_up
    return consume(field, blob, align_up(pos, field.align))


def make_poly_resolver(tb):
    """class full name -> TypeNode(struct of that class' fields), memoised.

    `polyarray` elements write their own class name, so the fitter has to be able
    to lay out an arbitrary subclass on demand.
    """
    cache = {}

    def fn(full):
        if full in cache:
            return cache[full]
        cache[full] = None                      # recursion guard
        if '.' in full:
            ns, _, cls = full.rpartition('.')
        else:
            ns, cls = '', full
        td = tb.resolve(cls, ns)
        if td < 0:
            return None
        fields = tb.fields_of(td)
        node = TypeNode('', 'struct', 0, 4, children=fields, cls=full)
        node.size, node.align = layout(fields)
        cache[full] = node
        return node

    return fn


def main():
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    samples = load_samples()
    pids_of = Pids()
    ext_of = Externals(pids_of)
    set_resolver(make_poly_resolver(tb))
    only = sys.argv[1] if len(sys.argv) > 1 else None
    report = {}
    stats = collections.Counter()
    t0 = time.time()
    for (cls, ns), pairs in sorted(samples.items()):
        if only and cls != only:
            continue
        td = tb.resolve(cls, ns)
        if td < 0:
            stats['no metadata'] += 1
            continue
        fields = tb.fields_of(td)
        key = (ns + '.' + cls).lstrip('.')
        if not fields:
            ok = all(len(b) - (decode_header(b, None)[0] or 0) == 0 for b, _s, _p in pairs)
            stats['empty ok' if ok else 'empty bad'] += 1
            report[key] = {'status': 'empty' if ok else 'empty_mismatch'}
            continue
        pairs = sorted(pairs, key=lambda t: len(t[0]))
        start0 = decode_header(pairs[0][0], None)[0]
        if start0 is None:
            stats['bad header'] += 1
            continue
        # A sample that no layout can explain is evidence about the *sample*:
        # either the class label is wrong or it is a variant whose fields are
        # not in this metadata at all.  Letting it empty the intersection would
        # throw away the whole class, so such samples only get scored, never
        # enforced.
        sets = []
        unusable = 0
        usable = []
        for b, _s, _p in pairs:
            st = decode_header(b, None)[0]
            if st is None:
                unusable += 1
                continue
            s = set(solve_stream(fields, b, st, limit=4000))
            if not s:
                unusable += 1
                continue
            usable.append((b, _s, _p))
            sets.append(s)
        # Objects of one class may be *variants*: LocomotionState_RootMotionTurn
        # never writes its m_moveComp PPtr, so no single field subset explains
        # every blob and a plain intersection would drop the whole class.
        # Fall back to the layout that explains the most instances.
        gap_mode = False
        common = set.intersection(*sets) if sets else set()
        if not common:
            # Second attempt: let one stretch of bytes stay unexplained.  That is
            # what stripped types / managed-reference tables look like, and those
            # classes are reported as `gap` rather than `ok`.
            gsets = []
            gusable = []
            for b, _s, _p in pairs:
                st = decode_header(b, None)[0]
                if st is None:
                    continue
                s2 = set(solve_stream(fields, b, st, limit=4000, allow_gap=1))
                if not s2:
                    continue
                gusable.append((b, _s, _p))
                gsets.append(s2)
            if gsets:
                sets, usable, gap_mode = gsets, gusable, True
                common = set.intersection(*gsets)
        min_support = max(1, math.ceil(0.3 * len(sets))) if sets else 1
        if common:
            cand_list = sorted(common)
            cand_support = {inc: list(range(len(sets))) for inc in cand_list}
        else:
            cnt = collections.Counter()
            for s in sets:
                cnt.update(s)
            cand_list = [inc for inc, _n in cnt.most_common(240)]
            cand_support = None
        if only:
            print(f'\n{cls} L={[len(p[0]) for p in pairs]} start={start0} '
                  f'fields={len(fields)} common={len(common)} cands={len(cand_list)}')
            for i, f in enumerate(fields):
                print(f'   [{i:>2}] {f.name:<30} {f.kind:<6} cls={f.cls} size={f.size} align={f.align}')
        if not cand_list:
            stats['no solution'] += 1
            report[key] = {'status': 'no_solution', 'fields': len(fields), 'L': len(pairs[0][0])}
            continue
        scored = []
        for inc in cand_list[:240]:
            lay = layout_of(fields, inc)
            if cand_support is not None:
                sup = cand_support[inc]
            else:
                sup = [i for i, s in enumerate(sets) if inc in s]
            if len(sup) < min_support:
                continue
            miss = len(sets) - len(sup)
            hard, soft, exact = evaluate(lay, [usable[i] for i in sup], pids_of, ext_of)
            # Unity writes a class' serialized fields as one contiguous run in
            # declaration order, so a layout that silently drops the *leading*
            # fields and keeps the rest is far less likely than one that keeps
            # a prefix and drops runtime-only stragglers.
            lead = inc.index(True) if True in inc else len(inc)
            if gap_mode:
                q = start0
                for f in lay:
                    qq = consume_field(f, usable[sup[0]][0], q)
                    if qq is None:
                        q = None
                        break
                    q = qq
                explained = 0 if q is None else q - start0
                scored.append((-explained, miss, hard, soft, lead, -exact, -len(lay), inc, sup))
            else:
                scored.append((miss, hard, soft, lead, -exact, -len(lay), inc, sup))
        if not scored:
            stats['no solution'] += 1
            report[key] = {'status': 'no_solution', 'fields': len(fields), 'L': len(pairs[0][0])}
            continue
        scored.sort(key=lambda x: (x[0], x[1], x[2], x[3], x[4], x[5]))
        if gap_mode:
            _neg_exp, miss, hard, soft, _lead, neg_exact, _n, best, sup = scored[0]
        else:
            miss, hard, soft, _lead, neg_exact, _n, best, sup = scored[0]
        lay = layout_of(fields, best)
        supported = len(sup)
        bad_ends = supported - (-neg_exact)
        has_opaque = any(n.kind == 'opaque' for n in lay)
        report_gap = 0
        if gap_mode:
            # how much of the record the typed fields actually explain
            q = start0
            for f in lay:
                qq = consume_field(f, usable[0][0], q)
                if qq is None:
                    break
                q = qq
            explained = q - start0
            status = 'gap' + ('' if miss == 0 else '_partial')
            report_gap = len(usable[0][0]) - q
        elif hard == 0 and bad_ends == 0:
            status = 'ok' if miss == 0 else 'partial'
        else:
            status = 'weak' if hard <= 1 else 'poor'
        stats[status] += 1
        report[key] = {
            'status': status, 'candidates': len(cand_list), 'hard': hard, 'soft': soft,
            'exact': -neg_exact, 'instances': len(usable), 'supported': supported,
            'variant': miss, 'coverage': round(supported / max(1, len(usable)), 3),
            'sampled': len(pairs), 'dropped': len(fields) - len(lay), 'unusable': unusable,
            'opaque': has_opaque, 'gap': report_gap if gap_mode else 0,
            'fields': [f.name for f in lay],
            'tree': [dump_node(f) for f in lay],
        }
        if only:
            print('  best:', [f.name for f in lay])
            print(f'  hard={hard} soft={soft} exact={-neg_exact}/{len(pairs)} -> {status}')
    print('\n', dict(stats), f'{time.time() - t0:.0f}s')
    if not only:
        if os.path.exists(REPORT) and not os.path.exists(BACKUP):
            os.replace(REPORT, BACKUP)
        with open(REPORT, 'w', encoding='utf-8') as f:
            json.dump(report, f, ensure_ascii=False, indent=1)
        print('wrote', REPORT)


if __name__ == '__main__':
    main()
