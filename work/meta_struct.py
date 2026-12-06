import struct, os
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
print("size", len(d), "first8", d[:8].hex())
body = bytes(b ^ 0x66 for b in d[8:])
names = ["magic","version"]
sections = ["stringLiteral","stringLiteralData","string","events","properties","methods",
            "parameterDefaultValues","fieldDefaultValues","fieldAndParameterDefaultValueData",
            "fieldMarshaledSizes","parameters","fields","genericParameters","genericParameterConstraints",
            "genericContainers","nestedTypes","interfaces","vtableMethods","interfaceOffsets",
            "typeDefinitions","images","assemblies","fieldRefs","referencedAssemblies",
            "attributeData","attributeDataRange","unresolvedVirtualCallParameterTypes",
            "unresolvedVirtualCallParameterRanges","windowsRuntimeTypeNames","windowsRuntimeStrings",
            "exportedTypeDefinitions"]
print("magic/version raw:", struct.unpack("<II", d[:8]))
print("body u32[0..3]:", struct.unpack("<IIII", body[:16]))
rows = []
for i, nm in enumerate(sections):
    off, cnt = struct.unpack_from("<ii", body, i*8)
    rows.append((nm, off, cnt))
base = 8
prev_end = 8
issues = 0
print(f"{'section':38s} {'off':>10s} {'cnt':>10s} {'foff':>10s} {'bytes':>10s}  q66 q00 prn")
for nm, off, cnt in rows:
    foff = base + off if off > 0 else 0
    size = cnt if cnt > 0 else 0
    ok = (0 <= foff <= len(d)) and (foff + size <= len(d))
    if not ok:
        issues += 1
        print(f"{nm:38s} {off:10d} {cnt:10d}  <out of range>")
        continue
    seg = d[foff:foff+size]
    if seg:
        q66 = seg.count(0x66)/len(seg)
        q00 = seg.count(0x00)/len(seg)
        prn = sum(1 for b in seg if 32 <= b < 127)/len(seg)
    else:
        q66=q00=prn=0
    print(f"{nm:38s} {off:10d} {cnt:10d} {foff:10d} {size:10d}  {q66:.2f} {q00:.2f} {prn:.2f}")
print("issues:", issues)
