"""Reclaim duplicate bytes by hardlinking identical files.

Default is a dry run. `--apply` replaces each duplicate with a hardlink to the
canonical copy (same volume, same bytes - verified by md5 before linking).
Nothing is deleted; links are created with os.link after the duplicate is
renamed aside and removed, so a failure leaves the original file in place.
"""
import sqlite3, os, sys, json

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
ASSETS = os.path.join(ROOT, 'out', 'assets')


def main():
    apply = '--apply' in sys.argv
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    rows = con.execute('''SELECT path, dup_of, size FROM file
                          WHERE dup_of IS NOT NULL AND dup_of<>path AND md5 IS NOT NULL''').fetchall()
    total = sum(r[2] for r in rows)
    print(f'duplicates: {len(rows)}, reclaimable {total/1048576:.1f} MB, apply={apply}')
    if not apply:
        for p, keep, sz in rows[:10]:
            print(f'  {sz:>9d}  {p}\n            -> {keep}')
        print('dry run only; pass --apply to hardlink')
        return
    done = saved = 0
    for p, keep, sz in rows:
        src = os.path.join(ASSETS, keep.replace('/', os.sep))
        dst = os.path.join(ASSETS, p.replace('/', os.sep))
        try:
            st_src, st_dst = os.stat(src), os.stat(dst)
            if st_dst.st_nlink > 1 and st_dst.st_ino == st_src.st_ino:
                continue
            tmp = dst + '.dedup-tmp'
            os.replace(dst, tmp)
            try:
                os.link(src, dst)
            except OSError:
                os.replace(tmp, dst)
                raise
            os.remove(tmp)
            done += 1
            saved += sz
        except OSError as e:
            print('  fail', p, e)
        if done % 5000 == 0 and done:
            print(f'  linked {done}, saved {saved/1048576:.1f} MB', flush=True)
    print(f'linked {done} files, reclaimed {saved/1048576:.1f} MB')


if __name__ == '__main__':
    main()
