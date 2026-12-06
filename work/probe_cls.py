import sys, os, json, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
m = mdata.Meta()
by = {}
for i in range(m.n_types): by.setdefault(m.name(i), i)
for n in ["Macro","GamePlayMacro","GamePlayFlowGraph","SkillNumericalData"]:
    i = by.get(n)
    if i is None:
        cand = [k for k in by if k.endswith("."+n)]
        i = by.get(cand[0]) if cand else None
    print(n, "->", m.name(i) if i is not None else None,
          len(m.fields(i)) if i is not None else -1,
          [ (f[0], m.type_name(f[1])) for f in (m.fields(i) if i is not None else []) ][:10])
