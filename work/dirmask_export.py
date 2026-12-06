"""Export Bakery's directional-mask atlases (`_LMA<n>_dirmask`) next to the colour pages.

Bakery stores the dominant light direction of each texel in RGB (encoded as dir*0.5+0.5,
which is why the pages look like a normal map) and the shadow/occlusion term in alpha.
They are plain ASTC 6x6 like the colour pages, so `tex_export2.manual_texture` +
`tex_export2.decode` handle them without special cases.

    python work/dirmask_export.py --bundle assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab \
        --out D:\\tools\\test\\lma_dir
"""
import argparse, json, os, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import tex_export2 as T


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', required=True)
    ap.add_argument('--out', required=True)
    ap.add_argument('--names', default=os.path.join(ROOT, 'out', 'p2', 'pidname.json'))
    a = ap.parse_args()

    names = json.load(open(a.names, encoding='utf-8'))
    key = a.bundle[:-3] if a.bundle.endswith('.ab') else a.bundle
    os.makedirs(a.out, exist_ok=True)
    env = UnityPy.load(M.bundle_path(a.bundle))

    done = failed = 0
    for o in env.objects:
        if o.class_id != 28:
            continue
        name = names.get(f'{key}|{o.path_id}', '')
        if 'dirmask' not in name:
            continue
        d = T.manual_texture(o.get_raw_data())
        img = T.decode(d, env)[0] if d else None
        if img is None:
            failed += 1
            continue
        img.save(os.path.join(a.out, name + '.png'))
        done += 1
    print(f'dirmask exported {done} failed {failed} -> {a.out}')


if __name__ == '__main__':
    main()
