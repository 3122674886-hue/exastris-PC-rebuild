import json, sys
p = r'D:\Desktop\ExAstris\out\catalog.json'
d = json.load(open(p, encoding='utf-8'))
print('python', sys.version.split()[0])
print('keys', list(d.keys()))
for k, v in d.items():
    if isinstance(v, list):
        print(k, 'list', len(v), 'sample:', json.dumps(v[0], ensure_ascii=False)[:400] if v else None)
    elif isinstance(v, dict):
        it = list(v.items())[:2]
        print(k, 'dict', len(v), 'sample:', json.dumps(it, ensure_ascii=False)[:500])
    else:
        print(k, type(v).__name__, str(v)[:200])
