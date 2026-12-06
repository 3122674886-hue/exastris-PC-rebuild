import glob, json, os

p = r"D:\Desktop\ExAstris\out\gamedata\dialogue\StrongDialogueTree\DT_C02_SH_Main2010001_RedhoodStartMission.json"
d = json.load(open(p, encoding="utf-8"))
print("keys", list(d.keys()))
print("connections sample", json.dumps(d["connections"][:3], ensure_ascii=False)[:400])
print("nodes sample", json.dumps(d["nodes"][:2], ensure_ascii=False)[:400])
uid2 = {}
for n in d["nodes"]:
    uid2[n["uid"]] = n
indeg = {}
for c in d["connections"]:
    t = c.get("targetNodeUID")
    indeg[t] = indeg.get(t, 0) + 1
roots = [n for n in d["nodes"] if indeg.get(n["uid"], 0) == 0]
print("roots", [(r["type"], r.get("uid")) for r in roots][:6])
start = [n for n in roots if "Start" in (n["type"] or "")]
print("start-ish", start[:2])
