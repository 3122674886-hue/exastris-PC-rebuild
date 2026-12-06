r"""Batch-inject TypeTrees into many bundles, one subprocess each (bounded memory).

    python work/tt_batch.py --like "assets/res/ui/%" --out D:\tools\test\ui_ab
    python work/tt_batch.py --list tmp\bundles.txt --out DIR [--limit N]

Writes a manifest jsonl next to the output directory so a later step knows which
bundles went through and which failed.
"""
import argparse, json, os, sqlite3, subprocess, sys, time

ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
INJECT = os.path.join(ROOT, 'work', 'tt_inject2.py')
PY = sys.executable


def bundles(like=None, listfile=None, limit=None):
    if listfile:
        rows = [l.strip() for l in open(listfile, encoding='utf-8') if l.strip()]
    else:
        con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
        rows = [r[0] for r in con.execute(
            'select path from bundle where path like ? order by size', (like,))]
    return rows[:limit] if limit else rows


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--like')
    ap.add_argument('--list')
    ap.add_argument('--out', required=True)
    ap.add_argument('--limit', type=int)
    ap.add_argument('--skip-existing', action='store_true')
    args = ap.parse_args()

    rows = bundles(args.like, args.list, args.limit)
    os.makedirs(args.out, exist_ok=True)
    man_path = os.path.join(os.path.dirname(args.out.rstrip('\\')), 'manifest.jsonl')
    t0 = time.time()
    ok = fail = skipped = 0
    with open(man_path, 'w', encoding='utf-8') as man:
        for i, b in enumerate(rows, 1):
            dst = os.path.join(args.out, b.replace('/', '__'))
            if args.skip_existing and os.path.exists(dst):
                skipped += 1
                continue
            t = time.time()
            proc = subprocess.run([PY, INJECT, b, dst], capture_output=True, text=True, timeout=1800)
            ms = int((time.time() - t) * 1000)
            good = proc.returncode == 0 and os.path.exists(dst)
            ok += good
            fail += not good
            man.write(json.dumps({'bundle': b, 'out': dst, 'ok': good, 'ms': ms,
                                  'err': (proc.stderr or '')[-400:]}, ensure_ascii=False) + '\n')
            man.flush()
            if i % 20 == 0 or i == len(rows):
                print(f'{i}/{len(rows)} ok={ok} fail={fail} {time.time()-t0:.0f}s', flush=True)
            if not good:
                print('  FAIL', b, (proc.stderr or '')[-200:], flush=True)
    print(f'done {len(rows)} bundles: ok={ok} fail={fail} skipped={skipped} '
          f'in {time.time()-t0:.1f}s -> {args.out}')
    print('manifest:', man_path)


if __name__ == '__main__':
    main()
