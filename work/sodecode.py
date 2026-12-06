"""Decode Unity serialized MonoBehaviour fields using IL2CPP metadata field order."""
import struct

import mdata

UNITY_SEQ = {
    # name: (reader, size)
}


class Reader:
    def __init__(self, buf, align=4):
        self.b = buf
        self.o = 0
        self.align = align

    def left(self):
        return len(self.b) - self.o

    def pad(self, a=None):
        a = a or self.align
        r = self.o % a
        if r:
            self.o += a - r

    def u8(self):
        v = self.b[self.o]
        self.o += 1
        return v

    def i8(self):
        v = struct.unpack_from("<b", self.b, self.o)[0]
        self.o += 1
        return v

    def i16(self):
        self.pad(2)
        v = struct.unpack_from("<h", self.b, self.o)[0]
        self.o += 2
        return v

    def u16(self):
        self.pad(2)
        v = struct.unpack_from("<H", self.b, self.o)[0]
        self.o += 2
        return v

    def i32(self):
        self.pad(4)
        v = struct.unpack_from("<i", self.b, self.o)[0]
        self.o += 4
        return v

    def u32(self):
        self.pad(4)
        v = struct.unpack_from("<I", self.b, self.o)[0]
        self.o += 4
        return v

    def f32(self):
        self.pad(4)
        v = struct.unpack_from("<f", self.b, self.o)[0]
        self.o += 4
        return v

    def i64(self):
        self.pad(4)
        v = struct.unpack_from("<q", self.b, self.o)[0]
        self.o += 8
        return v

    def f64(self):
        self.pad(4)
        v = struct.unpack_from("<d", self.b, self.o)[0]
        self.o += 8
        return v

    def string(self):
        n = self.i32()
        if n < 0 or n > 1 << 20 or self.o + n > len(self.b):
            raise ValueError("bad string len %d at %d" % (n, self.o))
        s = self.b[self.o:self.o + n].decode("utf-8", "replace")
        self.o += n
        self.pad(4)
        return s

    def pptr(self):
        fid = self.i32()
        pid = self.i64()
        return {"fileID": fid, "pathID": pid}


PRIMS = {
    "bool": ("u8", 1),
    "byte": ("u8", 1),
    "sbyte": ("i8", 1),
    "short": ("i16", 2),
    "char": ("u16", 2),
    "ushort": ("u16", 2),
    "int": ("i32", 4),
    "uint": ("u32", 4),
    "float": ("f32", 4),
    "long": ("i64", 8),
    "ulong": ("i64", 8),
    "double": ("f64", 8),
    "System.IntPtr": ("i64", 8),
    "System.UIntPtr": ("i64", 8),
}


BUILTIN_STRUCTS = {"Vector2", "Vector3", "Vector4", "Quaternion", "Color", "Rect", "Bounds",
                   "LayerMask", "AnimationCurve", "Vector2Int", "Vector3Int"}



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
    r.pad(4)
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

class Decoder:
    def __init__(self, meta: mdata.Meta, align=4, verbose=False):
        self.m = meta
        self.align = align
        self.verbose = verbose
        self.log = []

    # -------------------------------------------------------------- utilities
    def is_delegate(self, tidx):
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
            if 0 <= d < self.m.n_types:
                tn = self.m.name(d)
                if self.is_delegate(d):
                    return False
                if tn in ("System.Type", "System.Reflection.MemberInfo", "System.Reflection.MethodInfo",
                          "System.Reflection.FieldInfo", "System.Reflection.PropertyInfo"):
                    return False
        if sw == 0x15:
            base, _args = self.generic_info(d)
            if not base or base.split(".")[-1] not in ("List`1", "IList`1", "ReadOnlyCollection`1"):
                return False
        return True

    def fields_of_all(self, tidx):
        chain = list(reversed(self.m.ancestors(tidx)))
        out = []
        for t in chain:
            nm = self.m.name(t)
            if nm in ("UnityEngine.ScriptableObject", "UnityEngine.MonoBehaviour",
                      "UnityEngine.Behaviour", "UnityEngine.Component",
                      "UnityEngine.Object", "System.Object"):
                continue
            out.extend(self.m.fields(t))
        return out

    def fields_of(self, tidx):
        chain = list(reversed(self.m.ancestors(tidx)))
        out = []
        for t in chain:
            nm = self.m.name(t)
            if nm in ("UnityEngine.ScriptableObject", "UnityEngine.MonoBehaviour",
                      "UnityEngine.Behaviour", "UnityEngine.Component",
                      "UnityEngine.Object", "System.Object"):
                continue
            flds = [f for f in self.m.fields(t) if self.serializable_field(t, f[1])]
            out.extend(flds)
        return out

    def is_unity_object(self, tidx):
        for t in self.m.ancestors(tidx):
            if self.m.name(t) in ("UnityEngine.Object", "UnityEngine.ScriptableObject",
                                  "UnityEngine.MonoBehaviour", "UnityEngine.Component"):
                return True
        return False

    def is_enum(self, tidx):
        p = self.m.parent(tidx)
        return p >= 0 and self.m.name(p) in ("System.Enum",)

    def generic_info(self, ptr):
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
            short = tname.split(".")[-1]
            if short in XSPECIAL:
                return XSPECIAL[short](self, r, depth)
            if short in BUILTIN_STRUCTS:
                return self.decode_special(r, tname, tidx=data, depth=depth)
            if self.is_unity_object(data):
                return r.pptr()
            if self.is_enum(data):
                return r.i32()
            return self.decode_class(r, data, depth + 1)
        if sw == 0x1D:
            n = r.i32()
            return [self.decode_at_obj(r, data, depth) for _ in range(max(0, min(n, 100000)))]
        if sw in (0x18, 0x19):
            return r.i64()
        if sw == 0x15:
            return self.decode_generic(r, data, depth)
        raise ValueError("unsupported sw %#x" % sw)

    def type_of_field(self, type_index):
        t = self.m.type_of_index(type_index)
        if t is None:
            raise ValueError("no type")
        data, attrs, sw = t
        return data, attrs, sw

    # ------------------------------------------------------------------ decode
    def decode_class(self, r: Reader, tidx, depth=0):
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
            try:
                val = self.decode_value(r, fti, depth + 1, fname)
            except Exception:
                if depth == 0:
                    out["__eof__"] = fname
                    break
                raise
            out[fname] = val
            if fname == "ports" and isinstance(val, dict) and isinstance(val.get("keys"), list):
                port_keys = set(val["keys"])
        return out

    PRIM_SW = {
        0x02: "bool", 0x03: "char", 0x04: "sbyte", 0x05: "byte", 0x06: "short",
        0x07: "ushort", 0x08: "int", 0x09: "uint", 0x0A: "long", 0x0B: "ulong",
        0x0C: "float", 0x0D: "double", 0x16: "IntPtr", 0x17: "UIntPtr",
    }

    SKIP_TYPES = {"NodePort"}

    def decode_value(self, r: Reader, fti, depth, fname=""):
        data, attrs, sw = self.type_of_field(fti)
        if sw in (0x11, 0x12) and 0 <= data < self.m.n_types:
            if self.m.name(data).split(".")[-1] in self.SKIP_TYPES:
                return None
        prim = self.PRIM_SW.get(sw)
        if prim:
            return getattr(r, PRIMS[prim][0])()
        if sw == 0x0E:  # string
            return r.string()
        if sw in (0x18, 0x19):
            return r.i64()
        if sw == 0x15:
            return self.decode_generic(r, data, depth)
        if sw in (0x11, 0x12):  # valuetype / class
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            _short = tname.split(".")[-1]
            if _short in XSPECIAL:
                return XSPECIAL[_short](self, r, depth)
            if self.is_unity_object(data):
                return r.pptr()
            if self.is_enum(data):
                return r.i32()
            return self.decode_special(r, tname, tidx=data, depth=depth)
        if sw == 0x1D:  # SZARRAY
            n = r.i32()
            if n < 0 or n > 100000:
                raise ValueError("bad array len %d" % n)
            items = []
            for _ in range(n):
                items.append(self.decode_at_obj(r, data, depth))
            return items
        if sw in (0x18, 0x19):  # IntPtr / UIntPtr
            return r.i64()
        if sw == 0x0F:  # PTR
            return {"$ptr": self.decode_at_obj(r, data, depth)}
        if sw in (0x13, 0x1E):
            return r.i32()
        raise ValueError("unsupported sw %#x for %s" % (sw, fname))

    def decode_at_ptr(self, r, ptr, depth):
        o = self.m.v2o(ptr)
        if o is None:
            raise ValueError("bad ptr")
        data, attrs, sw = self.m.type_at(o)
        if sw in (0x11, 0x12):
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            return self.decode_special(r, tname, tidx=data, depth=depth)
        if sw == 0x0E:
            return r.string()
        raise ValueError("unsupported elem sw %#x" % sw)

    # built-in Unity structs / enums
    def decode_special(self, r: Reader, tname, tidx=None, depth=0):
        short = tname.split(".")[-1]
        if short in PRIMS:
            return getattr(r, PRIMS[short][0])()
        if short == "LayerMask":
            return r.i32()
        if short in ("Vector2",):
            return [r.f32(), r.f32()]
        if short in ("Vector3",):
            return [r.f32(), r.f32(), r.f32()]
        if short in ("Vector4", "Quaternion", "Color"):
            return [r.f32(), r.f32(), r.f32(), r.f32()]
        if short in ("Rect",):
            return [r.f32(), r.f32(), r.f32(), r.f32()]
        if short in ("Bounds",):
            return {"center": [r.f32(), r.f32(), r.f32()], "extents": [r.f32(), r.f32(), r.f32()]}
        if short == "AnimationCurve":
            n = r.i32()
            keys = []
            for _ in range(max(0, min(n, 10000))):
                t, v, i1, o1 = r.f32(), r.f32(), r.f32(), r.f32()
                a, b, c = r.i32(), r.i32(), r.i32()
                keys.append({"t": t, "v": v, "in": i1, "out": o1, "a": a, "b": b, "c": c})
            return {"keys": keys, "pre": r.i32(), "post": r.i32(), "rot": r.i32()}
        if short in ("Vector2Int", "Vector3Int"):
            comps = 2 if short == "Vector2Int" else 3
            return [r.i32() for _ in range(comps)]
        if tidx is not None and 0 <= tidx < self.m.n_types:
            return self.decode_class(r, tidx, depth)
        raise ValueError("unknown special %s" % tname)
