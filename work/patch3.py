p = r"D:\Desktop\ExAstris\work\il2cpp_dump2.py"
t = open(p, encoding="utf-8").read()
old = '''    out = [{0: "private", 1: "famandassem", 2: "internal", 3: "protected",
            4: "protected internal", 5: "public"}.get(flags & 7, "private")]'''
new = '''    out = [{0: "private", 1: "private", 2: "private protected", 3: "internal",
            4: "protected", 5: "protected internal", 6: "public"}.get(flags & 7, "public")]'''
assert old in t
t = t.replace(old, new)
open(p, "w", encoding="utf-8").write(t)
print("patched access map")
