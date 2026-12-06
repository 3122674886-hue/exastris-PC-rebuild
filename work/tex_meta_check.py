"""Verify the full texture run from the produced .meta files.

Two things it does, both from ground truth on disk (not from the pipeline's own
JSON):

 1. FULL CENSUS - parse every Assets/TexpipeRun/*.meta in the 8 shard projects,
    count the Standalone textureFormat, and check sRGB/mip per role.
 2. RANDOM SAMPLE - pull 30 textures (>=3 per role), print the exact Standalone
    block values so the numbers can be eyeballed against the plan.

Role comes from the shard report rows (the C# classifier's own answer); the
format comes only from the .meta.

    python work/tex_meta_check.py [--sample 30] [--seed 20261205]
"""
import argparse
import collections
import json
import os
import random
import re
import sys

ROOT = r'D:\Desktop\ExAstris'
PROJ = r'D:\tools\test'
SHARDS = os.path.join(ROOT, 'tmp', 'cmp')
DATA = os.path.join(ROOT, 'out', 'p5', 'tex', 'data')

EXPECT = {
    # role -> (textureFormat, sRGBTexture, mipmapEnabled)
    'Normal':   ('BC5', 0, 1),
    'Mask':     ('BC4', 0, 1),
    'Vat':      ('RGBAHalf', 0, 0),
    'Lightmap': ('BC7', 0, 0),
    'Color':    ('BC7', 1, 1),
    'UI':       ('BC7', 1, 1),
    'Vfx':      ('BC7', 1, 1),
}

BLOCK_RE = re.compile(r'^  - serializedVersion:', re.M)


def parse_meta(path):
    txt = open(path, 'r', encoding='utf-8', errors='replace').read()
    out = {}

    def grab(key, default=None):
        m = re.search(r'^\s*%s:\s*(-?\d+)\s*$' % key, txt, re.M)
        return int(m.group(1)) if m else default

    out['sRGBTexture'] = grab('sRGBTexture')
    m = re.search(r'^\s*enableMipMap:\s*(-?\d+)', txt, re.M)
    out['mipmapEnabled'] = int(m.group(1)) if m else None
    out['textureType'] = grab('textureType')
    out['maxTextureSize'] = grab('maxTextureSize')
    m = re.search(r'^\s*streamingMipmaps:\s*(-?\d+)', txt, re.M)
    out['streaming'] = int(m.group(1)) if m else None

    # platformSettings entries all start at column 2 with "- serializedVersion:"
    starts = [m.start() for m in BLOCK_RE.finditer(txt)]
    blocks = {}
    for i, s in enumerate(starts):
        e = starts[i + 1] if i + 1 < len(starts) else len(txt)
        chunk = txt[s:e]
        bm = re.search(r'buildTarget:\s*(\S+)', chunk)
        if not bm:
            continue
        name = bm.group(1)
        rec = {}
        fm = re.search(r'textureFormat:\s*(-?\d+|\w+)', chunk)
        rec['format'] = fm.group(1) if fm else None
        for k in ('overridden', 'maxTextureSize', 'textureCompression'):
            km = re.search(r'^\s*%s:\s*(-?\d+)' % k, chunk, re.M)
            rec[k] = int(km.group(1)) if km else None
        blocks[name] = rec
    out['platform'] = blocks
    return out


def load_rows():
    rows = {}
    for i in range(8):
        p = os.path.join(SHARDS, 'texshard%d.json' % i)
        if not os.path.exists(p):
            print('MISSING shard report', p, file=sys.stderr)
            continue
        d = json.load(open(p, encoding='utf-8'))
        for r in d.get('rows', []):
            rows[r['name']] = dict(r, shard=i)
    return rows


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--sample', type=int, default=30)
    ap.add_argument('--seed', type=int, default=20261205)
    a = ap.parse_args()

    rows = load_rows()
    print('rows in shard reports:', len(rows))

    # ---- map name -> meta path (project i / Assets/TexpipeRun/<name>.meta)
    fmt_count = collections.Counter()
    role_fmt = collections.Counter()
    problems = []
    missing_meta = []
    total = 0
    per_role = collections.Counter()
    srgb_mip = collections.defaultdict(collections.Counter)

    for name, r in rows.items():
        i = r['shard']
        mp = os.path.join(PROJ, 'texpipe_shard%d' % i, 'Assets', 'TexpipeRun', name + '.meta')
        if not os.path.exists(mp):
            missing_meta.append({'name': name, 'shard': i, 'role': r.get('role')})
            continue
        total += 1
        m = parse_meta(mp)
        st = m['platform'].get('Standalone') or {}
        fmt = st.get('format')
        fmt_count[fmt] += 1
        role = r.get('role')
        per_role[role] += 1
        role_fmt[(role, fmt)] += 1
        srgb_mip[role][(m['sRGBTexture'], m['mipmapEnabled'])] += 1
        exp = EXPECT.get(role)
        if not exp:
            problems.append({'name': name, 'shard': i, 'role': role,
                             'why': 'failed/no role: ' + str(r.get('detail'))})
            continue
        efmt, esrgb, emip = exp
        bad = []
        if fmt != efmt:
            bad.append('format=%s want %s' % (fmt, efmt))
        if m['sRGBTexture'] != esrgb:
            bad.append('sRGB=%s want %s' % (m['sRGBTexture'], esrgb))
        if m['mipmapEnabled'] != emip:
            bad.append('mip=%s want %s' % (m['mipmapEnabled'], emip))
        if st.get('overridden') != 1:
            bad.append('Standalone.overridden=%s want 1' % st.get('overridden'))
        if bad:
            problems.append({'name': name, 'shard': i, 'role': role, 'why': '; '.join(bad),
                             'meta': {'format': fmt, 'sRGB': m['sRGBTexture'],
                                      'mip': m['mipmapEnabled'],
                                      'platform': st}})

    print('\n== FULL CENSUS ==')
    print('metas parsed:', total, ' missing:', len(missing_meta))
    print('by textureFormat:', dict(fmt_count))
    print('by role:', dict(per_role))
    print('role x format:')
    for k in sorted(role_fmt):
        print('  %-9s %-9s %d' % (k[0], k[1], role_fmt[k]))
    print('role x (sRGB,mip):', {k: dict(v) for k, v in srgb_mip.items()})
    if problems:
        print('PROBLEMS:', len(problems))
        for p in problems[:20]:
            print('  ', p)
    if missing_meta:
        print('MISSING META:', len(missing_meta))
        for p in missing_meta[:10]:
            print('  ', p)

    # ---- random sample, >=3 per role
    rnd = random.Random(a.seed)
    by_role = collections.defaultdict(list)
    for name, r in rows.items():
        if name in ('', None):
            continue
        by_role[r.get('role')].append(name)
    sample = []
    quota = {'Normal': 7, 'Mask': 5, 'Vat': 5, 'Lightmap': 5, 'Color': 4, 'UI': 2, 'Vfx': 2}
    for role, n in quota.items():
        pool = sorted(by_role.get(role, []))
        take = min(n, len(pool))
        sample.extend((role, x) for x in rnd.sample(pool, take))
    while len(sample) < a.sample:
        role = rnd.choice([r for r in quota if by_role.get(r)])
        cand = rnd.choice(by_role[role])
        if (role, cand) not in sample:
            sample.append((role, cand))
    sample = sample[:a.sample]

    print('\n== SAMPLE (%d) ==' % len(sample))
    detail = []
    for role, name in sample:
        i = rows[name]['shard']
        mp = os.path.join(PROJ, 'texpipe_shard%d' % i, 'Assets', 'TexpipeRun', name + '.meta')
        if not os.path.exists(mp):
            print('  %-9s %-60s META MISSING' % (role, name))
            continue
        m = parse_meta(mp)
        st = m['platform'].get('Standalone') or {}
        rec = {'name': name, 'role': role, 'shard': i,
               'format': st.get('format'), 'overridden': st.get('overridden'),
               'maxTextureSize': st.get('maxTextureSize'),
               'sRGB': m['sRGBTexture'], 'mip': m['mipmapEnabled'],
               'stream': m['streaming'], 'textureType': m['textureType'],
               'textureCompression': st.get('textureCompression'),
               'reportDetail': rows[name].get('detail')}
        detail.append(rec)
        print('  %-9s %-58s fmt=%-8s sRGB=%s mip=%s stream=%s type=%s over=%s max=%s' % (
            role, name[:58], rec['format'], rec['sRGB'], rec['mip'], rec['stream'],
            rec['textureType'], rec['overridden'], rec['maxTextureSize']))

    out = {
        'metasParsed': total,
        'missingMeta': missing_meta,
        'formatCount': dict(fmt_count),
        'roleCount': dict(per_role),
        'roleFormat': {'%s|%s' % k: v for k, v in role_fmt.items()},
        'problems': problems,
        'sample': detail,
    }
    os.makedirs(DATA, exist_ok=True)
    p = os.path.join(DATA, 'meta_check.json')
    json.dump(out, open(p, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('\n->', p)
    return 0 if not problems and not missing_meta else 1


if __name__ == '__main__':
    sys.exit(main())
