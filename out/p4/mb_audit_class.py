r"""Name the classes behind the suspicious MonoBehaviour values.

`mb_audit.py` only counts suspicious lines in the YAML; without the class name the
finding cannot be acted on.  This maps each block's `m_Script` guid to the exported
script asset (its .cs declares the class), then applies the same numeric plausibility
rules per class.

    python tmp/ref/mb_audit_class.py <ExportedProject> <prefab> [--top 12]
"""
import argparse
import io
import os
import re

NUM = re.compile(r'^\s+([A-Za-z_][\w ]*?):\s*(-?[\d.]+(?:[eE][-+]?\d+)?)\s*$')
GUID = re.compile(r'm_Script: \{fileID: \d+, guid: ([0-9a-f]{32})')
CLASS = re.compile(r'\b(?:class|struct)\s+([A-Za-z_]\w*)')


def script_map(proj):
    """guid -> declared class name, from the exported .cs/.meta pairs."""
    out = {}
    for root, _dirs, files in os.walk(os.path.join(proj, 'Assets')):
        for f in files:
            if not f.endswith('.cs.meta'):
                continue
            meta = os.path.join(root, f)
            cs = meta[:-5]
            if not os.path.exists(cs):
                continue
            try:
                g = re.search(r'guid: ([0-9a-f]{32})', io.open(meta, encoding='utf-8').read())
                if not g:
                    continue
                m = CLASS.search(io.open(cs, encoding='utf-8', errors='replace').read())
            except Exception:
                continue
            if g and m:
                out[g.group(1)] = m.group(1)
    return out


def suspicious(block):
    bad = []
    for line in block.split('\n'):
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
    return bad


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('project')
    ap.add_argument('prefab')
    ap.add_argument('--top', type=int, default=12)
    a = ap.parse_args()
    smap = script_map(a.project)
    text = io.open(a.prefab, encoding='utf-8', errors='replace').read()
    blocks = [b for b in text.split('--- !u!')[1:] if b.startswith('114 &')]
    per = {}
    for b in blocks:
        g = GUID.search(b)
        cls = smap.get(g.group(1), '?') if g else '?'
        rec = per.setdefault(cls, [0, 0, []])
        rec[0] += 1
        bad = suspicious(b)
        if bad:
            rec[1] += 1
            if len(rec[2]) < 2:
                rec[2].append('%s(%s)' % (bad[0][1], bad[0][2]))
    total = sum(v[0] for v in per.values())
    bad_total = sum(v[1] for v in per.values())
    print('blocks: %d, suspicious: %d (%.1f%%), classes: %d'
          % (total, bad_total, 100.0 * bad_total / total if total else 0, len(per)))
    for cls, (n, b, ex) in sorted(per.items(), key=lambda x: -x[1][1])[:a.top]:
        if b:
            print('   %-52s %3d/%-3d  %s' % (cls, b, n, '; '.join(ex)))


main()
