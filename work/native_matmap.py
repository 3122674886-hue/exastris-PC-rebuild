"""Build the material / lightmap binding table the native probe needs.

Input (both from our own dump pipeline, same source bundle as the AssetRipper export):
  D:/tools/test/rail_nodes2.json      world transform + mesh + material list per GameObject
  D:/tools/test/materials_array.json  material parameters we reconstructed from the bundle
  D:/tools/test/bakery.json           per-GameObject lightmap atlas + rect

Output:
  D:/tools/test/native_matmap.json    consumable by UnityEngine.JsonUtility (no dictionaries,
                                      only arrays of flat serializable records)

Why a separate file instead of the probe reading our JSON directly: JsonUtility cannot parse
Dictionary / nested arbitrary JSON, and the probe has to run inside Unity's batch mode where
any parse error costs a full editor launch.  Everything is flattened here, once, in Python.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import native_lmfb

ROOT = 'D:/tools/test'
NODES = os.path.join(ROOT, 'rail_nodes2.json')
MATS = os.path.join(ROOT, 'materials_array.json')
BAKERY = os.path.join(ROOT, 'bakery.json')
OUT = os.path.join(ROOT, 'native_matmap.json')
MESH_DIR = os.path.join(ROOT, 'meshes')
TEX_DIR = os.path.join(ROOT, 'tex')
LM_DIR = os.path.join(ROOT, 'lma_rail')
# The sky panorama and the post/sky shaders are copied into the AR project itself
# (Assets/Sky, Assets/Shaders).  The probe must not reach into the scene project at runtime:
# that path is owned by another domain and a render here would read whatever it happens to
# hold at the time.  Copy with md5 checked (see DEVLOG 2026-12-05).
AR_PROJ = os.path.join(ROOT, 'p4native/export2/ExportedProject')
SKY_PANO = os.path.join(AR_PROJ, 'Assets/Sky/sky_pano.png')
# default environment for the metal term: ShowScene.cs leaves _EnvPano at the sky pano unless
# EXA_ENVPANO is set, so the AR copy of the same panorama is the comparable input.
ENV_PANO = SKY_PANO


def main():
    nodes = json.load(open(NODES, encoding='utf-8'))['nodes']
    mats = json.load(open(MATS, encoding='utf-8'))['items']
    bakery = json.load(open(BAKERY, encoding='utf-8'))['items']

    by_go = {}
    for it in bakery:
        by_go[str(it['go'])] = it

    out_mats = []
    mat_index = {}
    for m in mats:
        # JsonUtility cannot read null / ragged arrays, so terrain layers are padded to exactly
        # four entries and every texture name gets its extension here (the dump stores them
        # without ".png").  Non-terrain materials get four empty strings.
        splat = [x for x in (m.get('splat') or []) if x][:4]
        splat += [''] * (4 - len(splat))
        ctl = m.get('control') or ''
        rec = {
            'name': m['name'],
            'albedo': m.get('albedo') or '',
            'nrm': m.get('nrm') or '',
            'r': float(m.get('r', 0.5)), 'g': float(m.get('g', 0.5)), 'b': float(m.get('b', 0.5)),
            'metallic': float(m.get('metallic', 0.0)), 'smooth': float(m.get('smooth', 0.5)),
            'scale': float(m.get('scale', 1.0)),
            'kind': m.get('kind') or 'plain',
            'alpha': bool(m.get('alpha')),
            'splat': [x if (not x or '.' in x) else x + '.png' for x in splat],
            'control': (ctl if '.' in ctl else ctl + '.png') if ctl else '',
        }
        mat_index[rec['name']] = len(out_mats)
        out_mats.append(rec)

    out_nodes = []
    atlases = {}
    no_mesh = no_mat = no_lm = 0
    # per-node lightmap decision: own rect / measured constant / nothing (see native_lmfb.py)
    lm_modes, _lm_report = native_lmfb.build(nodes, {m['name']: m for m in mats}, bakery)
    for n in nodes:
        mesh = n.get('mesh') or ''
        if not mesh:
            no_mesh += 1
            continue
        names = [x for x in (n.get('mats') or []) if x]
        idx = [mat_index[x] for x in names if x in mat_index]
        if not idx:
            no_mat += 1
        b = by_go.get(str(n['go']))
        atlas = ''
        rect = [0.0, 0.0, 1.0, 1.0]
        if b:
            atlas = b['atlas']
            atlases[atlas] = True
            rect = [float(x) for x in b['rect']]
        else:
            no_lm += 1
        lm = lm_modes.get(str(n['go'])) or {}
        out_nodes.append({
            'name': n['name'],
            'p': [float(x) for x in n['w']],
            'q': [float(x) for x in n.get('wrot') or [0, 0, 0, 1]],
            's': [float(x) for x in n.get('wscale') or [1, 1, 1]],
            'mesh': mesh,
            'mats': idx,
            'atlas': atlas,
            'rect': rect,
            'lm': 'rect' if atlas else (lm.get('mode') or 'none'),
            'lmColor': [float(x) for x in (lm.get('color') or [1.0, 1.0, 1.0])][:3],
            'lmReason': lm.get('reason') or '',
        })

    out_atl = []
    for a in sorted(atlases):
        out_atl.append({
            'name': a,
            'final': a + '.png',
            'dirmask': a.replace('_final', '_dirmask') + '.png',
        })

    data = {
        'meshDir': MESH_DIR.replace('\\', '/'),
        'texDir': TEX_DIR.replace('\\', '/'),
        'lmDir': LM_DIR.replace('\\', '/'),
        'skyPano': SKY_PANO.replace('\\', '/') if os.path.exists(SKY_PANO) else '',
        'envPano': ENV_PANO.replace('\\', '/') if os.path.exists(ENV_PANO) else '',
        'materials': out_mats,
        'nodes': out_nodes,
        'atlases': out_atl,
    }
    with open(OUT, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, separators=(',', ':'))

    # duplicate world transforms cannot be told apart geometrically: report how many
    keys = {}
    for n in out_nodes:
        k = '%.3f|%.3f|%.3f|%.3f|%.3f|%.3f|%.3f|%.3f|%.3f|%.3f' % (n['p'][0], n['p'][1], n['p'][2],
                                                                  n['q'][0], n['q'][1], n['q'][2], n['q'][3],
                                                                  n['s'][0], n['s'][1], n['s'][2])
        keys.setdefault(k, []).append(n['name'])
    dup = {k: v for k, v in keys.items() if len(v) > 1}
    same_name = sum(1 for v in dup.values() if len(set(v)) < len(v))
    print('nodes with mesh   : %d (skipped %d without)' % (len(out_nodes), no_mesh))
    print('materials         : %d referenced, %d nodes had no known material' % (len(out_mats), no_mat))
    print('lightmap          : %d nodes with atlas/rect, %d without' % (len(out_nodes) - no_lm, no_lm))
    lmc = {}
    for n in out_nodes:
        lmc[n['lm']] = lmc.get(n['lm'], 0) + 1
    print('lightmap modes    : ' + ', '.join('%s=%d' % kv for kv in sorted(lmc.items())))
    print('atlas pages       : %d' % len(out_atl))
    print('unique transforms : %d (collisions %d, of which %d share the same GameObject name)'
          % (len(keys), len(dup), same_name))
    print('wrote %s (%.1f KB)' % (OUT, os.path.getsize(OUT) / 1024.0))


if __name__ == '__main__':
    main()
