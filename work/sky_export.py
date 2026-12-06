r"""One-command, recorded build of the railway-station sky panorama.

The panorama is stitched from the chunk's baked reflection probes:

    cubemap_export.py  ->  tmp/sky/cube/<probe>_f0..5.png
    sky_pano.py        ->  tmp/sky/sky_pano.png          (4096x2048 equirect)

Both steps used to be run by hand, which is how the shipped `sky_pano.png` ended up
30 levels darker than a default re-run with no record of the flags.  This script
pins the flags, rebuilds, and writes `tmp/sky/manifest.json` with the sha256 of
every input and output so the asset can be traced back to a command.

    python work/sky_export.py            # rebuild + manifest
    python work/sky_export.py --check    # only verify the recorded hashes
"""
import argparse
import hashlib
import json
import os
import subprocess
import sys
import time

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SKY = os.path.join(ROOT, 'tmp', 'sky')
CUBE = os.path.join(SKY, 'cube')
PROBES = ['01_Ref', '04_Ref', '05_Ref', '06_Ref']
# the shipped panorama reproduces to within ~2 levels of mean with these
PANO_ARGS = ['--gain', '0.83,0.85,0.82']
PANO = os.path.join(SKY, 'sky_pano.png')
MANIFEST = os.path.join(SKY, 'manifest.json')


def sha(path, limit=None):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        while True:
            b = f.read(1 << 20)
            if not b:
                break
            h.update(b)
    return h.hexdigest()


def inputs():
    out = []
    for p in PROBES:
        for i in range(6):
            f = os.path.join(CUBE, f'RP_C01_POI_RailwayStation_1_Reflection_Probe_{p}_f{i}.png')
            if not os.path.exists(f):
                raise SystemExit(f'missing probe face {f}; run cubemap_export.py first')
            out.append(f)
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--check', action='store_true')
    a = ap.parse_args()
    files = inputs()
    if a.check:
        m = json.load(open(MANIFEST, encoding='utf-8'))
        bad = 0
        for rec in m['outputs']:
            got = sha(os.path.join(ROOT, rec['path']))
            if got != rec['sha256']:
                print('CHANGED', rec['path'])
                bad += 1
        print('check:', 'ok' if not bad else f'{bad} output(s) differ')
        return 1 if bad else 0

    t0 = time.time()
    cmd = [sys.executable, os.path.join(ROOT, 'work', 'sky_pano.py'), '--out', SKY] + PANO_ARGS
    print('$', ' '.join(cmd))
    subprocess.check_call(cmd)
    m = {
        'script': 'work/sky_export.py',
        'pano_args': PANO_ARGS,
        'probes': PROBES,
        'inputs': [{'path': os.path.relpath(f, ROOT), 'sha256': sha(f), 'bytes': os.path.getsize(f)}
                   for f in files],
        'outputs': [{'path': os.path.relpath(PANO, ROOT), 'sha256': sha(PANO),
                     'bytes': os.path.getsize(PANO), 'size': [4096, 2048]}],
        'seconds': round(time.time() - t0, 2),
        'built': time.strftime('%Y-%m-%dT%H:%M:%S'),
    }
    for extra in ('sky_pano_stats.json', 'sky_pano_prev.png'):
        p = os.path.join(SKY, extra)
        if os.path.exists(p):
            m['outputs'].append({'path': os.path.relpath(p, ROOT), 'sha256': sha(p),
                                 'bytes': os.path.getsize(p)})
    json.dump(m, open(MANIFEST, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('wrote', MANIFEST)
    print('pano sha256', m['outputs'][0]['sha256'])


if __name__ == '__main__':
    sys.exit(main() or 0)
