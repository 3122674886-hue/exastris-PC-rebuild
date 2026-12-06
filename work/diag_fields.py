import sys, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

m = mdata.Meta()
by = {}
for i in range(m.n_types):
    by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)
tidx = by["XNode.CommonNode.MathNode"]
for (fname, fti, _tok) in dec.fields_of(tidx):
    data, attrs, sw = dec.type_of_field(fti)
    nm = m.name(data) if 0 <= data < m.n_types else "?"
    print("%-14s sw=%#04x data=%-8d %s" % (fname, sw, data, nm))
