"""Dump IL2CPP metadata (decrypted) into a C#-like listing.

Layouts derived empirically for this build (Unity 2020.3.45f1, metadata v24.x):
  Il2CppTypeDefinition    88 bytes: 16*i32 + 8*u16 + u32 bitfield + u32 token
  Il2CppMethodDefinition  32 bytes
  Il2CppFieldDefinition   12 bytes
  Il2CppParameterDefinition 12 bytes
  Il2CppPropertyDefinition 20 bytes
  Il2CppEventDefinition   24 bytes
  Il2CppImageDefinition   40 bytes
"""
import json
import os
import struct

ROOT = r"D:\Desktop\ExAstris"
META = os.path.join(ROOT, "work", "meta_dec", "global-metadata.dat")
OUT = os.path.join(ROOT, "out", "il2cpp")

d = open(META, "rb").read()
H = struct.unpack_from("<62i", d, 8)

SEC = {
    "stringLiteral": (H[0], H[1]),
    "stringLiteralData": (H[2], H[3]),
    "string": (H[4], H[5]),
    "events": (H[6], H[7]),
    "properties": (H[8], H[9]),
    "methods": (H[10], H[11]),
    "parameters": (H[20], H[21]),
    "fields": (H[22], H[23]),
    "genericParameters": (H[24], H[25]),
    "genericContainers": (H[28], H[29]),
    "nestedTypes": (H[30], H[31]),
    "interfaces": (H[32], H[33]),
    "vtableMethods": (H[34], H[35]),
    "typeDefinitions": (H[38], H[39]),
    "images": (H[40], H[41]),
    "assemblies": (H[42], H[43]),
}

STR_OFF, STR_LEN = SEC["string"]
STRINGS = bytes(d[STR_OFF:STR_OFF + STR_LEN])


def s(idx):
    if idx < 0 or idx >= len(STRINGS):
        return None
    end = STRINGS.find(b"\x00", idx)
    if end < 0 or end - idx > 512:
        return None
    try:
        return STRINGS[idx:end].decode("utf-8")
    except UnicodeDecodeError:
        return STRINGS[idx:end].decode("utf-8", "replace")


# ---------------------------------------------------------------- flags
TYPE_ATTR = [
    (0x1, "NestedPublic"), (0x2, "NestedPrivate"), (0x3, "NestedFamily"),
    (0x4, "NestedAssembly"), (0x5, "NestedFamANDAssem"), (0x6, "NestedFamORAssem"),
    (0x7, "NestedPublic"), (0x8, "NestedPrivate"),
]
TYPE_VIS = {0: "internal", 1: "public", 2: "public", 3: "private",
            4: "protected", 5: "internal", 6: "private", 7: "protected"}
METHOD_ATTR = [
    (0x0001, "private"), (0x0002, "famandassem"), (0x0003, "assembly"),
    (0x0004, "family"), (0x0005, "famorassem"), (0x0006, "public"),
    (0x0010, "static"), (0x0020, "final"), (0x0040, "virtual"),
    (0x0080, "hidebysig"), (0x0100, "newslot"), (0x0200, "abstract"),
    (0x0400, "specialname"), (0x0800, "rtspecialname"), (0x2000, "pinvokeimpl"),
]
FIELD_ATTR = [(0x0007, "access"), (0x0010, "static"), (0x0020, "initonly"),
              (0x0040, "literal"), (0x0080, "notserialized"), (0x1000, "specialname")]


def method_mods(flags):
    out = []
    acc = flags & 0x0007
    name = {0: "private", 1: "famandassem", 2: "assembly", 3: "family",
            4: "famorassem", 5: "public", 6: "public"}.get(acc, "private")
    out.append(name)
    if flags & 0x0010:
        out.append("static")
    if flags & 0x0200:
        out.append("abstract")
    elif flags & 0x0040:
        out.append("virtual")
    if flags & 0x0020:
        out.append("final")
    if flags & 0x0800:
        out.append("rtspecialname")
    if flags & 0x1000:
        out.append("override")
    return " ".join(out)


def field_mods(flags):
    out = []
    acc = flags & 0x0007
    out.append({0: "private", 1: "famandassem", 2: "assembly", 3: "family",
                4: "famorassem", 5: "public", 6: "public"}.get(acc, "private"))
    if flags & 0x0010:
        out.append("static")
    if flags & 0x0020:
        out.append("readonly")
    if flags & 0x0040:
        out.append("const")
    return " ".join(out)


# ---------------------------------------------------------------- tables
n_types = SEC["typeDefinitions"][1] // 88
n_methods = SEC["methods"][1] // 32
n_fields = SEC["fields"][1] // 12
n_params = SEC["parameters"][1] // 12
n_props = SEC["properties"][1] // 20
n_events = SEC["events"][1] // 24
n_images = SEC["images"][1] // 40

mo, _ = SEC["methods"]
methods = []
for i in range(n_methods):
    nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = \
        struct.unpack_from("<5iI4H", d, mo + i * 32)
    methods.append((nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount))

fo, _ = SEC["fields"]
fields = [struct.unpack_from("<2iI", d, fo + i * 12) for i in range(n_fields)]

po, _ = SEC["parameters"]
params = [struct.unpack_from("<iIi", d, po + i * 12) for i in range(n_params)]

pro, _ = SEC["properties"]
props = [struct.unpack_from("<5i", d, pro + i * 20) for i in range(n_props)]

eo, _ = SEC["events"]
events = [struct.unpack_from("<6i", d, eo + i * 24) for i in range(n_events)]

io, _ = SEC["images"]
images = []
for i in range(n_images):
    v = struct.unpack_from("<10i", d, io + i * 40)
    images.append(v)

to, _ = SEC["typeDefinitions"]
types = []
for i in range(n_types):
    ints = struct.unpack_from("<16i", d, to + i * 88)
    u16 = struct.unpack_from("<8H", d, to + i * 88 + 64)
    bitfield, token = struct.unpack_from("<II", d, to + i * 88 + 80)
    types.append({"ints": ints, "u16": u16, "bitfield": bitfield, "token": token})


def type_ref(idx):
    """Types live in the binary's Il2CppType table; keep the index visible."""
    if idx < 0:
        return "void"
    return f"<T{idx}>"


def type_name(idx):
    if idx < 0 or idx >= n_types:
        return None
    return s(types[idx]["ints"][0])


def qual(idx):
    t = types[idx]
    nm = s(t["ints"][0]) or "?"
    ns = s(t["ints"][1]) or ""
    return (ns + "." + nm) if ns else nm


# ---------------------------------------------------------------- dump
os.makedirs(OUT, exist_ok=True)
lines = []
stats = {"types": n_types, "methods": n_methods, "fields": n_fields,
         "params": n_params, "props": n_props, "events": n_events, "images": n_images}
no_name = 0

for img_i, img in enumerate(images):
    name = s(img[0]) or f"image_{img_i}"
    tstart, tcount = img[2], img[3]
    lines.append(f"// ==================== {name}  ({tcount} types) ====================")
    for ti in range(tstart, min(tstart + tcount, n_types)):
        t = types[ti]
        ints, u16 = t["ints"], t["u16"]
        nm = s(ints[0])
        ns = s(ints[1])
        if nm is None:
            no_name += 1
            nm = f"<unnamed_{ti}>"
        flags = ints[7]
        is_enum = bool(t["bitfield"] & 0x2)
        is_value = bool(t["bitfield"] & 0x1)
        kind = "enum" if is_enum else ("struct" if is_value else "class")
        if flags & 0x80:
            kind = "interface"
        acc = TYPE_VIS.get(flags & 0x7, "")
        mods = " ".join(x for x in [acc, "sealed" if flags & 0x100 else "",
                                    "abstract" if flags & 0x80 and kind != "interface" else ""] if x)
        parent = ints[5]
        pname = ""
        if parent >= 0:
            pn = type_name(parent)
            if pn and pn not in ("object", "ValueType", "Enum"):
                pname = " : " + pn
        head = f"// token 0x{t['token']:08X}  typeref {ti}"
        lines.append("")
        lines.append(head)
        if ns:
            lines.append(f"namespace {ns}")
            lines.append("{")
        lines.append(f"  {mods} {kind} {nm}{pname}")
        lines.append("  {")

        fstart, fcount = ints[8], u16[2]
        if fstart >= 0:
            for fi in range(fstart, min(fstart + fcount, n_fields)):
                fn, ftype, ftoken = fields[fi]
                fname = s(fn) or f"<f{fi}>"
                lines.append(f"    // 0x{ftoken:08X}")
                lines.append(f"    public {type_ref(ftype)} {fname};")

        mstart, mcount = ints[9], u16[0]
        if mstart >= 0:
            for mi in range(mstart, min(mstart + mcount, n_methods)):
                mn, decl, ret, pstart, gcont, token, mflags, iflags, slot, pcount = methods[mi]
                mname = s(mn) or f"<m{mi}>"
                args = []
                for pi in range(pstart, min(pstart + pcount, n_params)):
                    pnm, ptok, ptype = params[pi]
                    args.append(f"{type_ref(ptype)} {s(pnm) or 'arg'}")
                lines.append(f"    // 0x{token:08X}  slot {slot}")
                lines.append(f"    {method_mods(mflags)} {type_ref(ret)} {mname}({', '.join(args)});")

        pstart_, pcount_ = ints[11], u16[1]
        if pstart_ >= 0:
            for pi in range(pstart_, min(pstart_ + pcount_, n_props)):
                pn, getter, setter, attrs, ptoken = props[pi]
                lines.append(f"    // 0x{ptoken:08X}")
                lines.append(f"    public {type_ref(getter)} {s(pn) or 'prop'} {{ get; set; }}")

        estart, ecount = ints[10], u16[3]
        if estart >= 0:
            for ei in range(estart, min(estart + ecount, n_events)):
                en, etype, add, rem, raise_, etoken = events[ei]
                lines.append(f"    // 0x{etoken:08X}")
                lines.append(f"    public event {type_ref(etype)} {s(en) or 'evt'};")

        lines.append("  }")
        if ns:
            lines.append("}")

dump_cs = os.path.join(OUT, "dump.cs")
with open(dump_cs, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
print("wrote", dump_cs, os.path.getsize(dump_cs), "bytes")
stats["unnamed_types"] = no_name
stats["dump_lines"] = len(lines)
with open(os.path.join(OUT, "stats.json"), "w", encoding="utf-8") as f:
    json.dump(stats, f, indent=2)
print(json.dumps(stats, indent=2))
