import io
p = r"D:\Desktop\ExAstris\work\run_pseudo.ps1"
s = io.open(p, encoding="utf-8").read()
s = s.replace('$shards = 4', '$shards = 12')
s = s.replace("'-Xmx2g'", "'-Xmx2g'")
io.open(p, "w", encoding="utf-8").write(s)
print("shards -> 12")
