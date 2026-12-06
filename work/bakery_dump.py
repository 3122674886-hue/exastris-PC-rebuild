"""Dump Bakery's prefab-lightmap mapping out of a map chunk.

The game bakes with Bakery in prefab mode.  Each chunk prefab carries one or two
``BakeryPrefabLightmapData`` MonoBehaviours holding, per renderer, which atlas it uses and
the UV rect inside that atlas.  Bakery reuses Unity's lightmap naming (``_LMA<n>_final`` /
``_LMA<n>_dirmask``) but not Unity's LightmapSettings, which is why a plain
"search for LightmapSettings" finds nothing.

Layout found by probing (little endian, PPtr = int32 fileID + int64 pathID)::

    +32   int32  atlasCount1
    +36   PPtr[] atlases          (atlasCount1 entries, 12 B each)
          int32  atlasCount2
          PPtr[] atlases2         (shadowmask / lod variant, same size)
          int32  rendererCount
          PPtr[] renderers
          int32  indexCount       (= rendererCount)
          int32[] lightmapIndex   (0 .. atlasCount1-1)
          Vector4[] uvRect        (x, y, w, h inside the atlas)
          ...additional arrays (baked-uv / material ids) that we do not need

Usage::

    python work/bakery_dump.py --bundle assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab \
        --out tmp/bakery_railwaystation.json
"""
import argparse, json, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M

NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')


def pptr(raw, off):
    fid = struct.unpack_from('<i', raw, off)[0]
    pid = struct.unpack_from('<q', raw, off + 4)[0]
    return fid, pid


def find_atlas_arrays(raw, lma_pids):
    """Walk the contiguous PPtr runs that point at LMA textures."""
    arrays = []
    off = 0
    while off + 12 <= len(raw):
        fid, pid = pptr(raw, off)
        if fid == 0 and pid in lma_pids:
            start = off
            while off + 12 <= len(raw):
                f, p = pptr(raw, off)
                if f == 0 and p in lma_pids:
                    off += 12
                else:
                    break
            arrays.append((start, (off - start) // 12))
            continue
        off += 4
    return arrays


def find_renderer_array(raw, mr_pids, after):
    """count + PPtr[] where every element is a MeshRenderer of the same bundle."""
    off = after
    while off + 16 < len(raw):
        c = struct.unpack_from('<i', raw, off)[0]
        if 50 <= c <= 8000 and off + 4 + c * 12 <= len(raw):
            ok = 0
            for k in range(min(c, 300)):
                f, p = pptr(raw, off + 4 + k * 12)
                if f == 0 and p in mr_pids:
                    ok += 1
            if ok >= min(c, 300) * 0.5:
                return off, c
        off += 4
    return None, 0


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', required=True)
    ap.add_argument('--out', required=True)
    ap.add_argument('--names', default=NAMES)
    a = ap.parse_args()

    names = json.load(open(a.names, encoding='utf-8'))
    key = a.bundle[:-3] if a.bundle.endswith('.ab') else a.bundle
    env = UnityPy.load(M.bundle_path(a.bundle))

    lma = {}
    for o in env.objects:
        if o.class_id != 28:
            continue
        n = names.get(f'{key}|{o.path_id}', '')
        if '_LMA' in n:
            lma[o.path_id] = n
    # renderer pathID -> owning GameObject pathID (MeshRenderer layout: 0 fid, 4 pid)
    go_of = {}
    for o in env.objects:
        if o.class_id != 23:
            continue
        b = o.get_raw_data()
        if len(b) >= 12:
            go_of[o.path_id] = struct.unpack_from('<q', b, 4)[0]
    mrs = set(go_of)
    print(f'atlas textures={len(lma)}  meshrenderers={len(mrs)}')

    result = {'bundle': a.bundle, 'renderers': {}, 'atlasSets': []}
    for o in env.objects:
        if o.class_id != 114:
            continue
        raw = o.get_raw_data()
        if len(raw) < 4096:
            continue
        arrays = find_atlas_arrays(raw, set(lma))
        if not arrays:
            continue
        first = arrays[0]
        r_off, r_count = find_renderer_array(raw, mrs, first[0] + first[1] * 12)
        if r_off is None:
            continue
        idx_off = r_off + 4 + r_count * 12
        idx_count = struct.unpack_from('<i', raw, idx_off)[0]
        if idx_count != r_count:
            print(f'  ! {o.path_id}: index count {idx_count} != {r_count}, skipped')
            continue
        ints = idx_off + 4
        vecs = ints + idx_count * 4
        if vecs + idx_count * 16 > len(raw):
            print(f'  ! {o.path_id}: uv array out of range')
            continue

        # atlas arrays: first one is the colour atlas, the second the shadowmask/lod set
        atlas_start, atlas_n = first
        atlas_pids = [struct.unpack_from('<q', raw, atlas_start + i * 12 + 4)[0]
                      for i in range(atlas_n)]
        atlas_names = [lma.get(p, f'pid{p}') for p in atlas_pids]
        result['atlasSets'].append({'component': str(o.path_id), 'atlases': atlas_names})

        got = 0
        for i in range(idx_count):
            fid, pid = pptr(raw, r_off + 4 + i * 12)
            li = struct.unpack_from('<i', raw, ints + i * 4)[0]
            v = struct.unpack_from('<4f', raw, vecs + i * 16)
            if not (0 <= li < atlas_n):
                continue
            key_go = go_of.get(pid)
            if key_go is None:
                continue
            result['renderers'][str(key_go)] = {
                'atlas': atlas_names[li],
                'rect': [round(float(x), 6) for x in v],
                'renderer': str(pid),
            }
            got += 1
        print(f'  component {o.path_id}: renderers={r_count} mapped={got}')

    out = os.path.abspath(a.out)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    json.dump(result, open(out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(f'mapped renderers={len(result["renderers"])} atlasSets={len(result["atlasSets"])} -> {out}')


if __name__ == '__main__':
    main()
