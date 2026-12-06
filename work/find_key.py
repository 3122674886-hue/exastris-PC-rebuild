import glob, json, os
ROOT = r"D:\Desktop\ExAstris"
key = "CT_C00_TA_EmergencyBroadcast_002"
hits = []
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\textassets\**\*.*"), recursive=True):
    try:
        b = open(p, "rb").read()
    except Exception:
        continue
    if key.encode() in b:
        hits.append(p)
print("textassets hits", len(hits), hits[:3])
# also scan l10n sources
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if key.encode() in open(p, "rb").read():
        print("l10n hit", p)
print("done")
