r"""Import the real C01 HLOD rock masses that surround the railway station.

The station chunk ships no cliff at all: the wall behind the plaza lives in the *terrain*
chunk's HLOD layer, as one merged mesh per cluster, and its vertices are already in world
space (the prefab root is identity, and the bboxes line up with the chunk coordinates).
`work/cliff_hunt.py` proves that; this script does the import.

For every kept cluster it

  1. exports the merged mesh (EXMS bin, see work/mesh_bin.py) into D:\tools\test\meshes,
  2. exports the cluster material's _BaseColorTex / _RMGITexture into D:\tools\test\tex,
  3. adds a MatInfo entry to D:\tools\test\materials_array.json,
  4. writes one identity-transform node per cluster into `--nodes` (default rail_nodes2.json),
     replacing every old `P_C01_Cliff_*` node.

    python work/cliff_import.py                  # dry run: list what would be imported
    python work/cliff_import.py --apply          # write meshes/tex/materials/nodes
"""
import argparse
import glob
import json
import os
import shutil
import struct
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab  # noqa: E402
exa_ab.install()
import UnityPy  # noqa: E402
import mesh_bin as MB  # noqa: E402
import mesh_export4 as E  # noqa: E402
import tex_export2 as T  # noqa: E402
import mesh_probe as MP  # noqa: E402

AB = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
HLOD = os.path.join(AB, 'assets/res/maps/c01/hlod')
MESH_DIR = r'D:\tools\test\meshes'
TEX_DIR = r'D:\tools\test\tex'
MATS = r'D:\tools\test\materials_array.json'
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')
STATION = (-1134.0, 82.0)
KEEP_RADIUS = 620.0          # nearest bbox point to the station, metres


def bin_bbox(path):
    b = open(path, 'rb').read()
    _, vc, _, _ = struct.unpack_from('<IIIi', b, 0)
    mn = [1e9] * 3
    mx = [-1e9] * 3
    for i in range(vc):
        x, y, z = struct.unpack_from('<fff', b, 16 + 12 * i)
        for j, v in enumerate((x, y, z)):
            if v < mn[j]:
                mn[j] = v
            if v > mx[j]:
                mx[j] = v
    return mn, mx


def dist_to_station(mn, mx):
    dx = max(mn[0] - STATION[0], 0.0, STATION[0] - mx[0])
    dz = max(mn[2] - STATION[1], 0.0, STATION[1] - mx[2])
    return (dx * dx + dz * dz) ** 0.5


def mats_of(env):
    """MeshRenderer materials of the prefab, in slot order, with their texture names."""
    out = []
    for o in env.objects:
        if o.class_id != 21:
            continue
        try:
            d = o.read_typetree()
        except Exception:
            continue
        sp = d.get('m_SavedProperties') or {}
        texs = {k: (v or {}).get('m_Texture') or {} for k, v in (sp.get('m_TexEnvs') or [])}
        out.append(dict(name=d.get('m_Name'), texs=texs))
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--apply', action='store_true')
    ap.add_argument('--nodes', default=r'D:\tools\test\rail_nodes2.json')
    ap.add_argument('--radius', type=float, default=KEEP_RADIUS)
    ap.add_argument('--flat', action='store_true', help='recompute per-face normals')
    a = ap.parse_args()

    names = json.load(open(NAMES, encoding='utf-8'))
    cands = sorted(glob.glob(os.path.join(HLOD, '**/hlod1/prefab/*_hlod.prefab.ab'), recursive=True))
    cands = [c for c in cands if os.sep + 'map_c01_terrain_0' in c and 'rock' in os.path.basename(c)]
    print('candidate clusters:', len(cands))

    keep = []
    for path in cands:
        bundle = os.path.relpath(path, AB).replace('\\', '/')
        key = bundle[:-3] if bundle.endswith('.ab') else bundle
        env = UnityPy.load(path)
        mesh_nodes = []
        for o in env.objects:
            if o.class_id != 43:
                continue
            # export just this mesh into a scratch dir so we can measure it
            scratch = os.path.join(ROOT, 'tmp', 'cmp', 'mp_one')
            os.makedirs(scratch, exist_ok=True)
            wrote = export_one(path, o, scratch)
            if not wrote:
                continue
            tt = os.path.basename(wrote)[:-4]
            mn, mx = bin_bbox(wrote)
            mesh_nodes.append((tt, wrote, mn, mx))
        if not mesh_nodes:
            continue
        d = min(dist_to_station(mn, mx) for _, _, mn, mx in mesh_nodes)
        ms = mats_of(env)
        keep.append(dict(path=path, bundle=bundle, key=key, meshes=mesh_nodes,
                         mats=ms, dist=d))

    keep.sort(key=lambda k: k['dist'])
    print('\nclusters within %.0f m of the station:' % a.radius)
    total_v = 0
    picked = []
    for k in keep:
        if k['dist'] > a.radius:
            continue
        for tt, wrote, mn, mx in k['meshes']:
            total_v += len(open(wrote, 'rb').read())
        picked.append(k)
        print('  d=%6.1f  %-58s meshes=%d mats=%s' % (
            k['dist'], os.path.basename(k['path']), len(k['meshes']),
            ','.join(m['name'] or '?' for m in k['mats'])))
        for tt, wrote, mn, mx in k['meshes']:
            print('      %-28s x[%6.0f,%6.0f] y[%6.0f,%6.0f] z[%6.0f,%6.0f]' % (
                tt, mn[0], mx[0], mn[1], mx[1], mn[2], mx[2]))
    print('picked %d clusters, %.1f MB of vertex data' % (len(picked), total_v / 1e6))
    if not a.apply:
        print('\n(dry run: nothing written)')
        return

    # ---- meshes + textures -------------------------------------------------------
    os.makedirs(MESH_DIR, exist_ok=True)
    os.makedirs(TEX_DIR, exist_ok=True)
    tex_cache = {}
    exported_tex = []
    new_nodes = []
    new_mats = []
    for k in picked:
        tag = '_T2' if '/map_c01_terrain_02/' in k['path'].replace(chr(92), '/') else ''
        k['tag'] = tag
        env = UnityPy.load(k['path'])
        stems = []
        for o in env.objects:
            if o.class_id == 43:
                w = export_one(k['path'], o, MESH_DIR, tag, a.flat)
                if w:
                    stems.append(os.path.basename(w)[:-4])
        for m in k['mats']:
            if not m['name']:
                continue
            albedo = ''
            for slot, pp in m['texs'].items():
                pid = pp.get('m_PathID')
                if not pid:
                    continue
                tn = names.get(k['key'] + '|' + str(pid))
                if not tn:
                    continue
                tagged = tn + k.get('tag', '')
                fn = T.export(tagged, TEX_DIR, {k['key'] + '|' + str(pid): tagged},
                              tex_cache)
                if fn and slot in ('_BaseColorTex', '_MainTex') and not albedo:
                    albedo = fn
                if fn:
                    exported_tex.append(fn)
            new_mats.append(dict(name=m['name'] + k.get('tag', ''), albedo=albedo, r=1.0, g=1.0, b=1.0,
                                 metallic=0.0, smooth=0.22, scale=0.4))
        for mesh_name in stems:
            new_nodes.append(dict(go=-(abs(hash(mesh_name)) % 10 ** 17),
                                  name=mesh_name, mesh=mesh_name,
                                  w=[0.0, 0.0, 0.0], wrot=[0.0, 0.0, 0.0, 1.0],
                                  wscale=[1.0, 1.0, 1.0], pos=[0.0, 0.0, 0.0],
                                  rot=[0.0, 0.0, 0.0, 1.0], scale=[1.0, 1.0, 1.0],
                                  mats=[m['name'] + k.get('tag', '') for m in k['mats'] if m['name']]))
    print('meshes exported ->', MESH_DIR)
    print('textures exported:', len(exported_tex))

    # ---- materials ---------------------------------------------------------------
    doc = json.load(open(MATS, encoding='utf-8'))
    have = {it['name'] for it in doc['items']}
    added = 0
    for m in new_mats:
        if m['name'] in have:
            continue
        if not m['albedo']:
            continue
        doc['items'].append(m)
        have.add(m['name'])
        added += 1
    json.dump(doc, open(MATS, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('materials added:', added)

    # ---- nodes -------------------------------------------------------------------
    doc = json.load(open(a.nodes, encoding='utf-8'))
    old = len(doc['nodes'])
    doc['nodes'] = [n for n in doc['nodes']
                    if not (n.get('name') or '').startswith(('P_C01_Cliff_', 'MS_Rock_HLOD_'))]
    doc['nodes'].extend(new_nodes)
    doc['total'] = len(doc['nodes'])
    json.dump(doc, open(a.nodes, 'w', encoding='utf-8'), ensure_ascii=False)
    print('nodes %d -> %d (removed %d old cliff nodes, added %d)' % (
        old, doc['total'], old - (doc['total'] - len(new_nodes)), len(new_nodes)))


def export_one(bundle_path, obj, out_dir, tag='', flat=False):
    """Export a single Mesh object the same way work/mesh_bin.py does."""
    # tex_export2.texture_dict() swaps mesh_probe's global typetree for the Texture2D one;
    # without restoring the Mesh tree every later mesh parses as garbage.
    MP.set_tree(MP.TREE)
    try:
        m = E.parse_mesh(obj.get_raw_data())
        vd = E.vertex_bytes(m, None)
        got = MB.build(vd, m['chans'], m['vcount']) if vd else None
    except Exception as e:
        import traceback
        print('  FAIL mesh:', type(e).__name__, e)
        print(traceback.format_exc().splitlines()[-4:])
        return None
    if not got:
        return None
    P, N, Tt, T1 = got
    idx = bytes(m.get('m_IndexBuffer') or b'')
    fmt = m.get('m_IndexFormat') or 0
    icount = len(idx) // (2 if fmt == 0 else 4)
    indices = (struct.unpack_from('<%dH' % icount, idx, 0) if fmt == 0
               else struct.unpack_from('<%dI' % icount, idx, 0))
    name = (m.get('m_Name') or str(obj.path_id)) + tag
    safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
    bpe = 2 if fmt == 0 else 4
    subs = []
    for sm in (m.get('m_SubMeshes') or []):
        st = int(int(sm.get('firstByte') or 0) / bpe)
        cnt = int(sm.get('indexCount') or 0)
        if cnt > 0 and st + cnt <= icount:
            subs.append((st, cnt))
    if subs and sum(c for _, c in subs) != icount:
        subs = []
    if flat and Tt is not None and len(indices) >= 3:
        P2, N2, T2 = [], [], []
        for t in range(0, len(indices) - 2, 3):
            ia, ib, ic = indices[t], indices[t + 1], indices[t + 2]
            if max(ia, ib, ic) >= len(P):
                continue
            pa, pb, pc = P[ia], P[ib], P[ic]
            u = [pb[i] - pa[i] for i in range(3)]
            v = [pc[i] - pa[i] for i in range(3)]
            n = (u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2],
                 u[0] * v[1] - u[1] * v[0])
            L = (n[0] ** 2 + n[1] ** 2 + n[2] ** 2) ** 0.5
            if L < 1e-9:
                continue
            n = (n[0] / L, n[1] / L, n[2] / L)
            P2 += [pa, pb, pc]
            N2 += [n, n, n]
            T2 += [Tt[ia], Tt[ib], Tt[ic]]
        if P2:
            P, N, Tt = P2, N2, T2
            indices = list(range(len(P2)))
    out = os.path.join(out_dir, safe + '.bin')
    MB.write(out, name, P, N, Tt, indices, T1, subs)
    return out


if __name__ == '__main__':
    main()
