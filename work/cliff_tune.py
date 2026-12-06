r"""Retune the imported HLOD rock materials (tint / smoothness) without re-exporting.

The HLOD rock textures are pre-baked (`_HLOD_FULLFACTORBAKE`): the albedo already contains
the original sun + GI, so our directional light multiplies it a second time and the wall
blows out to white with neon-green bands.  This script rewrites the M_Rock_HLOD_* entries
in materials_array.json so the tint/smoothness can be swept without touching the importer.

    python work/cliff_tune.py --tint 0.55 --smooth 0.0
    python work/cliff_tune.py --report
"""
import argparse
import json
import os

MATS = r'D:\tools\test\materials_array.json'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--tint', type=float, default=None)
    ap.add_argument('--rgb', default=None, help='r,g,b tint override')
    ap.add_argument('--smooth', type=float, default=None)
    ap.add_argument('--metallic', type=float, default=None)
    ap.add_argument('--report', action='store_true')
    a = ap.parse_args()

    doc = json.load(open(MATS, encoding='utf-8'))
    n = 0
    for it in doc['items']:
        if not it['name'].startswith('M_Rock_HLOD_'):
            continue
        it.setdefault('kind', None)
        if a.report:
            print('%-26s albedo=%-46s rgb=%.2f/%.2f/%.2f smooth=%.2f metal=%.2f' % (
                it['name'], it.get('albedo'), it.get('r', 1), it.get('g', 1), it.get('b', 1),
                it.get('smooth', 0), it.get('metallic', 0)))
            n += 1
            continue
        if a.tint is not None:
            it['r'] = it['g'] = it['b'] = a.tint
        if a.rgb:
            v = [float(x) for x in a.rgb.split(',')]
            it['r'], it['g'], it['b'] = v
        if a.smooth is not None:
            it['smooth'] = a.smooth
        if a.metallic is not None:
            it['metallic'] = a.metallic
        n += 1
    if not a.report:
        json.dump(doc, open(MATS, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('rock hlod materials:', n)


if __name__ == '__main__':
    main()
