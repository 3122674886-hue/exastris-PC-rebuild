r"""Summarise a DiagnoseDark TSV: which materials cover the most surface, and which of
them are the ones that can only ever render dark (no albedo, near-black tint, or no
lightmap assigned after the last build).

    python work/dark_report.py D:\tools\test\diag_c01_railwaystation.tsv
"""
import collections
import sys


def main():
    path = sys.argv[1] if len(sys.argv) > 1 else r'D:\tools\test\diag_c01_railwaystation.tsv'
    rows = []
    with open(path, encoding='utf-8') as f:
        head = f.readline().rstrip('\n').split('\t')
        for line in f:
            parts = line.rstrip('\n').split('\t')
            if len(parts) != len(head):
                continue
            rows.append(dict(zip(head, parts)))

    total = len(rows)
    print(f'renderers {total}')

    def num(r, k):
        try:
            return float(r[k])
        except (KeyError, ValueError):
            return 0.0

    no_tex = [r for r in rows if r['hasTex'] == '0']
    dark = [r for r in rows if num(r, 'colorR') + num(r, 'colorG') + num(r, 'colorB') < 0.18]
    nolm = [r for r in rows if int(num(r, 'lmIndex')) < 0]
    print(f'no albedo texture : {len(no_tex):5d}  ({100 * len(no_tex) / max(total,1):.1f}%)')
    print(f'near-black tint   : {len(dark):5d}  ({100 * len(dark) / max(total,1):.1f}%)')
    print(f'no lightmap index : {len(nolm):5d}  ({100 * len(nolm) / max(total,1):.1f}%)')

    by_mat = collections.Counter(r['material'] for r in rows)
    print('\ntop materials by renderer count:')
    for mat, n in by_mat.most_common(15):
        sub = [r for r in rows if r['material'] == mat]
        nx = sum(1 for r in sub if r['hasTex'] == '0')
        dk = sum(1 for r in sub if num(r, 'colorR') + num(r, 'colorG') + num(r, 'colorB') < 0.18)
        nl = sum(1 for r in sub if int(num(r, 'lmIndex')) < 0)
        print(f'  {n:5d}  {mat[:44]:44s} noTex={nx:4d} dark={dk:4d} noLM={nl:4d}')

    worst = [m for m, n in by_mat.most_common(40)
             if sum(1 for r in rows if r['material'] == m and r['hasTex'] == '0') == n]
    if worst:
        print('\nmaterials with NO albedo on every renderer:')
        for m in worst:
            print(f'  {by_mat[m]:5d}  {m}')


if __name__ == '__main__':
    main()
