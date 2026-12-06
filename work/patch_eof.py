import io

p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()

old = '''            val = self.decode_value(r, fti, depth + 1, fname)
            out[fname] = val
            if fname == "ports" and isinstance(val, dict) and isinstance(val.get("keys"), list):
                port_keys = set(val["keys"])
        return out'''

new = '''            try:
                val = self.decode_value(r, fti, depth + 1, fname)
            except Exception:
                if depth == 0:
                    out["__eof__"] = fname
                    break
                raise
            out[fname] = val
            if fname == "ports" and isinstance(val, dict) and isinstance(val.get("keys"), list):
                port_keys = set(val["keys"])
        return out'''
assert old in s
s = s.replace(old, new, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("patched graceful eof")
