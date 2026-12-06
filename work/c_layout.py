import os, collections
root = r'D:\Desktop\ExAstris\out\assets\hot\assets'
dirs = []
for dp, dn, fn in os.walk(root):
    if fn:
        dirs.append((dp, fn))
    if len(dirs) >= 400:
        break
print('sampled dirs', len(dirs))
for dp, fn in dirs[:6]:
    print('---', dp.replace(root, ''), len(fn))
    for f in fn[:8]:
        print('   ', f)
ext = collections.Counter()
for dp, fn in dirs:
    for f in fn:
        ext[os.path.splitext(f)[1].lower()] += 1
print(ext.most_common(20))
