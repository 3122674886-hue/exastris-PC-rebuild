import os
src = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
mem = open(r"D:\Desktop\ExAstris\work\mem_code\guest_400023200000.bin","rb").read()
buf = bytearray(open(src,"rb").read())
PAGE = 4096
n = min(len(mem), len(buf))
patched = 0
for p in range(0, n, PAGE):
    m = mem[p:p+PAGE]; f = buf[p:p+PAGE]
    if len(m) == len(f) and m != f:
        buf[p:p+PAGE] = m
        patched += 1
out = r"D:\Desktop\ExAstris\work\native\libil2cpp_patched.so"
open(out, "wb").write(bytes(buf))
print("patched pages:", patched, "->", out, os.path.getsize(out))
