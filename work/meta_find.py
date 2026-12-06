import re
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
for pat in [b"\xaf\x1b\xb1\xfa", b"mscorlib", b"UnityEngine", b"System.", b"Assembly-CSharp", b"MonoBehaviour", b"ExAstris", b"Hypergryph"]:
    idx = d.find(pat)
    n = d.count(pat)
    print(f"{pat[:20]!r}: first={idx} count={n}")

print("\nfirst 256 bytes:")
for i in range(0, 256, 16):
    print(f"  {i:04x}  {d[i:i+16].hex(' ')}")
