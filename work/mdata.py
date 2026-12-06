"""Metadata model: type definitions + ordered field lists (decrypted global-metadata.dat)."""
import struct

META = r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat"
SO = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
TYPES_ARRAY_VA = 0x671EA98  # Il2CppMetadataRegistration.types
TYPES_COUNT = 57101

PRIM = {
    0x02: "bool", 0x03: "char", 0x04: "sbyte", 0x05: "byte", 0x06: "short",
    0x07: "ushort", 0x08: "int", 0x09: "uint", 0x0A: "long", 0x0B: "ulong",
    0x0C: "float", 0x0D: "double", 0x0E: "string", 0x18: "IntPtr", 0x19: "UIntPtr",
    0x1C: "object",
}
CLASS, VALUETYPE, VAR, MVAR = 0x12, 0x11, 0x13, 0x1E
PTR, BYREF, ARRAY, GENERICINST, SZARRAY = 0x0F, 0x10, 0x14, 0x15, 0x1D


class Meta:
    def __init__(self):
        self.d = open(META, "rb").read()
        H = struct.unpack_from("<62i", self.d, 8)
        self.types_off, n = H[38], H[39]
        self.n_types = n // 88
        self.str_off, str_len = H[4], H[5]
        self.strings = self.d[self.str_off:self.str_off + str_len]
        self.fields_off, fbytes = H[22], H[23]
        self.n_fields = fbytes // 12
        self.params_off, pbytes = H[20], H[21]
        self.methods_off, mbytes = H[10], H[11]
        self.n_methods = mbytes // 32
        self.so = open(SO, "rb").read()
        self.segs = []
        import struct as st
        e_phoff, = st.unpack_from("<Q", self.so, 0x20)
        e_phnum, = st.unpack_from("<H", self.so, 0x38)
        for i in range(e_phnum):
            o = e_phoff + i * 56
            p_type, = st.unpack_from("<I", self.so, o)
            if p_type != 1:
                continue
            p_off, p_va, _pa, p_filesz = st.unpack_from("<QQQQ", self.so, o + 8)
            self.segs.append((p_off, p_va, p_filesz))
        self._names = {}
        self._fields = {}

    # ------------------------------------------------------------------ utils
    def v2o(self, va):
        for off, vaddr, sz in self.segs:
            if vaddr <= va < vaddr + sz:
                return off + (va - vaddr)
        return None

    def s(self, idx):
        if idx < 0 or idx >= len(self.strings):
            return ""
        end = self.strings.find(b"\x00", idx)
        if end < 0 or end - idx > 400:
            return ""
        return self.strings[idx:end].decode("utf-8", "replace")

    def tdef(self, i):
        return self.types_off + i * 88

    def name(self, i):
        if i in self._names:
            return self._names[i]
        b = self.tdef(i)
        nm, ns = struct.unpack_from("<ii", self.d, b)
        n = self.s(nm)
        p = self.s(ns)
        full = (p + "." + n) if (ns > 0 and p) else n
        self._names[i] = full
        return full

    def parent(self, i):
        """parentIndex is an Il2CppType index; resolve it to a typedef index."""
        v = struct.unpack_from("<i", self.d, self.tdef(i) + 16)[0]
        if v < 0 or v >= TYPES_COUNT:
            return -1
        t = self.type_of_index(v)
        if not t:
            return -1
        data, _a, sw = t
        if sw in (0x11, 0x12) and 0 <= data < self.n_types:
            return data
        if sw == 0x15:
            # generic instance: -> Il2CppGenericClass -> Il2CppType* -> typedef index
            o = self.v2o(data)
            if o is not None:
                tp, = struct.unpack_from("<Q", self.so, o)
                to = self.v2o(tp)
                if to is not None:
                    d2, _a2, sw2 = self.type_at(to)
                    if sw2 in (0x11, 0x12) and 0 <= d2 < self.n_types:
                        return d2
        return -1

    def field_range(self, i):
        b = self.tdef(i)
        ff, = struct.unpack_from("<i", self.d, b + 32)
        fc, = struct.unpack_from("<H", self.d, b + 68)
        return ff, fc

    def fields(self, i):
        if i in self._fields:
            return self._fields[i]
        ff, fc = self.field_range(i)
        out = []
        if ff >= 0 and fc > 0:
            for k in range(fc):
                o = self.fields_off + (ff + k) * 12
                ni, ti, tok = struct.unpack_from("<iii", self.d, o)
                out.append((self.s(ni), ti, tok))
        self._fields[i] = out
        return out

    def ancestors(self, i, limit=16):
        chain = []
        seen = set()
        while i >= 0 and i not in seen and len(chain) < limit:
            seen.add(i)
            chain.append(i)
            i = self.parent(i)
        return chain

    def all_fields(self, i):
        chain = list(reversed(self.ancestors(i)))
        out = []
        for t in chain:
            out.extend((self.name(t),) + f for f in self.fields(t))
        return out

    # ------------------------------------------------------------- type decode
    def type_of_index(self, i):
        pt = self.v2o(TYPES_ARRAY_VA + i * 8)
        if pt is None:
            return None
        ptr, = struct.unpack_from("<Q", self.so, pt)
        o = self.v2o(ptr)
        if o is None:
            return None
        return self.type_at(o)

    def type_at(self, o):
        data, = struct.unpack_from("<Q", self.so, o)
        w, = struct.unpack_from("<I", self.so, o + 8)
        return data, w & 0xFFFF, (w >> 16) & 0xFF

    def type_name(self, ti, depth=0):
        t = self.type_of_index(ti)
        if t is None:
            return "?"
        data, attrs, sw = t
        if depth > 6:
            return "..."
        if sw in PRIM:
            return PRIM[sw]
        if sw in (CLASS, VALUETYPE):
            return self.name(data) if 0 <= data < self.n_types else "?"
        if sw in (PTR, BYREF):
            return self._name_at_ptr(data, depth) + ("&" if sw == BYREF else "*")
        if sw == SZARRAY:
            return self._name_at_ptr(data, depth) + "[]"
        if sw == GENERICINST:
            return self._generic(data, depth)
        if sw in (VAR, MVAR):
            return "T"
        if sw == ARRAY:
            return "arr"
        return "?" + hex(sw)

    def _name_at_ptr(self, ptr, depth):
        o = self.v2o(ptr)
        if o is None:
            return "?"
        data, attrs, sw = self.type_at(o)
        if sw in PRIM:
            return PRIM[sw]
        if sw in (CLASS, VALUETYPE):
            return self.name(data) if 0 <= data < self.n_types else "?"
        return "?"

    def _generic(self, ptr, depth):
        o = self.v2o(ptr)
        if o is None:
            return "?"
        td, ci = struct.unpack_from("<qq", self.so, o)
        base = self.name(td) if 0 <= td < self.n_types else "?"
        if base.endswith("`1") or base.endswith("`2"):
            base = base.split("`")[0]
        args = []
        cip = self.v2o(ci & 0xFFFFFFFFFFFFFFFF)
        if cip is not None:
            argc, = struct.unpack_from("<q", self.so, cip)
            argv, = struct.unpack_from("<Q", self.so, cip + 8)
            for k in range(min(argc, 8)):
                a = self.v2o(argv + k * 8)
                if a is None:
                    continue
                ap, = struct.unpack_from("<Q", self.so, a)
                ao = self.v2o(ap)
                if ao is None:
                    continue
                d2, _at, sw2 = self.type_at(ao)
                if sw2 in (CLASS, VALUETYPE) and 0 <= d2 < self.n_types:
                    args.append(self.name(d2))
                elif sw2 in PRIM:
                    args.append(PRIM[sw2])
                else:
                    args.append("?")
        return base + "<" + ",".join(args) + ">"


if __name__ == "__main__":
    m = Meta()
    print("types", m.n_types, "fields", m.n_fields, "methods", m.n_methods)
    import sys
    for probe in ("LipAnimCurve", "CompareIntNode", "SkillLogicNodeGraph"):
        for i in range(m.n_types):
            if m.name(i).endswith("." + probe) or m.name(i) == probe:
                print("\n==", m.name(i), "fields", len(m.fields(i)), "parent", m.name(m.parent(i)) if m.parent(i) >= 0 else None)
                for f in m.fields(i)[:24]:
                    print("   %-28s %s" % (f[0], m.type_name(f[1])))
                break
