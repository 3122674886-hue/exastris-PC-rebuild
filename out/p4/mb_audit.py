r"""Plausibility audit of the MonoBehaviour fields AssetRipper wrote from our TypeTree.

`ttimp_compare.py` proves *consistency* (our byte walker and AssetRipper agree), which
is not the same as *correctness*: the fitted tree can put a float where an int lives and
both decoders will happily agree.  This audit looks at the values themselves and flags
shapes that no real serializer would produce:

    denormal floats    |v| < 1e-30 and v != 0     (an int reinterpreted as float)
    non-finite         inf / nan
    huge vector        any |component| > 1e7
    negative area      m_DefaultArea / *Area < 0 or > 2**20

    python tmp/ref/mb_audit.py <prefab> [--top 8]
"""
import argparse
import io
import re

NUM = re.compile(r'^\s+([A-Za-z_][\w ]*?):\s*(-?[\d.]+(?:[eE][-+]?\d+)?)\s*$')


def blocks(text):
    for b in text.split('--- !u!')[1:]:
        if b.startswith('114 &'):
            yield b


def audit(path):
    text = io.open(path, encoding='utf-8', errors='replace').read()
    total = suspicious = 0
    reasons = {}
    for b in blocks(text):
        total += 1
        bad = []
        for line in b.split('\n'):
            m = NUM.match(line)
            if not m:
                continue
            name, raw = m.group(1).strip(), m.group(2)
            try:
                v = float(raw)
            except ValueError:
                continue
            if v != 0 and abs(v) < 1e-30:
                bad.append(('denormal', name, raw))
            elif v != v or v in (float('inf'), float('-inf')):
                bad.append(('nonfinite', name, raw))
            elif abs(v) > 1e7 and 'Area' not in name:
                bad.append(('huge', name, raw))
            elif 'Area' in name and (v < 0 or v > (1 << 20)):
                bad.append(('area', name, raw))
        if bad:
            suspicious += 1
            for kind, _n, _r in bad[:1]:
                reasons[kind] = reasons.get(kind, 0) + 1
    return total, suspicious, reasons


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('prefab')
    ap.add_argument('--top', type=int, default=0)
    a = ap.parse_args()
    total, susp, reasons = audit(a.prefab)
    print('MonoBehaviour blocks: %d, with suspicious values: %d (%.1f%%)'
          % (total, susp, 100.0 * susp / total if total else 0))
    for k, v in sorted(reasons.items(), key=lambda x: -x[1]):
        print('   %-10s %d blocks' % (k, v))


main()
