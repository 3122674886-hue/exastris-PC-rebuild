import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
# ELF64 program headers
assert d[:4] == b"\x7fELF"
e_phoff, = struct.unpack_from("<Q", d, 0x20)
e_phentsize, e_phnum = struct.unpack_from("<HH", d, 0x36)
segs = []
for i in range(e_phnum):
    off = e_phoff + i*e_phentsize
    p_type, p_flags = struct.unpack_from("<II", d, off)
    p_offset, p_vaddr, p_paddr, p_filesz, p_memsz, p_align = struct.unpack_from("<QQQQQQ", d, off+8)
    if p_type == 1:
        segs.append((p_offset, p_vaddr, p_filesz, p_flags))
for s in segs:
    print("PT_LOAD off=%#x va=%#x filesz=%#x flags=%d" % (s[0], s[1], s[2], s[3]))
def v2o(va):
    for off, vaddr, sz, fl in segs:
        if vaddr <= va < vaddr+sz:
            return off + (va - vaddr)
    return None
def o2v(off):
    for o, vaddr, sz, fl in segs:
        if o <= off < o+sz:
            return vaddr + (off - o)
    return None
# scan for arrays of pointers to Il2CppType-like structures
cands = []
for off, vaddr, sz, fl in segs:
    if not (fl & 2):
        continue
    start = off
    end = off + sz
    pos = start & ~7
    run_start = None
    run_len = 0
    best = None
    while pos + 8 <= end:
        val, = struct.unpack_from("<Q", d, pos)
        ok = False
        t = v2o(val)
        if t is not None and t + 12 <= len(d):
            w, = struct.unpack_from("<I", d, t+8)
            typ = (w >> 16) & 0xFF
            num_mods = (w >> 24) & 0x3F
            if 1 <= typ <= 0x20 and (w & 0xFFFF) < 0x2000 and num_mods < 8:
                ok = True
        if ok:
            if run_start is None:
                run_start = pos; run_len = 0
            run_len += 1
        else:
            if run_len >= 200:
                cands.append((run_start, run_len, o2v(run_start)))
            run_start = None; run_len = 0
        pos += 8
    if run_len >= 200:
        cands.append((run_start, run_len, o2v(run_start)))
cands.sort(key=lambda c: -c[1])
print("candidate pointer-array runs:", len(cands))
for c in cands[:10]:
    print("  file=%#x va=%#x count=%d" % (c[0], c[2], c[1]))
