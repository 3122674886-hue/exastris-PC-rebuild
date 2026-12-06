"""Convert the fitted layouts into Unity TypeTree nodes.

Unity's TypeTree is a flat, level-indented node list:

    {"m_Type": "MonoBehaviour", "m_Name": "Base", "m_Level": 0, "m_MetaFlag": 0x4000}
    {"m_Type": "PPtr<GameObject>", "m_Name": "m_GameObject", "m_Level": 1, ...}
    ...

That is the shape AssetStudio / AssetsTools / AssetRipper exchange (see the
bundled TypeTreeGeneratorAPI, whose node struct is exactly m_Type/m_Name/
m_Level/m_MetaFlag).  This script rebuilds that list from out/p2/tt/typetree.json
so the layouts we proved against real bytes can be handed to an importer.

    python work/tt_to_unity.py

Writes out/p2/tt/typetree_unity.json:
    {"Assembly-CSharp": {"HGLodGroup": [node, ...], ...}, ...}
Assembly is always Assembly-CSharp here because every fitted class is a game
script; the decoder never needed the assembly name to resolve a class.

Node flags follow what Unity 2020.3 itself emitted for the probe bundle built in
D:\\tools\\test\\p4ttyp (see work/ttimp_canon.py):
    vector           0x8000  (anyChildUsesAlignBytes, NOT alignBytes)
    Array (prim)     0x4000        Array (struct) 0x8000     Array (string) 0xc000
    size             0x0           data (prim)    0x0        data (struct)  0x8000
    m_ByteSize       real size for prims / PPtr, -1 for string, vector, struct
    m_TypeFlags      1 on Array nodes, 0 elsewhere
Strings keep the layout the game's own bundles proved readable (0x4000 family);
Unity's probe writes 0x88001/0x84001/0x80001/0x80001 for top-level strings and
0x8000/0x4001/0x1/0x1 for strings nested in a struct -- both decode identically
in AssetRipper, so the working encoding is left alone.
"""
import json, os, shutil
ROOT = r'D:\Desktop\ExAstris'
IN = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json')
OUT = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json')
BACKUP = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity_prev.json')

ALIGN = 0x4000            # kAlignBytes: this node is followed by padding
ANY_CHILD_ALIGN = 0x8000  # a child needs alignment

PRIM = {
    'bool': 'UInt8', 'byte': 'UInt8', 'sbyte': 'SInt8', 'char': 'char',
    'short': 'SInt16', 'ushort': 'UInt16', 'int': 'int', 'uint': 'unsigned int',
    'long': 'SInt64', 'ulong': 'UInt64', 'float': 'float', 'double': 'double',
}
PRIM_SIZE = {
    'bool': 1, 'byte': 1, 'sbyte': 1, 'char': 1, 'short': 2, 'ushort': 2,
    'int': 4, 'uint': 4, 'float': 4, 'long': 8, 'ulong': 8, 'double': 8,
    'UInt8': 1, 'SInt8': 1, 'SInt16': 2, 'UInt16': 2, 'unsigned int': 4,
    'SInt64': 8, 'UInt64': 8,
}


def align_up(v, a):
    return (v + a - 1) & ~(a - 1)


class Builder:
    def __init__(self):
        self.nodes = []

    def add(self, level, mtype, name, metaflag=0, size=0, tflags=0):
        self.nodes.append({'m_Type': mtype, 'm_Name': name, 'm_Level': level,
                           'm_MetaFlag': metaflag, 'm_ByteSize': size,
                           'm_TypeFlags': tflags})

    def pptr(self, level, name, target):
        self.add(level, f'PPtr<{target}>', name, 0, 12)
        self.add(level + 1, 'int', 'm_FileID', 0, 4)
        self.add(level + 1, 'SInt64', 'm_PathID', 0, 8)

    def string(self, level, name):
        self.add(level, 'string', name, ALIGN, -1)
        self.add(level + 1, 'Array', 'Array', ALIGN, -1, 1)
        self.add(level + 2, 'int', 'size', 0, 4)
        self.add(level + 2, 'char', 'data', ALIGN, 1)

    def field(self, level, node):
        """Emit one field; returns the index of the node that may need align."""
        kind = node['kind']
        name = node['name']
        if kind == 'prim':
            tname = node.get('type') or node.get('cls') or 'int'
            self.add(level, PRIM.get(tname, 'int'), name, 0,
                     PRIM_SIZE.get(tname, 4))
            return len(self.nodes) - 1
        if kind == 'pptr':
            self.pptr(level, name, node.get('type') or 'Object')
            return len(self.nodes) - 1
        if kind == 'string':
            self.string(level, name)
            return len(self.nodes) - 1
        if kind == 'array':
            elem = node['elem']
            ek = elem.get('kind')
            # Unity: the vector node itself only carries anyChildUsesAlignBytes;
            # the Array gets align (prims), anyChildAlign (structs) or both
            # (strings); size/data carry no flag of their own.
            arr_flag = {'prim': ALIGN, 'struct': ANY_CHILD_ALIGN,
                        'string': ALIGN | ANY_CHILD_ALIGN}.get(ek, ALIGN)
            self.add(level, 'vector', name, ANY_CHILD_ALIGN, -1)
            self.add(level + 1, 'Array', 'Array', arr_flag, -1, 1)
            self.add(level + 2, 'int', 'size', 0, 4)
            if ek == 'struct':
                self.add(level + 2, elem.get('type', 'data'), 'data',
                         ANY_CHILD_ALIGN, -1)
                self.struct_body(level + 3, elem['fields'])
            elif ek == 'string':
                self.string(level + 2, 'data')
            else:
                self.field(level + 2, dict(elem, name='data'))
            return len(self.nodes) - 1
        if kind == 'struct':
            self.add(level, node.get('type', name), name, ANY_CHILD_ALIGN, -1)
            self.struct_body(level + 1, node['fields'])
            return len(self.nodes) - 1
        raise ValueError(f'unknown kind {kind}')

    def struct_body(self, level, fields):
        prev = None
        off = 0
        for f in fields:
            a = max(1, f.get('align', 1))
            if align_up(off, a) != off and prev is not None:
                self.nodes[prev]['m_MetaFlag'] |= ALIGN
            self.field(level, f)
            prev = len(self.nodes) - 1
            off = align_up(off, a) + f.get('size', 0)
        # a struct's own tail pads to 4 inside the parent
        if prev is not None and align_up(off, 4) != off:
            self.nodes[prev]['m_MetaFlag'] |= ALIGN


def main():
    trees = json.load(open(IN, encoding='utf-8'))
    if os.path.exists(OUT) and not os.path.exists(BACKUP):
        shutil.copyfile(OUT, BACKUP)
        print('backup ->', BACKUP)
    out = {}
    for full, v in trees.items():
        b = Builder()
        b.add(0, 'MonoBehaviour', 'Base', ALIGN, -1)
        b.pptr(1, 'm_GameObject', 'GameObject')
        b.add(1, 'UInt8', 'm_Enabled', ALIGN, 1)
        b.pptr(1, 'm_Script', 'MonoScript')
        b.string(1, 'm_Name')
        b.struct_body(1, v['fields'])
        out[full] = b.nodes
    json.dump({'Assembly-CSharp': out}, open(OUT, 'w', encoding='utf-8'),
              ensure_ascii=False, indent=1)
    n = sum(len(v) for v in out.values())
    print(f'{len(out)} classes, {n} nodes -> {OUT}')


if __name__ == '__main__':
    main()
