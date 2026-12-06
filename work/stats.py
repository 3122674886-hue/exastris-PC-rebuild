import json, glob, os, collections, re

logs = glob.glob(r"D:\Desktop\ExAstris\out\logs\shard_full_*.jsonl")
bundles = 0
files = 0
raws = 0
errs = collections.Counter()
types = collections.Counter()
bad_bundles = 0
for lp in logs:
    for line in open(lp, encoding="utf-8"):
        st = json.loads(line)
        bundles += 1
        files += st["files"]
        raws += st.get("raw", 0)
        for k, v in st["types"].items():
            types[k] += v
        for e in st["errors"]:
            m = re.sub(r"#-?\d+", "#N", e)
            m = re.sub(r"\d+", "N", m)
            errs[m[:100]] += 1
        if st["files"] == 0:
            bad_bundles += 1

print(f"bundles={bundles} files={files} raw_dumps={raws} bundles_with_no_output={bad_bundles}")
print(f"total errors={sum(errs.values())}")
print("\ntypes:")
for k, v in types.most_common(40):
    print(f"  {v:8d} {k}")
print("\ntop errors:")
for k, v in errs.most_common(15):
    print(f"  {v:7d} {k}")
