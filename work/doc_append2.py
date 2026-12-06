import os
p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
add = """

---

## 15. 类型签名解析（Il2CppType 表定位）

`libil2cpp.so` 的 `.dynsym` 被抹名，找不到 `g_MetadataRegistration`，改用**结构特征扫描**定位：

- 扫 RW 段里的 `u32 count∈[40000,60000]` + 紧邻的 8 字节指针，要求该指针指向的连续数组里 ≥90% 的元素是"合法 Il2CppType 指针"（目标处 `type` 字段在 1..0x20）。
- 唯一命中：文件偏移 **0x6899DA0**，`typesCount = 57101`，`types = 0x671EA98`（va）。score 1.000。

`Il2CppType` 结构（16 字节，本作实测）：

| 偏移 | 类型 | 含义 |
|---|---|---|
| 0 | u64 | `data`：CLASS/VALUETYPE 时是 **TypeDefinitionIndex**（小数），数组/指针/泛型时是 VA |
| 8 | u32 | bitfield：attrs 低 16 位、`type` 在 bit16–23、num_mods bit24–29、byref bit30、pinned bit31 |

`Il2CppTypeEnum` 用的是 **END=0x00** 这一套（不是 0x01 起）：VOID=0x01、I4=0x08、R4=0x0C、STRING=0x0E、PTR=0x0F、BYREF=0x10、VALUETYPE=0x11、CLASS=0x12、VAR=0x13、ARRAY=0x14、GENERICINST=0x15、OBJECT=0x1C、SZARRAY=0x1D、MVAR=0x1E。

辅助结构（同样按本作布局）：

- `Il2CppGenericClass`：`typeDefinitionIndex`(i64) @0、`context.class_inst` @8、`context.method_inst` @16、`cached_class` @24。
- `Il2CppGenericInst`：`type_argc`(i64) @0、`type_argv`(ptr) @8。
- `Il2CppArrayType`：`etype`(ptr) @0、`rank` @8、`numsizes` @9、`numlobounds` @10、`sizes` @16、`lobounds` @24。

`Il2CppTypeDefinition` 第 5 个 i32（索引 4）是 **parentIndex**（索引 2 才是 byval/self），验证：`LightControlClip : PlayableAsset`、`LightControlTrack : TrackAsset`、`NavMeshAgentControlMixerBehaviour : PlayableBehaviour`，以及全表 parent 分布 object/ValueType/Enum/MonoBehaviour/Attribute/MulticastDelegate。

**成果**：`work/typeres.py`（解析器）+ `work/il2cpp_dump2.py`（带类型的 dump）→ `out/il2cpp/dump.cs` 23.2 MB / 630,465 行，**0 处未解析占位符**；再按程序集切成 `out/il2cpp/assemblies/*.cs`（104 个文件，`Assembly-CSharp.dll.cs` 8.6 MB 最大）。

**仍缺**：方法体（RVA/汇编）与字段访问修饰符（这两项在 metadata 里没有，需要 CodeRegistration 与方法指针表）。
"""
if "## 15. 类型签名解析" not in t:
    open(p, "a", encoding="utf-8").write(add)
    print("appended")
else:
    print("exists")
