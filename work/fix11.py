import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''    def fields_of(self, tidx):''', '''    def is_delegate(self, tidx):
        for t in self.m.ancestors(tidx):
            if self.m.name(t) in ("System.Delegate", "System.MulticastDelegate"):
                return True
        return False

    def serializable_field(self, tidx, fti):
        """Mirror Unity's serialization filter as far as metadata allows."""
        d, a, sw = self.type_of_field(fti)
        if sw == 0x1C:            # System.Object
            return False
        if sw in (0x13, 0x1E):    # generic vars
            return False
        if sw == 0x0F:            # pointer
            return False
        if sw in (0x11, 0x12):
            if 0 <= d < self.m.n_types and self.is_delegate(d):
                return False
        if sw == 0x15:
            base, _args = self.generic_info(d)
            if not base or base.split(".")[-1] not in ("List`1", "IList`1", "ReadOnlyCollection`1"):
                return False
        return True

    def fields_of(self, tidx):''')
s = s.replace('''        out = []
        for t in chain:''', '''        out = []
        for t in chain:''')
s = s.replace('''            out.extend(self.m.fields(t))
        return out''', '''            flds = [f for f in self.m.fields(t) if self.serializable_field(t, f[1])]
            out.extend(flds)
        return out''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
