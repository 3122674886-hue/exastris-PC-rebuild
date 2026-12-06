r"""Patch BuildMapScene2.cs so a full rebuild keeps the sub-meshes and their materials.

The manual repair (Assets/Editor/RemeshSubs.cs) fixes the existing scene, but the
rebuild path has to produce the same result or the next `BuildMapScene2.Run` would
flatten the station again (every node rendered with material slot 0).

    python work/patch_build_submesh.py [--dry]

Two edits:
  1. ReadBin(): parse the optional trailing sub-mesh table and SetTriangles per slot.
  2. node placement: assign a Material[] sized to mesh.subMeshCount instead of
     `mr.sharedMaterial = mats[n.mats[0]]`.
"""
import argparse
import io
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CS = r'D:\tools\test\scene\proj\ExportedProject\Assets\Editor\BuildMapScene2.cs'

MAT_OLD = """            var mr = go.AddComponent<MeshRenderer>();
            Material m = null;
            if (n.mats != null && n.mats.Length > 0) mats.TryGetValue(n.mats[0], out m);
            if (m == null) { m = fallback; noMat++; }
            mr.sharedMaterial = m;"""

MAT_NEW = """            var mr = go.AddComponent<MeshRenderer>();
            // one material per sub-mesh: slot i drives sub-mesh i, so a floor mesh that
            // carries [wall, blue tile] stops rendering as a wall-only slab
            int slots = Mathf.Max(1, mesh.subMeshCount);
            var assign = new Material[slots];
            for (int s = 0; s < slots; s++)
            {
                Material ms = null;
                if (n.mats != null && n.mats.Length > 0)
                    mats.TryGetValue(n.mats[Mathf.Min(s, n.mats.Length - 1)], out ms);
                if (ms == null) { ms = fallback; if (s == 0) noMat++; }
                assign[s] = ms;
            }
            mr.sharedMaterials = assign;
            Material m = assign[0];"""

READ_OLD = """        var tris = new int[icount];
        for (int i = 0; i < icount; i++, p += 4) tris[i] = (int)BitConverter.ToUInt32(b, p);

        var m = new Mesh { name = name };
        if (vcount > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.vertices = verts;
        m.triangles = tris;"""

READ_NEW = """        var tris = new int[icount];
        for (int i = 0; i < icount; i++, p += 4) tris[i] = (int)BitConverter.ToUInt32(b, p);

        // optional trailing sub-mesh table: uint32 count, then (start, count) pairs
        var subs = new List<Vector2Int>();
        if (p + 4 <= b.Length)
        {
            int ns = BitConverter.ToInt32(b, p); p += 4;
            if (ns > 0 && ns <= 16 && p + ns * 8 <= b.Length)
                for (int i = 0; i < ns; i++, p += 8)
                    subs.Add(new Vector2Int(BitConverter.ToInt32(b, p), BitConverter.ToInt32(b, p + 4)));
        }
        int subTotal = 0;
        foreach (var sv in subs) subTotal += sv.y;
        if (subs.Count < 2 || subTotal != icount) subs.Clear();

        var m = new Mesh { name = name };
        if (vcount > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.vertices = verts;
        if (subs.Count > 1)
        {
            m.subMeshCount = subs.Count;
            for (int i = 0; i < subs.Count; i++)
            {
                var slice = new int[subs[i].y];
                Array.Copy(tris, subs[i].x, slice, 0, subs[i].y);
                m.SetTriangles(slice, i, false);
            }
        }
        else
        {
            m.triangles = tris;
        }"""


MARK = {'materials': 'one material per sub-mesh: slot i drives sub-mesh i',
        'readbin': 'optional trailing sub-mesh table: uint32 count'}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--dry', action='store_true')
    a = ap.parse_args()
    s = io.open(CS, encoding='utf-8-sig').read()
    n = 0
    for old, new, tag in ((MAT_OLD, MAT_NEW, 'materials'), (READ_OLD, READ_NEW, 'readbin')):
        if MARK[tag] in s:
            print('already patched:', tag)
            continue
        if old not in s:
            raise SystemExit('anchor not found: ' + tag)
        s = s.replace(old, new)
        n += 1
    if a.dry or n == 0:
        print('would patch', n, 'block(s)')
        return
    io.open(CS, 'w', encoding='utf-8').write(s)
    print('patched', n, 'block(s) ->', CS)


if __name__ == '__main__':
    main()
