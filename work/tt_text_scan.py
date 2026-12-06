"""Locate FontData inside UnityEngine.UI.Text payloads by plausibility."""
import sys, os, json, struct

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')]

SPEC = [  # (name, fmt, size)
    ('m_Font', '<Iq', 12),
    ('m_FontSize', '<i', 4),
    ('m_FontStyle', '<i', 4),
    ('m_BestFit', '<B', 1),
    ('m_CustomBestFit', '<B', 1),
    ('m_MinSize', '<i', 4),
    ('m_MaxSize', '<i', 4),
    ('m_Alignment', '<i', 4),
    ('m_AlignByGeometry', '<B', 1),
    ('m_RichText', '<B', 1),
    ('m_HorizontalOverflow', '<i', 4),
    ('m_VerticalOverflow', '<i', 4),
    ('m_LineSpacing', '<f', 4),
]


def decode(b, start):
    pos = start
    vals = {}
    for name, fmt, size in SPEC:
        pos = (pos + 3) & ~3 if size == 4 else pos
        if pos + size > len(b):
            return None, None
        got = struct.unpack_from(fmt, b, pos)
        vals[name] = got if len(got) > 1 else got[0]
        pos += size
    return vals, pos


def score(v):
    s = 0
    fid, pid = v['m_Font']
    if fid in (0, 1) and abs(pid) < 2 ** 63:
        s += 1
    if 0 < v['m_FontSize'] <= 300:
        s += 1
    if 0 <= v['m_FontStyle'] <= 8:
        s += 1
    if v['m_BestFit'] in (0, 1) and v['m_CustomBestFit'] in (0, 1):
        s += 1
    if 0 <= v['m_MinSize'] <= v['m_MaxSize'] <= 500:
        s += 2
    if 0 <= v['m_Alignment'] <= 8:
        s += 1
    if v['m_AlignByGeometry'] in (0, 1) and v['m_RichText'] in (0, 1):
        s += 1
    if v['m_HorizontalOverflow'] in (0, 1) and v['m_VerticalOverflow'] in (0, 1):
        s += 1
    if 0 <= v['m_LineSpacing'] <= 3:
        s += 1
    return s


def main():
    rows = [json.loads(l) for l in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'),
                                        encoding='utf-8')]
    for s in sorted([x for x in rows if x['cls'] == 'Text'], key=lambda x: x['size']):
        b = bytes.fromhex(s['hex'])
        best = []
        for start in range(64, 130):
            v, end = decode(b, start)
            if not v:
                continue
            sc = score(v)
            # m_Text length must sit right after FontData (modulo 4-align)
            tail = end
            if tail + 4 <= len(b):
                n = struct.unpack_from('<i', b, tail)[0]
                if 0 <= n <= len(b) - tail - 4:
                    sc += 2
            best.append((sc, start, end, v['m_FontSize'], v['m_MaxSize'], v['m_LineSpacing'],
                         v['m_Alignment']))
        best.sort(reverse=True)
        print(s['size'], best[:3])


if __name__ == '__main__':
    main()
