import os
MAGIC = b"\xaf\x1b\xb1\xfa"
roots = [r"D:\Desktop\ExAstris\raw\files", r"D:\Desktop\ExAstris\raw\apk_ab"]
hits = []
scanned = 0
for root in roots:
    for dp, dn, fn in os.walk(root):
        for f in fn:
            p = os.path.join(dp, f)
            try:
                sz = os.path.getsize(p)
            except OSError:
                continue
            if sz < 64:
                continue
            scanned += 1
            try:
                with open(p, "rb") as fh:
                    head = fh.read(min(sz, 4096))
            except OSError:
                continue
            if MAGIC in head:
                hits.append((p, sz, head.find(MAGIC)))
print("scanned", scanned, "files; metadata-magic hits:", len(hits))
for h in hits[:20]:
    print(h)
