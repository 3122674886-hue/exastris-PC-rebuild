"""TypeTree synthesis from IL2CPP metadata.

The game strips TypeTrees, so MonoBehaviour layouts have to be rebuilt from the
IL2CPP metadata we recovered.  This module knows the three pieces needed:

  * which fields of a class actually get serialized (Unity's rules),
  * how each C# type maps onto Unity's serialized layout (size + alignment),
  * how to walk that layout over a byte buffer to decode values.

Unity's serialization rules used here (Unity 2020.3):
  - the object header for a MonoBehaviour is
        PPtr m_GameObject (12) | bool m_Enabled (1 + 3 pad)
        PPtr m_Script (12) | string m_Name
  - fields are serialized base class first, then declaration order;
  - a field is dropped when its type cannot be serialized: interfaces,
    delegates, pointers, static/fixed buffers, classes not deriving from
    UnityEngine.Object, generic types other than List<T>/T[];
  - bool is 1 byte, enums are their underlying integer, PPtr is 12 bytes
    (align 4), string is 4-byte length + bytes aligned to 4, arrays are
    4-byte count + elements aligned to 4;
  - each field is placed at the next offset aligned to the field alignment,
    and the whole object is padded to a 4-byte boundary.
"""
import re
import struct

PRIM_SIZE = {
    'bool': (1, 1), 'char': (2, 2), 'sbyte': (1, 1), 'byte': (1, 1),
    'short': (2, 2), 'ushort': (2, 2), 'int': (4, 4), 'uint': (4, 4),
    'long': (8, 8), 'ulong': (8, 8), 'float': (4, 4), 'double': (8, 8),
    'System.IntPtr': (8, 8), 'System.UIntPtr': (8, 8),
}

# Unity structs that appear as serialized fields of MonoBehaviours.
UNITY_STRUCTS = {
    'UnityEngine.Vector2': [('x', 'float'), ('y', 'float')],
    'UnityEngine.Vector3': [('x', 'float'), ('y', 'float'), ('z', 'float')],
    'UnityEngine.Vector4': [('x', 'float'), ('y', 'float'), ('z', 'float'), ('w', 'float')],
    'UnityEngine.Quaternion': [('x', 'float'), ('y', 'float'), ('z', 'float'), ('w', 'float')],
    'UnityEngine.Color': [('r', 'float'), ('g', 'float'), ('b', 'float'), ('a', 'float')],
    'UnityEngine.Color32': [('rgba', ('u8x4', 4, 1))],
    'UnityEngine.Rect': [('x', 'float'), ('y', 'float'), ('width', 'float'), ('height', 'float')],
    'UnityEngine.Bounds': [('m_Center', 'UnityEngine.Vector3'), ('m_Extent', 'UnityEngine.Vector3')],
    'UnityEngine.LayerMask': [('m_Mask', 'int')],
}

# Unity native base classes whose fields never appear in serialized data.
DELEGATES = {'System.Delegate', 'System.MulticastDelegate'}
UNITY_EVENT_BASES = {'UnityEngine.Events.UnityEventBase', 'UnityEngine.Events.UnityEvent'}

STOP_CLASSES = {
    'UnityEngine.Object', 'UnityEngine.Component', 'UnityEngine.Behaviour',
    'UnityEngine.MonoBehaviour', 'UnityEngine.ScriptableObject',
}

MAX_DEPTH = 12


class TypeNode:
    """One serialized field: name + kind + payload."""

    __slots__ = ('name', 'kind', 'size', 'align', 'children', 'elem', 'cls', 'offset')

    def __init__(self, name, kind, size=0, align=1, children=None, elem=None, cls=None):
        self.name = name
        self.kind = kind          # prim/string/pptr/array/struct/bytes
        self.size = size
        self.align = align
        self.children = children or []
        self.elem = elem
        self.cls = cls
        self.offset = 0

    def __repr__(self):
        if self.children:
            return f'{self.name}:{self.kind}[{len(self.children)}]'
        return f'{self.name}:{self.kind}({self.size})'


def align_up(v, a):
    return (v + a - 1) & ~(a - 1)


STATIC_RE = re.compile(r'^s_[A-Z]')


def is_static_name(name):
    """True for fields Unity conventionally declares static (s_Foo)."""
    return bool(STATIC_RE.match(name))


class TreeBuilder:
    """Builds serialized layouts out of metadata type definitions."""

    def __init__(self, meta, overrides=None):
        self.m = meta
        self._cache = {}
        self._by_name = None
        self._enum_under = {}
        self._inprogress = set()
        self._cycles = 0
        self.overrides = overrides or {}

    @classmethod
    def with_overrides(cls, meta, path):
        """Load hand-fitted field orders (see work/tt_overrides.json)."""
        import json, os
        if not os.path.exists(path):
            return cls(meta)
        return cls(meta, json.load(open(path, encoding='utf-8')))

    # ------------------------------------------------------------------ docs
    def by_name(self, full):
        if self._by_name is None:
            self._by_name = {}
            for i in range(self.m.n_types):
                self._by_name.setdefault(self.m.name(i), i)
        return self._by_name.get(full, -1)

    def resolve(self, cls, ns=''):
        """MonoScript gives a short class name plus namespace; map it to a typedef.

        Nested IL2CPP types use '/' where C# uses '+', so both spellings are tried.
        """
        if self._by_name is None:
            self.by_name('')
        candidates = []
        short = cls.replace('+', '/')
        if ns:
            candidates.append(f'{ns}.{short}')
            candidates.append(f'{ns}.{cls}')
        candidates.append(short)
        candidates.append(cls)
        for cand in candidates:
            i = self._by_name.get(cand)
            if i is not None:
                return i
        # fall back to a unique suffix match
        hits = [i for full, i in self._by_name.items()
                if full.endswith('.' + short) or full.endswith('.' + cls)]
        if len(hits) == 1:
            return hits[0]
        return -1

    def is_enum(self, tdef):
        if tdef in self._enum_under:
            return self._enum_under[tdef]
        res = None
        p = self.m.parent(tdef)
        hops = 0
        while p >= 0 and hops < 8:
            if self.m.name(p) == 'System.Enum':
                res = self.m.name(tdef)
                break
            p = self.m.parent(p)
            hops += 1
        self._enum_under[tdef] = res
        return res

    def is_valuetype(self, tdef):
        p, hops = self.m.parent(tdef), 0
        while p >= 0 and hops < 8:
            n = self.m.name(p)
            if n == 'System.ValueType':
                return True
            if n in ('System.Object', 'System.Enum'):
                return False
            p = self.m.parent(p)
            hops += 1
        return False

    def derives_from_unity_object(self, tdef, limit=16):
        p, hops = tdef, 0
        while p >= 0 and hops < limit:
            n = self.m.name(p)
            if n in STOP_CLASSES:
                return True
            p = self.m.parent(p)
            hops += 1
        return False

    def generic_of(self, ti):
        """-> (definition typedef index, [arg Il2CppType indices]) or (None, [])"""
        t = self.m.type_of_index(ti)
        if not t:
            return None, []
        data, _attrs, sw = t
        if sw != 0x15:
            return None, []
        o = self.m.v2o(data)
        if o is None:
            return None, []
        tp, ci = struct.unpack_from('<QQ', self.m.so, o)
        to = self.m.v2o(tp)
        td = -1
        if to is not None:
            d2, _a2, sw2 = self.m.type_at(to)
            if sw2 in (0x11, 0x12):
                td = d2
        args = []
        cip = self.m.v2o(ci)
        if cip is not None:
            # Il2CppGenericInst { uint32 type_argc; Il2CppType** type_argv; }
            argc = struct.unpack_from('<I', self.m.so, cip)[0]
            argv = struct.unpack_from('<Q', self.m.so, cip + 8)[0]
            for k in range(min(argc, 6)):
                a = self.m.v2o(argv + k * 8)
                if a is None:
                    continue
                # argv holds Il2CppType* values
                tp2 = struct.unpack_from('<Q', self.m.so, a)[0]
                if self.m.v2o(tp2) is None:
                    # fallback: argv holds type indices
                    args.append(('idx', tp2))
                    continue
                args.append(('ptr', tp2))
        return td, args

    # ------------------------------------------------------------- type sizes
    def size_align_of_type_index(self, ti, depth=0):
        """-> TypeNode describing this type as a field (kind None if not serializable)."""
        t = self.m.type_of_index(ti)
        if not t:
            return None
        data, _attrs, sw = t
        if depth > MAX_DEPTH:
            return None
        # primitives
        if sw in (0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D):
            nm = {0x02: 'bool', 0x03: 'char', 0x04: 'sbyte', 0x05: 'byte', 0x06: 'short',
                  0x07: 'ushort', 0x08: 'int', 0x09: 'uint', 0x0A: 'long', 0x0B: 'ulong',
                  0x0C: 'float', 0x0D: 'double'}[sw]
            sz, al = PRIM_SIZE[nm]
            return TypeNode('', 'prim', sz, al, cls=nm)
        if sw == 0x0E:            # string
            return TypeNode('', 'string', 4, 4)
        if sw == 0x18 or sw == 0x19:   # IntPtr / UIntPtr -> not serialized
            return None
        if sw == 0x11 or sw == 0x12:   # valuetype / class
            tdef = data
            if not (0 <= tdef < self.m.n_types):
                return None
            return self.size_align_of_class(tdef, depth)
        if sw == 0x1D:            # SZARRAY
            elem = self._elem_from_ptr(data, depth + 1)
            if elem is None and self._is_class_ptr(data):
                # The declared element class is abstract with every field living
                # in subclasses (GamePlayTool.BaseModuleSpawn), so its layout is
                # unknowable.  What the blob actually holds there is a managed
                # reference table: int32 count, then per entry three strings
                # (class, namespace, assembly) - Unity writes that for types it
                # cannot resolve, e.g. "Terminus" / "UnityEngine.DMAT" /
                # "FAKE_ASM" in SceneItemSpawnNode.
                return TypeNode('', 'typeref', 4, 4, cls=self._class_name_of_ptr(data))
            if elem is None:
                return None
            return TypeNode('', 'array', 4, 4, elem=elem)
        if sw == 0x15:            # generic instance
            td, args = self.generic_of(ti)
            if td < 0:
                return None
            base = self.m.name(td)
            if base == 'System.Collections.Generic.List`1' and len(args) == 1:
                elem = self._elem_from_arg(args[0], depth + 1)
                if elem is None:
                    return None
                return TypeNode('', 'array', 4, 4, elem=elem)
            if base.endswith('[]'):
                return None
            # any other generic container (Dictionary, HashSet, custom<T>) is skipped
            return None
        return None

    def _class_name_of_ptr(self, ptr):
        """Best-effort fully qualified name of the class a type pointer denotes."""
        o = self.m.v2o(ptr)
        if o is None:
            return ''
        try:
            d, _at, sw = self.m.type_at(o)
            if sw == 0x12 and 0 <= d < self.m.n_types:
                return self.m.name(d) or ''
        except Exception:
            pass
        return ''

    def _is_class_ptr(self, ptr):
        """True when the SZARRAY element Il2CppType is a class, not a valuetype."""
        o = self.m.v2o(ptr)
        if o is None:
            return False
        d, _at, sw = self.m.type_at(o)
        if sw in (0x11, 0x12):
            return sw == 0x12
        p2, = struct.unpack_from('<Q', self.m.so, o)
        o2 = self.m.v2o(p2)
        if o2 is None:
            return False
        _d2, _a2, sw2 = self.m.type_at(o2)
        return sw2 == 0x12

    def _elem_from_ptr(self, ptr, depth):
        o = self.m.v2o(ptr)
        if o is None:
            return None
        # SZARRAY data points either at the element Il2CppType or at a pointer to it
        d, _at, sw = self.m.type_at(o)
        if sw in (0x11, 0x12, 0x0E) or sw in PRIM_SIZE or sw in (0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x15, 0x1D):
            return self._node_of_type_at(o, depth)
        # pointer to Il2CppType
        p2, = struct.unpack_from('<Q', self.m.so, o)
        o2 = self.m.v2o(p2)
        if o2 is None:
            return None
        return self._node_of_type_at(o2, depth)

    def _elem_from_arg(self, arg, depth):
        kind, val = arg
        if kind == 'ptr':
            o = self.m.v2o(val)
            if o is None:
                return None
            return self._node_of_type_at(o, depth)
        return self.size_align_of_type_index(val, depth)

    def _node_of_type_at(self, o, depth):
        d, _at, sw = self.m.type_at(o)
        if sw in (0x11, 0x12):
            return self.size_align_of_class(d, depth)
        if sw == 0x0E:
            return TypeNode('', 'string', 4, 4)
        if sw in (0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D):
            nm = {0x02: 'bool', 0x03: 'char', 0x04: 'sbyte', 0x05: 'byte', 0x06: 'short',
                  0x07: 'ushort', 0x08: 'int', 0x09: 'uint', 0x0A: 'long', 0x0B: 'ulong',
                  0x0C: 'float', 0x0D: 'double'}[sw]
            sz, al = PRIM_SIZE[nm]
            return TypeNode('', 'prim', sz, al, cls=nm)
        if sw == 0x1D:
            return TypeNode('', 'array', 4, 4, elem=self._elem_from_ptr(d, depth + 1))
        if sw == 0x15:
            td, args = self.generic_of(0)  # not applicable
            return None
        return None

    def size_align_of_class(self, tdef, depth=0):
        """Serialized layout of a class or struct (no MonoBehaviour header)."""
        if tdef in self._cache:
            return self._cache[tdef]
        if tdef in self._inprogress:
            # a type that contains itself cannot be laid out; the caller drops
            # that field, but the result must not be cached because it is only
            # valid for this recursion path
            self._cycles += 1
            return None
        self._inprogress.add(tdef)
        try:
            mark = self._cycles
            node = self._size_align_of_class(tdef, depth)
            if self._cycles != mark:
                # built while a cycle was cut, so its field list is incomplete
                self._cache.pop(tdef, None)
            return node
        finally:
            self._inprogress.discard(tdef)

    def _native_layout(self, name):
        """Native Unity types whose binary layout is fixed by the engine, not by the
        managed field list.  Getting these wrong shifts every field after them."""
        if name == 'UnityEngine.AnimationCurve':
            key = TypeNode('Keyframe', 'struct', 0, 4, children=[
                TypeNode('time', 'prim', 4, 4, cls='float'),
                TypeNode('value', 'prim', 4, 4, cls='float'),
                TypeNode('inSlope', 'prim', 4, 4, cls='float'),
                TypeNode('outSlope', 'prim', 4, 4, cls='float'),
                TypeNode('tangentMode', 'prim', 4, 4, cls='int'),
                TypeNode('weightedMode', 'prim', 4, 4, cls='int'),
                TypeNode('inWeight', 'prim', 4, 4, cls='float'),
                TypeNode('outWeight', 'prim', 4, 4, cls='float'),
            ], cls='UnityEngine.Keyframe')
            key.size, key.align = layout(key.children)
            node = TypeNode('', 'struct', 0, 4, children=[
                TypeNode('m_Curve', 'array', 4, 4, elem=key),
                TypeNode('m_PreInfinity', 'prim', 4, 4, cls='int'),
                TypeNode('m_PostInfinity', 'prim', 4, 4, cls='int'),
            ], cls=name)
            node.size, node.align = layout(node.children)
            return node
        if name == 'UnityEngine.Gradient':
            # color keys are RGBA + time, alpha keys are alpha + time
            ck = TypeNode('colorKey', 'struct', 20, 4, children=[
                TypeNode('r', 'prim', 4, 4, cls='float'),
                TypeNode('g', 'prim', 4, 4, cls='float'),
                TypeNode('b', 'prim', 4, 4, cls='float'),
                TypeNode('a', 'prim', 4, 4, cls='float'),
                TypeNode('time', 'prim', 4, 4, cls='float'),
            ], cls='UnityEngine.GradientColorKey')
            ak = TypeNode('alphaKey', 'struct', 8, 4, children=[
                TypeNode('alpha', 'prim', 4, 4, cls='float'),
                TypeNode('time', 'prim', 4, 4, cls='float'),
            ], cls='UnityEngine.GradientAlphaKey')
            node = TypeNode('', 'struct', 0, 4, children=[
                TypeNode('m_NumColorKeys', 'prim', 4, 4, cls='int'),
                TypeNode('m_NumAlphaKeys', 'prim', 4, 4, cls='int'),
                TypeNode('m_ColorKeys', 'array', 4, 4, elem=ck),
                TypeNode('m_AlphaKeys', 'array', 4, 4, elem=ak),
                TypeNode('m_Mode', 'prim', 4, 4, cls='int'),
            ], cls=name)
            node.size, node.align = layout(node.children)
            return node
        return None

    def _size_align_of_class(self, tdef, depth=0):
        name = self.m.name(tdef)
        native = self._native_layout(name)
        if native is not None:
            self._cache[tdef] = native
            return native
        # Unity built-in structs we know exactly
        if name in UNITY_STRUCTS:
            node = self._unity_struct(name, depth)
            self._cache[tdef] = node
            return node
        # enums become their underlying integer
        if self.is_enum(tdef):
            under = None
            for fname, ti, tok in self.m.fields(tdef):
                if fname == 'value__':
                    under = self.m.type_name(ti)
                    break
            sz, al = PRIM_SIZE.get(under or 'int', (4, 4))
            node = TypeNode(name, 'prim', sz, al, cls=under or 'int')
            node.name = ''
            self._cache[tdef] = node
            return node
        if self.derives_from_unity_object(tdef):
            node = TypeNode('', 'pptr', 12, 4, cls=name)
            self._cache[tdef] = node
            return node
        # Delegates and plain System.Object fields are never serialized; treating
        # them as inline structs (UnityAction is 48 bytes of two pointers) makes
        # every class that owns one unsolvable.
        if self.is_delegate(tdef) or name == 'System.Object':
            self._cache[tdef] = None
            return None
        # UnityEvent serialises as its persistent-call list: int count followed by
        # the calls.  Inlining the wrapper class instead would fix the field to a
        # constant size, which is wrong for every event that actually has calls.
        if self.derives_from(tdef, UNITY_EVENT_BASES):
            node = self._unity_event(tdef, depth)
            self._cache[tdef] = node
            return node
        # Plain classes are only serialized when marked [Serializable], which
        # IL2CPP strips, so they stay candidates: the layout search decides by
        # whether the bytes actually parse that way.
        fields = self.fields_of(tdef, depth + 1)
        if not fields:
            self._cache[tdef] = None
            return None
        node = TypeNode('', 'struct', 0, 1, children=fields, cls=name)
        sz, al = layout(fields)
        node.size, node.align = sz, al
        self._cache[tdef] = node
        return node

    def _unity_struct(self, name, depth):
        kids = []
        for fname, spec in UNITY_STRUCTS[name]:
            if isinstance(spec, tuple):
                kind, sz, al = spec
                kids.append(TypeNode(fname, kind, sz, al))
            else:
                sub = self.size_align_of_class(self.by_name(spec), depth + 1)
                sub = sub or TypeNode(fname, 'prim', 4, 4, cls='float')
                kids.append(TypeNode(fname, sub.kind, sub.size, sub.align, sub.children, sub.elem, sub.cls))
        node = TypeNode('', 'struct', 0, 1, children=kids, cls=name)
        node.size, node.align = layout(kids)
        return node

    def derives_from(self, tdef, names):
        if self.m.name(tdef) in names:
            return True
        return any(self.m.name(a) in names for a in self.m.ancestors(tdef))

    def _unity_event(self, tdef, depth):
        """UnityEvent -> its persistent-call group (int count + calls).

        UnityEventBase declares both m_Calls (PersistentCallGroup, the serialised
        one) and m_PersistentCalls (editor-only list); taking the wrong one costs
        every class that owns an event.
        """
        chain = [tdef] + [a for a in self.m.ancestors(tdef)
                          if self.m.name(a) in UNITY_EVENT_BASES]
        for t in chain:
            # m_PersistentCalls is the serialised group; m_Calls is the runtime
            # InvokableCallList that never reaches the file
            for want in ('m_PersistentCalls',):
                for fname, ti, _tok in self.m.fields(t):
                    if fname == want:
                        node = self.size_align_of_type_index(ti, depth + 1)
                        if node is not None:
                            return node
        return None

    def _runtime_only(self, tname):
        """Field types that never reach the serialized blob."""
        short = tname.rsplit('/', 1)[-1]
        if short in ('System.Action', 'System.Delegate', 'System.MulticastDelegate',
                     'UnityEngine.Events.UnityAction', 'System.Object',
                     'UnityEngine.Coroutine', 'UnityEngine.Profiling.ProfilerMarker'):
            return True
        return ('Delegate' in short) or short.endswith('EventHandler')

    def is_delegate(self, tdef):
        name = self.m.name(tdef)
        if name in DELEGATES:
            return True
        for a in self.m.ancestors(tdef):
            if self.m.name(a) in DELEGATES:
                return True
        return False

    def _is_valuetype(self, tdef):
        # Il2CppType kind check via the class's own type index is not stored;
        # use the fact that valuetypes have no parent chain to System.Object
        p = self.m.parent(tdef)
        return p < 0 or self.m.name(p) not in ('System.Object',)

    def _has_serializable_fields(self, tdef):
        return any(True for _ in self.fields_of(tdef, 0) or [])

    # ----------------------------------------------------------------- fields
    def fields_of(self, tdef, depth=0, policy=None):
        """Ordered serialized fields of a class, base classes first."""
        if depth > MAX_DEPTH:
            return []
        chain = list(reversed(self.m.ancestors(tdef)))
        raw = []
        for t in chain:
            if self.m.name(t) in STOP_CLASSES:
                continue
            for fname, ti, tok in self.m.fields(t):
                # IL2CPP metadata drops field flags, so a static field looks
                # exactly like an instance one.  Unity's own naming gives it
                # away: s_xxx is static, and statics are never serialized.
                if is_static_name(fname):
                    continue
                raw.append((fname, ti))
        order = self.override_for(tdef)
        if order is not None:
            by_name = {n: ti for n, ti in raw}
            picked = []
            for entry in order:
                if isinstance(entry, dict):
                    # An override may spell out a field the metadata cannot
                    # type, e.g. a generic parameter (T text) or an obfuscated
                    # container.  The spec is what the bytes say.
                    picked.append((entry, None))
                    continue
                if entry not in by_name:
                    raise KeyError(f'override field {entry!r} not found on {self.m.name(tdef)}')
                picked.append((entry, by_name[entry]))
            raw = picked
        out = []
        for fname, ti in raw:
            if isinstance(fname, dict):
                node = self._node_from_spec(fname)
                node.name = fname.get('name') or ''
                out.append(node)
                continue
            node = self.size_align_of_type_index(ti, depth + 1)
            if node is None:
                if order is not None:
                    raise KeyError(f'override field {fname!r} of {self.m.name(tdef)} is not serializable')
                # Delegates, events and anything else without a known layout are
                # dropped: experiments with keeping a zero-width `opaque` marker
                # instead made already-solved classes worse (UnityEngine.UI.Image
                # went ok -> weak, 9,275 objects), because the marker changes how
                # the candidate layouts rank without adding any bytes.
                continue
            # cached nodes are shared between fields of the same type, so
            # never rename them in place
            node = TypeNode(fname, node.kind, node.size, node.align,
                            node.children, node.elem, node.cls)
            out.append(node)
        return out

    def _node_from_spec(self, spec):
        """Build a TypeNode from an explicit override spec."""
        kind = spec['type']
        if kind == 'pptr':
            return TypeNode(spec.get('name') or '', 'pptr', 12, 4, cls=spec.get('cls') or '')
        if kind == 'string':
            return TypeNode(spec.get('name') or '', 'string', 4, 4)
        if kind == 'prim':
            cls = spec['cls']
            sz, al = PRIM_SIZE[cls]
            return TypeNode(spec.get('name') or '', 'prim', sz, al, cls=cls)
        if kind == 'array':
            elem = self._node_from_spec(spec['elem'])
            return TypeNode(spec.get('name') or '', 'array', 4, 4, elem=elem)
        if kind == 'struct':
            if 'children' not in spec:
                ns, _, nm = (spec.get('cls') or '').rpartition('.')
                tdef = self.resolve(nm, ns) if nm else None
                if tdef is None:
                    raise KeyError(f'override struct {spec.get("name")!r}: unknown cls {spec.get("cls")!r}')
                base = self.size_align_of_class(tdef)
                return TypeNode(spec.get('name') or '', 'struct', base.size, base.align,
                                children=base.children, cls=spec.get('cls') or '')
            kids = [self._node_from_spec(c) for c in spec['children']]
            node = TypeNode(spec.get('name') or '', 'struct', 0, 1, children=kids,
                            cls=spec.get('cls') or '')
            node.size, node.align = layout(kids)
            return node
        raise KeyError(f'unknown override spec type {kind!r}')

    def override_for(self, tdef):
        """Explicit serialized-field order for classes the generic rules miss."""
        if not self.overrides:
            return None
        full = self.m.name(tdef)
        return self.overrides.get(full) or self.overrides.get(full.rsplit('.', 1)[-1])


def layout(nodes):
    """Place nodes consecutively with alignment; returns (size, align)."""
    off = 0
    align = 1
    for n in nodes:
        a = max(1, n.align)
        off = align_up(off, a)
        n.offset = off
        off += n.size
        align = max(align, a)
    return off, align


def dump_node(n):
    """Plain-dict form of a TypeNode, for the saved layout report."""
    d = {'name': n.name, 'kind': n.kind, 'size': n.size, 'align': n.align}
    if n.cls:
        d['type'] = n.cls
    if n.children:
        d['fields'] = [dump_node(c) for c in n.children]
    if n.elem is not None:
        d['elem'] = dump_node(n.elem)
    return d
