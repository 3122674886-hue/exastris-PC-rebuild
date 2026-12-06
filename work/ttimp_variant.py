"""Inject a *variant* of the generated TypeTree, to isolate which node detail an
importer actually depends on.

    python work/ttimp_variant.py <bundle> <out.ab> [--int-sint32] [--canon-flags]
                                 [--strip-self-align] [--bytesize]

Why: AssetRipper wrote `rendererMappingList: 00000000` (a hex blob) instead of
`- 0`, i.e. it did not recognise our `int` array element as an integer.  The
canonical Unity spelling of a 4-byte signed int in a TypeTree is `SInt32`
(UnityPy's TPK database uses `int` only for PPtr.m_FileID and a few fields), and
the canonical flag layout puts kAlignBytes (0x4000) on the `Array` node only,
not on `vector` / `string` / the `char` data node.  This script flips one knob at
a time so the effect can be measured on a real AssetRipper export.

`--bytesize` fills m_ByteSize for every node (prims from size, string/vector/
struct = -1 as Unity writes them) instead of the 0 that tt_inject2 uses for
non-primitives.
"""
import argparse, json, os, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import tt_inject2 as I

TREES_PATH = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json')
ALIGN = 0x4000


def load_trees():
    return json.load(open(TREES_PATH, encoding='utf-8'))['Assembly-CSharp']


def parent_types(nodes):
    """index -> parent index (level based), for single-bundle node lists."""
    par = {}
    stack = []
    for i, n in enumerate(nodes):
        while stack and nodes[stack[-1]]['m_Level'] >= n['m_Level']:
            stack.pop()
        par[i] = stack[-1] if stack else None
        stack.append(i)
    return par


def transform(nodes, opt):
    nodes = [dict(n) for n in nodes]
    par = parent_types(nodes)
    for i, n in enumerate(nodes):
        t = n['m_Type']
        pt = nodes[par[i]]['m_Type'] if par[i] is not None else None
        if opt.int_sint32 and t == 'int' and not (pt or '').startswith('PPtr<'):
            n['m_Type'] = 'SInt32'
        if opt.strip_self_align:
            # canonical: kAlignBytes lives on the Array node only
            if t in ('string', 'vector'):
                n['m_MetaFlag'] &= ~ALIGN
            elif t == 'char' and n['m_Name'] == 'data':
                n['m_MetaFlag'] &= ~ALIGN
        if opt.canon_flags and t in ('vector', 'Array', 'int', 'char') and n['m_Name'] in ('Array', 'size', 'data'):
            n['m_MetaFlag'] |= 0x41
    return nodes


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundle')
    ap.add_argument('out')
    ap.add_argument('--int-sint32', action='store_true')
    ap.add_argument('--canon-flags', action='store_true')
    ap.add_argument('--strip-self-align', action='store_true')
    ap.add_argument('--bytesize', action='store_true')
    a = ap.parse_args()

    trees = load_trees()
    if a.int_sint32:
        I.SIZES['SInt32'] = 4
    I.TREES = {k: transform(v, a) for k, v in trees.items()}
    if a.bytesize:
        # monkeypatch build's SIZES fallback: string/vector/struct -> -1
        orig_build = I.build

        def build(nodes):
            root, stack = None, []
            from UnityPy.helpers.TypeTreeNode import TypeTreeNode
            for i, n in enumerate(nodes):
                size = I.SIZES.get(n['m_Type'], -1)
                node = TypeTreeNode(
                    m_Level=n['m_Level'], m_Type=n['m_Type'], m_Name=n['m_Name'],
                    m_ByteSize=size, m_Version=1, m_TypeFlags=0,
                    m_VariableCount=0, m_Index=i, m_MetaFlag=n['m_MetaFlag'],
                    m_RefTypeHash=0, m_Children=[])
                while stack and stack[-1].m_Level >= node.m_Level:
                    stack.pop()
                if stack:
                    stack[-1].m_Children.append(node)
                elif root is None:
                    root = node
                stack.append(node)
            return root
        I.build = build
    sys.argv = ['tt_inject2', a.bundle, a.out]
    I.main()


if __name__ == '__main__':
    main()
