import sys, os, re, math, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\prefabs\npcs\npc_f_1001\p_ms_tpose_npc_f_1001_1.prefab.ab"
data = open(p, "rb").read()
b = Bundle(data)
print("blocks", b.blocks[:4], "data_start", b.data_start, "nodes", [(n[1], n[3][:40]) for n in b.nodes])
off = b.data_start
pay = data[off:off + b.blocks[0][1]]
print("payload len", len(pay))
h = collections.Counter(pay)
ent = -sum(c / len(pay) * math.log2(c / len(pay)) for c in h.values())
print(f"entropy={ent:.2f} bits/byte")
strs = re.findall(rb"[ -~]{8,}", pay)
print("printable runs >=8:", len(strs))
for s in strs[:12]:
    print("   ", s[:70])
