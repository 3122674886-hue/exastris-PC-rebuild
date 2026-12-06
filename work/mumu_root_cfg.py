import os, re, json
roots = [r"D:\MuMuPlayer\vms", r"D:\MuMuPlayer\configs", r"D:\MuMuPlayer"]
seen = set()
for root in roots:
    if not os.path.isdir(root):
        continue
    for dp, dn, fn in os.walk(root):
        if dp.count(os.sep) - root.count(os.sep) > 3:
            continue
        for f in fn:
            if not f.lower().endswith((".json", ".ini", ".cfg", ".conf")):
                continue
            p = os.path.join(dp, f)
            if p in seen: continue
            seen.add(p)
            try:
                t = open(p, "rb").read(400000).decode("utf-8", "ignore")
            except OSError:
                continue
            if re.search(r"root|superuser|\bsu\b", t, re.I) and len(t) < 200000:
                keys = [ln.strip() for ln in t.splitlines() if re.search(r"root|superuser", ln, re.I)][:6]
                if keys:
                    print(p)
                    for k in keys: print("    ", k[:160])
