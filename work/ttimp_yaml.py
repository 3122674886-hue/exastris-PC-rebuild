"""Minimal reader for the Unity YAML that AssetRipper exports.

There is no PyYAML in this environment, and Unity's dialect is small enough:
`%YAML`/`%TAG` headers, `--- !u!<classID> &<anchor>` document markers, block
mappings, block sequences, flow maps `{fileID: 1}`, flow sequences `[]`, quoted
strings and plain scalars.  Everything here is read-only: the comparison script
needs field values, not a general YAML implementation.

    from ttimp_yaml import load_unity_yaml
    docs = load_unity_yaml(path)          # [{class_id, anchor, class, data}]

`data` keeps the order of the file, values are python objects.  Hex blobs that
AssetRipper writes for byte-ish fields stay strings (e.g. '00000000').
"""
import re

_DOC = re.compile(r'^--- !u!(-?\d+) &(-?\d+)( stripped)?\s*$')
_HEX = re.compile(r'^[0-9a-f]+$')
_INT = re.compile(r'^[+-]?\d+$')
_FLOAT = re.compile(r'^[+-]?(?:\d+\.\d*|\.\d+|\d+)(?:[eE][+-]?\d+)?$')


class HexStr(str):
    """A scalar that looks like a hex byte blob (AssetRipper writes those)."""


def _scalar(s):
    s = s.strip()
    if s == '':
        return None
    if s[0] == '"' and s[-1] == '"':
        return _unescape(s[1:-1])
    if s[0] == "'" and s[-1] == "'":
        return s[1:-1].replace("''", "'")
    if s in ('null', '~', 'Null', 'NULL'):
        return None
    if s in ('true', 'True'):
        return True
    if s in ('false', 'False'):
        return False
    if len(s) >= 8 and _HEX.match(s) and s[0] == '0' and len(s) % 2 == 0:
        return HexStr(s)          # AssetRipper's byte blob for a primitive vector
    if _INT.match(s):
        return int(s)
    if _FLOAT.match(s):
        try:
            return float(s)
        except ValueError:
            return s
    if len(s) >= 6 and _HEX.match(s) and s[0] == '0':
        return HexStr(s)
    return s


def _unescape(s):
    out, i = [], 0
    while i < len(s):
        c = s[i]
        if c == '\\' and i + 1 < len(s):
            n = s[i + 1]
            if n == 'n':
                out.append('\n'); i += 2
            elif n == 't':
                out.append('\t'); i += 2
            elif n == 'r':
                out.append('\r'); i += 2
            elif n == '0':
                out.append('\0'); i += 2
            elif n == 'u' and i + 5 < len(s):
                out.append(chr(int(s[i + 2:i + 6], 16))); i += 6
            elif n == 'x' and i + 3 < len(s):
                out.append(chr(int(s[i + 2:i + 4], 16))); i += 4
            else:
                out.append(n); i += 2
        else:
            out.append(c); i += 1
    return ''.join(out)


def _split_flow(s):
    """Split a flow collection body on top-level commas."""
    parts, depth, buf, q = [], 0, [], None
    for c in s:
        if q:
            buf.append(c)
            if c == q:
                q = None
            continue
        if c in '"\'"':
            q = c; buf.append(c)
        elif c in '{[':
            depth += 1; buf.append(c)
        elif c in '}]':
            depth -= 1; buf.append(c)
        elif c == ',' and depth == 0:
            parts.append(''.join(buf)); buf = []
        else:
            buf.append(c)
    if buf:
        parts.append(''.join(buf))
    return [p.strip() for p in parts if p.strip()]


def _flow(s):
    s = s.strip()
    if s.startswith('{') and s.endswith('}'):
        d = {}
        for part in _split_flow(s[1:-1]):
            k, _, v = part.partition(':')
            d[k.strip()] = _scalar(v) if v.strip() else None
        return d
    if s.startswith('[') and s.endswith(']'):
        return [_scalar(p) for p in _split_flow(s[1:-1])]
    return _scalar(s)


def _indent(line):
    return len(line) - len(line.lstrip(' '))


def _is_seq(line):
    s = line.strip()
    return s == '-' or s.startswith('- ')


def _kv(line):
    """Split `key: value` / `key:`; returns (key, rest) or None."""
    s = line.strip()
    i = s.find(': ')
    if i < 0:
        if s.endswith(':'):
            return s[:-1], ''
        return None
    return s[:i], s[i + 2:]


def _parse_block(lines, i, indent):
    if i >= len(lines):
        return None, i
    if _is_seq(lines[i]):
        return _parse_seq(lines, i, indent)
    return _parse_map(lines, i, indent)


def _parse_map(lines, i, indent):
    out = {}
    while i < len(lines):
        line = lines[i]
        ind = _indent(line)
        if ind < indent:
            break
        if ind > indent:            # malformed; skip
            i += 1
            continue
        if _is_seq(line):
            break
        kv = _kv(line)
        if kv is None:
            i += 1
            continue
        key, rest = kv
        i += 1
        if rest == '':
            if i < len(lines) and (_indent(lines[i]) > indent or
                                   (_indent(lines[i]) == indent and _is_seq(lines[i]))):
                val, i = _parse_block(lines, i, _indent(lines[i]))
            else:
                val = None
            out[key] = val
        elif rest.startswith('{') or rest.startswith('['):
            out[key] = _flow(rest)
        else:
            out[key] = _scalar(rest)
    return out, i


def _parse_seq(lines, i, indent):
    out = []
    while i < len(lines):
        line = lines[i]
        ind = _indent(line)
        if ind != indent or not _is_seq(line):
            break
        body = line.strip()[1:].lstrip()
        if body == '':
            i += 1
            if i < len(lines) and _indent(lines[i]) > indent:
                val, i = _parse_block(lines, i, _indent(lines[i]))
            else:
                val = None
        elif body.startswith('{') or body.startswith('['):
            val = _flow(body)
            i += 1
        else:
            kv = _kv(body)
            if kv is not None:
                # item is a mapping whose first key sits on the '-' line
                key, rest = kv
                item = {}
                i += 1
                if rest == '':
                    if i < len(lines) and _indent(lines[i]) > indent:
                        item[key], i = _parse_block(lines, i, _indent(lines[i]))
                    else:
                        item[key] = None
                else:
                    item[key] = _flow(rest) if rest[0] in '{[' else _scalar(rest)
                # continuation keys are indented deeper than the '-'
                if i < len(lines) and _indent(lines[i]) > indent and not _is_seq(lines[i]):
                    more, i = _parse_map(lines, i, _indent(lines[i]))
                    item.update(more)
                val = item
            else:
                val = _scalar(body)
                i += 1
        out.append(val)
    return out, i


def _clean_lines(text):
    lines = []
    for raw in text.splitlines():
        if not raw.strip():
            continue
        if raw.startswith('%YAML') or raw.startswith('%TAG') or raw.startswith('#'):
            continue
        lines.append(raw.rstrip())
    return lines


def load_unity_yaml(path):
    with open(path, encoding='utf-8', errors='replace') as f:
        lines = _clean_lines(f.read())
    docs = []
    cur = None
    body = []

    def flush():
        if cur is None:
            return
        data = None
        if body:
            try:
                data, _ = _parse_block(body, 0, _indent(body[0]))
            except Exception:
                data = None
        docs.append(dict(cur, data=data if isinstance(data, dict) else {}))

    for line in lines:
        m = _DOC.match(line)
        if m:
            flush()
            body = []
            cur = {'class_id': int(m.group(1)), 'anchor': int(m.group(2)),
                   'class': None}
            continue
        if cur is None:
            continue
        if cur['class'] is None and line.strip().endswith(':') and _indent(line) == 0:
            cur['class'] = line.strip()[:-1]
            continue
        body.append(line)
    flush()
    return [d for d in docs if d['data']]
