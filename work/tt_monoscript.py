"""Parse Unity MonoScript objects out of the bundles.

MonoScript is a native class whose payload turned out to be fully readable
without a TypeTree (verified 2026-12-02, bundle battlemainpanel):

    [m_Name string][m_ExecutionOrder i32][16B hash][m_ClassName string]
    [m_Namespace string][m_AssemblyName string]

Strings are 4-byte-length prefixed, NOT null terminated, and every field is
4-byte aligned.  This gives us pathID -> (class, namespace, assembly) for every
script shipped in an AssetBundle, which is the missing link between a
MonoBehaviour's m_Script PPtr and the IL2CPP metadata class whose field layout
we need for a TypeTree.

Usage:
  python work/tt_monoscript.py probe <bundle>      # parse + verify sizes
  python work/tt_monoscript.py build               # all bundles -> out/p2/scripts.json
"""
import sys, os, json, struct

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
OUT = os.path.join(ROOT, 'out', 'p2', 'scripts.json')


def rd_str(d, p):
    if p + 4 > len(d):
        raise ValueError('short read at %d' % p)
    n = struct.unpack_from('<i', d, p)[0]
    if n < 0 or n > 4096 or p + 4 + n > len(d):
        raise ValueError('bad string length %d at %d' % (n, p))
    raw = d[p + 4:p + 4 + n]
    try:
        s = raw.decode('utf-8')
    except UnicodeDecodeError:
        s = raw.decode('latin-1')
    p += 4 + n
    p = (p + 3) & ~3
    return s, p


def parse_monoscript(d):
    """Return (name, exec_order, hash16, class_name, namespace, assembly) or None."""
    try:
        name, p = rd_str(d, 0)
        order = struct.unpack_from('<i', d, p)[0]
        p += 4
        h = d[p:p + 16]
        p += 16
        cls, p = rd_str(d, p)
        ns, p = rd_str(d, p)
        asm, p = rd_str(d, p)
        return name, order, h, cls, ns, asm, p
    except (ValueError, struct.error):
        return None


def load_env(path):
    import exa_ab
    exa_ab.install()
    import UnityPy
    return UnityPy.load(path)


def probe(path):
    env = load_env(path)
    n_ok = n_bad = 0
    for o in env.objects:
        if o.class_id != 115:
            continue
        d = o.get_raw_data()
        r = parse_monoscript(d)
        if r is None:
            n_bad += 1
            print('  FAIL pid', o.path_id, 'size', len(d), d[:32].hex())
            continue
        name, order, h, cls, ns, asm, consumed = r
        status = 'OK ' if consumed == len(d) else f'TAIL {len(d)-consumed}'
        print(f'  {status} pid={o.path_id:>20} size={len(d):>4} order={order} '
              f'cls={cls!r} ns={ns!r} asm={asm!r}')
        n_ok += 1
    print(f'parsed {n_ok} ok, {n_bad} failed')


def iter_bundles():
    for src, base in (('hot', HOT), ('apk', APK)):
        for dp, dn, fn in os.walk(base):
            for f in fn:
                if f.endswith('.ab'):
                    p = os.path.join(dp, f)
                    rel = os.path.relpath(p, base).replace(os.sep, '/')
                    yield src, rel, p


def build():
    import sqlite3
    con = sqlite3.connect(os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite'))
    have = {(r[0], r[1]) for r in con.execute("SELECT bundle, path_id FROM object WHERE class_name='MonoScript'")}
    print('bundles with MonoScript objects:', len(have))
    scripts = {}
    done = 0
    for src, rel, p in iter_bundles():
        if (rel, ) and not any(b == rel for b, _ in have):
            continue
        try:
            env = load_env(p)
        except Exception as e:
            print('  load fail', rel, e)
            continue
        for o in env.objects:
            if o.class_id != 115:
                continue
            r = parse_monoscript(o.get_raw_data())
            if not r:
                continue
            name, order, h, cls, ns, asm, consumed = r
            scripts[f'{rel}|{o.path_id}'] = [cls, ns, asm, name]
        done += 1
        if done % 200 == 0:
            print('  scanned', done, 'bundles,', len(scripts), 'scripts', flush=True)
    with open(OUT, 'w', encoding='utf-8') as f:
        json.dump(scripts, f, ensure_ascii=False)
    print('wrote', OUT, len(scripts))


if __name__ == '__main__':
    cmd = sys.argv[1] if len(sys.argv) > 1 else 'probe'
    if cmd == 'probe':
        probe(sys.argv[2])
    else:
        build()
