import io
p = r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp.java"
s = io.open(p, encoding="utf-8").read()
if "startsWith(\"#SKIP\")" not in s:
    s = s.replace("            long nxt = (i + 1 < rvas.size()) ? rvas.get(i + 1)[0] : rva + 0x400;",
                  "            if (\"#SKIP\".equals(label)) { skipped++; continue; }\n            long nxt = (i + 1 < rvas.size()) ? rvas.get(i + 1)[0] : rva + 0x400;")
    io.open(p, "w", encoding="utf-8").write(s)
    print("patched skip")
else:
    print("already")
