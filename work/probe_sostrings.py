P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
tests = [b"General non-predefined entity reference", b"AkRoomManagerEx", b"PlayerController", b"Load failed", b"%s", b"StackOverflow"]
for t in tests:
    print(t, d.count(t), hex(d.find(t)) if d.find(t) >= 0 else "-")
