"""What are the duplicates, and which asset paths are duplicated across sources?"""
import sqlite3, os, collections

DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)

print('== duplicate files by extension (files, batches) ==')
rows = con.execute('''SELECT ext, COUNT(*) n, SUM(size) s FROM file
                      WHERE dup_of IS NOT NULL AND dup_of<>path GROUP BY ext ORDER BY n DESC''').fetchall()
for ext, n, s in rows[:12]:
    print(f'  {ext or "(none)":10s} {n:7d} files {s/1048576:8.2f} MB')

print('\n== duplicate files by source ==')
for src, n in con.execute('''SELECT b.src, COUNT(*) FROM file f JOIN bundle b ON b.path=f.bundle
                             WHERE f.dup_of IS NOT NULL AND f.dup_of<>f.path GROUP BY b.src'''):
    print(f'  {src}: {n}')

print('\n== asset paths present in more than one bundle ==')
q = con.execute('''SELECT asset_path, COUNT(*) c, COUNT(DISTINCT class_name) k FROM asset
                   GROUP BY asset_path HAVING c>1 ORDER BY c DESC''').fetchall()
print('  duplicated asset paths:', len(q))
for ap, c, k in q[:8]:
    print(f'   {c}x {ap}')

print('\n== same asset path, different content (stale copy) ==')
diff = same = 0
for ap, c, k in q:
    md5s = [r[0] for r in con.execute(
        'SELECT f.md5 FROM asset a JOIN file f ON f.path=a.file WHERE a.asset_path=?', (ap,))]
    md5s = [m for m in md5s if m]
    if len(md5s) < 2:
        continue
    if len(set(md5s)) > 1:
        diff += 1
    else:
        same += 1
print(f'  identical content: {same}, different content: {diff}')

print('\n== biggest duplicate groups ==')
for r in con.execute('''SELECT md5, COUNT(*) c, MIN(size) s FROM file WHERE md5 IS NOT NULL
                        GROUP BY md5 HAVING c>1 ORDER BY (c-1)*s DESC LIMIT 8'''):
    print(f'  {r[1]}x {r[2]}B')
