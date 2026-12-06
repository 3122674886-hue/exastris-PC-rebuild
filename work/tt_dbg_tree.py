"""Debug helper: dump a TPK engine tree with byte offsets, and/or our exported nodes.

    python work/tt_dbg_tree.py tpk <bundle> <classID>
    python work/tt_dbg_tree.py ours <Class> <field path...>
"""
import os, sys, json
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
from UnityPy.helpers.Tpk import get_typetree_node

SIZES = {'char': 1, 'UInt8': 1, 'SInt8': 1, 'UInt16': 2, 'SInt16': 2, 'int': 4,
         'unsigned int': 4, 'float': 4, 'SInt64': 8, 'UInt64': 8, 'double': 8, 'bool': 1}


def walk(node, depth=0):
    lines = []
    for nd in node.traverse():
        lines.append(f"{'  ' * nd.m_Level}{nd.m_Type} {nd.m_Name} "
                     f"size={nd.m_ByteSize} flag={nd.m_MetaFlag:#x} idx={nd.m_Index} lvl={nd.m_Level}")
    return lines


def tpk(bundle, cid):
    path = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab', bundle)
    env = UnityPy.load(path)
    sf = next(iter(next(iter(env.files.values())).files.values()))
    print('unity version', sf.version, 'file version', sf.header.version)
    node = get_typetree_node(int(cid), sf.version)
    print('\n'.join(walk(node)))
    for pid, o in sf.objects.items():
        if o.class_id == int(cid):
            print('object', pid, 'bytes', o.byte_size)
            o.reset()
            data = o.reader.read(o.byte_size)
            print(data[:64].hex(' '))
            break


def ours(cls, *path):
    T = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json'),
                       encoding='utf-8'))['Assembly-CSharp']
    nodes = T[cls]
    want = list(path)
    stack = []
    for n in nodes:
        lvl = n['m_Level']
        while stack and stack[-1]['m_Level'] >= lvl:
            stack.pop()
        names = [s['m_Name'] for s in stack] + [n['m_Name']]
        if not want or names[-len(want):] == want or (len(names) >= len(want) and names[-len(want):] == want):
            print(f"{'  ' * lvl}{n['m_Type']} {n['m_Name']} flag={n['m_MetaFlag']:#x}")
        stack.append(n)


if __name__ == '__main__':
    if sys.argv[1] == 'tpk':
        tpk(sys.argv[2], sys.argv[3])
    else:
        ours(sys.argv[2], *sys.argv[3:])
