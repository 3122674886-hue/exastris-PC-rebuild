import json

p = r"D:\Desktop\ExAstris\out\gamedata\l10n\_index.json"
idx = json.load(open(p, encoding="utf-8"))
tables = idx["tables"]
print("tables type:", type(tables).__name__)
if isinstance(tables, dict):
    k0 = list(tables)[0]
    print("first table key:", k0, "->", str(tables[k0])[:200])
keys = idx["keys"]
print("keys type:", type(keys).__name__, "count", len(keys))
k = "CT_C01_VI_Main1013004_BounceBackByBlack_001"
print("lookup:", str(keys.get(k))[:200])
sample = list(keys.items())[:3]
print("sample:", sample)
