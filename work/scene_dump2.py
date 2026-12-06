r"""scene_dump + material names: same node graph, but each node also carries the
materials its MeshRenderer/SkinnedMeshRenderer points at.

The renderer component is not part of the old dump because the pipeline only needed
geometry.  Materials live in their own bundles, so we resolve them exactly the same
way as meshes: PPtr(fileID, pathID) -> externals[fileID-1] CAB -> bundle -> the
`bundle|pathID -> name` index.

    python work/scene_dump2.py <bundle.ab> --out rail_nodes2.json
"""
import argparse, json, math, os, sqlite3, struct, sys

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


def _quat_scale(m):
    """Rotation (x,y,z,w) and per-axis scale of a 3x4 TRS world matrix.

    The builder needs the accumulated world rotation, not the node's local one: the chunk
    root alone carries a 135 degree yaw, so using local rotations rendered every prop
    rotated away from where the level put it.
    """
    sx = math.sqrt(sum(m[i][0] ** 2 for i in range(3))) or 1.0
    sy = math.sqrt(sum(m[i][1] ** 2 for i in range(3))) or 1.0
    sz = math.sqrt(sum(m[i][2] ** 2 for i in range(3))) or 1.0
    r = [[m[i][j] / (sx, sy, sz)[j] for j in range(3)] for i in range(3)]
    det = (r[0][0] * (r[1][1] * r[2][2] - r[1][2] * r[2][1])
           - r[0][1] * (r[1][0] * r[2][2] - r[1][2] * r[2][0])
           + r[0][2] * (r[1][0] * r[2][1] - r[1][1] * r[2][0]))
    if det < 0:
        for i in range(3):
            r[i][0] = -r[i][0]
        sx = -sx
    t = r[0][0] + r[1][1] + r[2][2]
    if t > 0.0:
        s = math.sqrt(t + 1.0) * 2.0
        q = [(r[2][1] - r[1][2]) / s, (r[0][2] - r[2][0]) / s, (r[1][0] - r[0][1]) / s, 0.25 * s]
    elif r[0][0] > r[1][1] and r[0][0] > r[2][2]:
        s = math.sqrt(1.0 + r[0][0] - r[1][1] - r[2][2]) * 2.0
        q = [0.25 * s, (r[0][1] + r[1][0]) / s, (r[0][2] + r[2][0]) / s, (r[2][1] - r[1][2]) / s]
    elif r[1][1] > r[2][2]:
        s = math.sqrt(1.0 + r[1][1] - r[0][0] - r[2][2]) * 2.0
        q = [(r[0][1] + r[1][0]) / s, 0.25 * s, (r[1][2] + r[2][1]) / s, (r[0][2] - r[2][0]) / s]
    else:
        s = math.sqrt(1.0 + r[2][2] - r[0][0] - r[1][1]) * 2.0
        q = [(r[0][2] + r[2][0]) / s, (r[1][2] + r[2][1]) / s, 0.25 * s, (r[1][0] - r[0][1]) / s]
    return [round(c, 6) for c in q], [round(sx, 5), round(sy, 5), round(sz, 5)]


def _world(pid, trs, cache, depth=0, missing=None):
    """World matrix of the Transform with path id `pid`.

    The cache MUST be keyed by the Transform's own path id.  An earlier version passed the
    parent dictionary straight into the recursion without its id, so every ancestor was
    cached under `None` and the first ancestor ever computed (the chunk root) was reused
    for all of them: every intermediate transform in the chain was silently dropped.  A
    merged mesh whose parent carried the placement offset therefore landed on the chunk
    root instead of where the level put it.
    """
    if pid in cache:
        return cache[pid]
    tr = trs.get(pid)
    if tr is None:
        if missing is not None:
            missing.add(pid)
        return [[1.0, 0.0, 0.0, 0.0], [0.0, 1.0, 0.0, 0.0],
                [0.0, 0.0, 1.0, 0.0], [0.0, 0.0, 0.0, 1.0]]
    local = _trs(
        [tr['m_LocalPosition'][k] for k in 'xyz'],
        [tr['m_LocalRotation'][k] for k in 'xyzw'],
        [tr['m_LocalScale'][k] for k in 'xyz'])
    fa = (tr.get('m_Father') or {}).get('m_PathID')
    m = _mul(_world(fa, trs, cache, depth + 1, missing), local) if fa and depth < 64 else local
    cache[pid] = m
    return m


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundle')
    ap.add_argument('--out', required=True)
    ap.add_argument('--db', default=DB)
    ap.add_argument('--names', default=NAMES)
    ap.add_argument('--keep-assets', action='store_true',
                    help='keep the source prefab assets the level was flattened from (default: drop them)')
    a = ap.parse_args()

    names = json.load(open(a.names, encoding='utf-8'))
    con = sqlite3.connect(f'file:{a.db}?mode=ro', uri=True)
    cab_bundle = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}

    env = UnityPy.load(a.bundle)
    gos, trs, mfs, rnd = {}, {}, {}, {}
    for o in env.objects:
        if o.class_id not in (1, 4, 23, 33):
            continue
        sf_name = (o.assets_file.name or '').lower()
        if o.class_id == 23:
            # The 2020 TypeTree in the TPK carries fields this build lacks
            # (m_RayTracingMode / m_RayTraceProcedural), so typing the whole
            # Renderer drifts.  Empirically every MeshRenderer in this build is
            # `152 + 12 * n` bytes with the material count at 76 and the PPtr
            # array at 80 -- validated per object below, and only that array is
            # needed here.
            b = o.get_raw_data()
            n = struct.unpack_from('<i', b, 76)[0]
            if not (0 <= n <= 40) or len(b) != 152 + 12 * n:
                continue
            gid = struct.unpack_from('<q', b, 4)[0]
            rnd[gid] = ([(struct.unpack_from('<i', b, 80 + 12 * i)[0],
                          struct.unpack_from('<q', b, 84 + 12 * i)[0]) for i in range(n)], sf_name)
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
            mfs[o.path_id] = (d, sf_name)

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

    def resolve(sf_name, pp):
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
    missing_fathers = set()
    tr_by_go = {(d.get('m_GameObject') or {}).get('m_PathID'): pid for pid, d in trs.items()}

    # The bundle carries the level AND the source prefab assets it was flattened from
    # (Map_*_Env, P_C01_* ...).  Only the level belongs in the scene: the asset copies sit
    # at their authoring origin, so keeping them duplicated every mesh at wrong places.
    children = {}
    for pid, d in trs.items():
        fa = (d.get('m_Father') or {}).get('m_PathID')
        if fa:
            children.setdefault(fa, []).append(pid)

    def _desc(pid, seen):
        n = 0
        for c in children.get(pid, []):
            if c not in seen:
                seen.add(c)
                n += 1 + _desc(c, seen)
        return n

    root_pids = [pid for pid, d in trs.items() if not (d.get('m_Father') or {}).get('m_PathID')]
    root_desc = sorted(((_desc(pid, set()), pid) for pid in root_pids), reverse=True)
    chunk_key = os.path.basename(a.bundle).split('.')[0].replace('_', '').lower()
    level_root, rule = None, 'none'
    for n, pid in root_desc:
        if (gos.get((trs[pid].get('m_GameObject') or {}).get('m_PathID')) or '').replace('_', '').lower() == chunk_key:
            level_root, rule = pid, 'name'
            break
    if level_root is None and root_desc:
        level_root, rule = root_desc[0][1], 'descendants'
    in_level = set()
    if level_root is not None:
        stack = [level_root]
        while stack:
            p = stack.pop()
            if p in in_level:
                continue
            in_level.add(p)
            stack.extend(children.get(p, []))
    print(f'roots={len(root_pids)} levelRoot={gos.get((trs[level_root].get("m_GameObject") or {}).get("m_PathID")) if level_root else None} '
          f'rule={rule} levelTransforms={len(in_level)}')

    nodes = []
    dropped = 0
    for pid, (d, sf_name) in mfs.items():
        go_pid = (d.get('m_GameObject') or {}).get('m_PathID')
        tpid = tr_by_go.get(go_pid)
        tr = trs.get(tpid)
        if tr is None:
            continue
        if not a.keep_assets and level_root is not None and tpid not in in_level:
            dropped += 1
            continue
        wm = _world(tpid, trs, wcache, 0, missing_fathers)
        wpos = [round(wm[i][3], 3) for i in range(3)]
        wrot, wscale = _quat_scale(wm)
        pos, rot, scl = tr['m_LocalPosition'], tr['m_LocalRotation'], tr['m_LocalScale']
        mats = []
        rd = rnd.get(go_pid)
        if rd:
            for fid_, pid_ in rd[0]:
                n = resolve(rd[1], {'m_FileID': fid_, 'm_PathID': pid_})
                if n:
                    mats.append(n)
        nodes.append(dict(w=wpos, wrot=wrot, wscale=wscale,
            go=go_pid, name=gos.get(go_pid, ''),
            pos=[round(pos['x'], 4), round(pos['y'], 4), round(pos['z'], 4)],
            rot=[round(rot['x'], 4), round(rot['y'], 4), round(rot['z'], 4), round(rot['w'], 4)],
            scale=[round(scl['x'], 4), round(scl['y'], 4), round(scl['z'], 4)],
            mesh=resolve(sf_name, d.get('m_Mesh') or {}),
            mats=mats))

    json.dump(dict(bundle=os.path.basename(a.bundle), total=len(nodes), nodes=nodes),
              open(a.out, 'w', encoding='utf-8'), ensure_ascii=False)
    dist = {m for n in nodes for m in n['mats']}
    print(f'nodes={len(nodes)} withMesh={sum(1 for n in nodes if n["mesh"])} '
          f'withMat={sum(1 for n in nodes if n["mats"])} distinctMats={len(dist)} '
          f'droppedAssetCopies={dropped} missingFathers={len(missing_fathers)} -> {a.out}')


if __name__ == '__main__':
    main()
