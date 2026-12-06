"""Inject TypeTrees (engine classes from UnityPy's TPK + our synthesized MonoBehaviours)
into a bundle, then rewrite it uncompressed so stock tools can read it.

    python work/tt_inject2.py <bundle> <out.ab> [--limit-class CLASS]

Engine classes get the official tree from `UnityPy.helpers.Tpk.get_typetree_node`
(the bundled `lzma.tpk` database). classID 114 gets the tree we fitted, looked up
through the `mb` table of `out/p2/exastris.sqlite`.

Object payloads are copied verbatim: UnityPy only rewrites the metadata section
(`ObjectReader.write` re-reads raw bytes when the object was never parsed).
"""
import argparse, json, os, sqlite3, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
from UnityPy.helpers.TypeTreeNode import TypeTreeNode
from UnityPy.helpers.Tpk import get_typetree_node

TREES = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json'),
                       encoding='utf-8'))['Assembly-CSharp']
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
SOURCES = (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'),
           os.path.join(ROOT, 'raw', 'apk_ab'))


def resolve(bundle):
    for base in SOURCES:
        p = os.path.join(base, bundle)
        if os.path.exists(p):
            return p
    raise FileNotFoundError(bundle)


SIZES = {
    'char': 1, 'UInt8': 1, 'SInt8': 1, 'UInt16': 2, 'SInt16': 2,
    'int': 4, 'unsigned int': 4, 'float': 4, 'SInt64': 8, 'UInt64': 8, 'double': 8,
}


def build(nodes):
    root, stack = None, []
    for i, n in enumerate(nodes):
        node = TypeTreeNode(
            m_Level=n['m_Level'], m_Type=n['m_Type'], m_Name=n['m_Name'],
            m_ByteSize=SIZES.get(n['m_Type'], 0), m_Version=1, m_TypeFlags=0,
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


BUILT = {}


def normalize(node):
    """TPK nodes leave several blob fields as None; the writer packs raw ints."""
    for nd in node.traverse():
        for k in ('m_TypeFlags', 'm_VariableCount', 'm_RefTypeHash', 'm_ByteSize'):
            if getattr(nd, k, None) is None:
                setattr(nd, k, 0)
    return node


HEADER = [
    {'m_Level': 0, 'm_Type': 'MonoBehaviour', 'm_Name': 'Base', 'm_MetaFlag': 0x4000},
    {'m_Level': 1, 'm_Type': 'PPtr<GameObject>', 'm_Name': 'm_GameObject', 'm_MetaFlag': 0},
    {'m_Level': 2, 'm_Type': 'int', 'm_Name': 'm_FileID', 'm_MetaFlag': 0},
    {'m_Level': 2, 'm_Type': 'SInt64', 'm_Name': 'm_PathID', 'm_MetaFlag': 0},
    {'m_Level': 1, 'm_Type': 'UInt8', 'm_Name': 'm_Enabled', 'm_MetaFlag': 0x4000},
    {'m_Level': 1, 'm_Type': 'PPtr<MonoScript>', 'm_Name': 'm_Script', 'm_MetaFlag': 0},
    {'m_Level': 2, 'm_Type': 'int', 'm_Name': 'm_FileID', 'm_MetaFlag': 0},
    {'m_Level': 2, 'm_Type': 'SInt64', 'm_Name': 'm_PathID', 'm_MetaFlag': 0},
    {'m_Level': 1, 'm_Type': 'string', 'm_Name': 'm_Name', 'm_MetaFlag': 0x4000},
    {'m_Level': 2, 'm_Type': 'Array', 'm_Name': 'Array', 'm_MetaFlag': 0x4000},
    {'m_Level': 3, 'm_Type': 'int', 'm_Name': 'size', 'm_MetaFlag': 0},
    {'m_Level': 3, 'm_Type': 'char', 'm_Name': 'data', 'm_MetaFlag': 0},
]
_HEADER_TREE = None


_NATIVE = {}


def _native_tree(cid):
    """Authoritative engine tree lifted from a Unity 2020.3.45 bundle we built ourselves."""
    if cid in _NATIVE:
        return _NATIVE[cid]
    import json, os
    path = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                        'out', 'p2', 'tt', 'native_%d.json' % cid)
    tree = None
    if os.path.exists(path):
        try:
            tree = build(json.load(open(path)))
        except Exception:
            tree = None
    _NATIVE[cid] = tree
    return tree


def header_tree():
    """Fallback for MonoBehaviours we could not fit: read the 28-byte header only."""
    global _HEADER_TREE
    if _HEADER_TREE is None:
        _HEADER_TREE = build(HEADER)
    return _HEADER_TREE


def our_tree(cls):
    if cls not in BUILT:
        BUILT[cls] = build(TREES[cls]) if cls in TREES else None
    return BUILT[cls]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundle')
    ap.add_argument('out')
    args = ap.parse_args()

    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    by_pid = {}
    asm_of = {}
    # the mb table keys bundles lower-cased with forward slashes; a case mismatch
    # silently matches nothing and every class-114 type falls back to the TPK tree
    bundle_key = args.bundle.replace(chr(92), chr(47)).lower()
    for pid, cls, ns, asm in con.execute('select path_id, cls, ns, asm from mb where bundle=?', (bundle_key,)):
        by_pid[pid] = f'{ns}.{cls}' if ns else cls
        asm_of[pid] = asm

    src = resolve(args.bundle)
    env = UnityPy.load(src)
    bf = next(iter(env.files.values()))
    injected, skipped = 0, []
    files = {}
    for o in env.objects:
        files[id(o.assets_file)] = o.assets_file
    # Files nobody references still get their types written into the metadata blob.
    for f in bf.files.values():
        if hasattr(f, 'types') and getattr(f, 'types', None):
            files[id(f)] = f
    for sf in files.values():
        ver_obj = sf.version
        if isinstance(ver_obj, str):
            from UnityPy.helpers.UnityVersion import UnityVersion as _UV
            try:
                ver_obj = _UV.from_str(ver_obj)
            except Exception:
                pass
        # Which script each MonoBehaviour type belongs to (one type may cover many objects).
        type_cls = {}
        for pid, obj in sf.objects.items():
            if obj.serialized_type is not None and by_pid.get(pid):
                type_cls.setdefault(id(obj.serialized_type), by_pid[pid])
        all_types = list(sf.types) + [t for t in (sf.ref_types or [])
                                      if all(t is not x for x in sf.types)]
        for t in all_types:
            if t.class_id < 0 and t.node is not None:
                continue  # placeholder entry, node copied after the real types are done
        for t in all_types:
            cid = t.class_id
            if getattr(t, 'type_dependencies', None) is None:
                t.type_dependencies = []
            tree = None
            if cid == 114:
                cls = type_cls.get(id(t))
                for cand in (cls, cls.rsplit('.', 1)[-1] if cls else None):
                    if cand and our_tree(cand) is not None:
                        tree = our_tree(cand)
                        break
                if tree is None:
                    skipped.append((cid, cls))
                    tree = header_tree()
            else:
                injected += 1
            if tree is None and cid >= 0:
                nat = _native_tree(cid)
                if nat is not None:
                    tree = nat

                try:
                    tree = get_typetree_node(cid, ver_obj)
                except Exception as exc:  # unknown class id for this engine version
                    skipped.append((cid, f'TPK:{exc}'))
                    tree = header_tree()
            t.node = normalize(tree) if tree is not None else None
            if t.node is not None:
                injected += 1
        # Placeholder reference types (class_id == -1) reuse a MonoBehaviour tree.
        ref_t = next((t for t in all_types if t.class_id == 114 and t.node is not None), None)
        ref_full = type_cls.get(id(ref_t)) if ref_t is not None else None
        for t in all_types:
            if t.class_id < 0:
                if ref_t is not None:
                    t.node = ref_t.node
                if ref_full:
                    ns_, _, cls_ = ref_full.rpartition('.')
                    t.m_ClassName = cls_ or ref_full
                    t.m_NameSpace = ns_ or ''
                    t.m_AssemblyName = 'Assembly-CSharp.dll'
        sf._enable_type_tree = True
    data = bf.save(packer='none')
    open(args.out, 'wb').write(data)
    print(f'metadata rewritten: {injected} types, {len(skipped)} fell back to TPK '
          f'({skipped[:5]}), {len(data)} bytes -> {args.out}')


if __name__ == '__main__':
    main()
