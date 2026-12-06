r"""Hunt the C01 HLOD layer for rock/cliff geometry that carries a real placement.

`tmp/ref/hlod_hunt.py` only counted non-identity transforms per file.  This walks every
`*.prefab.ab` under `maps/c01/hlod/**` (i.e. hlod0/ of each POI, which the earlier pass
only sampled by basename and therefore mixed up duplicates), accumulates the Transform
chain relative to the prefab root, and reports for each mesh node:

    file | object name | world pos | world scale | mesh name

then filters rock/cliff entries to the station-back box.

    python work/cliff_hunt.py                 # summary + rock rows near the station
    python work/cliff_hunt.py --all-pos        # every rock row with its pos
"""
import argparse
import json
import os
import sqlite3
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab  # noqa: E402
exa_ab.install()
import UnityPy  # noqa: E402

AB = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab', 'assets', 'res', 'maps', 'c01', 'hlod')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')
KEYS = ('rock', 'cliff', 'mountain', 'blocking')

# station back: generous box, plus a near-station filter (within 900 m of the platform)
ST_BOX = (-1300, -950, 80, 260)         # xmin xmax zmin zmax
ST_CENTRE = (-1134.0, 82.0)


def mul(a, b):
    return [[sum(a[i][k] * b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]


def trs(p, q, s):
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


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--all-pos', action='store_true')
    ap.add_argument('--rows-out', default='')
    a = ap.parse_args()

    names = json.load(open(NAMES, encoding='utf-8'))
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    cab_bundle = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}

    files = []
    for dp, _, fs in os.walk(AB):
        for f in fs:
            if f.endswith('.prefab.ab'):
                files.append(os.path.join(dp, f))
    files.sort()
    print('prefab files:', len(files))

    all_rows = []           # (rel dir, file, go name, x,y,z, sx,sy,sz, mesh)
    per_file = []
    for path in files:
        try:
            env = UnityPy.load(path)
        except Exception as e:
            print('  load fail', os.path.basename(path), type(e).__name__)
            continue
        gos, trmap, mfs = {}, {}, {}
        for o in env.objects:
            try:
                if o.class_id == 1:
                    gos[o.path_id] = o.read_typetree().get('m_Name') or ''
                elif o.class_id == 4:
                    trmap[o.path_id] = o.read_typetree()
                elif o.class_id == 33:
                    mfs[o.path_id] = (o.read_typetree(), (o.assets_file.name or '').lower())
            except Exception:
                continue
        if not mfs:
            continue
        # externals: fileID-1 -> cab -> bundle -> name index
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

        def resolve(sf_cab, pp):
            fid = pp.get('m_FileID', 0) or 0
            pid = pp.get('m_PathID')
            if fid == 0:
                b = cab_bundle.get(sf_cab)
            else:
                lst = fid_bundle.get(sf_cab) or []
                b = lst[fid - 1] if 0 < fid <= len(lst) else None
            if not b:
                return ''
            key = b[:-3] if b.endswith('.ab') else b
            return names.get(f'{key}|{pid}') or ''

        cache = {}

        def world(pid, depth=0):
            if pid in cache:
                return cache[pid]
            d = trmap.get(pid)
            if d is None:
                return [[1, 0, 0, 0], [0, 1, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]]
            p = d.get('m_LocalPosition') or {}
            q = d.get('m_LocalRotation') or {}
            s = d.get('m_LocalScale') or {}
            local = trs([p.get('x', 0), p.get('y', 0), p.get('z', 0)],
                        [q.get('x', 0), q.get('y', 0), q.get('z', 0), q.get('w', 1)],
                        [s.get('x', 1), s.get('y', 1), s.get('z', 1)])
            fa = (d.get('m_Father') or {}).get('m_PathID')
            m = mul(world(fa, depth + 1), local) if fa and depth < 64 else local
            cache[pid] = m
            return m

        mf_by_go = {(d.get('m_GameObject') or {}).get('m_PathID'): (d, cab) for d, cab in mfs.values()}
        tr_by_go = {(d.get('m_GameObject') or {}).get('m_PathID'): pid for pid, d in trmap.items()}
        rel = os.path.relpath(os.path.dirname(path), AB).replace('\\', '/')
        rows = []
        for go_pid, (mf, sf_cab) in mf_by_go.items():
            tpid = tr_by_go.get(go_pid)
            if tpid is None:
                continue
            m = world(tpid)
            pos = [round(m[i][3], 3) for i in range(3)]
            sc = [round((m[0][j] ** 2 + m[1][j] ** 2 + m[2][j] ** 2) ** 0.5, 3) for j in range(3)]
            mesh = resolve(sf_cab, mf.get('m_Mesh') or {})
            rows.append((rel, os.path.basename(path), gos.get(go_pid, ''), pos, sc, mesh))
        for r in rows:
            all_rows.append(r)
        per_file.append((rel, os.path.basename(path), len(trmap), len(rows)))

    if a.rows_out:
        json.dump([dict(dir=r[0], file=r[1], name=r[2], pos=r[3], scale=r[4], mesh=r[5])
                   for r in all_rows], open(a.rows_out, 'w', encoding='utf-8'), ensure_ascii=False)
    print('files with meshes:', len(per_file), 'mesh rows:', len(all_rows))

    def is_rock(r):
        s = (r[2] + ' ' + r[5]).lower()
        return any(k in s for k in KEYS)

    rocks = [r for r in all_rows if is_rock(r)]
    print('rock/cliff mesh rows (all files):', len(rocks))

    # coordinate-space report: bbox of all mesh nodes per file, and global
    if all_rows:
        xs = [r[3][0] for r in all_rows]
        zs = [r[3][2] for r in all_rows]
        print('global mesh-node x %.0f..%.0f  z %.0f..%.0f' % (min(xs), max(xs), min(zs), max(zs)))

    in_box = [r for r in rocks
              if ST_BOX[0] <= r[3][0] <= ST_BOX[1] and ST_BOX[2] <= r[3][2] <= ST_BOX[3]]
    near = sorted(rocks, key=lambda r: ((r[3][0] - ST_CENTRE[0]) ** 2 + (r[3][2] - ST_CENTRE[1]) ** 2) ** 0.5)
    print('\n--- rock rows inside box x[%d,%d] z[%d,%d]: %d ---' % (ST_BOX + (len(in_box),)))
    for r in in_box[:80]:
        print('  %-46s %-34s pos=(%8.1f,%8.1f,%8.1f) sc=(%.2f,%.2f,%.2f) mesh=%s' % (
            r[0] + '/' + r[1], r[2][:34], r[3][0], r[3][1], r[3][2], r[4][0], r[4][1], r[4][2], r[5]))

    print('\n--- 25 rock rows nearest the station platform ---')
    for r in near[:25]:
        d = ((r[3][0] - ST_CENTRE[0]) ** 2 + (r[3][2] - ST_CENTRE[1]) ** 2) ** 0.5
        print('  d=%6.0f  %-44s %-30s pos=(%8.1f,%8.1f,%8.1f) sc=(%.2f,%.2f,%.2f) mesh=%s' % (
            d, r[0] + '/' + r[1], r[2][:30], r[3][0], r[3][1], r[3][2], r[4][0], r[4][1], r[4][2], r[5]))

    if a.all_pos:
        print('\n--- all rock rows ---')
        for r in sorted(rocks, key=lambda r: (r[1], r[2])):
            print('  %-46s %-34s pos=(%8.1f,%8.1f,%8.1f) sc=(%.2f,%.2f,%.2f) mesh=%s' % (
                r[0] + '/' + r[1], r[2][:34], r[3][0], r[3][1], r[3][2], r[4][0], r[4][1], r[4][2], r[5]))

    # per-file summary for files that contain rocks
    rock_files = {}
    for r in rocks:
        rock_files.setdefault(r[0] + '/' + r[1], 0)
        rock_files[r[0] + '/' + r[1]] += 1
    print('\n--- files with rock rows (top 40 by count) ---')
    for k, v in sorted(rock_files.items(), key=lambda kv: -kv[1])[:40]:
        print('  %-58s rocks=%d' % (k, v))


if __name__ == '__main__':
    main()
