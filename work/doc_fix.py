p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
old = "**代码保护情况**：随机抽 2,000 个有 RVA 的方法，反汇编首条指令，**82.9% 是合法 ARM64 指令**，**17.1% 落在 TPRT 保护字节里**（`.byte` 垃圾，与之前 `0x1561000` 处的现象一致）。即约 9.3 万个方法体是明文，约 1.9 万个被加密。"
new = "**代码保护情况**（全量反汇编实测）：85,766 个方法成功反汇编（明文 ARM64），**26,736 个落在 TPRT 保护字节里**（首条指令即 `.byte`，与 `0x1561000` 处现象一致）——即约 76% 方法体明文、24% 加密。抽样 2,000 个时估的 82.9%/17.1% 偏低，以全量为准。"
assert old in t
open(p, "w", encoding="utf-8").write(t.replace(old, new))
print("doc numbers fixed")
