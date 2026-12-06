p = r"D:\Desktop\ExAstris\work\il2cpp_dump2.py"
t = open(p, encoding="utf-8").read()
t = t.replace("from typeres import IL2Cpp  # noqa: E402",
              "from typeres import IL2Cpp  # noqa: E402\nfrom rva import Rva  # noqa: E402")
t = t.replace("il = IL2Cpp()", "il = IL2Cpp()\nrva = Rva()\nRVAS = rva.rva", 1)
old = '''                lines.append(f"    // 0x{mtok:08X}  slot {slot}")'''
new = '''                rv = RVAS.get(mi)
                lines.append(f"    // 0x{mtok:08X}  slot {slot}  " + (f"RVA 0x{rv:08X}" if rv else "no body"))'''
assert old in t
t = t.replace(old, new)
t = t.replace('stats["unresolved_type_refs"] = unresolved',
              'stats["unresolved_type_refs"] = unresolved\nstats.update(rva.stats)')
open(p, "w", encoding="utf-8").write(t)
print("patched dumper with rva")
