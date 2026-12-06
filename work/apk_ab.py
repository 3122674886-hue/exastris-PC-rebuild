import zipfile, sys, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

apk = r"D:\Desktop\ExAstris\raw\base.apk"
z = zipfile.ZipFile(apk)
names = [n for n in z.namelist() if n.startswith("assets/ab/") and n.endswith(".ab")]
print("apk .ab entries:", len(names))
import random
random.seed(3)
for n in random.sample(names, 12):
    data = z.read(n)
    try:
        b = Bundle(data)
        fl = collections.Counter(x[2] for x in b.blocks)
        print(f"OK  {len(data)/1024:9.1f}K blocks={len(b.blocks)} flags={dict(fl)} nodes={len(b.nodes)} {n[-60:]}")
    except Exception as e:
        print(f"ERR {len(data)/1024:9.1f}K {n[-50:]}: {type(e).__name__} {str(e)[:60]}")
