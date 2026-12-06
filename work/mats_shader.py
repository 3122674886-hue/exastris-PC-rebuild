r"""Map every material we ship to the *original* shader it used in the game.

P5 needs this: the original shaders are compiled variants inside the bundles, so a PC
build has to either recompile them or use our replacement shaders.  Nothing in the
pipeline recorded which original shader a material pointed at, so collect it here from
the material object JSON (`m_Shader` PPtr + `m_ShaderKeywords`).

The shader name is NOT the object name: bundle shaders are named "unnamed" in
`pidname.json`, and the Material's own `m_Name` is the material.  The real name (with
its `Elrond/` prefix) only exists in the Shader dump's `m_ParsedForm.m_Name`, so that is
what gets resolved here, through the sqlite path index (no 1.4M-file os.walk).

    python work/mats_shader.py [--mats D:/tools/test/materials_array.json]
                              [--out out/p5/shader_map.json]
"""
import argparse
import collections
import io
import json
import os
import sqlite3

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, 'out', 'assets')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
PIDNAME = os.path.join(ROOT, 'out', 'p2', 'pidname.json')


def load_names(path):
    """Accept a name->record dict, a flat list, or {'items': [...]} (materials_array)."""
    d = json.load(io.open(path, encoding='utf-8'))
    if isinstance(d, dict) and 'items' in d:
        return [it['name'] for it in d['items']]
    if isinstance(d, dict):
        return list(d)
    if isinstance(d, list):
        return [it['name'] if isinstance(it, dict) else str(it) for it in d]
    raise SystemExit('unsupported --mats shape: %r' % type(d))


def index_materials(con, wanted):
    """material name -> [(dump path, bundle)] in file order, via the sqlite index.

    `_T2` table rows are aliases created by work/cliff_import.py: the table name is
    `<base>_T2` while the on-disk dump keeps the real material name `<base>`, so the
    base name is indexed too (see the s2_extract.py:167-190 rule).
    """
    by_name = collections.defaultdict(list)
    want = set(wanted) | set(n[:-3] for n in wanted if n.endswith('_T2'))
    for path, pid, bundle in con.execute(
            "select path, path_id, bundle from file where ext='json'"):
        fn = path.rsplit('/', 1)[-1][:-5]
        name, _, sp = fn.rpartition('_')
        if name in want and sp.lstrip('-').isdigit():
            by_name[name].append((path, bundle))
    return by_name


def dep_list(con, cache, bundle):
    if bundle not in cache:
        cache[bundle] = [r[0] for r in con.execute(
            'select dep_bundle from dep where bundle=?', (bundle,))]
    return cache[bundle]


def resolve_path(con, cache, bundle, fid, pid):
    """PPtr -> dump path relative to out/assets, or ''. Same order as the audit: same
    bundle first, then its dependency list."""
    if not pid:
        return ''
    order = [bundle] + dep_list(con, cache, bundle)
    # m_FileID is deliberately NOT used to jump into the dep list: the same PPtr id
    # exists in several shader-variant bundles (assets/shaders.ab, HQ/HT variants), and
    # only the dep-order hit is the dump the material actually pointed at (mats_full:
    # MQ_TAAU_True_shaders).  Same order as s2_extract.py:45-56.
    for b in order:
        r = con.execute('select path from file where bundle=? and path_id=?',
                        (b, pid)).fetchone()
        if r:
            return r[0]
    return ''


def shader_name(con, cache, bundle, dump):
    """Material dump -> real shader name from m_Shader PPtr -> Shader dump."""
    fid = (dump.get('m_Shader') or {}).get('m_FileID', 0) or 0
    pid = (dump.get('m_Shader') or {}).get('m_PathID', 0) or 0
    sp = resolve_path(con, cache, bundle, fid, pid)
    if not sp:
        return ''
    d = json.load(io.open(os.path.join(ASSETS, sp.replace('/', os.sep)),
                          encoding='utf-8', errors='replace'))
    return ((d.get('m_ParsedForm') or {}).get('m_Name') or '')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--mats', default=r'D:\tools\test\materials_array.json')
    ap.add_argument('--out', default=os.path.join(ROOT, 'out', 'p5', 'shader_map.json'))
    a = ap.parse_args()

    names = load_names(a.mats)
    print('materials to resolve: %d' % len(names))
    con = sqlite3.connect('file:%s?mode=ro' % DB, uri=True)
    pidname = json.load(io.open(PIDNAME, encoding='utf-8')) if os.path.exists(PIDNAME) else {}
    idx = index_materials(con, names)
    print('material object json found: %d' % len(idx))

    out = {}
    miss = []
    cache = {}
    for name in names:
        cands = []
        if name.endswith('_T2'):
            # cliff clones live in the terrain_02 map bundle (work/cliff_import.py:154)
            cands = [r for r in idx.get(name[:-3], []) if 'terrain_02' in r[0]][:1]
        if not cands:
            cands = idx.get(name) or []
        if not cands:
            miss.append(name)
            continue
        path, bundle = cands[0]
        try:
            d = json.load(io.open(os.path.join(ASSETS, path.replace('/', os.sep)),
                                  encoding='utf-8', errors='replace'))
            sh = shader_name(con, cache, bundle, d)
            if not sh:
                pid = (d.get('m_Shader') or {}).get('m_PathID')
                sh = pidname.get('%s|%d' % (bundle[:-3] if bundle.endswith('.ab') else bundle,
                                            pid or 0)) or ''
        except Exception as e:
            miss.append('%s (%s)' % (name, e))
            continue
        # DefaultMaterial genuinely has no shader (m_Shader PPtr 0): keep '' rather than
        # a '?' that later reads like a resolution failure.
        if not sh and not (d.get('m_Shader') or {}).get('m_PathID'):
            sh = ''
        out[name] = {'shader': sh or '?', 'keywords': d.get('m_ShaderKeywords') or ''}

    os.makedirs(os.path.dirname(a.out), exist_ok=True)
    json.dump(out, io.open(a.out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('resolved: %d, unresolved: %d' % (len(out), len(miss)))
    c = collections.Counter(v['shader'] for v in out.values())
    for k, v in c.most_common(30):
        print('   %-52s %d' % (k, v))
    if miss:
        print('unresolved sample: %s' % ', '.join(miss[:8]))
    print('wrote', a.out)


if __name__ == '__main__':
    main()
