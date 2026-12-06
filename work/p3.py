import io
p = r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp.java"
s = io.open(p, encoding="utf-8").read()
s = s.replace("di.decompileFunction(f, 5, monitor)", "di.decompileFunction(f, 2, monitor)")
io.open(p, "w", encoding="utf-8").write(s)
print("timeout -> 2s")
