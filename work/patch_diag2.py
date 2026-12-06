import io
p = r"D:\Desktop\ExAstris\work\ghidra\Diag2.java"
s = io.open(p, encoding="utf-8").read()
s = s.replace('            long t2 = System.currentTimeMillis();', '            println("BEFORE " + i + " 0x" + Long.toHexString(rva) + " body=" + f.getBody().getNumAddresses());\n            long t2 = System.currentTimeMillis();')
io.open(p, "w", encoding="utf-8").write(s)
print("patched")
