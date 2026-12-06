import re, os
d = r"D:\Desktop\ExAstris\work\native\mumu"
for f in ["nemuinit", "nemu_sys_opt", "nemuhotd"]:
    p = os.path.join(d, f)
    b = open(p, "rb").read()
    strs = re.findall(rb"[\x20-\x7e]{5,}", b)
    hits = [s.decode("latin1") for s in strs if re.search(rb"root|su\b|superuser|magisk|daemon", s, re.I)]
    uniq = []
    for h in hits:
        if h not in uniq:
            uniq.append(h)
    print("==", f, len(b), "strings:", len(strs), "root-ish:", len(uniq))
    for h in uniq[:60]:
        print("   ", h[:140])
