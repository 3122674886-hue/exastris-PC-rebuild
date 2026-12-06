"""Resolve dialogue graph text via localization tables and export a dataset."""
import glob, json, os, collections

ROOT = r"D:\Desktop\ExAstris"
GRAPHS = os.path.join(ROOT, r"out\gamedata\graphs")
L10N = os.path.join(ROOT, r"out\gamedata\l10n")
OUT = os.path.join(ROOT, r"out\gamedata\dialogue")
LANGS = ["Chinese", "English", "Japanese", "Korean", "ChineseTraditional"]


def load_l10n():
    store = {}
    for p in glob.glob(os.path.join(L10N, "*.json")):
        if os.path.basename(p).startswith("_"):
            continue
        try:
            rows = json.load(open(p, encoding="utf-8"))
        except Exception:
            continue
        if not isinstance(rows, list):
            continue
        for row in rows:
            k = row.get("key")
            if k and k not in store:
                store[k] = row
    return store


def node_text(node, store):
    key = node.get("key") or node.get("localizationKey") or node.get("Key")
    if not isinstance(key, str):
        for k in ("statement", "text", "dialogue"):
            v = node.get(k)
            if isinstance(v, dict):
                key = v.get("key")
            elif isinstance(v, str):
                key = v
            if key:
                break
    if not isinstance(key, str) or not key:
        return None, None
    row = store.get(key)
    if not row:
        return key, None
    return key, row.get("Chinese") or row.get("English")


def main():
    store = load_l10n()
    os.makedirs(OUT, exist_ok=True)
    lines_path = os.path.join(OUT, "lines.jsonl")
    stats = collections.Counter()
    resolved = 0
    unresolved = 0
    total_nodes = 0
    with open(lines_path, "w", encoding="utf-8") as lines:
        for d in sorted(glob.glob(os.path.join(GRAPHS, "*"))):
            cls = os.path.basename(d)
            dest = os.path.join(OUT, cls)
            os.makedirs(dest, exist_ok=True)
            for f in sorted(glob.glob(os.path.join(d, "*.json"))):
                try:
                    g = json.loads(open(f, encoding="utf-8").read())
                except Exception:
                    stats["bad_json"] += 1
                    continue
                name = os.path.splitext(os.path.basename(f))[0]
                out_nodes = []
                for n in g.get("nodes") or []:
                    total_nodes += 1
                    key, text = node_text(n, store)
                    if key and text:
                        resolved += 1
                    elif key:
                        unresolved += 1
                    t = (n.get("$type") or "").split(".")[-1]
                    sp = n.get("SpeakerTargetSelect") or {}
                    item = {
                        "uid": n.get("_UID"),
                        "type": t,
                        "x": (n.get("_position") or {}).get("x"),
                        "y": (n.get("_position") or {}).get("y"),
                    }
                    if key:
                        item["key"] = key
                        item["text"] = text
                    if sp:
                        item["speaker"] = sp
                    if n.get("OverrideWwiseEventName"):
                        item["audio"] = n.get("OverrideWwiseEventName")
                    if t:
                        stats[t] += 1
                    out_nodes.append(item)
                    if text:
                        lines.write(json.dumps({
                            "graph": name, "class": cls, "uid": n.get("_UID"),
                            "type": t, "speaker": sp.get("id") if sp else None,
                            "key": key, "text": text,
                        }, ensure_ascii=False) + "\n")
                doc = {
                    "graph": name,
                    "class": cls,
                    "connections": g.get("connections") or [],
                    "nodes": out_nodes,
                }
                json.dump(doc, open(os.path.join(dest, name + ".json"), "w", encoding="utf-8"),
                          ensure_ascii=False, indent=1)
    summary = {
        "graphs": sum(1 for _ in glob.glob(os.path.join(OUT, "*", "*.json"))),
        "nodes": total_nodes,
        "text_resolved": resolved,
        "text_missing": unresolved,
        "l10n_keys": len(store),
        "node_types": dict(stats.most_common(20)),
    }
    json.dump(summary, open(os.path.join(OUT, "summary.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print(json.dumps(summary, ensure_ascii=False, indent=1))


if __name__ == "__main__":
    main()
