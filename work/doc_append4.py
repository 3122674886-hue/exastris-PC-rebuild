import os
p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
add = """

---

## 16. 方法指针（RVA）与反汇编

`Il2CppCodeRegistration` 里没有直接的全局方法表（v24.5 把 methodPointers 下放到**每个程序集的 codegen module**），所以按结构找模块数组：

- 在 RW 段扫"指向模块结构的指针"：模块结构形如 `{ const char* name; s64 count; u64* methodPointers; ... }`，要求 count 在 8..60000 且 methodPointers 前 8 项都落在代码段。
- 命中的数组起点 **va 0x6C8FE48**，共 **104 项**（= images 数），**按程序集名字母序排列**。
- 校验：104 个模块的 `methodPointerCount` 多重集合与 104 个 image 的方法数**完全一致**（每个值唯一）。

模块 ↔ image 匹配策略：① 按名字（80 个可读，模块名字符串在 .so 里是明文 C 串）；② 按唯一方法数（17 个）；③ 按字母序夹逼（6 个）；失败 1 个（`Ak.Wwise.Api.WAAPI.dll`，152 个方法）。

**结果**：`125,980` 个方法中

| 类别 | 数量 |
|---|---|
| 有 RVA（指向代码段） | **112,502** |
| 无函数体（指针为 0：abstract/interface/PInvoke） | 13,305 |
| 未映射（模块没匹配上） | 173 |

**代码保护情况**：随机抽 2,000 个有 RVA 的方法，反汇编首条指令，**82.9% 是合法 ARM64 指令**，**17.1% 落在 TPRT 保护字节里**（`.byte` 垃圾，与之前 `0x1561000` 处的现象一致）。即约 9.3 万个方法体是明文，约 1.9 万个被加密。

**产出**：`work/rva.py`（RVA 表，含 `out/il2cpp/methods.tsv`）、`work/disasm.py`（按 RVA 或整程序集反汇编，`bl` 目标自动标注成 `Type::Method`）、`out/il2cpp/disasm/<assembly>.asm`。

`dump.cs` 里每个方法现在都带 `// 0x060001F6 slot 65535 RVA 0x03B69CD4` 一行。
"""
if "## 16. 方法指针" not in t:
    open(p, "a", encoding="utf-8").write(add)
    print("appended")
else:
    print("exists")
