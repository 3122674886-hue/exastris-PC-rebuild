import os
p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
add = """

---

## 13. global-metadata.dat 加壳规则（已破解）

文件 16,095,028 B，**不是整体加密**，而是"64KB 分块 + 局部异或"：

| 区域 | 处理 |
|---|---|
| 前 0x1000 字节 | 全部 `^ 0x66`（含被改写的 magic 与头部字段） |
| 每个 64KB 块内 `[0x1000, 0x5000)` | `^ 0x66`（每块 16KB，共 245 块） |
| 其余 | 明文 |

- 原 magic `0xFAB11BAF` 被替换成 `0x12724394`，version 字段同样被覆盖；解密后需写回 `0xFAB11BAF` + `24`。
- 解密脚本：`work/meta_decrypt.py` → `work/meta_dec/global-metadata.dat`（16,095,028 B，与源同大小，零填充/零偏移）。
- 判定依据：按 64KB 分块统计 `0x66` 占比，块内 `[0x1000,0x5000)` 均值 0.289 / 中位 0.350，块外均值 0.003 → 规则成立；解密后名字表首串即 `mscorlib`，类型表 `nameIndex` 命中率 98%+。

## 14. IL2CPP 元数据布局（本作实测）

`Il2CppGlobalMetadataHeader` 之后按 (offset,size) 成对排列 31 段，本作实测：

```
stringLiteral 256/134152      stringLiteralData 134408/464052   string 598460/3585796
events 4184256/6072           properties 4190328/419200         methods 4609528/4031360
parameters 9552100/1552968    fields 11105068/1242396           typeDefinitions 13638456/1666984
images 15305440/4160          assemblies 15309600/6656          ...
```

结构体尺寸（全部用"总字节数能否整除 + 字段自洽"反推）：

| 结构 | 尺寸 | 关键字段顺序 |
|---|---|---|
| Il2CppTypeDefinition | **88 B** | nameIndex, namespaceIndex, byvalType, byrefType, declaringType, parentType, elementType, **flags**, fieldStart, methodStart, eventStart, propertyStart, nestedTypesStart, interfacesStart, vtableStart, interfaceOffsetsStart（空段为 -1）, 8×u16 计数, bitfield, token |
| Il2CppMethodDefinition | 32 B | nameIndex, declaringType, returnType, parameterStart, genericContainer, token, flags, iflags, slot, parameterCount |
| Il2CppFieldDefinition | 12 B | nameIndex, typeIndex, token |
| Il2CppParameterDefinition | 12 B | nameIndex, token, typeIndex |
| Il2CppPropertyDefinition | 20 B | nameIndex, get, set, attrs, token |
| Il2CppEventDefinition | 24 B | nameIndex, typeIndex, add, remove, raise, token |
| Il2CppImageDefinition | 40 B | nameIndex, assemblyIndex, typeStart, typeCount, exportedTypeStart, exportedTypeCount, entryPoint, token, customAttributeStart, customAttributeCount |

校验：`max(fieldStart+field_count)=103,533`（= fields 段总数）、`max(methodStart+method_count)=125,980`（= methods 段总数）、`sum(image.typeCount)=18,943`（= 类型总数）—— 三者全部精确相等，说明布局解析正确。

**产出**：`work/il2cpp_dump.py` → `out/il2cpp/dump.cs`（22.7 MB / 630,465 行）：18,943 个类型、125,980 个方法、103,533 个字段、129,414 个参数、20,960 个属性、253 个事件、104 个程序集，全部带 token 与中文命名空间。

**已知限制**：字段/返回值/参数的具体类型仍显示为 `<T索引>`，因为类型信息在 `libil2cpp.so` 的 `Il2CppType` 全局表里，需要先定位 `Il2CppMetadataRegistration` 才能解析。
"""
if "## 13. global-metadata.dat" not in t:
    open(p, "a", encoding="utf-8").write(add)
    print("appended, size", os.path.getsize(p))
else:
    print("already present")
