import struct, sys
from collections import Counter
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
to = H[38]
N = il.n_types
scores = {k: Counter() for k in (2,3,4,5,6)}
for ti in range(0, N, 7):
    ints = struct.unpack_from("<16i", d, to + ti*88)
    for k in scores:
        v = ints[k]
        if v >= 0:
            scores[k][il.type_name(v)] += 1
for k, c in scores.items():
    print(f"[{k}] top:", c.most_common(6))
