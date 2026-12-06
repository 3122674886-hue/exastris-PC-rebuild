import sys, os, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()
import UnityPy

paths = [
    r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab",
]
import glob
more = sorted(glob.glob(r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\*\*.ab"))[:2]
paths += more

for p in paths:
    print("\n###", os.path.basename(p), os.path.getsize(p) // 1024, "KB")
    try:
        env = UnityPy.load(p)
    except Exception as e:
        print("  LOAD FAIL", type(e).__name__, str(e)[:120]); continue
    objs = list(env.objects)
    print("  objects:", len(objs))
    c = collections.Counter()
    for o in objs[:200]:
        try:
            c[o.type.name] += 1
        except Exception as e:
            c[f"?{e}"] += 1
    print("  types:", dict(c))
    if objs:
        o = objs[0]
        st = o.serialized_type
        print("  first obj:", o.type.name, "class_id", st.class_id, "tree:", "yes" if st.node else "NO")
        try:
            d = o.read()
            print("  read ok:", type(d).__name__)
        except Exception as e:
            print("  read fail:", type(e).__name__, str(e)[:100])
