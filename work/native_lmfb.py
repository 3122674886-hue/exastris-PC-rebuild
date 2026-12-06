"""Lightmap fallback for the renderers Bakery never baked.

1143 MeshFilters are exported; 66 of the bound ones have no `bakery.json` entry and were
drawn with `_LMAtlas` = white + `_LMColor` = white, i.e. a flat albedo.  This module decides
per node what to do instead and **refuses to invent brightness**:

  rect   the node has its own Bakery atlas + rect (data exists) -- also covers the two
         terrain islands, whose bakery entry was being thrown away by the old kind filter
  const  no own entry, but other renderers that share the material (or, for sign / prop
         kinds, share the `kind`) WERE baked: use the mean of the measured texel colours of
         their rect tiles as a constant `_LMColor`
  none   nothing measurable exists; the caller logs the reason instead of guessing

The colour is always sampled from `lma_rail/*_final.png` through the same rect convention the
shader uses (uvLM = rect.zw + uv2 * rect.xy), so "const" means "the average of what Bakery
actually wrote for this material", not a hand-picked number.

CLI:  python work/native_lmfb.py      -> out/p4/lm_fallback.json + a printed table
"""
import json
import os

import numpy as np
from PIL import Image

ROOT = 'D:/tools/test'
NODES = os.path.join(ROOT, 'rail_nodes2.json')
MATS = os.path.join(ROOT, 'materials_array.json')
BAKERY = os.path.join(ROOT, 'bakery.json')
LM_DIR = os.path.join(ROOT, 'lma_rail')
OUT_JSON = 'D:/Desktop/ExAstris/out/p4/lm_fallback.json'

MIN_SRC = 5          # fewer baked instances than this is a coincidence, not a tone
PAGE_CACHE = {}


def _page(path):
    """RGB float array in [0,1], row 0 = v=1 (Unity texture v grows upwards)."""
    a = PAGE_CACHE.get(path)
    if a is None:
        im = Image.open(path).convert('RGB')
        a = np.asarray(im, dtype=np.float32) / 255.0
        PAGE_CACHE[path] = a
    return a


def tile_mean(atlas, rect):
    """Mean colour of one Bakery rect tile.  rect = (sx, sy, ox, oy) as the shader reads it."""
    path = os.path.join(LM_DIR, atlas + '.png')
    if not os.path.exists(path):
        return None
    a = _page(path)
    h, w = a.shape[:2]
    sx, sy, ox, oy = rect
    x0, x1 = max(0.0, ox), min(1.0, ox + abs(sx))
    y0, y1 = max(0.0, oy), min(1.0, oy + abs(sy))
    if x1 - x0 < 1e-4 or y1 - y0 < 1e-4:
        return None
    c0, c1 = int(round(x0 * w)), max(int(round(x1 * w)), int(round(x0 * w)) + 1)
    # uv y grows up, image rows grow down
    r0 = h - int(round(y1 * h))
    r1 = h - int(round(y0 * h))
    r0, r1 = max(0, r0), min(h, max(r0 + 1, r1))
    tile = a[r0:r1, c0:c1]
    if tile.size == 0:
        return None
    return tile.reshape(-1, 3).mean(0)


def _kind_of(names, mats):
    for mn in names:
        k = (mats.get(mn) or {}).get('kind')
        if k:
            return k
    return 'plain'


def build(nodes, mats, bakery, min_src=MIN_SRC):
    """-> {go_str: {mode, color, reason, src}} plus a report dict."""
    by_go_bak = {str(b['go']): b for b in bakery}

    # measured tile colour + material/kind index for every node Bakery did bake
    node_tile = {}
    mat_samples = {}
    kind_samples = {}
    no_page = 0
    for n in nodes:
        b = by_go_bak.get(str(n['go']))
        if not b:
            continue
        c = tile_mean(b['atlas'], b['rect'])
        if c is None:
            no_page += 1
            continue
        node_tile[str(n['go'])] = c
        names = [m for m in (n.get('mats') or []) if m]
        for mn in names:
            mat_samples.setdefault(mn, []).append(c)
        kind_samples.setdefault(_kind_of(names, mats), []).append(c)

    mat_mean = {k: np.mean(np.array(v), axis=0) for k, v in mat_samples.items()}
    kind_mean = {k: np.mean(np.array(v), axis=0) for k, v in kind_samples.items()}

    SKIP = {
        'water': 'ExAstris/Water alpha:fade surface shader consumes no lightmap',
        'cloud': 'ExAstris/Cloud is an unlit pass, consumes no lightmap',
        'light': 'lamp plane: no albedo, white _MainTex is its emissive stand-in; a bake tone only darkens it',
    }

    out = {}
    for n in nodes:
        go = str(n['go'])
        names = [m for m in (n.get('mats') or []) if m]
        kind = _kind_of(names, mats)
        b = by_go_bak.get(go)
        if b and go in node_tile:
            out[go] = {'mode': 'rect', 'color': [round(float(x), 4) for x in node_tile[go]],
                       'reason': 'own bakery entry ' + b['atlas'], 'src': 1}
            continue
        if kind in SKIP:
            out[go] = {'mode': 'none', 'color': [1, 1, 1], 'reason': SKIP[kind], 'src': 0}
            continue
        # material level first: same material elsewhere on the map
        best = None
        for mn in names:
            v = mat_samples.get(mn) or []
            if len(v) >= min_src:
                best = ('mat:' + mn, len(v), mat_mean[mn])
                break
        if best is None and kind not in ('plain',):
            v = kind_samples.get(kind) or []
            if len(v) >= min_src:
                best = ('kind:' + kind, len(v), kind_mean[kind])
        if best is None:
            why = 'no baked instance for this material/kind (need >= %d)' % min_src
            detail = ', '.join('%s=%d' % (mn, len(mat_samples.get(mn) or [])) for mn in names) or 'no material'
            out[go] = {'mode': 'none', 'color': [1, 1, 1], 'reason': why + ' (' + detail + ')',
                       'src': 0, 'kind': kind}
            continue
        src, cnt, col = best
        out[go] = {'mode': 'const', 'color': [round(float(x), 4) for x in col],
                   'reason': 'mean of %d baked rect tiles from %s' % (cnt, src),
                   'src': cnt, 'source': src, 'kind': kind}

    report = {
        'min_src': min_src,
        'pages_unreadable': no_page,
        'material_means': {k: [round(float(x), 4) for x in v] for k, v in mat_mean.items()
                           if len(mat_samples[k]) >= min_src},
        'material_counts': {k: len(v) for k, v in mat_samples.items()},
        'kind_means': {k: [round(float(x), 4) for x in v] for k, v in kind_mean.items()},
        'kind_counts': {k: len(v) for k, v in kind_samples.items()},
        'nodes': out,
    }
    return out, report


def load():
    nodes = json.load(open(NODES, encoding='utf-8'))['nodes']
    mats = {m['name']: m for m in json.load(open(MATS, encoding='utf-8'))['items']}
    bakery = json.load(open(BAKERY, encoding='utf-8'))['items']
    return nodes, mats, bakery


def main():
    nodes, mats, bakery = load()
    modes, report = build(nodes, mats, bakery)
    os.makedirs(os.path.dirname(OUT_JSON), exist_ok=True)
    with open(OUT_JSON, 'w', encoding='utf-8') as f:
        json.dump(report, f, ensure_ascii=False, indent=1)

    # the 66 bound renderers the probe reported as "no lightmap" are the no-bakery ones that
    # are MeshRenderers in the export; we report every no-bakery node so nothing hides
    nobak = [n for n in nodes if str(n['go']) not in {str(b['go']) for b in bakery}]
    print('nodes without bakery entry : %d' % len(nobak))
    groups = {}
    for n in nobak:
        m = modes[str(n['go'])]
        kind = m.get('kind') or _kind_of([x for x in (n.get('mats') or []) if x], mats)
        key = (m['mode'], kind, m['reason'])
        groups.setdefault(key, []).append(n['name'])
    for (mode, kind, reason), names in sorted(groups.items()):
        print('  %-5s kind=%-9s n=%-3d  %s' % (mode, kind, len(names), reason))
        if mode == 'const':
            for nm in names:
                print('           - ' + nm)
    print('\nmaterial means (>=%d baked instances):' % report['min_src'])
    for k, v in sorted(report['material_means'].items(), key=lambda x: -report['material_counts'][x[0]]):
        print('   %-46s n=%-4d rgb=%s' % (k, report['material_counts'][k], v))
    print('kind means:')
    for k, v in sorted(report['kind_means'].items()):
        print('   %-10s n=%-4d rgb=%s' % (k, report['kind_counts'][k], v))
    print('\nwrote ' + OUT_JSON)


if __name__ == '__main__':
    main()
