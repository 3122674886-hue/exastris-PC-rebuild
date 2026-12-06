import io
p = r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp.java"
s = io.open(p, encoding="utf-8").read()
lines = [l for l in s.split("\n") if not l.strip().startswith('println("@" + i')]
s = "\n".join(lines)
s = s.replace("di.decompileFunction(f, 12, monitor)", "di.decompileFunction(f, 5, monitor)")
io.open(p, "w", encoding="utf-8").write(s)
print("patched: removed per-fn println, timeout=5s")
