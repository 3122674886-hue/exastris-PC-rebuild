p1 = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
p2 = r"D:\Desktop\ExAstris\work\native\libil2cpp_patched.so"
off = 0x162b81c
for p in (p1, p2):
    d = open(p, "rb").read()
    print(p.split("\\")[-1], d[off:off+32].hex(" "))
print("expect from capstone: 60 03 00 d1 (sub sp,sp,#0x60)")
