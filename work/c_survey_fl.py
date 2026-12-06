import json
d = json.load(open(r'D:\Desktop\ExAstris\raw\files\Download\files_list.json', encoding='utf-8'))
print(list(d.keys()))
for k, v in d.items():
    if isinstance(v, list):
        print(k, 'list', len(v))
        for x in v[:2]:
            print('  ', json.dumps(x, ensure_ascii=False)[:400])
    elif isinstance(v, dict):
        print(k, 'dict', len(v), list(v)[:3])
    else:
        print(k, type(v).__name__, str(v)[:120])
