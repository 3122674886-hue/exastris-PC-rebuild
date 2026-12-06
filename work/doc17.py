p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
sec = """
## 17. 字符串字面量（16,769 条，88% 可还原）

metadata 里的字面量段有两块：`stringLiteral`（表，每条 8 字节 `{u32 length; u32 dataIndex}`）与 `stringLiteralData`（UTF-8 字节流）。本作的偏移是 `256 / 134152` 与 `134408 / 464052`，即 **16,769 条字面量**。

用 `work/make_strings2.py` 导出到 `out/il2cpp/strings.txt`（Tab 分隔 `index / length / text`）：

| 类别 | 条数 |
|---|---|
| 正常文本（含 192 条中文） | 14,608 |
| 非 UTF-8 二进制 | 113 |
| **无法还原** | **2,048** |

那 2,048 条正好是表内索引 **480..2527**，落在第 0 个 64 KiB 块的 `[0x1000, 0x5000)` 窗口里。这个窗口 **熵 7.99、`0x66` 占比 0.006**，是真正的强加密（不是 XOR-0x66），只能由 TPRT 保护的运行时例程在内存里解，静态拿不到。全文件同类窗口统计：`xor0x66=177`、`cipher=1`、`plain=67` —— 只有这一个窗口是密文。

**代码侧回连失败（记录，避免重做）**：尝试把 `mov w0, #imm` 后面紧随的 `bl` 参数当字面量索引，扫描 Assembly-CSharp 得到 11,941 处站点，但查表结果是 `'klo'` / `'FBW'` / `'F5?52#+FD'` 这类垃圾 —— 假设错误，那些 imm 是 type/method 索引，不是字面量索引。另：`metadataUsages` 计数为 0（本作不生成 usage 表）；字面量**不在 .so 里**（搜 `AkRoomManagerEx`、`PlayerController`、`Load failed` 全 0 命中），所以只能停在 metadata 侧。

查询工具：`python work/strings.py 942` 直接按索引取文本。

"""
if "## 17. 字符串字面量" not in t:
    t = t.rstrip() + "\n" + sec
    open(p, "w", encoding="utf-8").write(t)
    print("appended section 17")
else:
    print("already present")
