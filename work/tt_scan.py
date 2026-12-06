"""Pass over every bundle that ships MonoScripts: dump script identities and
link each MonoBehaviour instance to the script it uses.

Output: out/p2/tt/scan_<shard>.jsonl, one record per bundle:
  {"b": bundle, "s": [[pid, cls, ns, asm, name], ...],
   "m": [[mb_pid, size, script_fileid, script_pid], ...]}

Run:  python work/tt_scan.py 6
"""
import sys, os, json, time, sqlite3
from concurrent.futures import ProcessPoolExecutor

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
OUTDIR = os.path.join(ROOT, 'out', 'p2', 'tt')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')

import struct

_env = None


def _init():
    global _env
    if _env is None:
        import exa_ab
        exa_ab.install()
        import UnityPy
        _env = UnityPy


def rd_str(d, p):
    n = struct.unpack_from('<i', d, p)[0]
    if n < 0 or n > 4096 or p + 4 + n > len(d):
        raise ValueError('bad len')
    raw = d[p + 4:p + 4 + n]
    try:
        s = raw.decode('utf-8')
    except UnicodeDecodeError:
        s = raw.decode('latin-1')
    p += 4 + n
    return s, (p + 3) & ~3


def parse_script(d):
    name, p = rd_str(d, 0)
    p += 4          # m_ExecutionOrder
    p += 16         # hash
    cls, p = rd_str(d, p)
    ns, p = rd_str(d, p)
    asm, p = rd_str(d, p)
    return [cls, ns, asm, name]


def scan_one(job):
    src, rel, path = job
    t0 = time.time()
    try:
        env = _env.load(path)
    except Exception as e:
        return {'b': rel, 'err': f'{type(e).__name__}: {e}'}
    scripts, mbs = [], []
    for o in env.objects:
        cid = o.class_id
        if cid == 115:
            try:
                d = o.get_raw_data()
                s = parse_script(d)
            except Exception:
                continue
            scripts.append([o.path_id] + s)
        elif cid == 114:
            try:
                d = o.get_raw_data()
            except Exception:
                continue
            if len(d) < 28:
                continue
            fid, spid = struct.unpack_from('<iq', d, 16)
            mbs.append([o.path_id, len(d), fid, spid])
    return {'b': rel, 'src': src, 's': scripts, 'm': mbs, 'ms': int((time.time() - t0) * 1000)}


def main():
    nproc = int(sys.argv[1]) if len(sys.argv) > 1 else 6
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    want = {r[0] for r in con.execute(
        "SELECT DISTINCT bundle FROM object WHERE class_name IN ('MonoScript','MonoBehaviour')")}
    jobs = []
    for src, base in (('hot', HOT), ('apk', APK)):
        for dp, dn, fn in os.walk(base):
            for f in fn:
                if f.endswith('.ab'):
                    p = os.path.join(dp, f)
                    rel = os.path.relpath(p, base).replace(os.sep, '/')
                    if rel in want:
                        jobs.append((src, rel, p))
    print('bundles to scan', len(jobs))
    os.makedirs(OUTDIR, exist_ok=True)
    shard = nproc
    t0 = time.time()
    chunk = (len(jobs) + shard - 1) // shard
    fhs = [open(os.path.join(OUTDIR, f'scan_{i}.jsonl'), 'w', encoding='utf-8') for i in range(shard)]
    counts = [0] * shard
    with ProcessPoolExecutor(max_workers=nproc, initializer=_init) as ex:
        idx = {}
        for k, j in enumerate(jobs):
            idx[k] = k % shard
        for k, rec in enumerate(ex.map(scan_one, jobs, chunksize=8)):
            i = idx[k]
            fhs[i].write(json.dumps(rec, ensure_ascii=False) + '\n')
            counts[i] += 1
            if (k + 1) % 500 == 0:
                print(f'  {k+1}/{len(jobs)} in {time.time()-t0:.0f}s', flush=True)
    for f in fhs:
        f.close()
    print('done in', round(time.time() - t0), 's')


if __name__ == '__main__':
    main()
