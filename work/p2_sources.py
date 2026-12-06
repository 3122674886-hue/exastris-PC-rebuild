"""Write out/p2/sources.json - where the extracted data came from.

Records the hot-update manifest (version, timestamp, entry count), the APK
identity (size + sha256 of base.apk), and per-source bundle/file totals, so a
later reader can tell which client version produced out/assets/.
"""
import json, os, hashlib, sqlite3, time

ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
APK = os.path.join(ROOT, 'raw', 'base.apk')
MAN = os.path.join(ROOT, 'raw', 'files', 'Download', 'files_list.json')
OUT = os.path.join(ROOT, 'out', 'p2', 'sources.json')


def sha256(path):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        while True:
            b = f.read(8 << 20)
            if not b:
                break
            h.update(b)
    return h.hexdigest()


def main():
    d = json.load(open(MAN, encoding='utf-8'))
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    t0 = time.time()
    apk_sha = sha256(APK) if os.path.exists(APK) else ''
    print('apk sha256', apk_sha[:16], 'in', round(time.time() - t0), 's')
    by_src = {r[0]: {'bundles': r[1], 'bytes': r[2]} for r in con.execute(
        'SELECT src, COUNT(*), SUM(size) FROM bundle GROUP BY src')}
    files_by_src = {r[0]: r[1] for r in con.execute(
        'SELECT b.src, COUNT(*) FROM file f JOIN bundle b ON b.path=f.bundle GROUP BY b.src')}
    doc = {
        'hot_update': {
            'manifest': os.path.relpath(MAN, ROOT).replace(os.sep, '/'),
            'versionId': d.get('versionId'),
            'time': d.get('time'),
            'isFullVersion': d.get('isFullVersion'),
            'platform': d.get('platform'),
            'zipDatas': len(d.get('zipDatas') or []),
            'fileDatas': len(d.get('fileDatas') or []),
            'abEntries': sum(1 for x in d.get('fileDatas') or [] if x['fileName'].lower().endswith('.ab')),
        },
        'apk': {
            'path': 'raw/base.apk',
            'size': os.path.getsize(APK) if os.path.exists(APK) else 0,
            'sha256': apk_sha,
        },
        'bundles': by_src,
        'files_by_source': files_by_src,
        'note': 'md5/size per hot-update bundle come from files_list.json; APK bundles have no '
                'external manifest, so their identity is the APK sha256 + in-zip path.',
    }
    with open(OUT, 'w', encoding='utf-8') as f:
        json.dump(doc, f, ensure_ascii=False, indent=1)
    print('wrote', OUT)


if __name__ == '__main__':
    main()
