"""Shard runner with wave concurrency + memory telemetry.

texpipe_parallel.py launches all shards at once; on this 16 GB box that ended in
8 x abort (exit -1) right after the batched Refresh.  This runner does the same
work but only keeps `--wave` Unity instances alive at a time and records the
peak working set of each shard, so the memory ceiling is visible.

  python work/tex_wave.py --jobs 8 --wave 2 --out out/p5/tex/run_full_v2.json

Same report format as texpipe_parallel.py, plus "waves" and "peakMb".
"""
import argparse
import ctypes
import ctypes.wintypes as wt
import json
import os
import shutil
import subprocess
import sys
import time

ROOT = r'D:\Desktop\ExAstris'
UNITY = r'D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe'
WORKROOT = r'D:\tools\test'
TEMPLATE = os.path.join(WORKROOT, 'texpipe_run')
KEEP = ['Assets/Editor', 'ProjectSettings', 'Packages']

PROCESS_QUERY_INFORMATION = 0x0400
PROCESS_VM_READ = 0x0010


class PROCESS_MEMORY_COUNTERS_EX(ctypes.Structure):
    _fields_ = [('cb', wt.DWORD), ('PageFaultCount', wt.DWORD),
                ('PeakWorkingSetSize', ctypes.c_size_t),
                ('WorkingSetSize', ctypes.c_size_t),
                ('QuotaPeakPagedPoolUsage', ctypes.c_size_t),
                ('QuotaPagedPoolUsage', ctypes.c_size_t),
                ('QuotaPeakNonPagedPoolUsage', ctypes.c_size_t),
                ('QuotaNonPagedPoolUsage', ctypes.c_size_t),
                ('PagefileUsage', ctypes.c_size_t),
                ('PeakPagefileUsage', ctypes.c_size_t),
                ('PrivateUsage', ctypes.c_size_t)]


def rss_mb(pid):
    h = ctypes.windll.kernel32.OpenProcess(PROCESS_QUERY_INFORMATION | PROCESS_VM_READ, False, pid)
    if not h:
        return 0
    try:
        c = PROCESS_MEMORY_COUNTERS_EX()
        c.cb = ctypes.sizeof(c)
        if ctypes.windll.psapi.GetProcessMemoryInfo(h, ctypes.byref(c), c.cb):
            return int(c.WorkingSetSize / 1048576)
        return 0
    finally:
        ctypes.windll.kernel32.CloseHandle(h)


def free_mb():
    class MEMSTAT(ctypes.Structure):
        _fields_ = [('dwLength', wt.DWORD), ('dwMemoryLoad', wt.DWORD),
                    ('ullTotalPhys', ctypes.c_ulonglong), ('ullAvailPhys', ctypes.c_ulonglong),
                    ('ullTotalPageFile', ctypes.c_ulonglong), ('ullAvailPageFile', ctypes.c_ulonglong),
                    ('ullTotalVirtual', ctypes.c_ulonglong), ('ullAvailVirtual', ctypes.c_ulonglong),
                    ('ullAvailExtendedVirtual', ctypes.c_ulonglong)]
    m = MEMSTAT()
    m.dwLength = ctypes.sizeof(m)
    ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m))
    return int(m.ullAvailPhys / 1048576)


def log(msg):
    print('[wave] ' + msg, flush=True)


def make_project(dst):
    if os.path.isdir(dst):
        shutil.rmtree(dst, ignore_errors=True)
    os.makedirs(dst, exist_ok=True)
    for rel in KEEP:
        src = os.path.join(TEMPLATE, rel.replace('/', os.sep))
        if not os.path.exists(src):
            continue
        tgt = os.path.join(dst, rel.replace('/', os.sep))
        if os.path.isdir(src):
            shutil.copytree(src, tgt)
        else:
            shutil.copy2(src, tgt)
    os.makedirs(os.path.join(dst, 'Assets', 'TexpipeRun'), exist_ok=True)


def link_or_copy(src, dst):
    if os.path.exists(dst):
        return
    try:
        os.link(src, dst)
    except Exception:
        shutil.copy2(src, dst)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--src', default=os.path.join(ROOT, 'tmp', 'texfull_src'))
    ap.add_argument('--jobs', type=int, default=8)
    ap.add_argument('--wave', type=int, default=2)
    ap.add_argument('--shards', default=os.path.join(ROOT, 'tmp', 'texshards'))
    ap.add_argument('--out', default=os.path.join(ROOT, 'out', 'p5', 'tex', 'run_full_v2.json'))
    ap.add_argument('--reuse', action='store_true')
    ap.add_argument('--only', default='', help='comma list of shard indices to run (debug)')
    a = ap.parse_args()

    files = sorted(f for f in os.listdir(a.src) if f.lower().endswith('.png'))
    log('source=%s files=%d jobs=%d wave=%d' % (a.src, len(files), a.jobs, a.wave))
    if not files:
        return 2

    buckets = [[] for _ in range(a.jobs)]
    for i, f in enumerate(files):
        buckets[i % a.jobs].append(f)
    only = set(int(x) for x in a.only.split(',') if x.strip()) if a.only else None

    t0 = time.time()
    todo = []
    for i, bucket in enumerate(buckets):
        if only is not None and i not in only:
            continue
        sdir = os.path.join(a.shards, 's%d' % i)
        proj = os.path.join(WORKROOT, 'texpipe_shard%d' % i)
        rep = os.path.join(ROOT, 'tmp', 'cmp', 'texshard%d.json' % i)
        if not a.reuse:
            shutil.rmtree(sdir, ignore_errors=True)
            os.makedirs(sdir, exist_ok=True)
            make_project(proj)
            for f in bucket:
                link_or_copy(os.path.join(a.src, f), os.path.join(sdir, f))
            log('shard %d: %d files staged' % (i, len(bucket)))
        if os.path.exists(rep):
            os.remove(rep)
        todo.append({'i': i, 'bucket': bucket, 'sdir': sdir, 'proj': proj,
                     'rep': rep, 'log': os.path.join(ROOT, 'tmp', 'cmp', 'texshard%d.log' % i)})
    log('staging done in %.0fs' % (time.time() - t0))

    results = []
    wave_no = 0
    cursor = 0
    while cursor < len(todo):
        # a shard peaks at ~1.8 GB; never start a wave that would eat the box
        avail = free_mb()
        budget = max(1, int((avail - 1500) / 1900))
        size = min(a.wave, len(todo) - cursor, budget)
        wave = todo[cursor:cursor + size]
        cursor += size
        wave_no += 1
        log('--- wave %d: shards %s (free=%dMB budget=%d) ---' % (
            wave_no, [w['i'] for w in wave], avail, budget))
        running = []
        for w in wave:
            env = dict(os.environ)
            env['EXA_SHARD_SRC'] = w['sdir']
            env['EXA_TEX_OUT'] = w['rep']
            p = subprocess.Popen([UNITY, '-batchmode', '-quit', '-projectPath', w['proj'],
                                  '-executeMethod', 'ExAstris.TexPipe.BatchShard.Run',
                                  '-logFile', w['log']], env=env)
            running.append((w, p, 0))
        t_wave = time.time()
        while running:
            alive = []
            for w, p, peak in running:
                if p.poll() is None:
                    peak = max(peak, rss_mb(p.pid))
                    alive.append((w, p, peak))
                else:
                    size = os.path.getsize(w['rep']) if os.path.exists(w['rep']) else -1
                    log('shard %d exit=%s report=%s bytes=%d peakRSS=%dMB (%.0fs)' % (
                        w['i'], p.returncode, w['rep'], size, peak, time.time() - t_wave))
                    if p.returncode != 0 or size <= 0:
                        tail = []
                        if os.path.exists(w['log']):
                            with open(w['log'], 'r', encoding='utf-8', errors='replace') as fh:
                                tail = [l.rstrip() for l in fh.readlines()[-8:]]
                        for l in tail:
                            log('    %s' % l[:180])
                    results.append({'i': w['i'], 'exit': p.returncode, 'bytes': size, 'peak': peak})
            running = alive
            if running:
                time.sleep(5)
        log('wave %d wall %.0fs' % (wave_no, time.time() - t_wave))

    merged = {'jobs': a.jobs, 'wave': a.wave, 'files': len(files),
              'shards': [], 'ok': 0, 'failed': 0, 'totalMs': 0,
              'runs': results}
    # merge every shard report on disk, including ones done by an earlier
    # invocation (so a resumed run still sums the whole corpus)
    rep_dirs = [os.path.join(ROOT, 'tmp', 'cmp', 'texshard%d.json' % i) for i in range(a.jobs)]
    for rep in rep_dirs:
        if not os.path.exists(rep):
            continue
        d = json.load(open(rep, encoding='utf-8'))
        merged['shards'].append({'shard': d.get('shard'), 'ok': d.get('ok'), 'failed': d.get('failed'),
                                 'totalMs': d.get('totalMs'), 'copyMs': d.get('copyMs'),
                                 'importMs': d.get('importMs'), 'settingsMs': d.get('settingsMs')})
        merged['ok'] += d.get('ok') or 0
        merged['failed'] += d.get('failed') or 0
        merged['totalMs'] += d.get('totalMs') or 0
    merged['wallSeconds'] = round(time.time() - t0, 1)
    merged['perTextureSeconds'] = round(merged['totalMs'] / 1000.0 / max(1, merged['ok']), 3)
    merged['wallPerTextureSeconds'] = round(merged['wallSeconds'] / max(1, merged['ok']), 3)
    os.makedirs(os.path.dirname(a.out), exist_ok=True)
    json.dump(merged, open(a.out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    log('merged -> %s' % a.out)
    log('ok=%d failed=%d work=%ds wall=%ss cpu-per-texture=%ss' % (
        merged['ok'], merged['failed'], merged['totalMs'] // 1000, merged['wallSeconds'],
        merged['perTextureSeconds']))
    return 0 if merged['failed'] == 0 and merged['ok'] > 0 else 1


if __name__ == '__main__':
    sys.exit(main())
