import glob, json, os, re

ROOT = r"D:\Desktop\ExAstris"
store = {}
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if os.path.basename(p).startswith("_"):
        continue
    for r in json.load(open(p, encoding="utf-8")):
        k = r.get("key")
        if k:
            store.setdefault(k, r)

sample = [
    "dialogue_c01_VI_Main1003001_001",
    "story_c02_LHA_enterTop_01",
    "dialogue_levelinteractable_explosiveore_firstpickup_01",
]
for s in sample:
    parts = s.split("_")
    core = [p for p in parts if len(p) > 4]
    cands = []
    for k in store:
        kl = k.lower()
        score = sum(1 for c in core if c.lower() in kl)
        if score >= max(1, len(core) - 1):
            cands.append((score, k))
    cands.sort(reverse=True)
    print(s, "->", len(cands))
    for sc, k in cands[:4]:
        print("    ", sc, k, "|", (store[k].get("Chinese") or "")[:24])

# how many store keys look like subtitle keys (lowercase)
low = [k for k in store if k[:1].islower()]
print("lowercase store keys", len(low), low[:5])
