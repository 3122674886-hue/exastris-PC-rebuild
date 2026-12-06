"""Infer which metadata fields are actually serialized by matching the byte length exactly."""
import sodecode


class Inferencer:
    def __init__(self, dec):
        self.dec = dec
        self.m = dec.m
        self.masks = {}          # class -> tuple of bools
        self.nodes = 0

    def candidates(self, tidx):
        return self.dec.fields_of_all(tidx)

    def try_mask(self, body, tidx, mask, limit=400000):
        dec = self.dec
        r = sodecode.Reader(body, 4)
        out = {}
        fields = self.candidates(tidx)
        try:
            for keep, (fname, fti, _tok) in zip(mask, fields):
                if not keep:
                    continue
                out[fname] = dec.decode_value(r, fti, 1, fname)
        except Exception:
            return None
        return out if r.o == len(body) else None

    def infer(self, body, tidx, max_nodes=300000):
        key = tidx
        if key in self.masks:
            got = self.try_mask(body, tidx, self.masks[key])
            if got is not None:
                return got, self.masks[key]
        fields = self.candidates(tidx)
        n = len(fields)
        if n == 0:
            return ({}, ()) if not body else (None, None)
        dec = self.dec
        seen = set()
        nodes = [0]
        result = [None]

        def dfs(i, off, mask, vals):
            if result[0] is not None:
                return True
            if nodes[0] > max_nodes:
                return False
            nodes[0] += 1
            st = (i, off)
            if st in seen:
                return False
            if off > len(body):
                return False
            if i == n:
                if off == len(body):
                    result[0] = (dict(vals), tuple(mask))
                    return True
                return False
            # remaining field count lower/upper bound pruning
            if off == len(body):
                # everything left must be skipped
                if all(self.maybe_skip(fields[k]) for k in range(i, n)):
                    pass
            fname, fti, _tok = fields[i]
            r = sodecode.Reader(body, 4)
            r.o = off
            try:
                v = dec.decode_value(r, fti, 1, fname)
                ok = r.o > off
            except Exception:
                ok = False
            if ok:
                mask.append(True)
                vals.append((fname, v))
                if dfs(i + 1, r.o, mask, vals):
                    return True
                vals.pop()
                mask.pop()
            if self.maybe_skip(fields[i]):
                mask.append(False)
                if dfs(i + 1, off, mask, vals):
                    return True
                mask.pop()
            seen.add(st)
            return False

        dfs(0, 0, [], [])
        if result[0] is None:
            return None, None
        vals, mask = result[0]
        self.masks[key] = mask
        return vals, mask

    def maybe_skip(self, field):
        return True
