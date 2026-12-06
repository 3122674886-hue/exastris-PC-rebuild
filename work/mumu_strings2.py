import re, os
d = r"D:\Desktop\ExAstris\work\native\mumu"
pats = [rb"nemu\.[a-z_.]+", rb"ro\.nemu[a-z_.]*", rb"persist\.nemu[a-z_.]*", rb"root_permission", rb"disable-verity", rb"remount", rb"magisk", rb"xbin/su", rb"bin/su\b", rb"setuid", rb"uid=0"]
for f in ["nemuinit", "nemu_sys_opt"]:
    b = open(os.path.join(d, f), "rb").read()
    print("==", f)
    seen = set()
    for p in pats:
        for m in re.finditer(p, b):
            s = b[max(0, m.start()-40): m.end()+40]
            s = re.sub(rb"[^\x20-\x7e]", b".", s).decode("latin1")
            if s not in seen:
                seen.add(s)
                print("   ", p.decode(), "->", s[:110])
