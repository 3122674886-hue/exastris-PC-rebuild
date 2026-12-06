import glob, json, os, random
ROOT = r"D:\Desktop\ExAstris"
def grab(cls, limit):
    lines = []
    for f in glob.glob(os.path.join(ROOT, "out", "gamedata", "dialogue", cls, "*.json")):
        try: d = json.load(open(f, encoding="utf-8"))
        except Exception: continue
        for n in d.get("nodes") or []:
            if n.get("text"):
                lines.append({"who": ("#%s" % n["sp"]) if n.get("sp") else "旁白", "text": n["text"]})
    random.seed(11); random.shuffle(lines)
    return lines[:limit]
a = grab("BattleChatterDialogueTree", 60)
b = grab("ChatterDialogueTree", 60)
out = a + b
json.dump(out, open(os.path.join(ROOT, "demo", "data", "battle_lines.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=0)
print("lines", len(out))
