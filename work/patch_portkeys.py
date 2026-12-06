import io

p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()

old = '''    def decode_class(self, r: Reader, tidx, depth=0):
        if depth > 12:
            raise ValueError("deep")
        out = {}
        for (fname, fti, _tok) in self.fields_of(tidx):
            out[fname] = self.decode_value(r, fti, depth + 1, fname)
        return out'''

new = '''    def decode_class(self, r: Reader, tidx, depth=0):
        if depth > 12:
            raise ValueError("deep")
        out = {}
        port_keys = set()
        for (fname, fti, _tok) in self.fields_of(tidx):
            data, attrs, sw = self.type_of_field(fti)
            if fname in port_keys and sw in (0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                                             0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E):
                out[fname] = None
                continue
            val = self.decode_value(r, fti, depth + 1, fname)
            out[fname] = val
            if fname == "ports" and isinstance(val, dict) and isinstance(val.get("keys"), list):
                port_keys = set(val["keys"])
        return out'''
assert old in s
s = s.replace(old, new, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("patched port-key skip")
