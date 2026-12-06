import sys, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from TypeTreeGeneratorAPI import TypeTreeGenerator

meta = sys.argv[1]
il2cpp = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so", "rb").read()
gm = open(meta, "rb").read()
t = time.time()
gen = TypeTreeGenerator("2020.3.45f1")
try:
    gen.load_il2cpp(il2cpp, gm)
    print(f"OK loaded {meta} in {time.time()-t:.1f}s")
    nodes = gen.get_nodes("Assembly-CSharp.dll", "HG.Elrond.LevelStreaming")
    print("nodes for HG.Elrond.LevelStreaming:", len(nodes))
    for n in nodes[:6]:
        print("  ", n.m_Level, n.m_Type, n.m_Name, n.m_ByteSize, n.m_MetaFlag)
except Exception as e:
    print(f"FAIL {meta}: {type(e).__name__}: {e}")
