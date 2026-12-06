"""Resolve IL2CPP type indices to readable C# type names.

Il2CppType table located heuristically: Il2CppMetadataRegistration at file off 0x6899da0
holds typesCount=57101 followed by the Il2CppType** array at va 0x671ea98.
"""
import struct

SO = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
META = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"

TYPES_ARRAY_VA = 0x671EA98
TYPES_COUNT = 57101

PRIM = {
    0x01: "void", 0x02: "bool", 0x03: "char", 0x04: "sbyte", 0x05: "byte",
    0x06: "short", 0x07: "ushort", 0x08: "int", 0x09: "uint", 0x0A: "long",
    0x0B: "ulong", 0x0C: "float", 0x0D: "double", 0x0E: "string",
    0x16: "System.TypedReference", 0x18: "System.IntPtr", 0x19: "System.UIntPtr",
    0x1C: "object",
}

VALUETYPE, CLASS, VAR, ARRAY, GENERICINST = 0x11, 0x12, 0x13, 0x14, 0x15
PTR, BYREF, SZARRAY, MVAR = 0x0F, 0x10, 0x1D, 0x1E


class IL2Cpp:
    def __init__(self):
        self.so = open(SO, "rb").read()
        self.meta = open(META, "rb").read()
        e_phoff, = struct.unpack_from("<Q", self.so, 0x20)
        e_phentsize, e_phnum = struct.unpack_from("<HH", self.so, 0x36)
        self.segs = []
        for i in range(e_phnum):
            off = e_phoff + i * e_phentsize
            p_type = struct.unpack_from("<I", self.so, off)[0]
            p_offset, p_vaddr, _, p_filesz, _, _ = struct.unpack_from("<QQQQQQ", self.so, off + 8)
            if p_type == 1:
                self.segs.append((p_offset, p_vaddr, p_filesz))
        # metadata tables
        H = struct.unpack_from("<62i", self.meta, 8)
        self.types_off, n = H[38], H[39]
        self.n_types = n // 88
        self.str_off, str_len = H[4], H[5]
        self.strings = bytes(self.meta[self.str_off:self.str_off + str_len])
        go, gn = H[24], H[25]
        self.gparams = []
        if gn >= 16 and gn % 16 == 0:
            for i in range(gn // 16):
                owner, name, cstart, ccount, num, flags = struct.unpack_from("<4ihH", self.meta, go + i * 16)
                self.gparams.append((owner, name, num))
        self.cache = {}

    # ---------------------------------------------------------------- helpers
    def v2o(self, va):
        for off, vaddr, sz in self.segs:
            if vaddr <= va < vaddr + sz:
                return off + (va - vaddr)
        return None

    def s(self, idx):
        if idx < 0 or idx >= len(self.strings):
            return ""
        end = self.strings.find(b"\x00", idx)
        if end < 0 or end - idx > 300:
            return ""
        return self.strings[idx:end].decode("utf-8", "replace")

    def tdef_name(self, i):
        if i < 0 or i >= self.n_types:
            return None
        b = self.types_off + i * 88
        nm, ns = struct.unpack_from("<ii", self.meta, b)
        name = self.s(nm)
        nsp = self.s(ns)
        if not name:
            return None
        if ns > 0 and nsp:
            return nsp + "." + name
        return name

    def get_type(self, i):
        if i < 0 or i >= TYPES_COUNT:
            return None
        o = self.v2o(TYPES_ARRAY_VA + i * 8)
        if o is None:
            return None
        ptr, = struct.unpack_from("<Q", self.so, o)
        p = self.v2o(ptr)
        if p is None or p + 12 > len(self.so):
            return None
        data, = struct.unpack_from("<Q", self.so, p)
        w, = struct.unpack_from("<I", self.so, p + 8)
        return data, w & 0xFFFF, (w >> 16) & 0xFF, (w >> 24) & 0x3F, (w >> 29) & 1, (w >> 30) & 1

    def type_at_ptr(self, ptr, depth=0):
        p = self.v2o(ptr)
        if p is None or p + 12 > len(self.so):
            return None
        data, = struct.unpack_from("<Q", self.so, p)
        w, = struct.unpack_from("<I", self.so, p + 8)
        return self.decode(data, w & 0xFFFF, (w >> 16) & 0xFF, depth)

    def decode(self, data, attrs, sw, depth=0):
        key = (data, attrs, sw)
        if key in self.cache:
            return self.cache[key]
        if depth > 8:
            return "?"
        name = self._decode(data, attrs, sw, depth)
        self.cache[key] = name
        return name

    def _decode(self, data, attrs, sw, depth):
        if sw in PRIM:
            return PRIM[sw]
        if sw == 0x00:
            return "void"
        if sw in (CLASS, VAR):
            pass
        if sw in (VALUETYPE, CLASS):
            nm = self.tdef_name(data)
            return nm or f"<class{data}>"
        if sw == SZARRAY:
            return self.type_at_ptr(data, depth + 1) + "[]"
        if sw == ARRAY:
            o = self.v2o(data)
            if o is None:
                return "[]"
            etype, = struct.unpack_from("<Q", self.so, o)
            rank = self.so[o + 8]
            elem = self.type_at_ptr(etype, depth + 1)
            return elem + "[" + "," * (max(rank, 1) - 1) + "]"
        if sw == PTR:
            return self.type_at_ptr(data, depth + 1) + "*"
        if sw == BYREF:
            return "ref " + self.type_at_ptr(data, depth + 1)
        if sw == GENERICINST:
            o = self.v2o(data)
            if o is None:
                return "?"
            raw, = struct.unpack_from("<Q", self.so, o)
            class_inst, = struct.unpack_from("<Q", self.so, o + 8)
            if raw > 0x100000:
                base = self.type_at_ptr(raw, depth + 1) or "?"
                if "<" in base:
                    base = base.split("<", 1)[0]
            else:
                base = self.tdef_name(raw) or f"<generic{raw}>"
                if "`" in base:
                    base = base.rsplit("`", 1)[0]
            args = []
            if class_inst:
                io = self.v2o(class_inst)
                if io is not None:
                    argc, = struct.unpack_from("<q", self.so, io)
                    argv, = struct.unpack_from("<Q", self.so, io + 8)
                    for k in range(min(argc, 8)):
                        p, = struct.unpack_from("<Q", self.so, self.v2o(argv) + k * 8)
                        args.append(self.type_at_ptr(p, depth + 1))
            base = base.split("`")[0]
            return base + "<" + ", ".join(args) + ">" if args else base
        if sw in (VAR, MVAR):
            if 0 <= data < len(self.gparams):
                return self.s(self.gparams[data][1]) or f"T{data}"
            return f"T{data}"
        return f"<t{sw:#x}>"

    def type_name(self, i):
        t = self.get_type(i)
        if t is None:
            return "void"
        data, attrs, sw, num_mods, byref, pinned = t
        base = self.decode(data, attrs, sw)
        if byref:
            base = "ref " + base
        return base


if __name__ == "__main__":
    il = IL2Cpp()
    for idx in (32223, 43630, 46910, 38648, 32096, 41136, 41149, 35809):
        print(idx, "->", il.type_name(idx))
    print("count:", TYPES_COUNT, "max index used ok")
