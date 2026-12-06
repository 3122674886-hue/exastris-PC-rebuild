"""Convert LocalizationTable_*.txt (CSV) into JSON tables + a global key index."""
import os, glob, csv, json, collections

ROOT = r"D:\Desktop\ExAstris"
SRC = os.path.join(ROOT, r"out\assets\apk\assets\data\localizationtext")
DEST = os.path.join(ROOT, r"out\gamedata\l10n")


def main():
    os.makedirs(DEST, exist_ok=True)
    files = sorted(glob.glob(os.path.join(SRC, "LocalizationTable_*.txt")))
    index = {}
    stats = {}
    total = 0
    langs = collections.Counter()
    for p in files:
        base = os.path.basename(p)
        name = base[len("LocalizationTable_"):-4]
        with open(p, encoding="utf-8-sig", newline="") as f:
            rows = list(csv.reader(f))
        if not rows:
            continue
        header = rows[0]
        items = []
        for row in rows[1:]:
            if not row or not row[0]:
                continue
            rec = {header[i]: (row[i] if i < len(row) else "") for i in range(len(header))}
            items.append(rec)
        json.dump(items, open(os.path.join(DEST, name + ".json"), "w", encoding="utf-8"),
                  ensure_ascii=False, indent=0)
        stats[name] = len(items)
        total += len(items)
        for rec in items:
            k = rec.get("key", "")
            if k:
                index.setdefault(k, []).append(name)
            for lang in ("Chinese", "English", "Japanese", "Korean", "ChineseTraditional"):
                if rec.get(lang):
                    langs[lang] += 1
    json.dump({"tables": stats, "totalRows": total, "keys": index},
              open(os.path.join(DEST, "_index.json"), "w", encoding="utf-8"), ensure_ascii=False)
    print("tables", len(stats), "rows", total, "unique keys", len(index))
    print("lang coverage", dict(langs))
    top = sorted(stats.items(), key=lambda kv: -kv[1])[:8]
    for k, v in top:
        print("  ", v, k)


if __name__ == "__main__":
    main()
