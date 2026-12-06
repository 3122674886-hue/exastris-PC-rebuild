p = r"D:\Desktop\ExAstris\work\il2cpp_dump2.py"
t = open(p, encoding="utf-8").read()
t = t.replace("        parent = ints[5]", "        parent = ints[4]")
t = t.replace('lines.append(f"    {field_mods(0x6)} {ft} {fname};")',
              'lines.append(f"    {ft} {fname};")')
open(p, "w", encoding="utf-8").write(t)
print("patched")
