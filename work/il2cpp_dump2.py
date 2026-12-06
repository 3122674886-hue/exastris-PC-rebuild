"""Dump IL2CPP metadata with fully resolved C# type signatures.

Combines:
  - decrypted global-metadata.dat (names, tokens, flags, structure)
  - Il2CppType table found in libil2cpp.so (real types)
"""
import json
import os
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from typeres import IL2Cpp  # noqa: E402
from rva import Rva  # noqa: E402

ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, "out", "il2cpp")

il = IL2Cpp()
rva = Rva()
RVAS = rva.rva
d = il.meta
H = struct.unpack_from("<62i", d, 8)

SEC = {
    "methods": (H[10], H[11]),
    "parameters": (H[20], H[21]),
    "fields": (H[22], H[23]),
    "properties": (H[8], H[9]),
    "events": (H[6], H[7]),
    "typeDefinitions": (H[38], H[39]),
    "images": (H[40], H[41]),
}

mo, _ = SEC["methods"]
n_methods = SEC["methods"][1] // 32
methods = [struct.unpack_from("<5iI4H", d, mo + i * 32) for i in range(n_methods)]

fo, _ = SEC["fields"]
n_fields = SEC["fields"][1] // 12
fields = [struct.unpack_from("<2iI", d, fo + i * 12) for i in range(n_fields)]

po, _ = SEC["parameters"]
n_params = SEC["parameters"][1] // 12
params = [struct.unpack_from("<iIi", d, po + i * 12) for i in range(n_params)]

pro, _ = SEC["properties"]
n_props = SEC["properties"][1] // 20
props = [struct.unpack_from("<5i", d, pro + i * 20) for i in range(n_props)]

eo, _ = SEC["events"]
n_events = SEC["events"][1] // 24
events = [struct.unpack_from("<6i", d, eo + i * 24) for i in range(n_events)]

io, _ = SEC["images"]
n_images = SEC["images"][1] // 40
images = [struct.unpack_from("<10i", d, io + i * 40) for i in range(n_images)]

to = SEC["typeDefinitions"][0]
types = []
for i in range(il.n_types):
    b = to + i * 88
    ints = struct.unpack_from("<16i", d, b)
    u16 = struct.unpack_from("<8H", d, b + 64)
    bitfield, token = struct.unpack_from("<II", d, b + 80)
    types.append((ints, u16, bitfield, token))

TYPE_VIS = {0: "internal", 1: "public", 2: "public", 3: "private",
            4: "protected", 5: "internal", 6: "private", 7: "protected"}


def method_mods(flags):
    out = [{0: "private", 1: "private", 2: "private protected", 3: "internal",
            4: "protected", 5: "protected internal", 6: "public"}.get(flags & 7, "public")]
    if flags & 0x0010:
        out.append("static")
    if flags & 0x0200:
        out.append("abstract")
    elif flags & 0x0040:
        out.append("virtual")
    if flags & 0x0020:
        out.append("sealed")
    return " ".join(out)


def field_mods(flags):
    out = [{0: "private", 1: "private", 2: "private protected", 3: "internal",
            4: "protected", 5: "protected internal", 6: "public"}.get(flags & 7, "public")]
    if flags & 0x0010:
        out.append("static")
    if flags & 0x0020:
        out.append("readonly")
    if flags & 0x0040:
        out.append("const")
    return " ".join(out)


def type_name(idx):
    try:
        n = il.type_name(idx)
    except Exception:
        n = "?"
    return n or "?"


# ------------------------------------------------------------------ dump
os.makedirs(OUT, exist_ok=True)
lines = []
stats = {"types": il.n_types, "methods": n_methods, "fields": n_fields,
         "params": n_params, "props": n_props, "events": n_events, "images": n_images}
unresolved = 0

for img_i, img in enumerate(images):
    name = il.s(img[0]) or f"image_{img_i}"
    tstart, tcount = img[2], img[3]
    lines.append(f"// ==================== {name}  ({tcount} types) ====================")
    for ti in range(tstart, min(tstart + tcount, il.n_types)):
        ints, u16, bitfield, token = types[ti]
        nm = il.s(ints[0]) or f"<unnamed_{ti}>"
        ns = il.s(ints[1])
        flags = ints[7]
        is_enum = bool(bitfield & 0x2)
        is_value = bool(bitfield & 0x1)
        kind = "enum" if is_enum else ("struct" if is_value else "class")
        if flags & 0x80:
            kind = "interface"
        acc = TYPE_VIS.get(flags & 0x7, "")
        mods = " ".join(x for x in [acc,
                                    "sealed" if flags & 0x100 else "",
                                    "abstract" if kind != "interface" and flags & 0x80 else ""] if x)
        parent = ints[4]
        pname = ""
        if parent >= 0:
            pn = type_name(parent)
            if pn and pn.split(".")[-1] not in ("Object", "ValueType", "Enum", "object"):
                pname = " : " + pn

        lines.append("")
        if ns:
            lines.append(f"namespace {ns}")
            lines.append("{")
        lines.append(f"  // token 0x{token:08X}")
        lines.append(f"  {mods} {kind} {nm}{pname}")
        lines.append("  {")

        fstart, fcount = ints[8], u16[2]
        if fstart >= 0 and fcount:
            for fi in range(fstart, min(fstart + fcount, n_fields)):
                fn, ftype, ftoken = fields[fi]
                fname = il.s(fn) or f"<f{fi}>"
                ft = type_name(ftype)
                if ft.startswith("<"):
                    unresolved += 1
                lines.append(f"    // 0x{ftoken:08X}")
                lines.append(f"    {ft} {fname};")

        mstart, mcount = ints[9], u16[0]
        if mstart >= 0 and mcount:
            for mi in range(mstart, min(mstart + mcount, n_methods)):
                mn, decl, ret, pstart, gcont, mtok, mflags, iflags, slot, pcount = methods[mi]
                mname = il.s(mn) or f"<m{mi}>"
                rt = type_name(ret)
                args = []
                for pi in range(pstart, min(pstart + pcount, n_params)):
                    pnm, ptok, ptype = params[pi]
                    args.append(f"{type_name(ptype)} {il.s(pnm) or 'arg'}")
                if rt.startswith("<"):
                    unresolved += 1
                rv = RVAS.get(mi)
                lines.append(f"    // 0x{mtok:08X}  slot {slot}  " + (f"RVA 0x{rv:08X}" if rv else "no body"))
                lines.append(f"    {method_mods(mflags)} {rt} {mname}({', '.join(args)});")

        pstart_, pcount_ = ints[11], u16[1]
        if pstart_ >= 0 and pcount_:
            for pi in range(pstart_, min(pstart_ + pcount_, n_props)):
                pn, getter, setter, attrs, ptoken = props[pi]
                lines.append(f"    // 0x{ptoken:08X}")
                lines.append(f"    public {type_name(getter)} {il.s(pn) or 'prop'} {{ get; set; }}")

        estart, ecount = ints[10], u16[3]
        if estart >= 0 and ecount:
            for ei in range(estart, min(estart + ecount, n_events)):
                en, etype, add, rem, raise_, etoken = events[ei]
                lines.append(f"    // 0x{etoken:08X}")
                lines.append(f"    public event {type_name(etype)} {il.s(en) or 'evt'};")

        lines.append("  }")
        if ns:
            lines.append("}")

dump_cs = os.path.join(OUT, "dump.cs")
with open(dump_cs, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
stats["unresolved_type_refs"] = unresolved
stats.update(rva.stats)
stats["dump_lines"] = len(lines)
stats["dump_bytes"] = os.path.getsize(dump_cs)
with open(os.path.join(OUT, "stats.json"), "w", encoding="utf-8") as f:
    json.dump(stats, f, indent=2)
print("wrote", dump_cs, stats["dump_bytes"], "bytes,", len(lines), "lines")
print(json.dumps(stats, indent=2))
