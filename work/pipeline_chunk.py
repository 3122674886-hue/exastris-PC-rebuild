r"""Run the whole asset -> Unity pipeline for one map chunk.

    python work/pipeline_chunk.py --chunk c01_village --bundle <path to .prefab.ab>

Steps (each skipped if its output already exists, unless --force):

  1. scene_dump2   -> nodes.json          (transforms, mesh names, material names)
  2. mesh_bin_scene-> meshes/*.bin        (+-16 byte layout probe, non-finite channels dropped)
  3. mat_export    -> materials.json      (albedo/normal PNGs decoded to the shared tex dir)
  4. mats_array    -> materials_array.json(Unity-facing array: tint, tiling, kind)
  5. stage         -> D:\tools\test\<chunk>\{nodes.json,meshes,materials_array.json}
  6. Unity build   -> Assets/Scenes/<chunk>.unity            (EXA_CHUNK=<chunk>)
  7. Unity bake    -> Assets/Scenes/<chunk>/*.exr            (EXA_CLEAR_UV2=1: our uv2 can hold NaNs)
  8. Unity render  -> D:\tools\test\<chunk>_view_{a,b,close}.png
"""
import argparse, json, os, shutil, subprocess, sys, time

ROOT = r'D:\Desktop\ExAstris'
PY = sys.executable
UNITY = r'D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe'
PROJ = r'D:\tools\test\scene\proj\ExportedProject'
STAGE = r'D:\tools\test'
TEX_SHARED = os.path.join(STAGE, 'tex')

sys.path[:0] = [os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')]


def log(msg):
    print(f'[{time.strftime("%H:%M:%S")}] {msg}', flush=True)


def run(cmd, cwd=ROOT, timeout=3600, env=None):
    e = dict(os.environ)
    if env:
        e.update(env)
    p = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, timeout=timeout, env=e)
    return p.returncode, (p.stdout or '') + (p.stderr or '')


def unity(method, chunk, timeout=2400, extra_env=None):
    """Run one Unity method; a hung bake is turned into a failure instead of a stall."""
    # a crashed editor leaves Temp/UnityLockfile behind and the next batch run then dies
    # during project load (right after "AutoStreaming module initializing")
    busy = subprocess.run(['tasklist', '/FI', 'IMAGENAME eq Unity.exe', '/NH'],
                          capture_output=True, text=True).stdout
    if 'Unity.exe' not in busy:
        lock = os.path.join(PROJ, 'Temp', 'UnityLockfile')
        if os.path.exists(lock):
            try:
                os.remove(lock)
                log(f'{chunk}: removed stale UnityLockfile')
            except OSError as e:
                log(f'{chunk}: could not remove lockfile: {e}')

    env = {'EXA_CHUNK': chunk}
    if extra_env:
        env.update(extra_env)
    logf = os.path.join(ROOT, 'tmp', 'pipeline', f'{chunk}_{method}.log')
    os.makedirs(os.path.dirname(logf), exist_ok=True)
    # A Unity crash leaves UnityCrashHandler64 attached to the editor and the parent
    # process never exits, so subprocess.run would wait forever.  Watch for the handler
    # and clear the wreck immediately.
    # BUT UnityCrashHandler64.exe is also the normal crash MONITOR: it is attached for
    # the whole editor session, so its mere presence is not a crash (treating it as one
    # killed every healthy run 5 s after launch).  Only declare a wreck when the editor
    # itself is gone and only the handler is left.
    import threading

    stop = {'v': False}

    def watch():
        while not stop['v']:
            time.sleep(5)
            try:
                out = subprocess.run(['tasklist', '/NH'], capture_output=True, text=True, timeout=20).stdout
            except Exception:
                continue
            names = {ln.split()[0].lower() for ln in out.splitlines() if ln.split()}
            if 'unity.exe' in names:
                continue
            if 'unitycrashhandler64.exe' in names:
                subprocess.call(['taskkill', '/IM', 'Unity.exe', '/F'],
                                stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
                subprocess.call(['taskkill', '/IM', 'UnityCrashHandler64.exe', '/F'],
                                stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
                stop['v'] = True

    t = threading.Thread(target=watch, daemon=True)
    t.start()
    try:
        rc, out = run([UNITY, '-batchmode', '-quit', '-projectPath', PROJ,
                       '-executeMethod', method, '-logFile', logf], timeout=timeout, env=env)
    except subprocess.TimeoutExpired:
        # the lightmapper can grind forever on degenerate geometry; kill it and move on
        subprocess.call(['taskkill', '/IM', 'Unity.exe', '/F'], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        subprocess.call(['taskkill', '/IM', 'UnityCrashHandler64.exe', '/F'], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        return -1, 'timeout'
    finally:
        stop['v'] = True
    marker = None
    try:
        text = open(logf, encoding='utf-8', errors='ignore').read()
        for line in text.splitlines():
            if '[RT2]' in line and 'placed=' in line:
                marker = line.strip()
            elif '[BAKE] done' in line:
                marker = line.strip()
            elif '[TEXVIEW] wrote' in line and marker is None:
                marker = line.strip()
    except FileNotFoundError:
        pass
    return rc, marker


def stage(chunk, nodes, work):
    dst = os.path.join(STAGE, chunk)
    os.makedirs(os.path.join(dst, 'meshes'), exist_ok=True)
    shutil.copy2(nodes, os.path.join(dst, 'nodes.json'))
    src_meshes = os.path.join(work, 'meshes')
    for f in os.listdir(src_meshes):
        shutil.copy2(os.path.join(src_meshes, f), os.path.join(dst, 'meshes', f))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--chunk', required=True)
    ap.add_argument('--bundle', required=True)
    ap.add_argument('--force', action='store_true')
    ap.add_argument('--no-unity', action='store_true')
    ap.add_argument('--lm', default='0.9')
    a = ap.parse_args()

    chunk = a.chunk
    work = os.path.join(ROOT, 'tmp', 'pipeline', chunk)
    os.makedirs(work, exist_ok=True)
    nodes = os.path.join(work, 'nodes.json')
    mats = os.path.join(work, 'materials.json')
    arr = os.path.join(work, 'materials_array.json')
    scene = os.path.join(PROJ, 'Assets', 'Scenes', chunk + '.unity')

    t0 = time.time()

    if a.force or not os.path.exists(nodes):
        rc, out = run([PY, 'work/scene_dump2.py', a.bundle, '--out', nodes])
        if rc != 0:
            log(f'{chunk}: scene_dump2 failed\n{out[-1500:]}')
            return 2
        log(f'{chunk}: nodes ok')

    doc = json.load(open(nodes, encoding='utf-8'))
    n_nodes = len(doc['nodes'])
    n_meshes = len({x['mesh'] for x in doc['nodes'] if x.get('mesh')})
    log(f'{chunk}: nodes={n_nodes} meshes={n_meshes}')
    if n_meshes == 0:
        log(f'{chunk}: no meshes, skipping')
        return 0

    if a.force or not os.path.isdir(os.path.join(work, 'meshes')):
        rc, out = run([PY, 'work/mesh_bin_scene.py', '--nodes', nodes, '--out', os.path.join(work, 'meshes')],
                      timeout=2400)
        if rc != 0:
            log(f'{chunk}: mesh export failed\n{out[-1500:]}')
            return 2
        log(f'{chunk}: meshes ok')

    if a.force or not os.path.exists(mats):
        rc, out = run([PY, 'work/mat_export.py', '--nodes', nodes, '--out', mats,
                       '--tex', TEX_SHARED], timeout=2400)
        if rc != 0:
            log(f'{chunk}: material export failed\n{out[-1500:]}')
            return 2
        log(f'{chunk}: materials ok ' + (out.strip().splitlines()[-1] if out.strip() else ''))

    rc, out = run([PY, 'work/mats_array.py', mats, arr])
    if rc != 0:
        log(f'{chunk}: mats_array failed\n{out[-800:]}')
        return 2
    os.makedirs(os.path.join(STAGE, chunk), exist_ok=True)
    shutil.copy2(arr, os.path.join(STAGE, chunk, 'materials_array.json'))
    stage(chunk, nodes, work)
    log(f'{chunk}: staged')

    if a.no_unity:
        log(f'{chunk}: done (no unity) in {int(time.time() - t0)}s')
        return 0

    rc, marker = unity('BuildMapScene2.Run', chunk, timeout=900)
    log(f'{chunk}: build rc={rc} {marker or ""}')
    if rc != 0 or not marker or 'placed=' not in (marker or ''):
        return 3

    rc, marker = unity('BakeLightmaps.Run', chunk, timeout=420, extra_env={'EXA_CLEAR_UV2': '1'})
    log(f'{chunk}: bake rc={rc} {marker or ""}')

    rc, marker = unity('RenderRailTextured.Run', chunk, timeout=600, extra_env={'EXA_LMSCALE': a.lm})
    log(f'{chunk}: render rc={rc} {marker or ""}')
    log(f'{chunk}: DONE in {int(time.time() - t0)}s')
    return 0


if __name__ == '__main__':
    sys.exit(main())
