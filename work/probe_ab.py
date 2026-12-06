import os, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import UnityPy
from UnityPy.files import SerializedFile

root = r"D:\Desktop\ExAstris\raw\files\Download\ab"
files = []
for d, _, fs in os.walk(root):
    for f in fs:
        if f.endswith(".ab"):
            p = os.path.join(d, f)
            s = os.path.getsize(p)
            if s > 2000:
                files.append((s, p))
files.sort()
print("bundles >2KB:", len(files))
for sz, p in files[:2]:
    print(f"\n=== {sz/1024:.0f} KB  {os.path.relpath(p, root)}")
    with open(p, "rb") as fh:
        print("  head:", fh.read(48))
    env = UnityPy.load(p)
    for name, f in env.files.items():
        if not isinstance(f, SerializedFile):
            print("  non-sf:", type(f).__name__)
            continue
        print("  sf version:", f.header.version, "unity:", f.unity_version)
        for attr in ("m_EnableTypeTree", "enable_type_tree"):
            if hasattr(f, attr):
                print("  ", attr, getattr(f, attr))
        objs = list(f.objects.items())
        print("  objects:", len(objs))
        for oid, o in objs[:8]:
            tt = getattr(o, "serialized_type", None)
            node = getattr(tt, "node", None) if tt else None
            print(f"    id={oid} class={tt.class_id if tt else '?'} node={'yes' if node else 'NO'}")
