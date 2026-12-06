import glob, json, os, collections, re

ROOT = r"D:\Desktop\ExAstris"
ERR = os.path.join(ROOT, r"out\gamedata\so\_errors")
OK = os.path.join(ROOT, r"out\gamedata\so")

err_cls = collections.Counter()
for f in glob.glob(os.path.join(ERR, "*.json")):
    cls = os.path.basename(f).rsplit("_", 1)[0]
    err_cls[cls] += 1

ok_cls = collections.Counter()
for d in glob.glob(os.path.join(OK, "*")):
    if not os.path.isdir(d) or os.path.basename(d).startswith("_"):
        continue
    ok_cls[os.path.basename(d)] = len(glob.glob(os.path.join(d, "*.json")))

print("decoded classes", len(ok_cls), "objects", sum(ok_cls.values()))
print("failed classes", len(err_cls), "objects", sum(err_cls.values()))
print("\ntop failed classes:")
for k, v in err_cls.most_common(15):
    print("   %-32s %5d" % (k, v))

# classify failed classes: node-ish vs other
nodeish = [k for k in err_cls if re.search(r"(Node|Tree|Graph|Script|State|Condition|Evaluator|Sequencer|Selector)$", k)]
print("\nnode/graph-ish failed classes:", len(nodeish), "objects", sum(err_cls[k] for k in nodeish))
other = [(k, v) for k, v in err_cls.most_common() if k not in nodeish]
print("other failed classes:", len(other), "objects", sum(v for _, v in other))
for k, v in other[:15]:
    print("   %-32s %5d" % (k, v))

# do graph JSONs already contain those node payloads?
g = glob.glob(os.path.join(ROOT, r"out\gamedata\graphs\*\*.json"))
print("\ngraph files", len(g))
sample = json.load(open(g[0], encoding="utf-8"))
print("sample node keys:", list((sample.get("nodes") or [{}])[0].keys())[:12])
