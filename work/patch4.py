p = r"D:\Desktop\ExAstris\work\typeres.py"
t = open(p, encoding="utf-8").read()
old = '''            tdi, = struct.unpack_from("<q", self.so, o)
            class_inst, = struct.unpack_from("<Q", self.so, o + 8)
            base = self.tdef_name(tdi) or f"<generic{tdi}>"
            if base.endswith("`1") or "`" in base:
                base = base.rsplit("`", 1)[0]'''
new = '''            raw, = struct.unpack_from("<Q", self.so, o)
            class_inst, = struct.unpack_from("<Q", self.so, o + 8)
            if raw > 0x100000:
                base = self.type_at_ptr(raw, depth + 1) or "?"
                if "<" in base:
                    base = base.split("<", 1)[0]
            else:
                base = self.tdef_name(raw) or f"<generic{raw}>"
                if "`" in base:
                    base = base.rsplit("`", 1)[0]'''
assert old in t
t = t.replace(old, new)
open(p, "w", encoding="utf-8").write(t)
print("patched generic inst")
