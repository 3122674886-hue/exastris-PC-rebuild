"""Map IL2CPP method definitions to their native code addresses.

Il2CppCodeGenModule array found at va 0x6C8FE48 (104 entries, alphabetical by name).
Each module: { const char* moduleName; s64 methodPointerCount; u64* methodPointers; ... }
Module <-> metadata image are matched by name, then by unique method count.
"""
import struct
import sys

from typeres import IL2Cpp

SO = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
MODULE_ARRAY_VA = 0x6C8FE48
N_MODULES = 104
CODE_END = 0x657815C


class Rva:
    def __init__(self):
        self.il = IL2Cpp()
        self.d = self.il.so
        self.meta = self.il.meta
        H = struct.unpack_from("<62i", self.meta, 8)
        self.images = self._images(H)
        self.modules = self._modules()
        self.map = self._match()
        self.rva = {}
        self._build()

    # ------------------------------------------------------------- metadata
    def _images(self, H):
        io, to = H[40], H[38]
        out = []
        for i in range(H[41] // 40):
            v = struct.unpack_from("<10i", self.meta, io + i * 40)
            name, tstart, tcount = self.il.s(v[0]), v[2], v[3]
            lo = hi = None
            for ti in range(tstart, tstart + tcount):
                b = to + ti * 88
                ints = struct.unpack_from("<16i", self.meta, b)
                u16 = struct.unpack_from("<8H", self.meta, b + 64)
                ms, mc = ints[9], u16[0]
                if ms >= 0 and mc:
                    lo = ms if lo is None else min(lo, ms)
                    hi = ms + mc if hi is None else max(hi, ms + mc)
            out.append({"name": name, "lo": lo, "hi": hi, "n": (hi - lo) if lo is not None else 0})
        return out

    def _cstr(self, va):
        o = self.il.v2o(va)
        if o is None:
            return None
        raw = self.d[o:o + 72]
        z = raw.find(b"\x00")
        if 0 < z <= 64:
            s = raw[:z]
            if all(0x20 <= c <= 0x7E for c in s):
                return s.decode("ascii")
        return None

    def _modules(self):
        pos = self.il.v2o(MODULE_ARRAY_VA)
        out = []
        for k in range(N_MODULES):
            v, = struct.unpack_from("<Q", self.d, pos + k * 8)
            o = self.il.v2o(v)
            nameptr, cnt, ptrs = struct.unpack_from("<QqQ", self.d, o)
            out.append({"idx": k, "name": self._cstr(nameptr), "n": cnt, "ptrs": ptrs})
        return out

    # ------------------------------------------------------------- matching
    def _match(self):
        by_name = {}
        for m in self.modules:
            if m["name"]:
                by_name.setdefault(m["name"].lower(), []).append(m)
        used = set()
        for im in self.images:
            im["mod"] = None
            if im["n"] == 0:
                continue
            cands = [m for m in by_name.get(im["name"].lower(), []) if m["idx"] not in used]
            if len(cands) == 1:
                im["mod"] = cands[0]
                used.add(cands[0]["idx"])

        rest = [im for im in self.images if im["n"] and im["mod"] is None]
        by_cnt = {}
        for m in self.modules:
            if m["idx"] not in used:
                by_cnt.setdefault(m["n"], []).append(m)
        for im in rest:
            cands = [m for m in by_cnt.get(im["n"], []) if m["idx"] not in used]
            if len(cands) == 1:
                im["mod"] = cands[0]
                used.add(cands[0]["idx"])

        # alphabetical-bracket fallback for the leftovers
        left = [im for im in self.images if im["n"] and im["mod"] is None]
        if left:
            known = sorted((m["name"].lower(), m["idx"]) for m in self.modules if m["name"])
            for im in left:
                cands = [m for m in self.modules if m["idx"] not in used and m["n"] == im["n"]]
                best = None
                for c in cands:
                    prev = max((n for n, i in known if i < c["idx"]), default="")
                    nxt = min((n for n, i in known if i > c["idx"]), default="\uffff")
                    if prev <= im["name"].lower() <= nxt:
                        if best is None:
                            best = c
                if best is not None:
                    im["mod"] = best
                    used.add(best["idx"])
        return self.images

    # ------------------------------------------------------------- rva table
    def _build(self):
        ok = zero = none = 0
        for im in self.images:
            if not im["n"]:
                continue
            m = im["mod"]
            if m is None:
                none += im["n"]
                continue
            po = self.il.v2o(m["ptrs"])
            if po is None:
                none += im["n"]
                continue
            for i in range(im["n"]):
                p, = struct.unpack_from("<Q", self.d, po + i * 8)
                if 0 < p < CODE_END:
                    self.rva[im["lo"] + i] = p
                    ok += 1
                elif p == 0:
                    zero += 1
                else:
                    none += 1
        self.stats = {"methods_with_rva": ok, "methods_no_body": zero, "methods_unmapped": none}

    def of(self, method_index):
        return self.rva.get(method_index)


def main():
    r = Rva()
    print(r.stats)
    unmatched = [im["name"] for im in r.images if im["n"] and im["mod"] is None]
    print("unmatched images:", unmatched)
    out = r"D:\Desktop\ExAstris\out\il2cpp\methods.tsv"
    H = struct.unpack_from("<62i", r.meta, 8)
    mo = H[10]
    n = H[11] // 32
    name_of_image = {}
    for im in r.images:
        for i in range(im["lo"] or 0, (im["hi"] or 0)):
            name_of_image[i] = im["name"]
    with open(out, "w", encoding="utf-8") as f:
        f.write("method_index\ttoken\trva\tassembly\tmethod\n")
        for i in range(n):
            nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = \
                struct.unpack_from("<5iI4H", r.meta, mo + i * 32)
            rva = r.of(i)
            f.write(f"{i}\t0x{token:08X}\t{('0x%X' % rva) if rva else '-'}\t"
                    f"{name_of_image.get(i, '')}\t{r.il.s(nm)}\n")
    print("wrote", out)


if __name__ == "__main__":
    main()
