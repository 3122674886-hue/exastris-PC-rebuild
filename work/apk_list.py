import zipfile, collections, sys, os
p = r"D:\Desktop\ExAstris\raw\base.apk"
z = zipfile.ZipFile(p)
names = z.namelist()
print("total entries:", len(names))
# group by top-level dirs
c = collections.Counter()
for n in names:
    parts = n.split('/')
    c['/'.join(parts[:3]) if len(parts) >= 3 else n.rsplit('/',1)[0] if '/' in n else '(root)'] += 1
print("\n--- top areas (count, sum size) ---")
sz = collections.Counter()
for i in z.infolist():
    parts = i.filename.split('/')
    k = '/'.join(parts[:3]) if len(parts) >= 3 else (i.filename.rsplit('/',1)[0] if '/' in i.filename else '(root)')
    sz[k] += i.file_size
for k, v in sorted(sz.items(), key=lambda x: -x[1])[:30]:
    print(f"{v/1e6:10.1f} MB  {c[k]:6d}  {k}")

print("\n--- assets/bin/Data ---")
for n in names:
    if n.startswith('assets/bin/Data/') and n.count('/') <= 4:
        print("  ", n, z.getinfo(n).file_size)
print("\n--- lib ---")
for n in names:
    if n.startswith('lib/'):
        print("  ", n, z.getinfo(n).file_size)
print("\n--- Managed dll? ---")
print([n for n in names if n.lower().endswith('.dll')][:50])
