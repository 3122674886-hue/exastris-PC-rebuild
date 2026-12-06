"""Parse out/il2cpp/dump.cs (Il2CppDumper output) into a structured model.

Layout of dump.cs:
  // ==================== Assembly-CSharp.dll  (6694 types) ====================
  namespace Foo.Bar
  {
    // token 0x02000001
    public class Outer : Base
    {
      // 0x04000001
      int someField;
      // 0x06000001  slot 65535  RVA 0x11223344
      public void SomeMethod(int a, string b);
      public event System.Action OnThing;
    }
  }

Nested types are flattened to the top level by Il2CppDumper; class braces sit at
column 0, so namespace scope is tracked by brace depth rather than indentation.
"""
import json
import os
import re
import sys
from collections import Counter

SECTION = re.compile(r'^// =+ (.+?\.dll)\s+\((\d+) types\) =+')
TOKEN = re.compile(r'^\s*// token 0x([0-9A-Fa-f]+)')
FIELD_TOK = re.compile(r'^\s*// 0x04([0-9A-Fa-f]+)')
METHOD_TOK = re.compile(r'^\s*// 0x06([0-9A-Fa-f]+)')
TYPE_DECL = re.compile(
    r'^(?P<indent>\s*)(?P<mods>(?:(?:public|private|protected|internal|sealed|abstract|static|readonly|unsafe|partial|ref)\s+)*)'
    r'(?P<kind>class|struct|interface|enum)\s+(?P<name>[^\s:{]+)\s*(?P<rest>:.*)?$')
EVENT_DECL = re.compile(r'^\s*(?P<mods>(?:(?:public|private|protected|internal|static|virtual|override|abstract)\s+)*)event\s+(?P<type>[^\s]+)\s+(?P<name>[^\s;]+)\s*;')


def split_bases(text):
    out, depth, cur = [], 0, ''
    for ch in text:
        if ch == '<':
            depth += 1
        elif ch == '>':
            depth = max(0, depth - 1)
        if ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += ch
    if cur.strip():
        out.append(cur.strip())
    return [b for b in out if b]


def parse(path):
    asm = None
    ns = ''
    ns_depth = 0
    depth = 0
    types = []
    cur = None
    pending = None
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for raw in f:
            line = raw.rstrip('\n')
            m = SECTION.match(line)
            if m:
                asm = m.group(1)
                ns, ns_depth, depth, cur, pending = '', 0, 0, None, None
                continue
            if line.startswith('namespace '):
                ns = line[len('namespace '):].strip().rstrip('{').strip()
                ns_depth = depth + 1
                cur = None
                pending = None
                continue
            opens = line.count('{')
            closes = line.count('}')
            m = TYPE_DECL.match(line)
            if m and not line.rstrip().endswith(';'):
                rest = (m.group('rest') or '').strip()
                bases = split_bases(rest[1:]) if rest.startswith(':') else []
                cur = {
                    'asm': asm, 'ns': ns, 'name': m.group('name'), 'kind': m.group('kind'),
                    'mods': m.group('mods').split(), 'bases': bases,
                    'token': None, 'fields': [], 'methods': [], 'events': [],
                }
                types.append(cur)
                pending = None
            else:
                t = TOKEN.match(line)
                if t:
                    if cur is not None:
                        cur['token'] = t.group(1)
                    pending = None
                else:
                    ft = FIELD_TOK.match(line)
                    mt = METHOD_TOK.match(line)
                    if ft:
                        pending = ('field', ft.group(1))
                    elif mt:
                        pending = ('method', mt.group(1))
                    elif cur is not None:
                        body = line.strip()
                        if body and body not in ('{', '}') and not body.startswith('//'):
                            ev = EVENT_DECL.match(line)
                            if ev:
                                cur['events'].append({'type': ev.group('type'), 'name': ev.group('name'),
                                                      'mods': ev.group('mods').split()})
                            elif pending and pending[0] == 'field' and body.endswith(';'):
                                txt = body[:-1].strip()
                                parts = txt.rsplit(' ', 1)
                                if len(parts) == 2:
                                    cur['fields'].append({'type': parts[0].strip(), 'name': parts[1].strip(),
                                                          'static': 'static' in txt.split(), 'token': pending[1]})
                                pending = None
                            elif pending and pending[0] == 'method' and body.endswith(';'):
                                cur['methods'].append({'sig': body[:-1].strip(), 'token': pending[1]})
                                pending = None
            depth += opens - closes
            if ns and depth < ns_depth:
                ns, ns_depth, cur = '', 0, None
    return types


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else 'out/il2cpp/dump.cs'
    out = sys.argv[2] if len(sys.argv) > 2 else 'out/p2/cs/model.jsonl'
    types = parse(src)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, 'w', encoding='utf-8') as f:
        for t in types:
            f.write(json.dumps(t, ensure_ascii=False) + '\n')
    c = Counter(t['asm'] for t in types)
    print('types:', len(types), 'assemblies:', len(c))
    for a, n in c.most_common(5):
        print('  %s: %d' % (a, n))
    print('compiler-generated (skipped later):', sum(1 for t in types if t['name'].startswith('<')))
    print('no namespace:', sum(1 for t in types if not t['ns']))


if __name__ == '__main__':
    main()
