import json
d = json.load(open(r'D:\Desktop\ExAstris\raw\files\Download\files_list.json', encoding='utf-8'))
fd = d['fileDatas']
ab = [x for x in fd if x['fileName'].lower().endswith('.ab')]
print('total', len(fd), 'ab entries', len(ab))
for x in ab[:5]:
    print(json.dumps(x, ensure_ascii=False))
import collections
top = collections.Counter(x['fileName'].split('/')[0] for x in fd)
print(top.most_common(8))
