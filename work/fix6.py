import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
old_start = s.index("    def generic_info(self, ptr):")
old_end = s.index("    def decode_generic(self, r, ptr, depth):")
new = '''    def generic_info(self, ptr):
        """Return (base_name, [arg_type_ptr]) for an IMAGE generic type pointer."""
        o = self.m.v2o(ptr)
        if o is None:
            return None, []
        d0, ci = struct.unpack_from("<qq", self.m.so, o)
        base = None
        if 0 <= d0 < self.m.n_types:
            base = self.m.name(d0)
        else:
            to = self.m.v2o(d0)
            if to is not None:
                data, attrs, sw = self.m.type_at(to)
                if sw in (0x11, 0x12) and 0 <= data < self.m.n_types:
                    base = self.m.name(data)
        args = []
        cip = self.m.v2o(ci)
        if cip is not None:
            argc, = struct.unpack_from("<q", self.m.so, cip)
            argv, = struct.unpack_from("<Q", self.m.so, cip + 8)
            for k in range(max(0, min(argc, 8))):
                ao = self.m.v2o(argv + k * 8)
                if ao is None:
                    continue
                ap, = struct.unpack_from("<Q", self.m.so, ao)
                args.append(ap)
        return base, args

'''
s = s[:old_start] + new + s[old_end:]
# decode_at_obj / decode_at_ptr take type pointers now
s = s.replace('''    def decode_at_obj(self, r, ptr, depth):
        o = self.m.v2o(ptr)
        if o is None:
            raise ValueError("bad generic arg")
        data, attrs, sw = self.m.type_at(o)
        return self.decode_typed(r, data, sw, depth)''',
'''    def decode_at_obj(self, r, ptr, depth):
        o = self.m.v2o(ptr)
        if o is None:
            raise ValueError("bad generic arg")
        data, attrs, sw = self.m.type_at(o)
        return self.decode_typed(r, data, sw, depth)''')
io.open(p, "w", encoding="utf-8").write(s)
print("patched generic_info")
