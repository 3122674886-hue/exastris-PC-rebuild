import sys, os, glob, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\animal\al_1001\ac_al_1001.controller.ab"
env = UnityPy.load(p)
ms = {o.path_id: o for o in env.objects if o.type.name == "MonoScript"}
mbs = [o for o in env.objects if o.type.name == "MonoBehaviour"]
print("scripts", len(ms), "mbs", len(mbs))
for pid in list(ms)[:3]:
    try:
        d = ms[pid].read()
        print(" script", pid, d.m_ClassName, d.m_AssemblyName)
    except Exception as e:
        print(" script read err", e)
for o in mbs:
    raw = o.get_raw_data()
    hits = []
    for pid in ms:
        b = struct.pack("<Q", pid & 0xFFFFFFFFFFFFFFFF)
        i = raw.find(b, 0, 80)
        if i >= 0:
            hits.append((pid, i))
    print(" mb", o.path_id, "len", len(raw), "hits", hits[:3])
    if hits:
        off = hits[0][1]
        print("   bytes around", raw[max(0,off-16):off+24].hex())
