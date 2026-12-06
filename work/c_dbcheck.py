import sqlite3, time, os
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
t0 = time.time()
con = sqlite3.connect(DB)
print('integrity:', con.execute('PRAGMA integrity_check').fetchone()[0])
con.execute('PRAGMA wal_checkpoint(TRUNCATE)')
con.close()
con = sqlite3.connect(DB)
con.execute('VACUUM')
con.close()
print('db MB', round(os.path.getsize(DB) / 1048576, 1), 'in', round(time.time() - t0), 's')
