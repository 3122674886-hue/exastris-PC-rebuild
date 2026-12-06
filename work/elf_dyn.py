"""Parse ELF via PROGRAM HEADERS (what the Android loader actually uses).

Sections/symbols may be intentionally corrupted by a packer; PT_DYNAMIC + DT_SYMTAB
are the loader-visible truth. Prints exports and looks for il2cpp/metadata strings.
"""
import struct, re, json, sys

P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
n = len(d)
print("file size", n, "class", d[4], "machine", hex(struct.unpack_from("<H", d, 18)[0]))

e_phoff, = struct.unpack_from("<Q", d, 0x20)
e_phentsize, e_phnum = struct.unpack_from("<HH", d, 0x36)
print("phoff", e_phoff, "phentsize", e_phentsize, "phnum", e_phnum)

loads, dynamic = [], None
for i in range(e_phnum):
    off = e_phoff + i * e_phentsize
    p_type, p_flags, p_offset, p_vaddr, p_paddr, p_filesz, p_memsz, p_align = struct.unpack_from("<IIQQQQQQ", d, off)
    if p_type == 1:
        loads.append((p_offset, p_vaddr, p_filesz, p_memsz, p_flags))
    elif p_type == 2:
        dynamic = (p_offset, p_vaddr, p_filesz)
print("PT_LOAD count", len(loads))
for l in loads:
    print("  load off=%#x va=%#x filesz=%#x memsz=%#x flags=%d" % l)


def v2o(va):
    for off, pv, filesz, memsz, flags in loads:
        if pv <= va < pv + filesz:
            return off + (va - pv)
    return None


dyn = {}
if dynamic:
    doff, dva, dsz = dynamic
    for i in range(dsz // 16):
        tag, val = struct.unpack_from("<QQ", d, doff + i * 16)
        if tag == 0:
            break
        dyn.setdefault(tag, []).append(val)
    print("DT entries:", {hex(k): [hex(x) for x in v] for k, v in sorted(dyn.items())})

SYMTAB, STRTAB, STRSZ, SYMENT = 6, 5, 10, 11
GNU_HASH, HASH = 0x6ffffef5, 4
JMPREL, PLTRELSZ, RELA, RELASZ = 23, 2, 7, 8
NEEDED = 1
if NEEDED in dyn:
    so = v2o(dyn[STRTAB][0])
    print("NEEDED:", [d[so + x: d.find(b"\0", so + x)].decode("latin1") for x in dyn[NEEDED]])

symtab = dyn.get(SYMTAB, [None])[0]
strtab = dyn.get(STRTAB, [None])[0]
if symtab and strtab:
    so = v2o(strtab)
    symoff = v2o(symtab)
    # determine symbol count from hash tables
    count = None
    if GNU_HASH in dyn:
        gho = v2o(dyn[GNU_HASH][0])
        nbuckets, symoffset, bloom_size, bloom_shift = struct.unpack_from("<IIII", d, gho)
        bloom = gho + 16
        buckets = bloom + 8 * bloom_size
        maxbucket = max(struct.unpack_from("<%dI" % nbuckets, d, buckets))
        chain = buckets + 4 * nbuckets
        idx = maxbucket
        if idx >= symoffset:
            while True:
                h, = struct.unpack_from("<I", d, chain + 4 * (idx - symoffset))
                idx += 1
                if h & 1:
                    break
        count = idx
        print("GNU_HASH buckets=%d symoffset=%d -> count=%d" % (nbuckets, symoffset, count))
    syms = []
    for i in range(count or 4000):
        o = symoff + i * 24
        if o + 24 > n:
            break
        st_name, st_info, st_other, st_shndx, st_value, st_size = struct.unpack_from("<IBBHQQ", d, o)
        nm_end = d.find(b"\0", so + st_name)
        nm = d[so + st_name: nm_end].decode("latin1", "replace") if st_name else ""
        syms.append((i, nm, st_value, st_size, st_info))
    named = [s for s in syms if s[1]]
    print("symbols total", len(syms), "named", len(named))
    print("first 25 named:", [(s[0], s[1], hex(s[2]), s[3]) for s in named[:25]])
    hits = [s for s in named if "il2cpp" in s[1].lower()]
    print("il2cpp-named:", len(hits))
    for s in hits[:40]:
        print("   ", s[1], hex(s[2]), s[3])
    json.dump([{"i": s[0], "name": s[1], "value": s[2], "size": s[3]} for s in named],
              open(r"D:\Desktop\ExAstris\work\elf_dynsyms.json", "w"), indent=0)

for kw in [b"global-metadata.dat", b"Metadata", b"il2cpp_init", b"Il2CppCodeRegistration",
           b"CodeRegistration", b"MetadataRegistration", b"JNI_OnLoad"]:
    idxs = [m.start() for m in re.finditer(re.escape(kw), d)][:6]
    print(f"{kw!r}: {len(idxs)} hits {[hex(x) for x in idxs]}")
