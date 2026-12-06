"""Ex Astris AssetBundle support for UnityPy.

Block compression flag 5 = LZ4 block format with the token nibbles exchanged
(literal length in the low nibble, match length in the high nibble).
"""
try:
    import lz4.block  # noqa: F401  (only needed for stock LZ4 flags, not flag 5)
except ModuleNotFoundError:  # cp312 wheels in pylibs don't load on 3.14
    lz4 = None

BASES = [
    r"D:\Desktop\ExAstris\pylibs",
    r"D:\Desktop\ExAstris\work",
]


def lz4_swap_decompress(buf, usize):
    out = bytearray()
    i = 0
    n = len(buf)
    while i < n and len(out) < usize:
        tok = buf[i]
        i += 1
        ll = tok & 0xF
        if ll == 15:
            while True:
                if i >= n:
                    raise ValueError("truncated literal length")
                x = buf[i]
                i += 1
                ll += x
                if x != 255:
                    break
        if ll:
            out += buf[i:i + ll]
            i += ll
        if len(out) >= usize:
            break
        if i + 2 > n:
            break
        off = buf[i] | (buf[i + 1] << 8)
        i += 2
        ml = (tok >> 4) & 0xF
        if ml == 15:
            while True:
                if i >= n:
                    raise ValueError("truncated match length")
                x = buf[i]
                i += 1
                ml += x
                if x != 255:
                    break
        ml += 4
        if off == 0 or off > len(out):
            raise ValueError(f"invalid match offset {off} at output {len(out)}")
        s = len(out) - off
        if ml <= off:
            out += out[s:s + ml]
        else:
            for k in range(ml):
                out.append(out[s + k])
    if len(out) < usize:
        raise ValueError(f"short output {len(out)}/{usize}")
    return bytes(out[:usize])


_orig = None


def install():
    global _orig
    if _orig is not None:
        return
    from UnityPy.files.BundleFile import BundleFile

    _orig = BundleFile.decompress_data

    def decompress_data(self, compressed_data, uncompressed_size, flags, index=0):
        comp = int(flags) & 0x3F
        if comp == 5:
            return lz4_swap_decompress(compressed_data, uncompressed_size)
        return _orig(self, compressed_data, uncompressed_size, flags, index)

    BundleFile.decompress_data = decompress_data
