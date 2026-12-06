"""Rewrite bundles with standard compression so stock tools (AssetRipper, AssetStudio) can read them.

    python work/ar_repack.py <bundle> [<bundle> ...] --out DIR

The game's bundles store their data blocks with a non-standard LZ4 variant
(block-info flag 5, `lz4_swap`). UnityPy needs `exa_ab.install()` to read that;
AssetRipper / AssetStudio / UABEA do not know it and silently report
"could not find any valid assets". Rewriting with packer='none' produces a
normal UnityFS file with the same objects.
"""
import argparse, os, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy

SOURCES = (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'),
           os.path.join(ROOT, 'raw', 'apk_ab'))


def resolve(bundle):
    for base in SOURCES:
        p = os.path.join(base, bundle)
        if os.path.exists(p):
            return p
    raise FileNotFoundError(bundle)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundles', nargs='+')
    ap.add_argument('--out', required=True)
    ap.add_argument('--packer', default='none', help='none | lz4 | lz4hc | lzma')
    args = ap.parse_args()
    os.makedirs(args.out, exist_ok=True)
    for b in args.bundles:
        src = resolve(b)
        name = os.path.basename(b)
        dst = os.path.join(args.out, name)
        env = UnityPy.load(src)
        bf = next(iter(env.files.values()))
        data = bf.save(packer=args.packer)
        open(dst, 'wb').write(data)
        print(f'{name}: {os.path.getsize(src)} -> {len(data)} bytes ({args.packer})')
        del env


if __name__ == '__main__':
    main()
