"""Asset paths that appear in several bundles (and sometimes with different bytes).

When the same Unity asset path is shipped both in the APK and in the hot-update
bundle (or in several bundles), a rebuilt Unity project must pick one copy.
Default rule: hot-update wins over APK, because the client loads the hot copy -
everything in raw/files/Download/ab overrides the same path inside base.apk.

Output: out/p2/conflicts.json - one record per ambiguous asset path.
"""
import sqlite3, json, os, collections

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
OUT = os.path.join(ROOT, 'out', 'p2', 'conflicts.json')


def main():
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    con.row_factory = sqlite3.Row
    paths = [r[0] for r in con.execute(
        'SELECT asset_path FROM asset GROUP BY asset_path HAVING COUNT(*)>1')]
    recs = []
    n_same = n_diff = 0
    for ap in paths:
        copies = []
        for r in con.execute('''SELECT a.bundle, a.path_id, a.class_name, a.file,
                                       b.src, b.md5 AS bundle_md5, f.md5, f.size
                                FROM asset a
                                JOIN bundle b ON b.path = a.bundle
                                LEFT JOIN file f ON f.path = a.file
                                WHERE a.asset_path = ?''', (ap,)):
            copies.append({'bundle': r['bundle'], 'src': r['src'], 'path_id': r['path_id'],
                           'class': r['class_name'], 'file': r['file'],
                           'md5': r['md5'] or '', 'size': r['size'] or 0})
        md5s = {c['md5'] for c in copies if c['md5']}
        if len(copies) < 2 or len(md5s) < 2:
            n_same += 1
            continue
        # hot-update copy wins; otherwise keep the first by path order
        copies_sorted = sorted(copies, key=lambda c: (c['src'] != 'hot', c['bundle']))
        winner = copies_sorted[0]
        for c in copies:
            c['stale'] = (c['file'] != winner['file'])
        recs.append({'asset_path': ap, 'class': winner['class'], 'winner': winner, 'copies': copies})
        n_diff += 1
    doc = {
        'rule': 'hot-update (raw/files/Download/ab) overrides APK for the same asset path; '
                'within the same source the lexicographically first bundle wins',
        'ambiguous_paths': len(paths),
        'identical_copies': n_same,
        'conflicting_content': n_diff,
        'conflicts': recs,
    }
    with open(OUT, 'w', encoding='utf-8') as f:
        json.dump(doc, f, ensure_ascii=False, indent=1)
    print(f'wrote {OUT}: {len(paths)} ambiguous paths, {n_diff} with differing bytes, {n_same} identical')
    by_class = collections.Counter(r['class'] for r in recs)
    print('by class:', by_class.most_common(8))
    for r in recs[:5]:
        print(' ', r['asset_path'])
        for c in r['copies']:
            print(f"    {c['src']:4s} {c['size']:>9d} {c['md5'][:12]} {c['bundle']}")


if __name__ == '__main__':
    main()
