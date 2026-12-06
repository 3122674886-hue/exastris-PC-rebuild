import os, collections
ROOT = r'D:\Desktop\ExAstris\out\assets'
c = collections.Counter()
n = 0
for src in ('hot', 'apk'):
    base = os.path.join(ROOT, src)
    for dp, dn, fn in os.walk(base):
        for f in fn:
            if f.startswith('.'):
                c[f] += 1
                n += 1
print('hidden files', n, dict(c))
