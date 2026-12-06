import re
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
def show(name, off, cnt, n=12):
    seg = d[off:off+cnt]
    strs = re.findall(rb"[\x20-\x7e]{6,60}", seg)
    print("==", name, "strings:", len(strs))
    for s in strs[:n]:
        print("   ", s.decode("latin1"))
show("string sec", 598468, 3_585_796, 20)
show("stringLiteralData", 134416, 464052, 10)
print("== search known identifiers in whole file")
for kw in [b"MonoBehaviour", b"Assembly-CSharp", b"ExAstris", b"Damage", b"PlayerController", b"UnityEngine"]:
    print(kw, d.find(kw))
