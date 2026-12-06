r"""Index every extracted asset file as  bundle_rel|pathID -> asset name.

The extracted tree already names files "<ObjectName>_<pathID>.<ext>", so a single walk
gives us the missing link between a PPtr (cab + pathID) and a readable asset name.

    python work/build_pidname.py
"""
import json, os, time

ROOT = r'D:\Desktop\ExAstris'
IDX = os.path.join(ROOT, 'out', 'p2', 'pidname.json')


def main():
    t = time.time()
    idx = {}
    for src in ('hot', 'apk'):
        base = os.path.join(ROOT, 'out', 'assets', src)
        for root, dirs, files in os.walk(base):
            rel = os.path.relpath(root, base).replace(os.sep, '/')
            for f in files:
                if f in ('.done', '.skip'):
                    continue
                stem = f.rsplit('.', 1)[0]
                nm, _, pid = stem.rpartition('_')
                if not pid or not (pid[1:].isdigit() if pid.startswith('-') else pid.isdigit()):
                    continue
                idx.setdefault(rel + '|' + pid, nm)
    json.dump(idx, open(IDX, 'w', encoding='utf-8'))
    print('entries', len(idx), 'in', round(time.time() - t, 1), 's ->', IDX,
          os.path.getsize(IDX), 'bytes')


if __name__ == '__main__':
    main()
