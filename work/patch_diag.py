import io
p = r"D:\Desktop\ExAstris\work\ghidra\Diag.java"
s = io.open(p, encoding="utf-8").read()
if "getImageBase" not in s:
    s = s.replace('Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(rva);',
                  'long base = currentProgram.getImageBase().getOffset();\n        Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(base + rva);')
    io.open(p, "w", encoding="utf-8").write(s)
    print("patched")
else:
    print("already")
