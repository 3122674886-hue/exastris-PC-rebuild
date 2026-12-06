"""M2: emit C# stubs from out/p2/cs/model.jsonl so Unity keeps prefab components.

  --bind (default) : classes reachable from MonoBehaviour m_Script references
                     (sqlite mb table) plus their field/base closure.
  --all            : every non-interface game type.

Only fields and base classes are emitted. No methods, no interfaces: Unity needs
a type with the right name, a MonoBehaviour/ScriptableObject base chain and the
serialized field names to keep a component; behaviour is irrelevant here.

Every type reference is rewritten with a ``global::`` prefix so C# resolves it
from the root instead of relatively from the enclosing namespace, and fields
whose type cannot be resolved inside the generated set are dropped (a wrong
field type is worse than a missing one: it breaks compilation).

  python work/cs_gen2.py --all --out out/p2/cs/bindall
  python work/cs_gen2.py --out out/p2/cs/bind
"""
import json
import os
import re
import sqlite3
import sys
from collections import defaultdict

DB = 'out/p2/exastris.sqlite'
MODEL = 'out/p2/cs/model.jsonl'
IDENT = re.compile(r'^[A-Za-z_][A-Za-z0-9_]*$')
GEN_CAND = re.compile(r'^(T\d+|T[A-Z][A-Za-z0-9_]*|T)$')
SAFE_ASM = re.compile(r'^(mscorlib|System|Microsoft|Mono\.|netstandard|UnityEngine)', re.I)
SKIP_ASM = re.compile(r'^(mscorlib|System|Microsoft|Mono\.|netstandard|UnityEngine|Unity\.|Newtonsoft\.Json)', re.I)
PRIM_NAMES = {'bool', 'byte', 'sbyte', 'short', 'ushort', 'int', 'uint', 'long', 'ulong',
              'float', 'double', 'char', 'decimal', 'string', 'object', 'void', 'nint', 'nuint'}
KEYWORDS = {'abstract', 'as', 'base', 'bool', 'break', 'byte', 'case', 'catch', 'char', 'checked',
            'class', 'const', 'continue', 'decimal', 'default', 'delegate', 'do', 'double', 'else',
            'enum', 'event', 'explicit', 'extern', 'false', 'finally', 'fixed', 'float', 'for',
            'foreach', 'goto', 'if', 'implicit', 'in', 'int', 'interface', 'internal', 'is', 'lock',
            'long', 'namespace', 'new', 'null', 'object', 'operator', 'out', 'override', 'params',
            'private', 'protected', 'public', 'readonly', 'ref', 'return', 'sbyte', 'sealed', 'short',
            'sizeof', 'stackalloc', 'static', 'string', 'struct', 'switch', 'this', 'throw', 'true',
            'try', 'typeof', 'uint', 'ulong', 'unchecked', 'unsafe', 'ushort', 'using', 'virtual',
            'void', 'volatile', 'while'}

FIELD_OK = None  # set in main(); predicate over a raw type string
NS_ROOTS = set()
KINDS = {}       # set in main(); full name -> class/struct/enum
NS_SET = set()   # set in main(); every emitted namespace string
RESOLVE = None   # set in main(); maps a bare type name to its full name or None


def parse_type(t):
    """Split ``A.B<C[], D>[]`` into (bare base, [arg exprs], array suffix)."""
    t = t.strip()
    suffix = ''
    while t.endswith('[]'):
        suffix += '[]'
        t = t[:-2]
    if t.endswith('*'):
        return t[:-1], [], '*'
    if '<' in t and t.endswith('>'):
        head, _, tail = t.partition('<')
        inner = tail[:-1]
        args, depth, cur = [], 0, ''
        for ch in inner:
            if ch == '<':
                depth += 1
            elif ch == '>':
                depth -= 1
            if ch == ',' and depth == 0:
                args.append(cur.strip())
                cur = ''
            else:
                cur += ch
        if cur.strip():
            args.append(cur.strip())
        return head.strip(), args, suffix
    return t, [], suffix


def esc(n):
    return '@' + n if n in KEYWORDS else n


def qual(t, params):
    """Rewrite a type expression with global:: on resolvable references."""
    base, args, suffix = parse_type(t)
    if base in params:
        return base + suffix
    if base in PRIM_NAMES or not base:
        return base + suffix
    if base in KEYWORDS:
        return '@' + base + suffix
    target = RESOLVE(base) if RESOLVE else None
    name = target if target else base
    out = 'global::' + name
    if args:
        out += '<' + ', '.join(qual(a, params) for a in args) + '>'
    return out + suffix


def guess_params(t, arity):
    if not arity:
        return []
    toks = set()
    for f in t['fields']:
        toks.update(re.findall(r'[A-Za-z_][A-Za-z0-9_]*', f['type']))
    for b in t['bases']:
        toks.update(re.findall(r'[A-Za-z_][A-Za-z0-9_]*', b))
    cands = sorted({x for x in toks if GEN_CAND.match(x)})
    nums = sorted([c for c in cands if re.fullmatch(r'T\d+', c)], key=lambda z: int(z[1:]))
    rest = [c for c in cands if c not in nums]
    out = nums + rest
    if len(out) < arity:
        out += ['T%d' % i for i in range(len(out), arity)]
    return out[:arity]


def emit_type(fh, t, kinds, count, force_mono=False):
    name = t['name']
    simple, _, ar = name.partition('`')
    if ar and not ar.isdigit():
        return count
    arity = int(ar) if ar else 0
    if not IDENT.match(simple):
        return count
    fullname = (t['ns'] + '.' + simple) if t['ns'] else simple
    if fullname in NS_SET or (not t['ns'] and simple in NS_ROOTS):
        return count
    params = guess_params(t, arity)
    decl = esc(simple) + (('<' + ', '.join(params) + '>') if params else '')
    if t['kind'] == 'enum':
        fh.write('public enum %s\n{\n' % decl)
        for f in t['fields']:
            nm = f['name']
            if nm == 'value__' or not IDENT.match(nm):
                continue
            fh.write('    %s,\n' % nm)
        fh.write('}\n\n')
        return count + 1

    base = ''
    for b in t['bases']:
        bn = parse_type(b)[0]
        target = RESOLVE(bn) if RESOLVE else None
        if target and kinds.get(target) in ('class', 'struct'):
            base = ' : ' + qual(b, params)
            break
        if bn in ('UnityEngine.MonoBehaviour', 'UnityEngine.ScriptableObject', 'UnityEngine.Object'):
            base = ' : global::' + bn
            break
    if not base and force_mono:
        base = ' : global::UnityEngine.MonoBehaviour'
    fh.write('public class %s%s\n{\n' % (decl, base))
    kept = 0
    for f in t['fields']:
        ftype = f['type'].strip()
        nm = f['name']
        if ftype.startswith('<') or not IDENT.match(nm):
            continue
        def _bad_params(expr):
            b, args, _s = parse_type(expr)
            if GEN_CAND.match(b) and b not in params:
                return True
            return any(_bad_params(a) for a in args)
        if _bad_params(ftype):
            continue
        if FIELD_OK is not None and not FIELD_OK(ftype):
            continue
        fh.write('    public %s %s;\n' % (qual(ftype, params), esc(nm)))
        kept += 1
    fh.write('}\n\n')
    return count + 1


def write_groups(items_by_ns, kinds, out):
    os.makedirs(out, exist_ok=True)
    for f in os.listdir(out):
        if f.endswith('.cs'):
            os.remove(os.path.join(out, f))
    total = 0
    for ns, items in sorted(items_by_ns.items()):
        seen = set()
        with open(os.path.join(out, (ns or '_global') + '.cs'), 'w', encoding='utf-8') as fh:
            fh.write('// <auto-generated> M2 stubs from dump.cs </auto-generated>\n')
            if ns:
                fh.write('namespace %s\n{\n' % ns)
            for t in items:
                key = t['name']
                if key in seen:
                    continue
                seen.add(key)
                total = emit_type(fh, t, kinds, total)
            if ns:
                fh.write('}\n')
    print('written types:', total, 'files:', len(items_by_ns), 'dir:', out)


def main():
    global FIELD_OK, RESOLVE, NS_SET, NS_ROOTS
    args = sys.argv[1:]
    out = 'out/p2/cs/bind'
    if '--out' in args:
        out = args[args.index('--out') + 1]

    types = {}
    extern_ok = set()
    by_short = defaultdict(list)
    for line in open(MODEL, encoding='utf-8'):
        t = json.loads(line)
        if t['name'].startswith('<'):
            continue
        if SKIP_ASM.match(t['asm']):
            if SAFE_ASM.match(t['asm']):
                full0 = (t['ns'] + '.' + t['name']) if t['ns'] else t['name']
                extern_ok.add(full0)
                extern_ok.add(t['name'])
            continue
        full = (t['ns'] + '.' + t['name']) if t['ns'] else t['name']
        types[full] = t
        by_short[t['name']].append(full)
    kinds = {k: v['kind'] for k, v in types.items()}
    arity = {}
    emitted = set()
    for k, v in types.items():
        nm = v['name']
        simple, _, ar = nm.partition('`')
        if v['kind'] == 'interface' or not IDENT.match(simple):
            continue
        emitted.add(k)
        arity[k] = int(ar) if ar.isdigit() else 0
        arity.setdefault(simple, arity[k])

    def resolve(name):
        if name in emitted or name in extern_ok:
            return name
        if name in by_short:
            for cand in sorted(by_short[name]):
                if cand in emitted:
                    return cand
        return None

    def field_ok(ftype):
        base, fargs, suffix = parse_type(ftype)
        if not base or suffix == '*':
            return False
        if base not in PRIM_NAMES and not GEN_CAND.match(base) and not resolve(base):
            return False
        if base in ('System.Nullable', 'Nullable'):
            return False
        want = arity.get(resolve(base) or '', 0)
        if want and want != len(fargs):
            return False
        return all(field_ok(a) for a in fargs)

    FIELD_OK = field_ok
    RESOLVE = resolve
    NS_SET = {t['ns'] for t in types.values() if t['ns']}
    NS_ROOTS = {n.split('.')[0] for n in NS_SET} | NS_SET
    global KINDS
    KINDS = kinds

    if '--placeholders' in args:
        src_dir = args[args.index('--placeholders') + 1]
        names = {}
        total_cs = 0
        for root, _dirs, files in os.walk(src_dir):
            for fn in files:
                if not fn.endswith('.cs'):
                    continue
                total_cs += 1
                stem = fn[:-3]
                path = os.path.join(root, fn)
                if not os.path.exists(path[:-3] + '.cs.meta'):
                    continue
                hit = [k for k in types if k.rsplit('.', 1)[-1] == stem]
                hit = [k for k in hit if types[k]['kind'] == 'class']
                if hit:
                    names.setdefault(stem, (sorted(hit)[0], path))
        print('placeholders matched:', len(names), 'of', total_cs)
        os.makedirs(out, exist_ok=True)
        written = 0
        for stem in sorted(names):
            full, path = names[stem]
            t = types[full]
            fh = open(path, 'w', encoding='utf-8')
            fh.write('// <auto-generated> M2 stub, replaces AssetRipper placeholder </auto-generated>\n')
            if t['ns']:
                fh.write('namespace %s\n{\n' % t['ns'])
            emit_type(fh, t, kinds, 0, force_mono=True)
            if t['ns']:
                fh.write('}\n')
            fh.close()
            written += 1
        print('stub files written next to existing .meta:', written, 'dir:', out)
        return

    exclude = set()
    if '--exclude' in args:
        exclude = {ln.strip() for ln in open(args[args.index('--exclude') + 1], encoding='utf-8') if ln.strip()}

    if '--all' in args:
        by_ns = defaultdict(list)
        for name, t in types.items():
            if t['kind'] == 'interface':
                continue
            if t['name'].partition('`')[0] in exclude and '`' not in t['name']:
                continue
            if t['name'].partition('`')[0] in exclude:
                continue
            by_ns[t['ns']].append(t)
        print('all-mode types:', sum(len(v) for v in by_ns.values()))
        write_groups(by_ns, kinds, out)
        return

    con = sqlite3.connect('file:%s?mode=ro' % DB, uri=True)
    roots = [r[0] for r in con.execute('select distinct ns||"."||cls from mb where ns is not null')]
    roots = [r for r in roots if resolve(r)]
    print('root classes:', len(roots))

    needed = {}
    queue = list(roots)
    while queue:
        name = queue.pop()
        if name in needed or name not in types:
            continue
        t = types[name]
        if t['kind'] == 'interface':
            continue
        needed[name] = t
        for f in t['fields']:
            base, fargs, _s = parse_type(f['type'])
            for c in [base] + [parse_type(a)[0] for a in fargs]:
                r = resolve(c)
                if r and r in types and r not in needed and types[r]['kind'] != 'interface':
                    queue.append(r)
        for b in t['bases']:
            r = resolve(parse_type(b)[0])
            if r and r in types and r not in needed and types[r]['kind'] != 'interface':
                queue.append(r)
    print('types to emit:', len(needed))
    by_ns = defaultdict(list)
    for name, t in needed.items():
        by_ns[t['ns']].append(t)
    write_groups(by_ns, kinds, out)


if __name__ == '__main__':
    main()
