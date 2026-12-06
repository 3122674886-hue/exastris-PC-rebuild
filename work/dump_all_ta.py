import sys, os, glob, json, hashlib, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, r"out\gamedata\textassets")
os.makedirs(OUT, exist_ok=True)
bundles = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\**\*.ab", recursive=True)) + sorted(glob.glob(ROOT + r"\raw\apk_ab\**\*.ab", recursive=True))
seen = set()
kinds = collections.Counter()
saved = 0
meta = []
for p in bundles:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    rel = os.path.relpath(p, ROOT)
    for o in env.objects:
        if o.type.name != "TextAsset":
            continue
        try:
            d = o.read()
        except Exception:
            continue
        name = getattr(d, "m_Name", "") or ("ta_%d" % o.path_id)
        s = d.m_Script
        data = s.encode("utf-8", "surrogateescape") if isinstance(s, str) else bytes(s)
        h = hashlib.sha1(data).hexdigest()
        if h in seen:
            continue
        seen.add(h)
        ext = ".json" if data[:1] in (b"{", b"[") else (".txt" if all(32 <= c < 127 or c in (9, 10, 13) for c in data[:200]) else ".bin")
        kinds[ext] += 1
        safe = "".join(ch if ch.isalnum() or ch in "._-" else "_" for ch in name)[:80]
        fn = os.path.join(OUT, safe + "_" + h[:8] + ext)
        open(fn, "wb").write(data)
        saved += 1
        meta.append({"bundle": rel, "name": name, "size": len(data), "file": os.path.basename(fn)})
json.dump(meta, open(os.path.join(OUT, "_index.json"), "w", encoding="utf-8"), ensure_ascii=False)
print("bundles", len(bundles), "saved", saved, dict(kinds))
