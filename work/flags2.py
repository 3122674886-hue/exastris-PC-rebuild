import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from UnityPy.files import BundleFile
import enum

for n in dir(BundleFile):
    if "Flags" in n or "Compression" in n:
        print(n, getattr(BundleFile, n))

print("\n--- enums ---")
try:
    from UnityPy.enums import ArchiveFlags, CompressionFlags
    for f in ArchiveFlags:
        print("  ", f.name, hex(f.value))
    for c in CompressionFlags:
        print("  C", c.name, c.value)
except Exception as e:
    print("enum import err", e)

import UnityPy.files.BundleFile as BF
src = open(BF.__file__, encoding="utf-8").read()
i = src.find("class ArchiveFlags")
print(src[max(0,i-200):i+1200] if i >= 0 else "no class in file")
