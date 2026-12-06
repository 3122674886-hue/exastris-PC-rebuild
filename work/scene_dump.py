r"""Dump a scene chunk bundle into a JSON node graph Unity can rebuild.

AssetRipper cannot resolve PPtrs for this game (every mesh reference exports as the
deadbeef placeholder) and MeshRenderer/Mesh typetrees do not match this build, so we
take what *is* readable -- GameObject, Transform, MeshFilter -- and resolve each mesh
reference ourselves: PPtr(fileID, pathID) -> externals[fileID-1] CAB -> bundle -> the
extracted file name recorded in the bundle|pathID index.

    python work/scene_dump.py <bundle.ab> --out nodes.json
"""
import argparse, json, os, sqlite3, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab; exa_ab.install()
import UnityPy

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')



def _mul(a, b):
    return [[sum(a[i][k] * b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]


def _trs(p, q, s):
    x, y, z, w = q
    xx, yy, zz = x * x, y * y, z * z
    xy, xz, yz = x * y, x * z, y * z
    wx, wy, wz = w * x, w * y, w * z
    r = [[1 - 2 * (yy + zz), 2 * (xy - wz), 2 * (xz + wy)],
         [2 * (xy + wz), 1 - 2 * (xx + zz), 2 * (yz - wx)],
         [2 * (xz - wy), 2 * (yz + wx), 1 - 2 * (xx + yy)]]
    m = [[r[i][j] * s[j] for j in range(3)] + [p[i]] for i in range(3)]
    m.append([0.0, 0.0, 0.0, 1.0])
    return m


def _world(tr, trs, cache, depth=0):
    pid = tr.get('__pid__')
    if pid in cache:
        return cache[pid]
    local = _trs(
        [tr['m_LocalPosition'][k] for k in 'xyz'],
        [tr['m_LocalRotation'][k] for k in 'xyzw'],
        [tr['m_LocalScale'][k] for k in 'xyz'])
    fa = (tr.get('m_Father') or {}).get('m_PathID')
    parent = trs.get(fa)
    m = _mul(_world(parent, trs, cache, depth + 1), local) if parent is not None and depth < 64 else local
    cache[pid] = m
    return m


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundle')
    ap.add_argument('--out', required=True)
    ap.add_argument('--db', default=DB)
    ap.add_argument('--names', default=NAMES)
    a = ap.parse_args()

    names = json.load(open(a.names, encoding='utf-8'))
    con = sqlite3.connect(f'file:{a.db}?mode=ro', uri=True)
    cab_bundle = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}

    env = UnityPy.load(a.bundle)
    gos, trs, mfs = {}, {}, {}
    for o in env.objects:
        if o.class_id not in (1, 4, 33):
            continue
        try:
            d = o.read_typetree()
        except Exception:
            continue
        if o.class_id == 1:
            gos[o.path_id] = d.get('m_Name')
        elif o.class_id == 4:
            trs[o.path_id] = d
        else:
            try:
                mfs[o.path_id] = (d, (o.assets_file.name or '').lower())
            except Exception:
                mfs[o.path_id] = (d, '')

    # per serialized file: cab name -> list of external bundle paths (fileID index)
    fid_bundle = {}
    for bf in env.files.values():
        for cab, sf in getattr(bf, 'files', {}).items():
            ex = []
            try:
                for fi in sf.externals:
                    ex.append((fi.path or '').split('/')[-1].lower())
            except Exception:
                pass
            fid_bundle[cab.lower()] = [cab_bundle.get(c) for c in ex]

    def mesh_name(sf_name, pp):
        fid = pp.get('m_FileID', 0) or 0
        pid = pp.get('m_PathID')
        if fid == 0:
            b = cab_bundle.get(sf_name)
        else:
            lst = fid_bundle.get(sf_name) or []
            b = lst[fid - 1] if 0 < fid <= len(lst) else None
        if not b:
            return ''
        key = b[:-3] if b.endswith('.ab') else b
        return names.get(f'{key}|{pid}') or ''

    wcache = {}
    tr_by_go = {(d.get('m_GameObject') or {}).get('m_PathID'): pid for pid, d in trs.items()}
    nodes = []
    for pid, (d, sf_name) in mfs.items():
        go_pid = (d.get('m_GameObject') or {}).get('m_PathID')
        tr = trs.get(tr_by_go.get(go_pid))
        if tr is None:
            continue
        tr = dict(tr); tr['__pid__'] = tr_by_go.get(go_pid)
        wm = _world(tr, trs, wcache)
        wpos = [round(wm[i][3], 3) for i in range(3)]
        pos, rot, scl = tr['m_LocalPosition'], tr['m_LocalRotation'], tr['m_LocalScale']
        nodes.append(dict(w=wpos,
            go=go_pid, name=gos.get(go_pid, ''),
            pos=[round(pos['x'], 4), round(pos['y'], 4), round(pos['z'], 4)],
            rot=[round(rot['x'], 4), round(rot['y'], 4), round(rot['z'], 4), round(rot['w'], 4)],
            scale=[round(scl['x'], 4), round(scl['y'], 4), round(scl['z'], 4)],
            mesh=mesh_name(sf_name, d.get('m_Mesh') or {})))

    json.dump(dict(bundle=os.path.basename(a.bundle), total=len(nodes), nodes=nodes),
              open(a.out, 'w', encoding='utf-8'), ensure_ascii=False)
    print(f'nodes={len(nodes)} withMesh={sum(1 for n in nodes if n["mesh"])} -> {a.out}')


if __name__ == '__main__':
    main()
