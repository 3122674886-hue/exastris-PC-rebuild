import os, re
src = r"D:\Desktop\ExAstris\out\il2cpp\dump.cs"
dest = r"D:\Desktop\ExAstris\out\il2cpp\assemblies"
os.makedirs(dest, exist_ok=True)
hdr = re.compile(r"^// =+ (.+?)  \((\d+) types\) =+$")
cur = None; buf = []
total = 0; written = 0
def flush():
    global written
    if cur is None: return
    safe = re.sub(r'[<>:"/\\|?*]', "_", cur)
    with open(os.path.join(dest, safe + ".cs"), "w", encoding="utf-8") as f:
        f.write("\n".join(buf))
    written += 1
with open(src, encoding="utf-8") as f:
    for line in f:
        line = line.rstrip("\n")
        m = hdr.match(line)
        if m:
            flush(); cur = m.group(1); buf = [f"// {cur} ({m.group(2)} types)", ""]
            total += 1
        else:
            buf.append(line)
flush()
print("assemblies written:", written)
print("dir:", dest, "files:", len(os.listdir(dest)))
