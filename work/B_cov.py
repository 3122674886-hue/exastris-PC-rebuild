import glob, os, json, collections

SO = r"D:\Desktop\ExAstris\out\gamedata\so"
ERR = os.path.join(SO, "_errors")

ok = collections.Counter()
for d in glob.glob(os.path.join(SO, "*")):
    if os.path.isdir(d) and not os.path.basename(d).startswith("_"):
        ok[os.path.basename(d)] = len(glob.glob(os.path.join(d, "*.json")))

err = collections.Counter()
for f in glob.glob(os.path.join(ERR, "*.json")):
    err[os.path.basename(f).rsplit("_", 1)[0]] += 1

# partial files may live in same dirs with _partial flag; check a sample
total_ok = sum(ok.values())
total_err = sum(err.values())
print("ok classes", len(ok), "objects", total_ok)
print("err classes", len(err), "objects", total_err)

graph_like = [k for k in err if k.endswith(("Tree", "Graph", "Macro", "FSM", "FlowScript"))]
g_obj = sum(err[k] for k in graph_like)
print("redundant graph objects (already extractable as JSON):", g_obj, "in", len(graph_like), "classes")
print("node-param objects still failing:", total_err - g_obj)
print("\ntop node-param failures:")
for k, v in err.most_common(12):
    if k not in graph_like:
        print("   %-32s %5d" % (k, v))
