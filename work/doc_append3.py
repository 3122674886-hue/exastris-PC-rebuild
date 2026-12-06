p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
old = "**仍缺**：方法体（RVA/汇编）与字段访问修饰符（这两项在 metadata 里没有，需要 CodeRegistration 与方法指针表）。"
new = """**泛型实例**：`Il2CppGenericClass` 的第一个 8 字节在本作是 **Il2CppType\\* 指针**（不是 v24 文档里的 typedef 索引，值落在数据段 VA 范围内，如 0x69A0000），按 `> 0x100000 视为指针` 分流后，`List<AkRoomPortalEx>` 这类签名才能正确还原；泛型实参从 `context.class_inst` → `Il2CppGenericInst{argc, argv}` 取。

**仍缺**：方法体（RVA/汇编）与字段访问修饰符（这两项在 metadata 里没有，需要 CodeRegistration 与方法指针表）。"""
assert old in t
open(p, "w", encoding="utf-8").write(t.replace(old, new))
print("doc updated")
