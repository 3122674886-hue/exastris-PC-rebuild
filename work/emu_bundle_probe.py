r"""Poll the running game for its loaded AssetBundle files.

Unity keeps a file handle open for every bundle it has loaded, so `ls -l /proc/<pid>/fd`
on a rooted device is a live view of which resources the current scene needs.  Walk
around in the game while this runs; every new bundle that shows up is a resource the
rebuilt scene is missing (or already has, which is just as useful to know).

    python work/emu_bundle_probe.py [--seconds 600] [--interval 2]

Writes tmp/emu/bundles_<stamp>.tsv (one row per observation) and prints the union at the
end.  Read-only: it never writes to the device.
"""
import argparse
import datetime
import os
import subprocess
import sys
import time

ADB = r'D:\MuMuPlayer\nx_main\MuMuManager.exe'
ADB_EXE = r'D:\MuMuPlayer\nx_main\adb.exe'
SERIAL = '127.0.0.1:16384'
PKG = 'com.hypergryph.exastris'
OUT_DIR = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'tmp', 'emu')


def sh(cmd, timeout=25):
    try:
        r = subprocess.run([ADB_EXE, '-s', SERIAL, 'shell', cmd],
                           capture_output=True, text=True, timeout=timeout)
        return r.stdout.replace('\r', '')
    except Exception:
        return ''


def pid():
    out = sh('pidof ' + PKG).strip()
    return out.split()[0] if out else ''


def bundles(p):
    out = sh('ls -l /proc/%s/fd 2>/dev/null' % p)
    names = set()
    for line in out.splitlines():
        i = line.find('-> ')
        if i < 0:
            continue
        target = line[i + 3:].strip()
        base = target.rsplit('/', 1)[-1]
        if '.ab' in base:
            names.add(base)
    return names


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--seconds', type=int, default=600)
    ap.add_argument('--interval', type=float, default=2.0)
    a = ap.parse_args()

    os.makedirs(OUT_DIR, exist_ok=True)
    stamp = datetime.datetime.now().strftime('%Y%m%d_%H%M%S')
    tsv = os.path.join(OUT_DIR, 'bundles_%s.tsv' % stamp)
    print('probing for %ds -> %s' % (a.seconds, tsv))
    seen = {}
    fields = set()
    t0 = time.time()
    with open(tsv, 'w', encoding='utf-8', newline='') as f:
        f.write('t\tpid\tcount\tbundles\n')
        while time.time() - t0 < a.seconds:
            p = pid()
            if not p:
                f.write('%.1f\t-\t0\t(process gone)\n' % (time.time() - t0))
                f.flush()
                time.sleep(a.interval)
                continue
            now = bundles(p)
            for b in now:
                if b not in seen:
                    seen[b] = time.time() - t0
            fields |= now
            f.write('%.1f\t%s\t%d\t%s\n' % (time.time() - t0, p, len(now), ','.join(sorted(now))))
            f.flush()
            time.sleep(a.interval)

    print('\n=== union of %d bundles (first seen at s) ===' % len(seen))
    for b, t in sorted(seen.items(), key=lambda kv: kv[1]):
        print('%7.1f  %s' % (t, b))
    with open(os.path.join(OUT_DIR, 'bundle_union_%s.txt' % stamp), 'w', encoding='utf-8', newline='') as g:
        for b, t in sorted(seen.items(), key=lambda kv: kv[1]):
            g.write('%7.1f\t%s\n' % (t, b))
    print('\nrows ->', tsv)


main()
