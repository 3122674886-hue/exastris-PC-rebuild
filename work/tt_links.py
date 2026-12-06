"""Resolve MonoBehaviour -> MonoScript references that point into another bundle.

A MonoBehaviour keeps a PPtr to its MonoScript; when the script lives in another
asset bundle the pointer is (fileIndex, pathID) and fileIndex indexes the
SerializedFile's externals table.  Those externals are `archive:/CAB-x/CAB-x`,
so the CAB -> bundle map from the P2 index lets us find the target bundle and
then the MonoScript row already parsed there.

Fills mb.cls / mb.ns / mb.asm for the rows that tt_build left NULL.
Run:  python work/tt_links.py
"""
import os, sys, sqlite3, struct, collections
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')


def bundle_path(rel):
    for base in (HOT, APK):
        p = os.path.join(base, rel)
        if os.path.exists(p):
            return p
    return None


def main():
    con = sqlite3.connect(DB)
    con.execute('PRAGMA journal_mode=WAL')
    rows = con.execute("""SELECT bundle, count(*) FROM mb
                          WHERE cls IS NULL GROUP BY bundle
                          ORDER BY 2 DESC""").fetchall()
    print('bundles needing links:', len(rows), 'rows:', sum(n for _, n in rows))
    cab2bundle = dict(con.execute('SELECT cab, bundle FROM cab'))
    print('cab index size', len(cab2bundle))

    pending = []
    for rel, n in rows:
        p = bundle_path(rel)
        if not p:
            continue
        try:
            env = UnityPy.load(p)
        except Exception as e:
            print('  load fail', rel, e)
            continue
        for o in env.objects:
            if o.class_id != 114:
                continue
            try:
                d = o.get_raw_data()
            except Exception:
                continue
            if len(d) < 32:
                continue
            sfile, = struct.unpack_from('<i', d, 16)
            spid, = struct.unpack_from('<q', d, 20)
            if sfile <= 0:
                continue
            exts = getattr(o.assets_file, 'externals', None) or []
            if sfile - 1 >= len(exts):
                continue
            cab = os.path.basename(str(exts[sfile - 1].path).replace('\\', '/'))
            pending.append((rel, o.path_id, cab, spid))

    print('external refs found:', len(pending))
    hit = 0
    upd = []
    for rel, pid, cab, spid in pending:
        tb = cab2bundle.get(cab)
        if not tb:
            continue
        r = con.execute('SELECT cls, ns, asm FROM script WHERE bundle=? AND path_id=?',
                        (tb, spid)).fetchone()
        if r:
            upd.append((r[0], r[1], r[2], rel, pid))
            hit += 1
    con.executemany('UPDATE mb SET cls=?, ns=?, asm=? WHERE bundle=? AND path_id=?', upd)
    con.commit()
    print('resolved', hit, 'updated', len(upd))
    left = con.execute('SELECT count(*) FROM mb WHERE cls IS NULL').fetchone()[0]
    print('mb rows still unlabelled:', left)


if __name__ == '__main__':
    main()
