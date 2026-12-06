"""Decode a sample of real bundles and measure how many MonoBehaviour payloads
are consumed byte-exactly by the fitted TypeTree.

This is the honest quality gate for M3: the fit only proved that a layout
explains the sampled bytes; here every payload of every sampled bundle is
decoded and the leftover bytes are counted.

    python work/tt_decode_all.py [bundles=120]
"""
import json, os, sqlite3, sys, traceback
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
from tt_decode import TT, decode_object

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')


def main():
    want = int(sys.argv[1]) if len(sys.argv) > 1 else 120
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    bundles = [b for (b,) in con.execute(
        "select distinct bundle from mb where cls is not null")]
    stride = max(1, len(bundles) // want)
    picked = bundles[::stride][:want]
    stat = {'objects': 0, 'exact': 0, 'trailing': 0, 'fail': 0, 'not_fitted': 0}
    per_class = {}
    for b in picked:
        path = None
        for base in (HOT, APK):
            p = os.path.join(base, b)
            if os.path.exists(p):
                path = p
                break
        if path is None:
            continue
        cls_of = {(bb, pid): ((ns + '.' + cls).lstrip('.') if ns else cls)
                  for bb, pid, cls, ns in con.execute(
                      'select bundle, path_id, cls, ns from mb where bundle=? and cls is not null', (b,))}
        try:
            env = UnityPy.load(path)
        except Exception:
            print('load fail', b)
            continue
        for o in env.objects:
            if o.class_id != 114:
                continue
            key = cls_of.get((b, o.path_id))
            if not key:
                continue
            stat['objects'] += 1
            if key not in TT:
                stat['not_fitted'] += 1
                continue
            c = per_class.setdefault(key, {'objects': 0, 'exact': 0})
            c['objects'] += 1
            try:
                d = o.get_raw_data()
                val = decode_object(d, TT[key]['fields'])
                if '_trailing' in val:
                    stat['trailing'] += 1
                else:
                    stat['exact'] += 1
                    c['exact'] += 1
            except Exception:
                stat['fail'] += 1
    print(json.dumps(stat, indent=1))
    tot = stat['objects'] or 1
    print(f"exact {100*stat['exact']/tot:.1f}%  trailing {100*stat['trailing']/tot:.1f}%  "
          f"fail {100*stat['fail']/tot:.1f}%  not fitted {100*stat['not_fitted']/tot:.1f}%")
    worst = sorted(per_class.items(), key=lambda kv: kv[1]['objects'] - kv[1]['exact'],
                   reverse=True)[:10]
    print('worst classes:', [(k, v['objects'], v['exact']) for k, v in worst])


if __name__ == '__main__':
    main()
