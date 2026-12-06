"""Survey every chunk bundle for Bakery (LMA) textures and storage components.

Tells us how many chunks can get the original baked lighting, before touching Unity.
"""
import collections
import json
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab
exa_ab.install()
import UnityPy
import mesh_probe as M

AB_ROOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))


def main():
    bundles = []
    for dirpath, _dirs, files in os.walk(os.path.join(AB_ROOT, 'assets', 'res', 'maps')):
        for f in files:
            if f.endswith('.prefab.ab'):
                bundles.append(os.path.join(dirpath, f))
    bundles.sort()
    print('prefab bundles:', len(bundles))

    rows = []
    for path in bundles:
        rel = os.path.relpath(path, AB_ROOT).replace(os.sep, '/')
        key = rel[:-3]
        try:
            env = UnityPy.load(M.bundle_path(rel))
        except Exception as e:
            rows.append((os.path.basename(path), 0, 0, str(e)[:40]))
            continue
        final = dirmask = 0
        for o in env.objects:
            if o.class_id != 28:
                continue
            n = names.get('%s|%s' % (key, o.path_id), '')
            if 'lma' not in n.lower():
                continue
            if n.lower().endswith('_dirmask'):
                dirmask += 1
            elif n.lower().endswith('_final'):
                final += 1
        rows.append((os.path.basename(path), final, dirmask, ''))
        del env

    with_data = [r for r in rows if r[1] or r[2]]
    print('bundles with LMA:', len(with_data), '/', len(rows))
    print('total final:', sum(r[1] for r in rows), 'dirmask:', sum(r[2] for r in rows))
    for name, f, d, err in with_data:
        print('  %-52s final=%-3d dir=%-3d %s' % (name, f, d, err))


if __name__ == '__main__':
    main()
