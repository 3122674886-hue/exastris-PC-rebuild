"""Copy dialogue dataset into the demo and build its index."""
import glob, json, os, shutil

ROOT = r"D:\Desktop\ExAstris"
SRC = os.path.join(ROOT, r"out\gamedata\dialogue")
DEMO = os.path.join(ROOT, r"demo")
DST = os.path.join(DEMO, r"data\dialogue")


def main():
    if os.path.isdir(DST):
        shutil.rmtree(DST)
    os.makedirs(DST, exist_ok=True)
    index = []
    for d in sorted(glob.glob(os.path.join(SRC, "*"))):
        cls = os.path.basename(d)
        if not os.path.isdir(d):
            continue
        os.makedirs(os.path.join(DST, cls), exist_ok=True)
        for f in sorted(glob.glob(os.path.join(d, "*.json"))):
            name = os.path.splitext(os.path.basename(f))[0]
            doc = json.load(open(f, encoding="utf-8"))
            shutil.copyfile(f, os.path.join(DST, cls, name + ".json"))
            lines = sum(1 for n in doc["nodes"] if n.get("text"))
            index.append({"c": cls, "n": name, "nodes": len(doc["nodes"]), "lines": lines})
    index.sort(key=lambda x: (-x["lines"], x["c"], x["n"]))
    json.dump(index, open(os.path.join(DEMO, r"data\dialogue_index.json"), "w", encoding="utf-8"),
              ensure_ascii=False, separators=(",", ":"))
    tot = sum(x["lines"] for x in index)
    print("graphs", len(index), "lines", tot)
    print("top:", [(x["n"], x["lines"]) for x in index[:5]])


if __name__ == "__main__":
    main()
