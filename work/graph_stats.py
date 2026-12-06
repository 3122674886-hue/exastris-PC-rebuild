import glob, json, os, collections
ROOT = r"D:\Desktop\ExAstris\out\gamedata\graphs"
tot = collections.Counter(); nodes = collections.Counter(); conns = 0; bad = 0
types = collections.Counter()
withtext = 0
sample_text = []
for d in glob.glob(os.path.join(ROOT, "*")):
    cls = os.path.basename(d)
    for f in glob.glob(os.path.join(d, "*.json")):
        try:
            j = json.loads(open(f, encoding="utf-8").read())
        except Exception:
            bad += 1; continue
        tot[cls] += 1
        ns = j.get("nodes") or []
        nodes[cls] += len(ns)
        conns += len(j.get("connections") or [])
        for n in ns:
            t = n.get("$type") or n.get("type") or ""
            types[t.split(".")[-1]] += 1
            for k in ("statement", "text", "dialogue", "content", "line"):
                v = n.get(k)
                if isinstance(v, dict):
                    v = v.get("text") or v.get("statement") or v.get("key")
                if isinstance(v, str) and len(v) > 1:
                    withtext += 1
                    if len(sample_text) < 5: sample_text.append(v[:60])
                    break
print("files", sum(tot.values()), "bad", bad, "nodes", sum(nodes.values()), "connections", conns)
for k, v in tot.most_common(): print("  %-45s %5d files %7d nodes" % (k, v, nodes[k]))
print("node types top:", types.most_common(12))
print("with text", withtext)
for s in sample_text: print("  |", s)
