"""Field-level comparison: our TypeTree decode vs AssetRipper's own read.

Both sides are given the *same* bundle bytes (the injected copy that carries
out/p2/tt/typetree_unity.json).  Ours comes from work/tt_decode.py's byte walker,
theirs from AssetRipper 2.0.0 (which consumes the typetree we injected and emits
Unity YAML).  Matching is per asset file, then per GameObject name, then by
order among equal names -- AssetRipper renumbers path ids on export, so ids
cannot be used.

    python work/ttimp_compare.py --bundle <rel> --export <dir> [--class NAME|--all]
                                [--json out.json] [--table out.md]

Exit code 0 only when every compared field matches.
"""
import argparse
import json
import os
import re
import sqlite3
import struct
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy  # noqa: E402
from tt_decode import decode_object, read_string, align_up, read_field  # noqa: E402
from ttimp_yaml import load_unity_yaml, HexStr  # noqa: E402

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
SOURCES = (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'),
           os.path.join(ROOT, 'raw', 'apk_ab'))
TT = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json'), encoding='utf-8'))
# AssetRipper always writes these itself; they are not part of our typetree.
IGNORE_AR = {'m_ObjectHideFlags', 'm_CorrespondingSourceObject', 'm_PrefabInstance',
             'm_PrefabAsset', 'm_EditorHideFlags', 'm_EditorClassIdentifier',
             'serializedVersion', 'm_GameObject', 'm_Enabled', 'm_Script', 'm_Name'}
HDR = {'m_GameObject': '_gameObject', 'm_Enabled': '_enabled',
       'm_Script': '_script', 'm_Name': '_name'}

PRIM_SIZE = {'bool': 1, 'char': 1, 'byte': 1, 'sbyte': 1, 'short': 2, 'ushort': 2,
             'int': 4, 'uint': 4, 'float': 4, 'long': 8, 'ulong': 8, 'double': 8}


def close(a, b):
    if a == b:
        return True
    if isinstance(a, float) and isinstance(b, float):
        if a != a and b != b:          # NaN
            return True
        try:
            if struct.pack('<f', a) == struct.pack('<f', b):
                return True
        except (OverflowError, struct.error):
            pass
        return abs(a - b) <= 1e-5 * max(1.0, abs(a), abs(b))
    return False


def hex_to_list(s, elem_type):
    """AssetRipper prints vectors of primitives as a hex byte blob."""
    size = PRIM_SIZE.get(elem_type, 4)
    raw = bytes.fromhex(str(s))
    if size == 0 or len(raw) % size:
        return None
    fmt = {'bool': '?', 'char': 'B', 'byte': 'B', 'sbyte': 'b', 'short': 'h',
           'ushort': 'H', 'int': 'i', 'uint': 'I', 'float': 'f', 'long': 'q',
           'ulong': 'Q', 'double': 'd'}.get(elem_type, 'i')
    n = len(raw) // size
    return list(struct.unpack('<' + fmt * n, raw))


class Ctx:
    def __init__(self, env, assets, export):
        self.env = env
        self.assets = assets          # asset_path -> SerializedFile
        self.export = export
        self.ptr_name = {}            # (id(sf), path_id) -> name
        self.ptr_cls = {}             # (id(sf), path_id) -> class id
        self.docs = {}                # (yaml path, anchor) -> doc
        self.by_file = {}             # yaml path -> [docs]
        self.notes = []
        for o in env.objects:
            self.ptr_cls[(id(o.assets_file), o.path_id)] = o.class_id
            try:
                self.ptr_name[(id(o.assets_file), o.path_id)] = o.peek_name()
            except Exception:
                pass
        for dirpath, _, files in os.walk(export):
            for fn in files:
                if not fn.endswith('.prefab') and not fn.endswith('.asset'):
                    continue
                path = os.path.join(dirpath, fn)
                try:
                    docs = load_unity_yaml(path)
                except Exception as e:      # noqa: BLE001
                    self.notes.append(f'yaml parse failed {path}: {e}')
                    continue
                self.by_file[path] = docs
                for d in docs:
                    self.docs[(path, d['anchor'])] = d

    def ar_ptr_name(self, path, ref):
        if not isinstance(ref, dict):
            return None
        aid = ref.get('fileID') or 0
        d = self.docs.get((path, aid))
        if not d:
            return None
        data = d['data']
        nm = data.get('m_Name') if 'm_Name' in data else data.get('name')
        return nm or f'#{d["class_id"]}'

    def our_ptr_name(self, sf, ref):
        if not isinstance(ref, dict):
            return None
        pid = ref.get('path')
        key = (id(sf), pid)
        if pid in (0, None):
            return None
        return self.ptr_name.get(key) or f'#{self.ptr_cls.get(key, 0)}'


def norm_prim(t, v):
    if v is None:
        return None
    if t == 'bool':
        return bool(v)
    if t in ('float', 'double'):
        try:
            f = float(v)
        except (TypeError, ValueError):
            return v
        return f
    if t in PRIM_SIZE:
        try:
            return int(v)
        except (TypeError, ValueError):
            return v
    return v


def compare(node, ours, ars, path, ctx, sf, yaml_path, out, depth=0):
    """Append (field_path, ours, ars, equal, note) tuples to out."""
    kind = node.get('kind')
    if kind == 'prim':
        t = node.get('type', 'int')
        a, b = norm_prim(t, ours), norm_prim(t, ars)
        ok = close(a, b)
        out.append((path, a, b, ok, '' if ok else f'prim {t}'))
        return
    if kind == 'string':
        a = ours if ours is not None else ''
        b = ars if ars is not None else ''
        ok = (a == b)
        out.append((path, a, b, ok, '' if ok else 'string'))
        return
    if kind == 'pptr':
        MISSING_GUID = '0000000deadbeef15deadf00d0000000'
        ofile = (ours or {}).get('file')
        a = 'external' if ofile not in (0, None) else ctx.our_ptr_name(sf, ours)
        aguid = ars.get('guid') if isinstance(ars, dict) else None
        b = ('external' if aguid == MISSING_GUID
             else ctx.ar_ptr_name(yaml_path, ars))
        a0 = (ours or {}).get('path') in (0, None)
        b0 = not ars or (ars.get('fileID') in (0, None))
        if a0 and b0:
            out.append((path, 'null', 'null', True, ''))
        elif a == 'external' or b == 'external':
            if a == b:
                out.append((path, a, b, True, ''))
            else:
                out.append((path, a, b, None, 'skipped: target not in export'))
        else:
            ok = (a == b and a not in (None, 'null')) or (a == 'null' and b == 'null')
            out.append((path, a if a else 'null', b if b else 'null', ok,
                        '' if ok else 'pptr target'))
        return
    if kind == 'array':
        elem = node['elem']
        et = elem.get('type') if elem.get('kind') == 'prim' else None
        ar_list = ars
        if et and isinstance(ars, (str, int)) and not isinstance(ars, list):
            txt = str(ars)
            if re.fullmatch(r'[0-9a-fA-F]+', txt) and len(txt) % 2 == 0:
                dec = hex_to_list(txt, et)
                if dec is not None:
                    ar_list = dec
        if ar_list is None:
            ar_list = []
        if not isinstance(ar_list, list):
            out.append((path, ours, ars, False, 'array vs non-array'))
            return
        ours = ours if isinstance(ours, list) else []
        if len(ours) != len(ar_list):
            out.append((path, f'len={len(ours)}', f'len={len(ar_list)}', False, 'array length'))
            return
        if not ours:
            out.append((path, '[]', '[]', True, ''))
            return
        for i, (ov, av) in enumerate(zip(ours, ar_list)):
            compare(elem, ov, av, f'{path}[{i}]', ctx, sf, yaml_path, out, depth + 1)
        return
    if kind == 'struct':
        fields = node.get('fields', [])
        if not isinstance(ars, dict):
            out.append((path, '{...}', ars, False, 'struct vs non-struct'))
            return
        for f in fields:
            compare(f, (ours or {}).get(f['name']), ars.get(f['name']),
                    f'{path}.{f["name"]}', ctx, sf, yaml_path, out, depth + 1)
        extra = set(ars) - {f['name'] for f in fields}
        for k in sorted(extra):
            out.append((f'{path}.{k}', '<missing>', ars[k], False, 'field in YAML but not in our tree'))
        return
    out.append((path, ours, ars, False, f'unknown kind {kind}'))


def resolve(rel):
    for base in SOURCES:
        p = os.path.join(base, rel)
        if os.path.exists(p):
            return p
    raise FileNotFoundError(rel)


def script_guids(export):
    """full class name (and bare name) -> MonoScript guid, from exported stubs.

    AssetRipper writes `Assembly-CSharp/<namespace as dirs>/<Class>.cs`, so the
    path below Assembly-CSharp *is* the full class name.
    """
    out = {}
    for dirpath, _, files in os.walk(export):
        norm = dirpath.replace(chr(92), '/')
        if 'Assembly-CSharp' not in norm:
            continue
        base = norm[:norm.index('Assembly-CSharp') + len('Assembly-CSharp')]
        for fn in files:
            if not fn.endswith('.cs.meta'):
                continue
            p = os.path.join(dirpath, fn)
            try:
                guid = None
                for line in open(p, encoding='utf-8', errors='replace'):
                    if line.startswith('guid:'):
                        guid = line.split(':', 1)[1].strip()
                        break
            except OSError:
                continue
            if not guid:
                continue
            rel = os.path.relpath(p, base).replace(chr(92), '/')[:-len('.cs.meta')]
            out[rel.replace('/', '.')] = guid
            out.setdefault(rel.split('/')[-1], guid)
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', required=True, help='bundle path relative to raw/files/Download/ab')
    ap.add_argument('--bundle-file', help='explicit (injected) bundle path to decode')
    ap.add_argument('--export', required=True)
    ap.add_argument('--class', dest='cls')
    ap.add_argument('--all', action='store_true')
    ap.add_argument('--json', dest='json_out')
    ap.add_argument('--table', dest='table_out')
    ap.add_argument('--limit', type=int, default=0)
    a = ap.parse_args()

    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    rows = {pid: ((ns + '.' + c).lstrip('.') if ns else c)
            for pid, c, ns in con.execute(
                'select path_id, cls, ns from mb where bundle=? and cls is not null', (a.bundle,))}
    asset_rows = list(con.execute(
        'select asset_path, path_id from asset where bundle=?', (a.bundle,)))

    env = UnityPy.load(a.bundle_file or resolve(a.bundle))
    ctx = Ctx(env, {}, a.export)
    # One bundle can hold several assets in ONE SerializedFile (pillar: 5 prefabs),
    # so an asset is a *root GameObject*, not a file.  Walk GameObject -> Transform
    # -> m_Father to the root and map that root pid to the asset path.
    objs = {}
    go_comps, go_name, tr_father, tr_go, tr_children = {}, {}, {}, {}, {}
    for o in env.objects:
        objs[(id(o.assets_file), o.path_id)] = o
        try:
            if o.class_id == 1:
                d = o.read_typetree()
                go_name[(id(o.assets_file), o.path_id)] = d.get('m_Name')
                go_comps[(id(o.assets_file), o.path_id)] = [
                    c['component']['m_PathID'] for c in (d.get('m_Component') or [])]
            elif o.class_id in (4, 224):      # Transform / RectTransform
                # read Transform by hand: TPK's tree does not line up with this
                # game's Transform payload. Layout (2020.3):
                #   PPtr m_GameObject(12) quat(16) vec3(12) vec3(12)
                #   vector<PPtr> m_Children(4+12n) PPtr m_Father(12)
                raw = o.get_raw_data()
                nch, = struct.unpack_from('<i', raw, 52)
                tr_go[(id(o.assets_file), o.path_id)], = struct.unpack_from('<q', raw, 4)
                tr_father[(id(o.assets_file), o.path_id)], = struct.unpack_from(
                    '<q', raw, 56 + 12 * nch + 4)
                tr_children[(id(o.assets_file), o.path_id)] = [
                    struct.unpack_from('<q', raw, 60 + 12 * i)[0] for i in range(nch)]
        except Exception as e:      # noqa: BLE001
            ctx.notes.append(f'typetree read {o.class_id}/{o.path_id}: {e}')

    def root_go_of(sf, go_pid):
        key = (id(sf), go_pid)
        tr = None
        for c in go_comps.get(key, []):
            if (id(sf), c) in tr_go:
                tr = c
                break
        seen = 0
        while tr is not None and seen < 256:
            f = tr_father.get((id(sf), tr))
            if not f:
                return tr_go.get((id(sf), tr))
            tr = f
            seen += 1
        return None

    def go_path_ours(sf, go_pid):
        """Root/Child[1]/Leaf[0] -- identity that survives AssetRipper's id renumbering."""
        key = (id(sf), go_pid)
        trs = [c for c in go_comps.get(key, []) if (id(sf), c) in tr_go]
        if not trs:
            return go_name.get(key)
        tr = trs[0]
        parts = []
        for _ in range(64):
            f = tr_father.get((id(sf), tr))
            if not f:
                break
            kids = tr_children.get((id(sf), f), [])
            idx = kids.index(tr) if tr in kids else -1
            anc = go_name.get((id(sf), tr_go.get((id(sf), f))), '?')
            parts.append(f'{anc}[{idx}]')
            tr = f
        parts.append(str(go_name.get((id(sf), tr_go.get((id(sf), tr))), '?')))
        return '/'.join(reversed(parts))

    sf_asset = {}
    for asset_path, pid in asset_rows:
        for o in env.objects:
            if o.path_id == pid:
                sf_asset[(id(o.assets_file), pid)] = asset_path
                break

    guids = script_guids(a.export)
    # guid -> our TT class name (prefer the full namespace path, fall back to bare)
    guid_cls = {}
    for name, g in guids.items():
        bare = name.split('.')[-1]
        for cand in (name, bare):
            if cand in TT and g not in guid_cls:
                guid_cls[g] = cand
    ctx.assets = sf_asset

    def ar_paths(export):
        paths = {}
        for ypath, docs in ctx.by_file.items():
            by_anchor = {d['anchor']: d for d in docs}
            tr_of_go, go_of_tr, father, children = {}, {}, {}, {}
            for d in docs:
                if d['class'] == 'GameObject':
                    for c in (d['data'].get('m_Component') or []):
                        cd = by_anchor.get(c['component']['fileID'])
                        if cd and cd['class'] in ('Transform', 'RectTransform'):
                            tr_of_go[d['anchor']] = cd['anchor']
                            break
                elif d['class'] in ('Transform', 'RectTransform'):
                    go_of_tr[d['anchor']] = (d['data'].get('m_GameObject') or {}).get('fileID')
                    father[d['anchor']] = (d['data'].get('m_Father') or {}).get('fileID')
                    children[d['anchor']] = [x['fileID'] for x in
                                             (d['data'].get('m_Children') or [])]
            for go, tr in tr_of_go.items():
                parts = []
                t = tr
                for _ in range(64):
                    f = father.get(t)
                    if not f:
                        break
                    kids = children.get(f, [])
                    idx = kids.index(t) if t in kids else -1
                    anc = (by_anchor.get(go_of_tr.get(f), {}).get('data') or {}).get('m_Name', '?')
                    parts.append(f'{anc}[{idx}]')
                    t = f
                parts.append(str((by_anchor.get(go_of_tr.get(t), {}).get('data') or {}).get('m_Name', '?')))
                paths[(ypath, go)] = '/'.join(reversed(parts))
        return paths

    ar_path = ar_paths(a.export)

    # our objects, grouped by owning asset path
    ours = {}
    for o in env.objects:
        if o.class_id != 114:
            continue
        cls = rows.get(o.path_id)
        if not cls or cls not in TT:
            continue
        if a.cls and a.cls not in cls:
            continue
        sf = o.assets_file
        try:
            data = decode_object(o.get_raw_data(), TT[cls]['fields'])
        except Exception as e:      # noqa: BLE001
            ctx.notes.append(f'our decode failed pid={o.path_id} {cls}: {e}')
            continue
        go_pid = (data.get('_gameObject') or {}).get('path')
        gpath = go_path_ours(sf, go_pid) if go_pid else None
        root = root_go_of(sf, go_pid) if go_pid else None
        apath = sf_asset.get((id(sf), root)) if root is not None else None
        ours.setdefault((apath, cls), []).append({'pid': o.path_id, 'sf': sf,
                                                  'name': gpath, 'data': data})

    # AssetRipper objects, grouped by exported asset path
    exp_root = os.path.join(a.export, 'ExportedProject')
    ar = {}
    for ypath, docs in ctx.by_file.items():
        rel = os.path.relpath(ypath, exp_root).replace('\\', '/')
        asset_path = 'Assets/' + rel[len('Assets/'):]
        for d in docs:
            if d['class'] != 'MonoBehaviour' or not d['data']:
                continue
            sc = d['data'].get('m_Script') or {}
            g = sc.get('guid') if isinstance(sc, dict) else None
            if not g:
                continue
            cls = guid_cls.get(g)
            if cls is None or cls not in TT:
                continue
            if a.cls and a.cls not in cls:
                continue
            go = ar_path.get((ypath, (d['data'].get('m_GameObject') or {}).get('fileID')))
            ar.setdefault((asset_path, cls), []).append({'yaml': ypath, 'anchor': d['anchor'],
                                                         'name': go, 'data': d['data']})

    results, all_rows = [], []
    n_obj = n_field = n_bad = n_skip = n_rej = 0
    for key in sorted(set(ours) | set(ar), key=lambda k: (str(k[1]), str(k[0]))):
        apath, cls = key
        olist = ours.get(key, [])
        alist = ar.get(key, [])
        by_name_o, by_name_a = {}, {}
        for x in olist:
            by_name_o.setdefault(x['name'], []).append(x)
        for x in alist:
            by_name_a.setdefault(x['name'], []).append(x)
        if not olist or not alist:
            ctx.notes.append(f'{apath} {cls}: only one side has objects '
                             f'(ours={len(olist)} ar={len(alist)})')
            continue
        for name in sorted(set(by_name_o) | set(by_name_a), key=str):
            os_, as_ = by_name_o.get(name, []), by_name_a.get(name, [])
            if len(os_) != len(as_):
                ctx.notes.append(f'{apath} {cls} {name}: count ours={len(os_)} ar={len(as_)}')
            for i, (o_, a_) in enumerate(zip(os_, as_)):
                n_obj += 1
                if not (set(a_['data']) - IGNORE_AR) and TT[cls]['fields']:
                    ctx.notes.append(f'AR rejected our tree (only header): {cls} {name}')
                    n_rej += 1
                rows_out = []
                for f in TT[cls]['fields']:
                    ov = o_['data'].get(f['name'], o_['data'].get(HDR.get(f['name'], '')))
                    compare(f, ov, a_['data'].get(f['name']),
                            f['name'], ctx, o_['sf'], a_['yaml'], rows_out)
                extra = set(a_['data']) - {f['name'] for f in TT[cls]['fields']} - IGNORE_AR
                for k in sorted(extra):
                    rows_out.append((k, '<missing>', a_['data'][k], False,
                                     'field in YAML but not in our tree'))
                bad = [r for r in rows_out if r[3] is False]
                n_skip += sum(1 for r in rows_out if r[3] is None)
                n_field += len(rows_out)
                n_bad += len(bad)
                results.append({'asset': apath, 'class': cls, 'name': name, 'index': i,
                                'pid': o_['pid'], 'anchor': a_['anchor'],
                                'fields': len(rows_out), 'bad': len(bad),
                                'rows': rows_out})
                all_rows.extend((cls, name) + r for r in rows_out)
                if a.limit and len(results) >= a.limit:
                    break

    print(f'objects compared: {n_obj}  fields: {n_field}  '
          f'mismatched: {n_bad}  skipped(external): {n_skip}  '
          f'AR-rejected-trees: {n_rej}')
    for r in results[:5]:
        print(f'  {r["class"]} {r["name"]!r} anchor={r["anchor"]} fields={r["fields"]} bad={r["bad"]}')
    if ctx.notes:
        print(f'notes ({len(ctx.notes)}):')
        for n in ctx.notes[:12]:
            print('  -', n)
    if a.json_out:
        json.dump({'bundle': a.bundle, 'objects': n_obj, 'fields': n_field,
                   'mismatches': n_bad, 'skipped': n_skip, 'notes': ctx.notes,
                   'results': [dict(r, rows=r['rows']) for r in results]},
                  open(a.json_out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        print('wrote', a.json_out)
    if a.table_out:
        with open(a.table_out, 'w', encoding='utf-8') as f:
            f.write('| class | object | field | ours | AssetRipper | ok |\n')
            f.write('|---|---|---|---|---|---|\n')
            for cls, name, path, ov, av, ok, note in all_rows:
                f.write(f'| {cls} | {name} | `{path}` | `{ov}` | `{av}` | '
                        f'{"yes" if ok else "**NO**"} |\n')
        print('wrote', a.table_out)
    return 0 if n_bad == 0 else 1


if __name__ == '__main__':
    sys.exit(main())
