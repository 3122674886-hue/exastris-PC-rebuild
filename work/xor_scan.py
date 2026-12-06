import collections, struct
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read(1 << 20)  # first MB is enough
for N in (4, 8, 16, 32, 64, 256):
    keys = []
    for r in range(N):
        cnt = collections.Counter(d[r::N])
        keys.append(cnt.most_common(1)[0])
    kb = bytes(k for k, _ in keys)
    score = sum(c for _, c in keys) / len(d)
    print(f"N={N:3d} top-byte share={score:.2%} key={kb.hex()[:64]}")
    # test magic
    if len(kb) >= 4:
        m = bytes(d[i] ^ kb[i % N] for i in range(4))
        print(f"     magic -> {m.hex()}  (want af1bb1fa)")
