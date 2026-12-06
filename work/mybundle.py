"""Minimal UnityFS reader: header, blocks info, block decompression."""
import struct, lz4.block, lzma

class Bundle:
    def __init__(self, data):
        self.data = data
        pos = 0
        assert data[:7] == b"UnityFS", data[:8]
        pos = 8
        self.version = struct.unpack(">I", data[pos:pos+4])[0]; pos += 4
        e = data.index(b"\0", pos); self.player = data[pos:e].decode(); pos = e + 1
        e = data.index(b"\0", pos); self.engine = data[pos:e].decode(); pos = e + 1
        self.size = struct.unpack(">q", data[pos:pos+8])[0]; pos += 8
        self.cbis = struct.unpack(">I", data[pos:pos+4])[0]; pos += 4
        self.ubis = struct.unpack(">I", data[pos:pos+4])[0]; pos += 4
        self.flags = struct.unpack(">I", data[pos:pos+4])[0]; pos += 4
        self.hdr_pos = pos
        comp = self.flags & 0x3F
        if self.version >= 7:
            pos = (pos + 15) & ~15
        start = pos
        if self.flags & 0x80:
            pos = len(data) - self.cbis
        bi = decompress(data[pos:pos+self.cbis], self.ubis, comp)
        self.pos_after_bi = (pos + self.cbis) if not (self.flags & 0x80) else start
        self.blocks = []
        self.nodes = []
        o = 0
        self.hash = bi[:16]; o = 16
        n = struct.unpack(">i", bi[o:o+4])[0]; o += 4
        for _ in range(n):
            u, c, f = struct.unpack(">IIH", bi[o:o+10]); o += 10
            self.blocks.append((u, c, f))
        nn = struct.unpack(">i", bi[o:o+4])[0]; o += 4
        for _ in range(nn):
            off, sz, fl = struct.unpack(">qqI", bi[o:o+20]); o += 20
            e = bi.index(b"\0", o)
            self.nodes.append((off, sz, fl, bi[o:e].decode()))
            o = e + 1
        self.data_start = self.pos_after_bi
        if self.flags & 0x200:
            self.data_start = (self.data_start + 15) & ~15

    def raw_files(self):
        out = []
        off = self.data_start
        bufs = []
        for (u, c, f) in self.blocks:
            blob = self.data[off:off+c]
            off += c
            bufs.append((u, c, f, blob))
        joined = b"".join(self._try_decompress(b) for b in bufs)
        for (n_off, n_sz, fl, name) in self.nodes:
            out.append((name, joined[n_off:n_off+n_sz]))
        return out

    @staticmethod
    def _try_decompress(b):
        u, c, f, blob = b
        if f == 0:
            return blob
        try:
            return decompress(blob, u, f & 0x3F)
        except Exception:
            return blob


def decompress(blob, usize, comp):
    if comp == 0:
        return blob[:usize]
    if comp in (2, 3, 5):
        return lz4.block.decompress(blob, uncompressed_size=usize)
    if comp == 1:
        return lzma.decompress(blob)
    raise ValueError(f"comp {comp}")
