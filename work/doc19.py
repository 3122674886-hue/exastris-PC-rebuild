p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
sec = """
## 19. 运行时解出 TPRT 加密的方法体（覆盖率 76% → 99.99%）

**原理**：TPRT 把方法体加密在文件里，运行时按需解密。解密后的指令落在进程的**私有映射**里（`libil2cpp.so` 的 `r--p` 段，offset 0），所以 `/proc/<pid>/mem` 读出来就是明文，而磁盘上的文件仍是密文。

**步骤**（`work/dump_code.py` + `work/disasm_mem.py`）：
1. 从 `maps` 找 `libil2cpp.so` 的 `r--p` 段（本次 `0x400023200000-0x400029779000`，`0x6579000` = 101.3 MB，file offset 0）。
2. `adb exec-out "dd if=/proc/<pid>/mem bs=4096 skip=<start/4096> count=<size/4096>"` 抓 101 MB 到 `work/mem_code/guest_400023200000.bin`。
3. 与磁盘文件逐字节比：**有 4,570 个 4 KiB 页不同（17.9 MB）**，差异集中在 `0x??1000-0x??4FFF` 这种每 64 KiB 块内 16 KiB 的窗口 —— 和 metadata 的加密窗口是同一套排布；另有一处 `0x1a378-0x28ba7`（59 KB）是动态链接器改写的 `.dynsym/.rela`，与代码无关。
4. `work/disasm_mem.py` 用"页级混合镜像"反汇编：页不同就用内存副本，页相同就用文件字节；每条方法标注 `[mem]` 表示代码来自运行时段。

**结果**：

| 指标 | 文件版 | 内存版 |
|---|---|---|
| 成功反汇编 | 85,766 | **112,501** |
| 仍为乱码 | 26,736 | **1** |
| Assembly-CSharp | 30,561（10,111 乱码） | **40,672（0 乱码）** |
| 产物体积 | 161.4 MB | 215.9 MB |

- 28,118 个方法来自内存副本（含全部 10,111 个原先加密的游戏主逻辑方法）。
- 抽样检查（如 `Microsoft.CodeAnalysis.EmbeddedAttribute::.ctor` @ RVA 0x268D494）是合法的尾调用 `mov x1, xzr; b 0x38a39f8`，不是垃圾。

**注意**：同一份 `libil2cpp.so` 在 maps 里出现两次（`0x400023200000` 与 `0x7b1473070000`），两处都是 `r--p`；执行实际发生在翻译层 `[anon:Mem_0x20000000]`（`rwxp`）。取第一处即可，内容和执行用的源码一致。

"""
if "## 19. 运行时解出 TPRT" not in t:
    open(p, "w", encoding="utf-8").write(t.rstrip() + "\n" + sec)
    print("appended section 19")
else:
    print("present")
