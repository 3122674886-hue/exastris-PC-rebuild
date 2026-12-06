p = r"D:\Desktop\ExAstris\work\apk_meta\ab.json"
d = open(p, "rb").read()
print("size", len(d))
print(d[:600].decode("utf-8", "replace"))
print("=== around first $k ===")
i = d.find(b'"$k"')
print(d[max(0, i - 200):i + 400].decode("utf-8", "replace"))
