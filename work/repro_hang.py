import sys, os, faulthandler, time
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

target = sys.argv[1] if len(sys.argv) > 1 else r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\npc_f_1003\mesh\modelcombinesplitmesh\mod_npc_f_1003_2_face_lod0.mesh.ab"
print("target", os.path.exists(target), os.path.getsize(target) if os.path.exists(target) else -1)
faulthandler.dump_traceback_later(20, exit=True)
t = time.time()
st = export.process((target, "hot/test"))
print("done in %.1fs" % (time.time() - t), st["files"], st["types"], st["errors"][:3])
