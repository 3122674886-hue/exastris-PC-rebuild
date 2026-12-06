import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()

helper = '''
# ---------------------------------------------------------------- XNode special
def _xnode_port(dec, r, depth=0):
    if depth > 4:
        raise ValueError("deep port")
    d = {}
    d["field"] = r.string()
    d["node"] = r.pptr()
    d["type"] = r.string()
    n = r.i32()
    if n < 0 or n > 64:
        raise ValueError("bad conns %d" % n)
    conns = []
    for _ in range(n):
        c = {"field": r.string(), "node": r.pptr()}
        m = r.i32()
        if m < 0 or m > 256:
            raise ValueError("bad reroute %d" % m)
        c["reroute"] = [(r.f32(), r.f32()) for _ in range(m)]
        conns.append(c)
    d["conns"] = conns
    d["dir"] = r.i32()
    d["ctype"] = r.i32()
    d["tcons"] = r.i32()
    d["dyn"] = r.u8()
    r.align(4)
    return d


def _xnode_port_dict(dec, r, depth=0):
    nk = r.i32()
    if nk < 0 or nk > 256:
        raise ValueError("bad key count %d" % nk)
    keys = [r.string() for _ in range(nk)]
    nv = r.i32()
    if nv < 0 or nv > 256:
        raise ValueError("bad val count %d" % nv)
    vals = [_xnode_port(dec, r, depth + 1) for _ in range(nv)]
    return {"keys": keys, "values": vals}


XSPECIAL = {"NodePort": _xnode_port, "NodePortDictionary": _xnode_port_dict}
'''
s = s.replace("BUILTIN_STRUCTS", "BUILTIN_STRUCTS", 1)
marker = "class Decoder"
idx = s.index(marker)
s = s[:idx] + helper + "\n" + s[idx:]

old_typed = '''            if short in BUILTIN_STRUCTS:
                return self.decode_special(r, tname, tidx=data, depth=depth)'''
new_typed = '''            if short in XSPECIAL:
                return XSPECIAL[short](self, r, depth)
            if short in BUILTIN_STRUCTS:
                return self.decode_special(r, tname, tidx=data, depth=depth)'''
assert old_typed in s
s = s.replace(old_typed, new_typed, 1)

old_val = '''        if sw in (0x11, 0x12):  # valuetype / class
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"'''
new_val = '''        if sw in (0x11, 0x12):  # valuetype / class
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            _short = tname.split(".")[-1]
            if _short in XSPECIAL:
                return XSPECIAL[_short](self, r, depth)'''
assert old_val in s
s = s.replace(old_val, new_val, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("patched sodecode")
