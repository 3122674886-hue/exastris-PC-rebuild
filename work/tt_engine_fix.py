"""Repair TPK engine TypeTrees that don't match this game's objects byte-for-byte.

    python work/tt_engine_fix.py [classes...]

For every engine class found in a sample of bundles the TPK tree is tested against
real objects (`TypeTreeHelper.read_typetree` with check_read=True). On failure the
script tries a small set of repairs -- insert one 4-byte pad field / drop one field --
and keeps the first candidate that makes every sampled object parse exactly.

Result: `out/p2/tt/engine_fix.json` = {classID: [flat nodes]} plus a human report.
"""
import json, os, sys, gc
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
from UnityPy.helpers.Tpk import get_typetree_node
from UnityPy.helpers.TypeTreeNode import TypeTreeNode

SOURCES = (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'),
           os.path.join(ROOT, 'raw', 'apk_ab'))
OUT = os.path.join(ROOT, 'out', 'p2', 'tt', 'engine_fix.json')

# small bundles that between them carry the common engine classes
SAMPLE_BUNDLES = [
    'assets/artres/env/c00/c00_poi_train/prefab/p_c00_pillar_001.prefab.ab',
    'assets/res/prefabs/levelobject/dialoguewaypoints/dwp_scene_talk_sample.prefab.ab',
    'assets/res/prefabs/levelobject/gameplay/p_lo_butterflybirheffect.prefab.ab',
    'assets/res/prefabs/levelobject/gameplay/levelinteractables/p_li_gravityportal.prefab.ab',
    'assets/res/ui/panels/battlemainpanel.prefab.ab',
]


def flatten(node):
    """TypeTreeNode -> flat node dicts that tt_inject2 can rebuild."""
    out = []
    for nd in node.traverse():
        out.append({'m_Level': nd.m_Level, 'm_Type': nd.m_Type, 'm_Name': nd.m_Name,
                    'm_MetaFlag': int(nd.m_MetaFlag or 0)})
    return out


def clone(node):
    """Deep copy of a TPK node (children included)."""
    new = TypeTreeNode(
        m_Level=node.m_Level, m_Type=node.m_Type, m_Name=node.m_Name,
        m_ByteSize=int(node.m_ByteSize or 0), m_Version=int(node.m_Version or 1),
        m_TypeFlags=int(node.m_TypeFlags or 0), m_VariableCount=0,
        m_Index=int(node.m_Index or 0), m_MetaFlag=int(node.m_MetaFlag or 0),
        m_RefTypeHash=0, m_Children=[])
    for ch in node.m_Children:
        new.m_Children.append(clone(ch))
    return new


def renumber(node):
    i = 0
    for nd in node.traverse():
        nd.m_Index = i
        i += 1
    return node


def pad_node(depth):
    return TypeTreeNode(m_Level=depth, m_Type='int', m_Name='m_UnityPyPad',
                        m_ByteSize=4, m_Version=1, m_TypeFlags=0, m_VariableCount=0,
                        m_Index=0, m_MetaFlag=0x4000, m_RefTypeHash=0, m_Children=[])


def load_samples():
    """{class_id: [(bytes, unity_version)]} from a handful of small bundles."""
    seen = {}
    for rel in SAMPLE_BUNDLES:
        path = next((os.path.join(b, rel) for b in SOURCES
                     if os.path.exists(os.path.join(b, rel))), None)
        if not path:
            print('missing bundle', rel)
            continue
        env = UnityPy.load(path)
        for o in env.objects:
            cid = o.class_id
            lst = seen.setdefault(cid, [])
            if len(lst) >= 6:
                continue
            try:
                pids = set(o.assets_file.objects.keys())
            except Exception:
                pids = set()
            lst.append((o, o.assets_file.version, pids))
        del env
        gc.collect()
    return seen


import math


def _plausible(value, pids):
    """Reject decodes whose PPtrs dangle or whose numbers are absurd."""
    if isinstance(value, dict):
        if 'm_PathID' in value and 'm_FileID' in value:
            if value.get('m_FileID') == 0 and value['m_PathID'] not in (0, -1) and pids                     and value['m_PathID'] not in pids:
                return False
            return True
        return all(_plausible(v, pids) for v in value.values())
    if isinstance(value, list):
        return all(_plausible(v, pids) for v in value)
    if isinstance(value, float):
        return math.isfinite(value) and abs(value) < 1e12
    if isinstance(value, str):
        return len(value) < 4096 and all(31 < ord(c) < 0x10000 for c in value)
    return True


def reads(node, obj, version, pids):
    try:
        obj.reset()
        data = obj.read_typetree(nodes=node, check_read=True)
    except Exception:
        return False
    return _plausible(data, pids)


def repair(cid, samples):
    base = clone(get_typetree_node(cid, samples[0][1]))
    if all(reads(base, s[0], s[1], s[2]) for s in samples):
        return 'ok', base

    kids = base.m_Children

    def build(children):
        root = clone(base)
        root.m_Children = children
        for ch in children:
            ch.m_Level = 1
        return renumber(root)

    # 1) insert a 4-byte pad at each seam
    for i in range(len(kids) + 1):
        cand = build([clone(c) for c in kids[:i]] + [pad_node(1)] + [clone(c) for c in kids[i:]])
        if all(reads(cand, s[0], s[1], s[2]) for s in samples):
            return f'insert pad at {i}', cand
    # 2) drop one field
    for i in range(len(kids)):
        cand = build([clone(c) for c in kids[:i]] + [clone(c) for c in kids[i + 1:]])
        if all(reads(cand, s[0], s[1], s[2]) for s in samples):
            return f'drop {kids[i].m_Name}', cand
    # 3) both: drop + pad
    for i in range(len(kids)):
        rest = [clone(c) for c in kids[:i]] + [clone(c) for c in kids[i + 1:]]
        for j in range(len(rest) + 1):
            cand = build(rest[:j] + [pad_node(1)] + rest[j:])
            if all(reads(cand, s[0], s[1], s[2]) for s in samples):
                return f'drop {kids[i].m_Name} + pad at {j}', cand
    return 'unfixable', base


def main():
    wanted = [int(x) for x in sys.argv[1:] if x.isdigit()] or None
    samples = load_samples()
    print(f'classes sampled: {len(samples)}')
    fixes, report = {}, []
    for cid, objs in sorted(samples.items()):
        if wanted and cid not in wanted:
            continue
        if cid == 114:
            continue  # our own trees, handled elsewhere
        status, node = repair(cid, objs)
        name = node.m_Type
        report.append(f'{cid:>4} {name:<30} objs={len(objs):<3} {status}')
        if status != 'ok' and status != 'unfixable':
            fixes[str(cid)] = flatten(node)
        print(report[-1])
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    json.dump(fixes, open(OUT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    open(os.path.join(os.path.dirname(OUT), 'engine_fix.txt'), 'w', encoding='utf-8').write('\n'.join(report))
    print(f'wrote {len(fixes)} fixes -> {OUT}')


if __name__ == '__main__':
    main()
