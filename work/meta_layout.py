import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
S = {i: H[i] for i in range(62)}
td_off, td_sz = S[38], S[39]
N = td_sz // 88
cnt = {"methods": 4031360//32, "fields": 1242396//12, "parameters": 1552968//12,
       "properties": 419200//20, "events": 6072//24}
print("expected totals:", cnt)
def probe(ints_before, has_token):
    mx = {"field":0,"method":0,"event":0,"property":0}
    bad = 0
    for i in range(N):
        base = td_off + i*88
        ints = struct.unpack_from("<%di" % ints_before, d, base)
        u16 = struct.unpack_from("<8H", d, base + ints_before*4)
        fs, ms, es, ps = ints[-8], ints[-7], ints[-6], ints[-5] if ints_before >= 16 else (0,0,0,0)
        fc, pc, mc, ec = u16[2], u16[1], u16[0], u16[3]
        mx["field"] = max(mx["field"], fs+fc); mx["method"] = max(mx["method"], ms+mc)
        mx["event"] = max(mx["event"], es+ec); mx["property"] = max(mx["property"], ps+pc)
        if fs < 0 or ms < 0 or fs+fc > cnt["fields"]+10 or ms+mc > cnt["methods"]+10: bad += 1
    return mx, bad
# interpretation A: 17 ints + 8u16 + 4 (no token)
mxA, badA = probe(17, False)
print("A (17 ints):", mxA, "bad", badA)
# interpretation B: 16 ints + 8u16 + 8 (bitfield+token)
mxB, badB = probe(16, True)
print("B (16 ints):", mxB, "bad", badB)
