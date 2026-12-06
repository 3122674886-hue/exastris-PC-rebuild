"""Inject our synthesized TypeTree into a real bundle so a third-party reader can use it.

    python work/tt_inject.py <bundle> <Full.Class.Name> <out.ab>

The bundle is rewritten uncompressed (the game's own blocks use a non-standard LZ4
variant that stock tools reject). Afterwards UnityPy -- an independent typetree
reader -- must be able to decode the object's fields from the injected tree.
"""
import json, os, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
from UnityPy.helpers.TypeTreeNode import TypeTreeNode

TREES = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json'),
                       encoding='utf-8'))['Assembly-CSharp']


def build(nodes):
    """Flat m_Level list -> TypeTreeNode tree."""
    root = None
    stack = []
    for i, n in enumerate(nodes):
        node = TypeTreeNode(
            m_Level=n['m_Level'],
            m_Type=n['m_Type'],
            m_Name=n['m_Name'],
            m_ByteSize=0,
            m_Version=1,
            m_TypeFlags=0,
            m_VariableCount=None,
            m_Index=i,
            m_MetaFlag=n['m_MetaFlag'],
            m_Children=[],
        )
        while stack and stack[-1].m_Level >= node.m_Level:
            stack.pop()
        if stack:
            stack[-1].m_Children.append(node)
        else:
            root = root or node
        stack.append(node)
    return root


def main():
    bundle, cls, out = sys.argv[1], sys.argv[2], sys.argv[3]
    path = next(os.path.join(b, bundle) for b in
                (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'),
                 os.path.join(ROOT, 'raw', 'apk_ab'))
                if os.path.exists(os.path.join(b, bundle)))
    tree = build(TREES[cls])
    env = UnityPy.load(path)
    bf = next(iter(env.files.values()))
    hit = 0
    for cab, sf in bf.files.items():
        types = getattr(sf, 'm_Types', None) or []
        for o in sf.objects.values():
            if o.class_id != 114:
                continue
            o.type.node = tree
            hit += 1
        if hit:
            sf._enable_type_tree = True
    data = bf.save(packer='none')
    open(out, 'wb').write(data)
    print(f'injected {hit} MonoBehaviour types, wrote {len(data)} bytes -> {out}')


if __name__ == '__main__':
    main()
