import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()

s = s.replace('''    def type_of_field(self, type_index):''',
'''    def is_unity_object(self, tidx):
        for t in self.m.ancestors(tidx):
            if self.m.name(t) in ("UnityEngine.Object", "UnityEngine.ScriptableObject",
                                  "UnityEngine.MonoBehaviour", "UnityEngine.Component"):
                return True
        return False

    def is_enum(self, tidx):
        p = self.m.parent(tidx)
        return p >= 0 and self.m.name(p) in ("System.Enum",)

    def generic_info(self, ptr):
        """Return (base_name, [arg_type_indices]) for an Il2CppGenericClass pointer."""
        o = self.m.v2o(ptr)
        if o is None:
            return None, []
        td, ci = struct.unpack_from("<qq", self.m.so, o)
        base = self.m.name(td) if 0 <= td < self.m.n_types else "?"
        args = []
        cip = self.m.v2o(ci & 0xFFFFFFFFFFFFFFFF)
        if cip is not None:
            argc, = struct.unpack_from("<q", self.m.so, cip)
            argv, = struct.unpack_from("<Q", self.m.so, cip + 8)
            for k in range(min(argc, 8)):
                a = self.m.v2o(argv + k * 8)
                if a is None:
                    continue
                ap, = struct.unpack_from("<Q", self.m.so, a)
                ao = self.m.v2o(ap)
                if ao is None:
                    continue
                args.append(ao)
        return base, args

    def decode_generic(self, r, ptr, depth):
        base, args = self.generic_info(ptr)
        short = base.split(".")[-1]
        if short in ("List`1", "HashSet`1", "ReadOnlyCollection`1", "IList`1"):
            n = r.i32()
            if n < 0 or n > 200000:
                raise ValueError("bad list len %d" % n)
            return [self.decode_at_obj(r, args[0], depth) for _ in range(n)] if args else []
        if short in ("Dictionary`2",):
            n = r.i32()
            if n < 0 or n > 200000:
                raise ValueError("bad dict len %d" % n)
            out = []
            for _ in range(n):
                out.append([self.decode_at_obj(r, args[0], depth), self.decode_at_obj(r, args[1], depth)])
            return out
        raise ValueError("unsupported generic %s" % base)

    def decode_at_obj(self, r, ptr, depth):
        o = self.m.v2o(ptr)
        if o is None:
            raise ValueError("bad generic arg")
        data, attrs, sw = self.m.type_at(o)
        return self.decode_typed(r, data, sw, depth)

    def decode_typed(self, r, data, sw, depth):
        prim = self.PRIM_SW.get(sw)
        if prim:
            return getattr(r, PRIMS[prim][0])()
        if sw == 0x0E:
            return r.string()
        if sw in (0x11, 0x12):
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            if tname in ("UnityEngine.Object",) or self.is_unity_object(data):
                return r.pptr()
            if self.is_enum(data):
                return r.i32()
            return self.decode_class(r, data, depth + 1)
        if sw == 0x1D:
            n = r.i32()
            return [self.decode_at_obj(r, data, depth) for _ in range(max(0, min(n, 100000)))]
        if sw == 0x15:
            return self.decode_generic(r, data, depth)
        raise ValueError("unsupported sw %#x" % sw)

    def type_of_field(self, type_index):''')

s = s.replace('''        if sw in (0x11, 0x12):  # valuetype / class
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            return self.decode_special(r, tname, tidx=data, depth=depth)''',
'''        if sw == 0x15:
            return self.decode_generic(r, data, depth)
        if sw in (0x11, 0x12):  # valuetype / class
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            if self.is_unity_object(data):
                return r.pptr()
            if self.is_enum(data):
                return r.i32()
            return self.decode_special(r, tname, tidx=data, depth=depth)''')
io.open(p, "w", encoding="utf-8").write(s)
print("patched")
