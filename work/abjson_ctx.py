p = r"D:\Desktop\ExAstris\work\apk_meta\ab.json"
d = open(p, "rb").read()
i = 6514203
print(d[i - 300:i + 300].decode("utf-8", "replace"))
