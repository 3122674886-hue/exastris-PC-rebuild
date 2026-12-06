import re, struct
p = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(p, "rb").read()
print("size", len(d))
print("ident:", d[:16].hex(" "), "class", d[4], "machine", struct.unpack_from("<H", d, 18)[0])

# ELF sections
is64 = d[4] == 2
e_shoff, = struct.unpack_from("<Q", d, 0x28)
e_shentsize, e_shnum, e_shstrndx = struct.unpack_from("<HHH", d, 0x3A)
print("shoff", e_shoff, "shnum", e_shnum, "shstrndx", e_shstrndx)
shstr = struct.unpack_from("<IIQQQQ", d, e_shoff + e_shstrndx * e_shentsize)
strtab_off, strtab_size = shstr[4], shstr[5]
names = d[strtab_off:strtab_off + strtab_size]
secs = []
for i in range(e_shnum):
    s = struct.unpack_from("<IIQQQQIIQQ", d, e_shoff + i * e_shentsize)
    nm = names[s[0]:names.find(b"\0", s[0])].decode("latin1")
    secs.append((nm, s[4], s[5]))
print("sections:", [s[0] for s in secs])

for kw in [b"global-metadata", b"global_metadata", b"Il2Cpp", b"il2cpp_init", b"MetadataCache", b"decrypt", b"AES", b"xxtea", b"XXTEA"]:
    idx = [m.start() for m in re.finditer(re.escape(kw), d)][:5]
    print(f"{kw!r}: {len(idx)} hits e.g. {idx}")
