import re
p = r"D:\Desktop\ExAstris\work\il2cpp_dump.py"
t = open(p, encoding="utf-8").read()
t = t.replace('TYPE_VIS = {0: "NotPublic", 1: "Public", 2: "NestedPublic", 3: "NestedPrivate",\n            4: "NestedFamily", 5: "NestedAssembly", 6: "NestedFamANDAssem",\n            7: "NestedFamORAssem"}',
              'TYPE_VIS = {0: "internal", 1: "public", 2: "public", 3: "private",\n            4: "protected", 5: "internal", 6: "private", 7: "protected"}')
t = t.replace('lines.append(f"    public T{fname};   // field type index {ftype}")',
              'lines.append(f"    public {type_ref(ftype)} {fname};")')
t = t.replace('args.append(f"T{pnm and s(pnm) or \'arg\'}  /*type {ptype}*/")',
              'args.append(f"{type_ref(ptype)} {s(pnm) or \'arg\'}")')
t = t.replace('lines.append(f"    {method_mods(mflags)} T{ret} {mname}({\', \'.join(args)});")',
              'lines.append(f"    {method_mods(mflags)} {type_ref(ret)} {mname}({\', \'.join(args)});")')
t = t.replace('lines.append(f"    T{s(pn) or \'prop\'} {{ get; set; }}")',
              'lines.append(f"    public {type_ref(getter)} {s(pn) or \'prop\'} {{ get; set; }}")')
t = t.replace('lines.append(f"    event T{s(en) or \'evt\'};")',
              'lines.append(f"    public event {type_ref(etype)} {s(en) or \'evt\'};")')
t = t.replace("        lines.append(f\"  {mods} {kind} {nm}{pname}\")",
              "        lines.append(f\"  {mods} {kind} {nm}{pname}\")")
t = t.replace('''def type_name(idx):''', '''def type_ref(idx):
    """Types live in the binary's Il2CppType table; keep the index visible."""
    if idx < 0:
        return "void"
    return f"<T{idx}>"


def type_name(idx):''')
open(p, "w", encoding="utf-8").write(t)
print("patched")
