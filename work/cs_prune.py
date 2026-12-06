"""Delete the stub fields that Unity's compiler rejects, one pass per invocation.

  python work/cs_prune.py D:/tools/test/m2_compile.log D:/tools/test/m2proj/Assets/Stubs

Only lines that are field declarations are removed; anything else is reported so
a human can look at it. Deleting a field costs serialization of that one value,
which is cheaper than losing the whole component.
"""
import os
import re
import sys
from collections import defaultdict

ERR = re.compile(r'Assets\\(?P<file>[^:(]+\.cs)\((?P<line>\d+),\d+\): error CS\d+')


def main():
    log = sys.argv[1]
    stubs = sys.argv[2]
    hits = defaultdict(set)
    for raw in open(log, encoding='utf-8', errors='replace'):
        m = ERR.search(raw)
        if m:
            hits[m.group('file')].add(int(m.group('line')))
    removed = kept = 0
    for fname, lines in hits.items():
        path = os.path.join(stubs, fname)
        if not os.path.exists(path):
            print('missing file', fname)
            continue
        src = open(path, encoding='utf-8').read().split('\n')
        for ln in sorted(lines, reverse=True):
            idx = ln - 1
            if 0 <= idx < len(src):
                text = src[idx].strip()
                if text.startswith('public ') and text.endswith(';'):
                    del src[idx]
                    removed += 1
                else:
                    kept += 1
                    print('not a field: %s:%d: %s' % (fname, ln, text[:90]))
        open(path, 'w', encoding='utf-8').write('\n'.join(src))
    print('removed fields:', removed, 'kept lines:', kept, 'files touched:', len(hits))


if __name__ == '__main__':
    main()
