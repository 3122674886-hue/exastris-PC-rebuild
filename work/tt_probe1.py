import sys, os, binascii
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

B = os.path.join(ROOT, r'raw\files\Download\ab\assets\res\ui\panels\battlemainpanel.prefab.ab')
if not os.path.exists(B):
    B = os.path.join(ROOT, r'raw\apk_ab\assets\res\ui\panels\battlemainpanel.prefab.ab')
env = UnityPy.load(B)
print('bundle', B)
ms = []
mb = []
for o in env.objects:
    if o.class_id == 115:
        ms.append(o)
    elif o.class_id == 114:
        mb.append(o)
print('MonoScript', len(ms), 'MonoBehaviour', len(mb))
for o in ms[:3]:
    d = o.get_raw_data()
    print('\n== MonoScript pid', o.path_id, 'size', len(d))
    print(binascii.hexlify(d).decode())
    print(''.join(chr(c) if 32 <= c < 127 else '.' for c in d))
print('\n== smallest MonoBehaviours ==')
for o in sorted(mb, key=lambda x: x.byte_size)[:3]:
    d = o.get_raw_data()
    print('\npid', o.path_id, 'size', len(d))
    print(binascii.hexlify(d).decode())
    print(''.join(chr(c) if 32 <= c < 127 else '.' for c in d))
