"""Try the bundled TypeTreeGeneratorAPI on this game's IL2CPP pair.

If it works we get TypeTree nodes in AssetStudio / AssetsTools / AssetRipper
shape straight from libil2cpp.so + decrypted global-metadata.dat, which is the
format the importers actually consume.

    python work/tt_gen_probe.py [backend]
"""
import os, sys, zipfile
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'pylibs'))
from TypeTreeGeneratorAPI.TypeTreeGenerator import TypeTreeGenerator


def main():
    backend = sys.argv[1] if len(sys.argv) > 1 else 'AssetRipper'
    meta = open(os.path.join(ROOT, 'work', 'mem_meta', 'global-metadata.dat'), 'rb').read()
    with zipfile.ZipFile(os.path.join(ROOT, 'raw', 'base.apk')) as z:
        il2cpp = z.read('lib/arm64-v8a/libil2cpp.so')
    print('metadata', len(meta), 'il2cpp', len(il2cpp), 'backend', backend)
    g = TypeTreeGenerator('2020.3.45f1', backend)
    g.load_il2cpp(il2cpp, meta)
    names = g.get_loaded_dll_names()
    print('dlls', len(names), names[:5])
    defs = g.get_monobehaviour_definitions()
    print('monobehaviour definitions', len(defs), defs[:3])
    want = ('Assembly-CSharp', 'HGLodGroup')
    if want in defs:
        nodes = g.get_nodes(*want)
        print('HGLodGroup nodes', len(nodes))
        for n in nodes[:12]:
            print(' ' * n.m_Level, n.m_Level, n.m_Type, n.m_Name, hex(n.m_MetaFlag))
    else:
        print('HGLodGroup not in definitions')


if __name__ == '__main__':
    main()
