import sys, os
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

B = sys.argv[1] if len(sys.argv) > 1 else os.path.join(
    ROOT, r'out\..\raw\files\Download\ab\assets\artres\characters\animal\mesh\p_al_1001.prefab.ab')
env = UnityPy.load(B)
print('file', B)
for name, bf in env.files.items():
    print(' bundlefile', name, 'cabs', list(bf.files.keys())[:3])
for o in env.objects:
    nm = ''
    try:
        nm = o.peek_name()
    except Exception as e:
        nm = f'<err {type(e).__name__}>'
    print(f'  pid={o.path_id:>20} cid={o.class_id:<4} {o.type.name:<24} size={o.byte_size:<6} name={nm!r}')
