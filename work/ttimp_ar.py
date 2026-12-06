"""Drive AssetRipper 2.0.0 headless (Web API) from a script.

The GUI executable has no CLI beyond `--headless --port N --log-path F`; the
actual work is done through the same HTTP API the GUI uses.  This module wraps
the four calls the comparison pipeline needs and waits for the asynchronous
export by tailing AssetRipper's own log.

    python work/ttimp_ar.py reset
    python work/ttimp_ar.py load  D:\\path\\to\\bundle.ab
    python work/ttimp_ar.py export D:\\out\\dir
    python work/ttimp_ar.py run  <bundle> <outdir>     # reset+load+export
    python work/ttimp_ar.py serve --port 61785         # start the headless server

Environment: AR_EXE, AR_PORT (default 61785), AR_LOG.
"""
import argparse
import os
import subprocess
import sys
import time
import urllib.parse
import urllib.request

AR_EXE = os.environ.get('AR_EXE', r'D:\tools\AssetRipper\AssetRipper.GUI.Free.exe')
AR_PORT = os.environ.get('AR_PORT', '61785')
AR_LOG = os.environ.get('AR_LOG', r'D:\tools\test\p4inj\ar.log')
BASE = 'http://127.0.0.1:' + AR_PORT


def _post(path, data=None, timeout=1800):
    body = urllib.parse.urlencode(data or {}).encode()
    req = urllib.request.Request(BASE + path, data=body,
                                 headers={'Content-Type': 'application/x-www-form-urlencoded'})
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.status, r.read()


def _get(path, timeout=60):
    with urllib.request.urlopen(BASE + path, timeout=timeout) as r:
        return r.json()


def _log_size():
    try:
        return os.path.getsize(AR_LOG)
    except OSError:
        return 0


def _wait_log(marker, since, timeout=1800):
    """Wait until `marker` appears in bytes after offset `since`."""
    end = time.time() + timeout
    while time.time() < end:
        try:
            with open(AR_LOG, 'rb') as f:
                f.seek(since)
                text = f.read().decode('utf-8', 'replace')
        except OSError:
            text = ''
        if marker in text:
            return True
        time.sleep(0.4)
    raise TimeoutError(f'{marker!r} not seen in {AR_LOG} after {timeout}s')


def reset():
    _post('/Reset', timeout=120)
    _wait_log('Finished processing assets', 0, timeout=120)


def load(path):
    off = _log_size()
    _post('/LoadFile', {'Path': path}, timeout=3600)
    _wait_log('Finished processing assets', off, timeout=3600)
    # /Collections/Count requires a Path query; the log marker is the real ack
    return True


def export(out):
    if os.path.exists(out):
        import shutil
        shutil.rmtree(out)
    off = _log_size()
    status, _ = _post('/Export/UnityProject', {'Path': out})
    ok = _wait_log('Finished post-export', off, timeout=3600)
    return ok, status


def serve(port, log):
    p = subprocess.Popen([AR_EXE, '--headless', '--port', str(port), '--log-path', log],
                         stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL,
                         creationflags=getattr(subprocess, 'CREATE_NEW_PROCESS_GROUP', 0))
    return p


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('cmd', choices=['reset', 'load', 'export', 'run', 'serve'])
    ap.add_argument('args', nargs='*')
    ap.add_argument('--port', default=AR_PORT)
    ap.add_argument('--log', default=AR_LOG)
    a = ap.parse_args()
    globals()['AR_PORT'] = a.port
    globals()['BASE'] = 'http://127.0.0.1:' + a.port
    if a.cmd == 'serve':
        p = serve(a.port, a.log)
        print('pid', p.pid)
        return
    if a.cmd == 'reset':
        reset(); print('reset ok'); return
    if a.cmd == 'load':
        print('collections', load(a.args[0])); return
    if a.cmd == 'export':
        print('export', export(a.args[0])); return
    if a.cmd == 'run':
        reset(); print('collections', load(a.args[0]))
        print('export', export(a.args[1]))


if __name__ == '__main__':
    main()
