"""Parse Unity's Json.NET object-graph dump (assets/ab/ab.json) into a plain catalog."""
import json, sys, os, re

SRC = r"D:\Desktop\ExAstris\work\apk_meta\ab.json"
OUT = r"D:\Desktop\ExAstris\out\catalog.json"


def unwrap(v):
    if isinstance(v, list):
        return [unwrap(x) for x in v]
    if isinstance(v, dict):
        if "$k" in v and "$v" in v:
            return (unwrap(v["$k"]), unwrap(v["$v"]))
        if "$rcontent" in v:
            return unwrap(v["$rcontent"])
        if len(v) == 1:
            return unwrap(next(iter(v.values())))
        return {k: unwrap(x) for k, x in v.items() if not k.startswith("$")}
    return v


def main():
    raw = open(SRC, "rb").read()
    txt = raw.decode("utf-8", "replace")
    # Json.NET emits bare reference tokens like  "comparer": $iref:3  which are
    # not valid JSON; quote them so the standard parser accepts the document.
    txt = re.sub(r"\$iref:(\d+)", r'"$iref:\1"', txt)
    doc = json.loads(txt)
    print("top-level keys:", list(doc.keys()))
    cat = {}
    for k, v in doc.items():
        if k.startswith("$"):
            print(f"  {k} = {v}")
            continue
        u = unwrap(v)
        kind = type(u).__name__
        size = len(u) if hasattr(u, "__len__") else None
        print(f"  {k}: {kind} len={size}")
        cat[k] = u
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(cat, f, ensure_ascii=False)
    print("wrote", OUT, os.path.getsize(OUT) / 1e6, "MB")
    # quick shape report
    ap = cat.get("assetPathArray") or []
    print("bundles:", len(ap))
    for k, v in cat.items():
        if k == "assetPathArray":
            continue
        if isinstance(v, list) and v and isinstance(v[0], list):
            print(f"  {k}: {len(v)} pairs; sample {v[0]}")
        elif isinstance(v, dict):
            print(f"  {k}: dict {len(v)}; sample {list(v.items())[:2]}")


if __name__ == "__main__":
    main()
