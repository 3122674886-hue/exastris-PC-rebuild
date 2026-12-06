import sys, os, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
env = UnityPy.load(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); scripts[o.path_id] = (d.m_ClassName, getattr(d, "m_Namespace", ""), getattr(d, "m_AssemblyName", ""))
        except Exception: pass
n = 0
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    info = scripts.get(pid)
    if not info or info[0] != "MathNode": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    print("script", info, "objname", raw[32:32+nlen].decode("utf-8","replace"), "len", len(body))
    print(body[:200].hex())
    n += 1
    if n >= 2: break
