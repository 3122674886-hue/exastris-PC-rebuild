r"""Walk every map chunk through pipeline_chunk.py, sequentially, recording status.

    python work/pipeline_all.py [--only c01_village,...] [--limit N] [--no-unity] [--force]

Status lands in tmp/pipeline/status.json so a restarted run skips finished chunks.
Unity is single-threaded per project, so this must stay sequential.
"""
import argparse, glob, json, os, subprocess, sys, time

ROOT = r'D:\Desktop\ExAstris'
STATUS = os.path.join(ROOT, 'tmp', 'pipeline', 'status.json')


def chunks():
    out = []
    for path in glob.glob(os.path.join(ROOT, 'raw/files/Download/ab/assets/res/maps/*/chunks/*.prefab.ab')):
        name = os.path.basename(path)[:-len('.prefab.ab')]
        out.append((name, path))
    return sorted(out)


def load_status():
    try:
        return json.load(open(STATUS, encoding='utf-8'))
    except Exception:
        return {}


def save_status(st):
    os.makedirs(os.path.dirname(STATUS), exist_ok=True)
    json.dump(st, open(STATUS, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--only', default='')
    ap.add_argument('--limit', type=int, default=0)
    ap.add_argument('--no-unity', action='store_true')
    ap.add_argument('--force', action='store_true')
    ap.add_argument('--lm', default='0.9')
    ap.add_argument('--skip', default='')
    a = ap.parse_args()

    items = chunks()
    if a.only:
        wanted = {x.strip() for x in a.only.split(',') if x.strip()}
        items = [x for x in items if x[0] in wanted]
    skip = {x.strip() for x in a.skip.split(',') if x.strip()}
    items = [x for x in items if x[0] not in skip]
    st = load_status()
    todo = [x for x in items if a.force or st.get(x[0], {}).get('state') != 'ok']
    if a.limit:
        todo = todo[:a.limit]
    print(f'chunks total={len(items)} todo={len(todo)}', flush=True)

    for i, (name, path) in enumerate(todo, 1):
        t0 = time.time()
        cmd = [sys.executable, os.path.join(ROOT, 'work', 'pipeline_chunk.py'),
               '--chunk', name, '--bundle', path, '--lm', a.lm]
        if a.no_unity:
            cmd.append('--no-unity')
        if a.force:
            cmd.append('--force')
        logf = os.path.join(ROOT, 'tmp', 'pipeline', f'{name}.log')
        os.makedirs(os.path.dirname(logf), exist_ok=True)
        with open(logf, 'w', encoding='utf-8') as fh:
            rc = subprocess.call(cmd, stdout=fh, stderr=subprocess.STDOUT, cwd=ROOT)
        line = ''
        try:
            for ln in open(logf, encoding='utf-8', errors='ignore'):
                if ln.strip():
                    line = ln.strip()
        except FileNotFoundError:
            pass
        st[name] = {'state': 'ok' if rc == 0 else f'fail{rc}', 'seconds': int(time.time() - t0),
                    'last': line}
        save_status(st)
        print(f'[{i}/{len(todo)}] {name}: rc={rc} {st[name]["seconds"]}s {line}', flush=True)


if __name__ == '__main__':
    main()
