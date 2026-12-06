import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace("if depth > 6:", "if depth > 12:")
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
