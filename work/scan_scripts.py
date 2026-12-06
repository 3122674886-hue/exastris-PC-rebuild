"""Scan every bundle for MonoScript objects and extract class/assembly names from raw bytes."""
import sys, os, glob, json, struct, time

sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy

ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, r"work\scripts_map.json")


def read_str(b, o):
    if o + 4 > len(b):
        return None, o
    n, = struct.unpack_from("<i", b, o)
    if n < 0 or n > 4096 or o + 4 + n > len(b):
        return None, o
    s = b[o + 4:o + 4 + n].decode("utf-8", "replace")
    o = (o + 4 + n + 3) & ~3
    return s, o


def parse_monoscript(raw):
    """m_GameObject(12) m_Enabled(1) pad m_Script(12) m_Name string, then 3 strings."""
    if len(raw) < 40:
        return None
    o = 12 + 1
    o = (o + 3) & ~3
    o += 12
    name, o = read_str(raw, o)
    if name is None:
        return None
    # after name: int m_ExecutionOrder, then possibly hash, then className/namespace/assembly
    best = None
    for skip in (0, 4, 8, 12, 16, 20):
        p = o + skip
        cls, p1 = read_str(raw, p)
        if cls is None:
            continue
        ns, p2 = read_str(raw, p1)
        if ns is None:
            continue
        asm, p3 = read_str(raw, p2)
        if asm is None or not asm.endswith(".dll"):
            continue
        best = (cls, ns, asm)
        break
    return (name, best) if best else None


def main():
    bundles = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\**\*.ab", recursive=True))
    bundles += sorted(glob.glob(ROOT + r"\raw\apk_ab\**\*.ab", recursive=True))
    mapping = {}
    t0 = time.time()
    n = 0
    for p in bundles:
        n += 1
        try:
            env = UnityPy.load(p)
        except Exception:
            continue
        for o in env.objects:
            if o.type.name != "MonoScript":
                continue
            try:
                raw = o.get_raw_data()
            except Exception:
                continue
            got = parse_monoscript(raw)
            if got:
                mapping[str(o.path_id)] = got
        if n % 500 == 0:
            print("%d/%d scripts=%d %.0fs" % (n, len(bundles), len(mapping), time.time() - t0), flush=True)
    json.dump(mapping, open(OUT, "w", encoding="utf-8"), ensure_ascii=False)
    print("done", len(mapping), "in %.0fs" % (time.time() - t0))


if __name__ == "__main__":
    main()
