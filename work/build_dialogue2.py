"""Rebuild dialogue dataset with ordered flow (BFS over $ref connections)."""
import glob, json, os, collections

ROOT = r"D:\Desktop\ExAstris"
GRAPHS = os.path.join(ROOT, r"out\gamedata\graphs")
L10N = os.path.join(ROOT, r"out\gamedata\l10n")
OUT = os.path.join(ROOT, r"out\gamedata\dialogue")


def load_l10n():
    store = {}
    for p in glob.glob(os.path.join(L10N, "*.json")):
        if os.path.basename(p).startswith("_"):
            continue
        try:
            rows = json.load(open(p, encoding="utf-8"))
        except Exception:
            continue
        if isinstance(rows, list):
            for row in rows:
                k = row.get("key")
                if k and k not in store:
                    store[k] = row
    return store


def ref_index(v):
    if isinstance(v, dict):
        r = v.get("$ref")
        if r is not None:
            try:
                return int(r)
            except Exception:
                return None
    return None


def node_text(node, store):
    key = node.get("key")
    if not isinstance(key, str) or not key:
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
    return key, (row.get("Chinese") if row else None)


def main():
    store = load_l10n()
    os.makedirs(OUT, exist_ok=True)
    stats = collections.Counter()
    resolved = missing_txt = total_nodes = 0

    for d in sorted(glob.glob(os.path.join(GRAPHS, "*"))):
        cls = os.path.basename(d)
        if not os.path.isdir(d):
            continue
        dest = os.path.join(OUT, cls)
        os.makedirs(dest, exist_ok=True)
        for f in sorted(glob.glob(os.path.join(d, "*.json"))):
            name = os.path.splitext(os.path.basename(f))[0]
            try:
                g = json.loads(open(f, encoding="utf-8").read())
            except Exception:
                stats["bad_json"] += 1
                continue
            nodes = []
            for i, n in enumerate(g.get("nodes") or []):
                total_nodes += 1
                key, text = node_text(n, store)
                if key and text:
                    resolved += 1
                elif key:
                    missing_txt += 1
                t = (n.get("$type") or n.get("type") or "").split(".")[-1]
                sp = n.get("SpeakerTargetSelect") or {}
                item = {"i": i, "type": t, "x": (n.get("_position") or n.get("position") or {}).get("x"),
                        "y": (n.get("_position") or n.get("position") or {}).get("y")}
                if key:
                    item["key"] = key
                if text:
                    item["text"] = text
                if sp:
                    item["sp"] = sp.get("id")
                if n.get("OverrideWwiseEventName"):
                    item["audio"] = n.get("OverrideWwiseEventName")
                nodes.append(item)

            edges = []
            for c in g.get("connections") or []:
                s = ref_index(c.get("_sourceNode"))
                tgt = ref_index(c.get("_targetNode"))
                if s is None or tgt is None:
                    continue
                edges.append([s, tgt])

            adj = collections.defaultdict(list)
            indeg = [0] * len(nodes)
            for s, t in edges:
                adj[s].append(t)
                if 0 <= t < len(indeg):
                    indeg[t] += 1

            level = {}
            q = collections.deque([i for i in range(len(nodes)) if indeg[i] == 0])
            for i in q:
                level[i] = 0
            while q:
                u = q.popleft()
                for v in adj[u]:
                    if v in level:
                        continue
                    level[v] = level[u] + 1
                    q.append(v)
            for i in range(len(nodes)):
                level.setdefault(i, 10 ** 6 + i)

            order = sorted(range(len(nodes)), key=lambda i: (level[i], i))
            branches = {}
            for i in range(len(nodes)):
                outs = adj.get(i) or []
                if len(outs) > 1:
                    branches[i] = len(outs)

            flow = [{"i": i, "lvl": level[i]} for i in order]
            doc = {"graph": name, "class": cls, "nodes": nodes, "edges": edges,
                   "flow": flow, "branches": {str(k): v for k, v in branches.items()},
                   "lineOrder": [i for i in order if nodes[i].get("text")]}
            json.dump(doc, open(os.path.join(dest, name + ".json"), "w", encoding="utf-8"),
                      ensure_ascii=False, separators=(",", ":"))
            stats[cls] += 1

    summary = {"graphs": sum(stats.values()), "nodes": total_nodes,
               "text_resolved": resolved, "text_missing": missing_txt, "by_class": dict(stats)}
    json.dump(summary, open(os.path.join(OUT, "summary.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print(json.dumps(summary, ensure_ascii=False))


if __name__ == "__main__":
    main()
