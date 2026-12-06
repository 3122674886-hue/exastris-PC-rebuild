import struct, sys
p = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(p, "rb").read()
e_shoff, = struct.unpack_from("<Q", d, 0x28)
e_shentsize, e_shnum, e_shstrndx = struct.unpack_from("<HHH", d, 0x3A)

secs = {}
for i in range(e_shnum):
    s = struct.unpack_from("<IIQQQQIIQQ", d, e_shoff + i * e_shentsize)
    secs[i] = dict(name_off=s[0], type=s[1], flags=s[2], addr=s[3], off=s[4], size=s[5], link=s[6], info=s[7], align=s[8], entsize=s[9])

names = d[secs[e_shstrndx]["off"]:secs[e_shstrndx]["off"] + secs[e_shstrndx]["size"]]
for i in secs:
    n = names[secs[i]["name_off"]:names.find(b"\0", secs[i]["name_off"])].decode("latin1")
    secs[i]["nm"] = n

ds = next(s for s in secs.values() if s["nm"] == ".dynsym")
strs = next(s for s in secs.values() if s["nm"] == ".dynstr")
strtab = d[strs["off"]:strs["off"] + strs["size"]]
print("dynsym entries:", ds["size"] // 24, "dynstr size:", strs["size"])

syms = []
for i in range(ds["size"] // 24):
    st_name, st_info, st_other, st_shndx, st_value, st_size = struct.unpack_from("<IBBHQQ", d, ds["off"] + i * 24)
    if st_name == 0:
        continue
    nm = strtab[st_name:strtab.find(b"\0", st_name)].decode("latin1")
    syms.append((nm, st_value, st_size, st_shndx))

print("total syms:", len(syms))
kw = ["Metadata", "GlobalMetadata", "il2cpp_init", "Init", "Register", "Codegen", "MetadataCache", "Runtime"]
for nm, v, sz, sh in syms:
    if any(k in nm for k in ["GlobalMetadata", "MetadataCache", "il2cpp_init", "CodeRegistration", "MetadataRegistration"]):
        print(f"  {v:#x} size={sz} shndx={sh} {nm}")
print("\nfirst 40 symbols:")
for nm, v, sz, sh in syms[:40]:
    print(f"  {v:#x} {sz:6d} {nm}")
