import sqlite3
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
q = lambda s, *a: con.execute(s, a).fetchone()[0]
print('bundles with MonoScript objects:', q("SELECT COUNT(DISTINCT bundle) FROM object WHERE class_name='MonoScript'"))
print('bundles with MonoBehaviour objects:', q("SELECT COUNT(DISTINCT bundle) FROM object WHERE class_name='MonoBehaviour'"))
print('bundles with both:', q("""SELECT COUNT(*) FROM (SELECT bundle FROM object WHERE class_name='MonoScript'
                                INTERSECT SELECT bundle FROM object WHERE class_name='MonoBehaviour')"""))
print('\ntop bundles by MonoBehaviour count:')
for r in con.execute("""SELECT bundle, COUNT(*) c FROM object WHERE class_name='MonoBehaviour'
                        GROUP BY bundle ORDER BY c DESC LIMIT 5"""):
    print('  ', r)
print('\nsize distribution of MonoBehaviour objects:')
for r in con.execute("""SELECT CASE WHEN byte_size<64 THEN '<64' WHEN byte_size<256 THEN '64-255'
                        WHEN byte_size<1024 THEN '256-1023' WHEN byte_size<4096 THEN '1K-4K'
                        ELSE '4K+' END bucket, COUNT(*) FROM object WHERE class_name='MonoBehaviour'
                        GROUP BY 1 ORDER BY 2 DESC"""):
    print('  ', r)
