import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
for pat in (b"Assembly-CSharp", b"Assembly-CSharp.dll", b"mscorlib.dll", b"mscorlib", b"il2cpp", b"global-metadata"):
    cnt = d.count(pat)
    first = d.find(pat)
    print(pat, "count", cnt, "first", hex(first) if first >= 0 else None)
# show bytes around first Assembly-CSharp if any
i = d.find(b"Assembly-CSharp")
if i >= 0:
    print(d[max(0,i-40):i+60])
