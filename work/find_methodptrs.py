import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
CODE_END = 0x657815c
dseg_off, dsz = 0x6578160, 0x709600
def o2v(off):
    # only need for data seg
    return 0x6588160 + (off - 0x6578160)
runs = []
pos = dseg_off
cur_start = None; cur_len = 0
end = dseg_off + dsz - 8
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    ok = 0 < v < CODE_END
    if ok:
        if cur_start is None:
            cur_start = pos; cur_len = 0
        cur_len += 1
    else:
        if cur_len >= 500:
            runs.append((cur_start, cur_len))
        cur_start = None; cur_len = 0
    pos += 8
if cur_len >= 500:
    runs.append((cur_start, cur_len))
runs.sort(key=lambda r: -r[1])
print("runs >=500:", len(runs))
tot = 0
for st, ln in runs[:12]:
    prev, = struct.unpack_from("<Q", d, st-8) if st-8 >= 0 else (0,)
    print("va=%#x len=%d prev_qword=%#x" % (o2v(st), ln, prev))
print("sum top:", sum(r[1] for r in runs))
