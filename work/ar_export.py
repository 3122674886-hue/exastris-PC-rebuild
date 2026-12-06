r"""Drive the AssetRipper headless web API: reset -> load -> export -> wait.

    python work/ar_export.py <input path> <output dir> [--wait 5400] [--port 61785] [--folder]

The HTTP call that starts an export only returns once the (long) job is accepted, so a
read timeout is normal on big inputs: it means "sent", not "failed". Real progress is read
from D:\tools\ar.log.
"""
import argparse, os, socket, time, urllib.error, urllib.parse, urllib.request

LOG = r'D:\tools\ar.log'


def post(port, path, data=None, timeout=120):
    body = urllib.parse.urlencode(data or {}).encode()
    req = urllib.request.Request(f'http://127.0.0.1:{port}{path}', data=body, method='POST')
    try:
        with urllib.request.urlopen(req, timeout=timeout) as r:
            return r.status
    except (socket.timeout, TimeoutError):
        return 'sent-no-response'
    except urllib.error.HTTPError as exc:
        return f'http-{exc.code}'


def log_size():
    return os.path.getsize(LOG) if os.path.exists(LOG) else 0


def read_from(baseline):
    with open(LOG, encoding='utf-8', errors='replace') as f:
        f.seek(baseline)
        return f.read()


def wait_any(markers, timeout, baseline, interval=3):
    t0 = time.time()
    while time.time() - t0 < timeout:
        chunk = read_from(baseline)
        if any(m in chunk for m in markers):
            return chunk
        time.sleep(interval)
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('input')
    ap.add_argument('out')
    ap.add_argument('--port', type=int, default=61785)
    ap.add_argument('--wait', type=int, default=5400)
    ap.add_argument('--folder', action='store_true')
    args = ap.parse_args()

    post(args.port, '/Reset')
    time.sleep(1)
    base = log_size()
    t0 = time.time()
    post(args.port, '/LoadFolder' if args.folder else '/LoadFile', {'Path': args.input})
    chunk = wait_any(('Import : Finished reading files', 'could not find any valid assets'),
                     args.wait, base)
    if chunk is None:
        print('LOAD TIMEOUT'); return 1
    if 'could not find any valid assets' in chunk:
        print('LOAD FAILED: no valid assets'); print(chunk[-1200:]); return 1
    print(f'loaded in {time.time()-t0:.0f}s', flush=True)

    os.makedirs(args.out, exist_ok=True)
    started = None
    for attempt in range(1, 4):
        base = log_size()
        t1 = time.time()
        status = post(args.port, '/Export/UnityProject', {'Path': args.out})
        print(f'export request #{attempt} -> {status}', flush=True)
        started = wait_any(('Export : Exporting', 'ExportProgress', 'Export : Finished'),
                           120, base)
        if started is not None:
            break
        print('  no export activity in 120s, retrying', flush=True)
    if started is None:
        print('EXPORT NEVER STARTED'); return 1

    chunk = wait_any(('Export : Finished post-export', 'Export : Finished exporting assets'),
                     args.wait, base)
    if chunk is None:
        print('EXPORT TIMEOUT'); print(read_from(base)[-2000:]); return 1
    errs = [l for l in chunk.splitlines() if 'Error' in l or 'Exception' in l]
    print(f'exported in {time.time()-t1:.0f}s, {len(errs)} error lines', flush=True)
    for l in errs[:10]:
        print('  ', l.strip())
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
