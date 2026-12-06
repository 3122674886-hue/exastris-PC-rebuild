import sys, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from TypeTreeGeneratorAPI import TypeTreeGenerator

il2cpp = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so", "rb").read()
print("il2cpp loaded", len(il2cpp))
cases = {
    "garbage4": b"\xaf\x1b\xb1\xfa",
    "zeros1k": b"\x00" * 1024,
    "orig": open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat", "rb").read(4096),
}
for name, gm in cases.items():
    t = time.time()
    gen = TypeTreeGenerator("2020.3.45f1")
    try:
        gen.load_il2cpp(il2cpp, gm)
        print(f"{name}: OK")
    except Exception as e:
        print(f"{name}: FAIL {type(e).__name__} in {time.time()-t:.1f}s")
