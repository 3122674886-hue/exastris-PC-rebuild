r"""Run the texture pipeline on N shards in parallel.

Why: the single-process batch spends most of its wall clock on per-file
import/refresh round trips inside one Unity instance.  Sharding gives Unity one
independent project per CPU core, so the same total work finishes in roughly
1/N of the time.

    python work/texpipe_parallel.py --src tmp/texfull_src --jobs 4 [--limit 200]

Each shard project is a *fresh* copy of a template project that only carries the
editor scripts (no Library, no imported textures), so nothing is re-imported
twice.  Shard inputs are hardlinked when possible, so the split costs no disk.
"""
import argparse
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


def log(msg):
    print('[par] ' + msg, flush=True)


def make_project(dst):
    """Fresh project dir with only the editor scripts and project settings."""
    if os.path.isdir(dst):
        shutil.rmtree(dst, ignore_errors=True)
    os.makedirs(dst, exist_ok=True)
    for rel in KEEP:
        src = os.path.join(TEMPLATE, rel.replace('/', os.sep))
        if not os.path.exists(src):
            continue
        target = os.path.join(dst, rel.replace('/', os.sep))
        if os.path.isdir(src):
            shutil.copytree(src, target)
        else:
            shutil.copy2(src, target)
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
    ap.add_argument('--jobs', type=int, default=4)
    ap.add_argument('--limit', type=int, default=0, help='only the first N files (smoke test)')
    ap.add_argument('--shards', default=os.path.join(ROOT, 'tmp', 'texshards'))
    ap.add_argument('--out', default=os.path.join(ROOT, 'out', 'p5', 'tex', 'run_parallel.json'))
    ap.add_argument('--reuse', action='store_true', help='reuse existing shard dirs and projects')
    a = ap.parse_args()

    files = sorted(f for f in os.listdir(a.src) if f.lower().endswith('.png'))
    if a.limit:
        files = files[:a.limit]
    log('source=%s files=%d jobs=%d' % (a.src, len(files), a.jobs))
    if not files:
        log('nothing to do')
        return

    buckets = [[] for _ in range(a.jobs)]
    for i, f in enumerate(files):
        buckets[i % a.jobs].append(f)

    t0 = time.time()
    procs = []
    reports = []
    for i, bucket in enumerate(buckets):
        sdir = os.path.join(a.shards, 's%d' % i)
        proj = os.path.join(WORKROOT, 'texpipe_shard%d' % i)
        if not a.reuse:
            # a stale shard dir would silently add last run's files to this one
            shutil.rmtree(sdir, ignore_errors=True)
            os.makedirs(sdir, exist_ok=True)
            make_project(proj)
            log('shard %d: %d files -> %s (project %s)' % (i, len(bucket), sdir, proj))
            for f in bucket:
                link_or_copy(os.path.join(a.src, f), os.path.join(sdir, f))
        rep = os.path.join(ROOT, 'tmp', 'cmp', 'texshard%d.json' % i)
        os.makedirs(os.path.dirname(rep), exist_ok=True)
        if os.path.exists(rep):
            os.remove(rep)
        env = dict(os.environ)
        env['EXA_SHARD_SRC'] = sdir
        env['EXA_TEX_OUT'] = rep
        logfile = os.path.join(ROOT, 'tmp', 'cmp', 'texshard%d.log' % i)
        p = subprocess.Popen([UNITY, '-batchmode', '-quit', '-projectPath', proj,
                              '-executeMethod', 'ExAstris.TexPipe.BatchShard.Run',
                              '-logFile', logfile], env=env)
        procs.append((i, p, rep, logfile))
        reports.append(rep)

    ok = True
    for i, p, rep, logfile in procs:
        p.wait()
        size = os.path.getsize(rep) if os.path.exists(rep) else -1
        log('shard %d exit=%s report=%s bytes=%d' % (i, p.returncode, rep, size))
        if p.returncode != 0 or size <= 0:
            ok = False
            if os.path.exists(logfile):
                with open(logfile, 'r', encoding='utf-8', errors='replace') as fh:
                    for line in fh.readlines()[-12:]:
                        log('   %s' % line.rstrip())

    merged = {'jobs': a.jobs, 'files': len(files), 'shards': [], 'ok': 0, 'failed': 0, 'totalMs': 0}
    for rep in reports:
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
    log('ok=%d failed=%d work=%ds wall=%ss per-texture(cpu)=%ss wall=%ss' % (
        merged['ok'], merged['failed'], merged['totalMs'] // 1000, merged['wallSeconds'],
        merged['perTextureSeconds'], merged['wallPerTextureSeconds']))
    if merged['failed']:
        ok = False
    sys.exit(0 if ok else 1)


main()
