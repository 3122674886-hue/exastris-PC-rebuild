r"""One-off probe: structure of an HLOD group prefab that contains rocks.

Prints every Transform with its accumulated position/scale (relative to the prefab's own
root), its GameObject name, and the MeshFilter's mesh path id / resolved name when the
name index knows it.
"""
import json
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab  # noqa: E402
exa_ab.install()
import UnityPy  # noqa: E402

NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')
NAMES_D = json.load(open(NAMES, encoding='utf-8'))


def main(path):
    env = UnityPy.load(path)
    gos, trs, mfs = {}, {}, {}
    for o in env.objects:
        if o.class_id == 1:
            try:
                gos[o.path_id] = o.read_typetree().get('m_Name')
            except Exception:
                pass
        elif o.class_id == 4:
            try:
                trs[o.path_id] = o.read_typetree()
            except Exception:
                pass
        elif o.class_id == 33:
            try:
                mfs[o.path_id] = o.read_typetree()
            except Exception:
                pass
    print('objects go=%d tr=%d mf=%d' % (len(gos), len(trs), len(mfs)))
    # which meshes / names
    mf_by_go = {(d.get('m_GameObject') or {}).get('m_PathID'): d for d in mfs.values()}
    for pid, d in trs.items():
        go = (d.get('m_GameObject') or {}).get('m_PathID')
        fa = (d.get('m_Father') or {}).get('m_PathID') or 0
        pos = d.get('m_LocalPosition') or {}
        sc = d.get('m_LocalScale') or {}
        mf = mf_by_go.get(go)
        mesh = ''
        if mf:
            mp = (mf.get('m_Mesh') or {})
            mesh = 'mesh_fid=%s pid=%s' % (mp.get('m_FileID'), mp.get('m_PathID'))
        print('tr=%-6s go=%-6s father=%-6s name=%-42s pos=(%8.2f,%8.2f,%8.2f) sc=(%.2f,%.2f,%.2f) %s' % (
            pid, go, fa, (gos.get(go) or '')[:42],
            pos.get('x', 0), pos.get('y', 0), pos.get('z', 0),
            sc.get('x', 0), sc.get('y', 0), sc.get('z', 0), mesh))


if __name__ == '__main__':
    main(sys.argv[1])
