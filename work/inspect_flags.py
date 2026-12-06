import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import UnityPy.files.BundleFile as B, inspect
src = inspect.getsource(B)
for name in ["class ArchiveFlags", "class ArchiveFlagsOld", "class CompressionType"]:
    i = src.find(name)
    print(src[i:i + 900] if i >= 0 else name + " NOT FOUND")
    print("...")
print(inspect.getsource(B.BundleFile.decompress_data))
