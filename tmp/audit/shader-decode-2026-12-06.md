# 原版着色器 blob 解码：SMOL-V 判定 + 雾消费公式（2026-12-06）

只读分析。未修改任何既有文件、未开 Unity、未 commit。
所有新文件在 `D:\Desktop\ExAstris\tmp\audit\shader_decode\`；本报告是唯一写在上级目录的产物。

---

## 0. 结论摘要

| 问题 | 结论 | 置信度 |
|---|---|---|
| 容器是 SMOL-V 吗 | **是**。外层是 Unity `ShaderBinary`（count + [off,size,flag] 表），每个 program 内含 **2 条 SMOL-V 流**（Fragment 大、Vertex 小），尾部一张 Unity 反射表 | 确定（字节+规范逐字段对得上） |
| 能解码成标准 SPIR-V 吗 | **能**。纯 Python 实现的 `smolv_dec.py` 把 **638/638** 个模块还原成合法 SPIR-V，全部通过 `decoded_size` 与「指令词数与 OpData 长度一致」双重校验 | 确定 |
| SPIR-V 里还有源码级名字吗 | **几乎没有**。每模块只剩 5–7 个 `OpName`，全是 `vs_TEXCOORD*` 这类 varying；uniform 名被剥掉了 | 确定 |
| uniform 名从哪来 | **program 尾部的 Unity 反射表**（name → cbuffer 字节偏移）。这才是上一轮 `_FogParams1` 等字符串的真身 | 确定 |
| 雾公式读出来了吗 | **读出来了**（指令级，见 §3）。三层雾 `F1/C1 F2/C2 F3/C3`，`exp2(log2(c)*F.z)` 做幂、`C1` 那层用 `c²(3-2c)` 平滑、**`_FogDirAndPow.w > 0` 是运行时分支而不是着色器关键字** | 高 |
| ②–⑧ 读出来了吗 | **没有全部读出**。②③④⑦⑧ 只到「有几处采样 / 采样次数」；⑤⑥ 卡在**纹理变量名无法还原**（见 §5、§6） | — |

一句话：**blob 不再是黑盒，雾已经是读出的事实；剩下 ②–⑧ 的瓶颈从「格式不认识」变成了「纹理槽名字对不上号」，这是一步之遥的工作量，不是原理性障碍。**

---

## 1. 容器格式判定（证据链）

### 1.1 外层：Unity ShaderBinary

`Elrond/Object_HLOD` 的 `compressedBlob` lz4 解压后 **135892 B**（正好等于 JSON 里的 `decompressedLengths[0]`）。布局：

```
00000000  08 00 00 00              count = 8
00000004  64 00 00 00  8c 1b 00 00  00 00 00 00     entry0: off=0x64 size=0x1b8c flag=0
00000010  f0 1b 00 00  34 02 00 00  00 00 00 00     entry1: off=0x1bf0 size=0x234
...
```

- 首项 `off == 4 + 12*count == 0x64`；
- 8 项**逐项首尾相接**，最后一项 `off+size == 文件长度`；
- 同一规则在 `Elrond/Decal`（16 项）、`Elrond/MultiLayer`（52 项）、`Elrond/Water`（32 项）上复现。

这就是 Unity `ShaderBinary` 的「program 表」：一个 shader 的 8 / 16 / 52 个 program = 变体 × pass。

### 1.2 每个 program：0x74 字节头 + 2 条 SMOL-V + 反射表

以 `Elrond/Object_HLOD` program0（`off=0x64 len=0x1b8c`）为例：

| 偏移（文件内） | 内容 |
|---|---|
| 0x64 | program 头，**0x74 B**（长度不固定：0x74/0x80/0x84/0x90/0xa4/0xb8/0xc4，随 program 复杂度变） |
| 0xd8 | SMOL-V 流 #0（**Fragment**），11799 B |
| 0x2ee7 | SMOL-V 流 #1（**Vertex**），2692 B |
| 0x38c1 | 反射表，**2303 B**，到 0x41c0 = program 末尾 |

### 1.3 SMOL-V header 逐字段核对

`smol-v` 的 header 是 6 个 `uint32`（`smolv.h` 的 `kHeaderSize`）：

| 字段 | 实测（HLOD p0 frag） | 规范期望 |
|---|---|---|
| magic | `4c 4f 4d 53` = `0x534D4F4C` | `kSmolHeaderMagic = 'SMOL'`（字节序呈现为 "LOMS"）✅ |
| version | `0x01010000` | `(spirv_version & 0xFFFFFF) \| (encoding_version << 24)` → SPIR-V **1.0** + SMOL-V 编码 **1** ✅ |
| generator | `0x00080006` | glslang 生成器魔数 ✅ |
| bound | `1533` | id 上界，合理 ✅ |
| schema | `0` | 无 schema 扩展 ✅ |
| decoded_size | `0xA75C` = 42844 | 与解码结果**逐字节相等** ✅ |

> 上一轮「解压后头是 `08000000`」「没有 SPIR-V magic」的观察没错，但那是**容器头/程序头**，不是着色器头。真正的 SPIR-V 藏在第二层 SMOL-V 里，且 SMOL-V 把 `0x07230203` 换成了自己的 `SMOL` 魔数 —— 所以「全文搜不到 `0x07230203`」与「它就是 SPIR-V」并不矛盾。这是上一轮唯一的误判点。

### 1.4 排除过的其它格式

| 候选 | 否定证据 |
|---|---|
| 未压缩 SPIR-V | 无 `0x07230203`；头是 program 头 |
| GLSL/HLSL 文本再压缩 | 解压后无 `#version`/`void main`/`SV_Target`，只有零散 uniform 名 |
| DXBC / DXIL | 无 `DXBC` 四字符码、无 `0x43425844` |
| LLVM bitcode | 无 `BC C0 DE` |
| Unity 自有 `ShaderBinary`（无内层压缩）| 内层有 SMOL 魔数，且 `decoded_size` 精确成立 |
| PSSL/GLES 汇编 | 无 `!!shader`/`#pragma` 等标记 |

---

## 2. 解码方法与自校验

规范来源：`https://github.com/aras-p/smol-v`（public domain / MIT）。实际取到的是 vendored 副本
`https://cdn.jsdelivr.net/gh/godotengine/godot@master/thirdparty/misc/smolv.cpp`（GitHub raw 与镜像站当时 404 / 拒绝），
从中自动抽取了两张表：`kSpirvOpData`(367 项，hasResult/hasType/…) 与 `kSpirvOpNames`(367 项)，断言索引对齐。

解码关键规则（已实现）：
- 长度/操作码打包：`len = ((v>>20)<<4) | ((v>>4)&0xF)`，`op = ((v>>4)&0xFFF0) | (v&0xF)`；
- `op` 先过 `remap()`（15 组双射，如 `Decorate↔Nop`、`Load↔Undef`、`TypePointer↔MemoryModel`）；
- `len` 再过 `DecodeLen`（+1；`VectorShuffle` +4、`Decorate` +2、`Load`/`AccessChain` +3）；
- result id 用 zigzag 增量；`Decorate` 用 `prevDecorate` 增量；`MemberDecorate` 有批量 count 编码；
  `VectorShuffleCompact` 用 1 字节 swizzle。

校验（`s1_layout.py`，日志 `s1.log`）：

```
total SPIR-V modules decoded: 638
out/*.spv = 638 个
每个模块：len(out) == header.decoded_size  ✅
每个模块：Σ(指令 word 数) == len(out)      ✅
```

`smolv_dec.decode()` 的循环条件是 `while r.p < end and len(out) < decoded_size`，**因此一个 program 里的两条流可以顺序解、天然自定界**——这也是「每 program 恰好 2 条流」的独立旁证。

反汇编：`spirv_mod.py` 是手写的最小 SPIR-V 读取器（header + 指令流 + OpName/OpDecorate/OpMemberDecorate/OpType*/OpConstant/OpVariable/OpFunction/OpLabel/算术/采样），`s2_dump.py` 输出 `out/txt/<module>.spv.txt`，638 个全部通过、无一条格式化失败。

---

## 3. ① 雾：读出来的事实（最高优先级）

### 3.1 uniform 名 → cbuffer 偏移（`Elrond/Object_HLOD` fragment，PGlobals 结构体）

从 program 尾部反射表读出，并与 SPIR-V 的 `OpMemberDecorate Offset` **逐条对齐一致**（7 个 vec4 + 1 个 f32，名长字段 11/20/11/20/15/13/11/20 自洽）：

| 偏移 | 名字 | 形状 |
|---|---|---|
| 0xE4 | `_FogClearPar` | float（1×1） |
| 0x110 | `_FogParams2` | vec4 |
| 0x120 | `_FogColorAndOpacity2` | vec4 |
| 0x130 | `_FogParams3` | vec4 |
| 0x140 | `_FogColorAndOpacity3` | vec4 |
| 0x150 | `_MainLightColor` | vec4（雾也用！） |
| 0x160 | `_FogDirAndPow` | vec4 |
| 0x170 | `_FogParams1` | vec4 |
| 0x180 | `_FogColorAndOpacity1` | vec4 |

> 我方打包侧「22 个 HeightFog 参数 → 8 个 float4」现在有了**着色器侧的镜像**：这 8 个量就是 `_FogParams1..3` + `_FogColorAndOpacity1..3` + `_FogDirAndPow` + `_FogClearPar`。注意 **`_MainLightColor` 也在同一 struct 里且被雾代码读**，所以我方打包公式里若没有太阳色参与，那是缺项。

### 3.2 三层雾的语义（从指令序列反推）

三个「层」结构完全对称：`F?.xy` 两个高度、`F?.z` 指数、`F?.w` 未用；`C?.rgb` 颜色、`C?.w` 不透明度。

指令级证据（指令号对应 `out/txt/Elrond_Object_HLOD__p0_0.spv.txt`，`%N` 是 SPIR-V result id）：

```
%847-%850   -_FogParams2.y
%851-%856   -_FogParams3.y
%857-%859   %103.x = vs_TEXCOORD3.y          ; 高度来自 varying（不是直接取 worldPos）
%866-%875   (F2.x - F2.y), (F3.x - F3.y)
%882        1 / vec3(...)                    ; 归一化到 0..1
%886        %883.xyz = v123 * v162
%893        clamp(%883.xyz, 0, 1)
%898        log2(clamp.x)
%905        log2val * F2.z
%911        log2val * F3.z
%915        exp2(...)                        ; ==> pow(c, F.z) 用 exp2(log2(c)*F.z) 实现
%923        max(%883.zw, %123.xy)
%929        + 1
%933/%938   -_FogColorAndOpacity2.w / -_FogColorAndOpacity3.w
%945-%952   相加后 clamp(0,1)
%956-%964   %103.y - _FogParams1.xy          ; 第 1 层：高度减参考高度
%972        1 / (-_FogParams1.xy)
%975-%982   相乘后 clamp(0,1)                ; ==> clamp(1 - h/F1.x, 0, 1)，.x/.y 两路
```

第 1 层的衰减用**平滑曲线**，不是线性、也不是 pow：

```
%1149-%1153  C1.x - C1.y
%1165        1 / 它
%1175        clamp(0, 1)
%1180        c * (-2) + 3                 ; 3 - 2c
%1188        c * c
%1194        (3-2c)*c² - 1
%1201        C1.z * 它 + 1
```

即 **`factor1 = 1 + C1.z * (smoothstep01(c) - 1)`**，其中 `smoothstep01(c) = c²(3-2c)`。
`C1.z` = 强度（值 0 时 `factor1 ≡ 1`，即「不施加」）。

方向雾/散射项：

```
%1106   (%75 + 1) - _FogDirAndPow.w
%1110   clamp(0, 1)
%1115   1 - %956.y
%1119   加 %103.x
%1121   min(..., 1)
%1128   %103 = v90.xyz - _FogDirAndPow.xyz   ; 指向太阳的方向向量
%1132   (v75) * %103
%1136   + _FogDirAndPow.xyz
```

`_MainLightColor` 参与方向雾亮度：

```
%1041-%1057  1/(ML.x-ML.y) 一类归一化，ML.z 做指数
%1083-%1093  log2 -> * ML.z -> exp2          ; 又一处 pow，幂来自太阳色分量
%1099        max(...)
```

### 3.3 变体分支：不是关键字，是运行时 if

```
%1037  FOrdLessThan(0, _FogDirAndPow.w)   -> bool
%1137  OpLoad bool
       OpBranchConditional %1137 %1140 %1143
%1142  %1139 = %103        ; 方向雾分支
%1145  %1139 = v90.xyz     ; 非方向雾分支
```

**结论：没有 `_HEIGHT_FOG` / `multi_compile_fog` 这类关键字变体**（与上一轮「全文没有 `multi_compile_fog`」的观察一致）。雾的形态由 `_FogDirAndPow.w` 的**数值**在运行时切换。这对我们很关键：意味着 8 个全局量足以控制全部雾形态，不需要额外 keyword。

合成：

```
%1212/%1215  v90.xyz = fog * v552 + v63.xyz
%1226        clamp(v90.xyz, 0, 1)
%1232        1 - clamp
%1239        c * c
...
%1512        Output[0] = %1509 + %1511
```

### 3.4 尚未解出的部分

- `_FogClearPar`（0xE4, float）：在 `Elrond/Object` 里出现在 `%1927 = _FogClearPar`，紧邻 `1/%1926`、`*4.0` 与 Bitcast/BitFieldInsert 的哈希噪声区，**用途未定**（见 §6）。
- `_FogParams?.w` / `_FogColorAndOpacity1.w`：本 program 未见读取。
- 顶点阶段是否另算雾（`vs_TEXCOORD3.y` 是高度来源，其生成方式未追）。

---

## 4. ②–⑧ 状态

| # | 目标 | 状态 | 已有证据 |
|---|---|---|---|
| ② | `_INVERSEACES` | **未读出** | `Elrond/Skybox_C02` = `MQ_TAAU_True_shaders/unnamed_-5074471309389760797.json`；frag 仅 4 处采样（`ImageSampleImplicitLod`×3 + `ImageGather`×1 @ 指令 757/826/832/1501）。ACES 逆变换是纯算术、不涉纹理，需要把该模块按 `pow/exp2` 邻域扫一遍才能定位 |
| ③ | 云流动相位 | **未读出** | `Elrond/Sky/Cloud_Mid`；属性缺省值已读到（很有用）：`_TimeSpeed` 默认 `(0.2,-0.5,0.5,0)`、`_FlowSpeed` 默认 `(0.01,-0.5,0.5,0)`、`_SkyFlowmap` 是 2D 图、`_Tex2` 是 cubemap、`_LIGHTING`/`_Tex2mask`/`_lightingRCol` 是闪电组 |
| ④ | 太阳盘 | **未读出** | 与 ② 同一模块，`_SunDisc` 未在反射表确认 |
| ⑤ | `_NormalTex` 的 B/A | **未读出（卡点）** | 见 §5：纹理变量名无法还原，导致「哪一处采样是 `_NormalTex`」定不下来 |
| ⑥ | `_RMGITexture` | **有负结果（有价值）** | `Elrond/Object_HLOD` 的属性表只有 3 个：`_BaseColorTex _NormalTex _RMGITexture`，但该 program 的**反射纹理表里没有 `_RMGITexture`**（只有 `_BaseColorTex/_NormalTex/unity_Lightmap/unity_LightmapInd/unity_SpecCube0`），全模块采样点仅 6 处。**推断：`_RMGITexture` 在这条 pass 里根本没被采样**（判据：反射表无该名 + 采样点计数），它要么在别的 program（HLOD 共 8 个 program）、要么只作材质槽占位 |
| ⑦ | MultiLayer splat/control 8 槽 | **未读出** | 41 个属性名已拿全（`_UVMODE _Control _SplatRange _Splat1Col/_Splat1Color/_Splat1Roughness/_Splat1Metallic/_Splat1 _Splat2* _Splat3 _BaseNormalTex _UV01 ...`）；frag 7 处采样（指令 1471/1542/1549/1556/1564/2855/4160），形如「连续 4 次同坐标族采样」= splat 三层 + 基础层，但名字未挂上 |
| ⑧ | Water / StreamWater 6 槽 | **部分** | `Elrond/StreamWater` 反射表读出：`7=_underColorTex 8=unity_SpecCube0 9=_SceneDepthTexture 10=_SceneColorTexture 11=_SceneProxyShadowmapTexture`；frag 10 处采样。`Elrond/Water` frag 9 处采样，名字未挂上 |

---

## 5. 卡点（具体到字节）

**纹理/采样器变量名无法还原。** 原因有两层：

1. SPIR-V 里 `OpName` 被剥，`OpVariable`（`UniformConstant`）只剩 id；
2. 反射表的**纹理段**记录格式与 cbuffer 段不同：实测为
   `[name][pad][u32 0][u32 (binding<<8)][u32 0xFFFFFF08][u32 0x000004FF]`
   （`Elrond/Object` 上解出 `5=_BaseColorTex 6=_NormalTex 7=unity_SpecCube0 8=_PrevDepthTexture 9=_MainLightShadowmapTexture 10=_SceneProxyShadowmapTexture`，
   与 SPIR-V 的 `OpDecorate Binding` 数值吻合），
   但**该解析在 `Object_HLOD`/`MultiLayer`/`Skybox_C02` 等模块上会失步**（`s11_tex.py` 里 `bindings:` 为空），
   说明这些 program 的纹理段前面还有别的记录形状（推测是 sampler / structured-buffer 段），扫描器需要按段的**计数前缀**推进而不是靠形状猜。

于是「指令 964 的采样是不是 `_NormalTex`」无法断言 —— 而 ⑤⑥⑦⑧ 全都依赖这一条。这是**唯一**的卡点，且是工程性的（写一个按段计数的解析器），不是原理性的。

---

## 6. 复现命令

```bash
cd /d/Desktop/ExAstris/tmp/audit/shader_decode
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"

$PY s1_layout.py          # 容器解析 + 638 个 SMOL 流解码 -> out/*.spv, out/index.json
$PY s2_dump.py            # -> out/txt/*.spv.txt（638 个）
$PY s7_named.py           # 命名反汇编 -> named_<shader>_<stage>.txt
$PY s10_paths.py          # shader 名 -> 资产路径 -> shader_paths.json
$PY s11_tex.py            # 纹理 binding 解析 + 采样点清单
$PY s9_probe.py           # 对某 shader + 正则打印命中窗口
```

已生成的中间产物（都在同一目录）：`out/`（638 `.spv` + `index.json`）、`out/txt/`（638 反汇编）、`named_HLOD_frag.txt`、`sym_HLOD_frag.txt`、`shader_paths.json`、`s1.log`。脚本：`smolv_tables.py` `smolv_dec.py` `spirv_mod.py` `s0_tables.py` `s1_layout.py` `s2_dump.py` `s3_refl.py` `s4_fog.py` `s5_consts.py` `s6_sym.py` `s7_named.py` `s9_probe.py` `s10_paths.py` `s11_tex.py`。

---

## 7. 坑（下一个人别再踩）

1. **`grep` 工具不能搜 `out/assets/apk/assets/shaders/**/*.json`**：这些 JSON 是单行、几百 KB，grep 会把整行吐出来，一次就把上下文打爆。要按名字找 shader 用 Python 流式读。
2. 着色器资产 JSON 顶层 `m_Name` 恒为 `""`，真名在 `m_ParsedForm.m_Name`；而且**真名带 `Elrond/` 前缀**：`Elrond/Skybox_C02`、`Elrond/Sky/Cloud_Mid`、`Elrond/Water`、`Elrond/StreamWater`、`Elrond/Surface/TerrainT4M`、`Elrond/Elrond_VolumetricFogRayMarching`、`Elrond/Scene_Effect`、`Elrond/Scene/Rock`、`Elrond/Object_Light`、`Elrond/Billboard`、`Elrond/Decal`、`Elrond/MultiLayer`、`Elrond/Object`、`Elrond/Object_HLOD`。
3. `spirv_mod` 里 `it.name` **不带 `Op` 前缀**（是 `AccessChain`/`Load`/`Store`），写成 `"OpAccessChain"` 会静默匹配 0 条。
4. SPIR-V 的 `OpType*` **没有 type 操作数**：`OpTypeFloat` 宽度在 `w[2]`、`OpTypePointer` 在 `w[2]/w[3]`。按 `w[3]/w[4]` 写会 `IndexError`。
5. `OpTypeForwardPointer`(39) 无 result id，不能塞进 `types{}` 覆盖真正的 `OpTypePointer`。
6. 反射表每段**第一条**前面多一个 dword（`_Ash` 会被读成偏移 25）；只信 4 对齐且在 `0x40..0x800` 的项。`_CurveKeyMid` 会出现两次（0x104 真、0x260 假）。
7. `decompressedLengths[0]` 有时是 `[[n]]`、有时是 `int`，两种都要处理。
8. 同一模块里两个 UBO 会有**同名成员**（`PGlobals` 与另一个 31 成员 struct 都有 `_FogParams1`），靠「名字 → 变量」的朴素映射会互相覆盖；必须按 `OpAccessChain` 的根变量区分。
9. 纹理段解析不能靠「形状猜记录」，必须按段的计数前缀推进（§5 的卡点就出在这）。

---

## 8. 下一步（按性价比排序）

1. **（解锁 ⑤⑥⑦⑧，半天量级）** 修 `s11_tex.py` 的纹理段解析：先把 program 尾部的反射表按「段」切开（每段有一个 `[u32 计数]` 前缀，纹理段其后每条 = name + 16 字节），再按 `binding` 与 `OpDecorate Binding` 对齐。做完后 `_NormalTex`/`_RGMC`/`_Control`/splat 槽的名字自动落到采样指令上，⑤⑥⑦⑧ 基本是抄指令。
2. **（解锁 ②③④，1 小时量级）** 对 `Elrond/Skybox_C02`、`Elrond/Sky/Cloud_Mid` 的 frag 直接读 `out/txt/*.txt`：ACES 逆向的特征是 `log2/exp2` + 常数矩阵，云流动的特征是「`_Time` 乘 `_FlowSpeed` 后加到 UV」——这两类在反汇编里肉眼可辨，不需要纹理名。
3. **（补雾的最后一块）** `_FogClearPar` 的用途：对 `Elrond/Object` 的 `%1927` 附近做 use-def 回溯（`spirv_mod.uses_of()`），看它最后进的是 `OpFMul` 的哪一支。
4. 把 `named_*.txt` 里的 `?`（未命名）占比降到 0，靠 §8.1 一起解决。

---

## 9. 未验证

- 只逐字节核对了 `Elrond/Object_HLOD` 的 program0；其余 637 个模块只做了「解码成功 + 长度自洽 + 反汇编不崩」的机器校验，**没有人工逐条比对语义**。
- 雾公式的**数值语义**（`F?.xy` 到底是「两个高度」还是「起止距离」、单位是米还是归一化）未验证：指令层面只能确定它们进的是 `1/(x-y)` 与 `h - F1.xy` 这两种组合。需要拿真实关卡的 HeightFog 参数代入我方实现，与截图对比才能定标。
- `vs_TEXCOORD3.y` 作为高度来源，其顶点阶段生成方式未追（是否 `worldPos.y`、是否减去相机高度）。
- HLOD 的 8 个 program 里其余 7 个是否都含同样雾代码，未逐个数。
- 纹理段解析失败的具体失步位置未定位（只知道 `bindings:` 为空）。

---

# §9 追加：雾语义钉死（与 C# 打包的冲突裁决）

## 9.1 A1(a) 哪个 program 在消费这 8 个全局量

`Elrond/Object_HLOD` 共 8 个 program，各 2 条流（FRAG/VERT）。按符号命中次数统计（`s12_fogsem.py`）：

| program | stage | F1 | F2 | F3 | C1 | C2 | C3 | D | ML | ClearPar |
|---|---|---|---|---|---|---|---|---|---|---|
| p0 p1 p4 p5 p6 p7 | FRAG | 2 | 3 | 3 | 4 | 3 | 3 | 4 | 5 | 1 |
| p2 p3 | FRAG | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 0 |
| 全部 8 个 | VERT | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

结论：**6 个 FRAG program 完整消费全部 8 个量**（p0/p1/p4/p5/p6/p7）；p2/p3 只碰 `_FogColorAndOpacity1` 一次（另一类 pass）；**顶点阶段完全不碰雾**（雾是纯像素阶段，`vs_TEXCOORD3` 只提供插值数据）。

8 个名字的 cbuffer 偏移（§3.1 已与 `OpMemberDecorate Offset` 对齐）与 C# 推的 8 个 PropertyToID **一一对应**：F1@0x170、F2@0x110、F3@0x130、C1@0x180、C2@0x120、C3@0x140、D@0x160、ClearPar@0xE4（ML@0x150 同 struct）。**这条不是冲突来源。**

## 9.2 A1(c) 冲突裁决：`_FogDirAndPow` 是 lerp 起点，不是太阳方向（我上一轮读错）

读出的事实（修正 §3.2）：

```
1044  %1125 = _FogDirAndPow                                   ; 整向量 load
1047  %1128 = v90.xyz + (-_FogDirAndPow.xyz)
1048  %103  = v90.xyz + (-_FogDirAndPow.xyz)                  ; %103 := v90 - D.xyz
1052  %1132 = v75 * %103                                      ; v75*(v90 - D.xyz)
      %1136 = v75*(v90.xyz - D.xyz) + D.xyz                   ; = lerp(D.xyz, v90.xyz, v75)
```

`t = v75`（由 `_MainLightColor` 那条 pow 算出的方向强度），`lerp(起点=D.xyz, 终点=v90.xyz, t)`。**`.xyz` 是一个 vec3 起点（"雾外远处颜色"），不是太阳方向**——上一轮 §3.2 写成"太阳方向"是错的，在此更正。判据：`%1128 → %1132 = v75*%103 → %1136 = +D.xyz` 是 lerp 标准三步，不是方向散射。

分支（raw 反汇编逐字）：

```
%1036 = _FogDirAndPow.w
%1037 = (0 < _FogDirAndPow.w)        ; FOrdLessThan
%1137 = OpLoad bool
        OpBranchConditional %1137 %1140 %1143
%1142   %1139 = %103                  ; true  : lerp(D, v90, v75)
%1145   %1139 = %90.xyz               ; false : 原样 v90
```

**c01 日间 `D=(1e7,1e7,0,0)` 的行为：**
- `0 < D.w` = `0 < 0` = **false** → 走 `%1145`，**方向雾关闭**；
- `D.x/D.y`（两个 1e7）只进 `%1128/%1132` 那个**被分支丢弃**的 lerp 起点，**不进最终颜色**（`%103` 在 1048 被覆盖，之后只在 true 分支被读）；
- `D.z=0` 同理；`D.w=0` 还参与 `%1106 = %75 + (-D.w)`（= `%75`，即"不减"）。

**裁决：两边都没错，是我上一轮读错。** C# 填 `(HeightFogDepthFar, HeightFog01DepthFar, 0, 0)` 与 shader 自洽：
- `.w=0` 是**方向雾总开关**（`0 < w` 才启用）；
- `.x/.y` 是两个**远距离参数**，日间取 1e7 即"无穷远=退化"，且即便被读也在被丢弃的分支里；
- ⇒ **日间方向雾关闭**。我方实现照抄：`D.w<=0` 时整段方向项跳过，不要按"太阳方向"算。

> 遗留疑点（推断）：`.x/.y` 作为"far 距离"在 shader 里没有直接标量用法（只作 vec3 分量），真正的消费点可能在更深的 pass 或我没追到的位置。就本 program 而言，`.x/.y` 是**读取但不影响输出**。

## 9.3 A2 强度分量 = `.z`（蓝通道 0.896），不是 `.w`

逐字（`named_HLOD_frag.txt`）：

```
1060  %1149 = _FogColorAndOpacity1.y
1062  %1152 = _FogColorAndOpacity1.x
1067  %1159 = _FogColorAndOpacity1.y
1094  %1198 = _FogColorAndOpacity1.z      <-- 强度旋钮
```

`%1198` 立刻进 `%1201 = C1.z*... + 1`（§3.2 的 `1 + C1.z*(c²(3-2c) - 1)`）。
**`_FogColorAndOpacity1.w` 在本 program 一次都没 load** → 日间那个 `0.3` 是**死参数**，强度接 **`.z`（0.896）**。差 3 倍的风险解除。

## 9.4 A3 `h` 是什么 + 合成式

世界位置重建（逐字）：

```
114  %94  = -%vs_TEXCOORD3
124  %99  = (-%vs_TEXCOORD3) + %97
126  %101 = vshuf((-TEXCOORD3 + %97).x, .y, .z, %90.w)
```

`%97` 与 `_ZBufferParams`（123 行）相邻、且被加在负的 TEXCOORD3 上 → Unity 标准 `posWS = _WorldSpaceCameraPos - viewRay`（`vs_TEXCOORD3` = `camPos - posWS` 的插值）。
**推断（高置信，`%97` 的 def 行未钉死）**：`%101` = `posWS`，`h = posWS.y` = **世界高度**。判据：① 负号+相机位置的标准形式；② 雾块里 `h` 只被减 `F1.xy` 两个"高度"，量纲上必须是世界 Y；③ 顶点阶段完全不碰雾，`h` 只能是插值位置类 varying。

合成（逐字）：

```
1215  v90.xyz = fog * %552 + %63.xyz
1226  clamp(v90.xyz, 0, 1)
```

`%63` 是**累加的光照结果**（108–120 行被反复 `%63 = ... * NdotL` 累加），`fog` 是雾系数，`%552` **未追到定义**。
形态是 **`out = 光照 + fog * %552`（加法）**，不是 lerp。若 `%552` 本身是 `(1-a)` 则与 lerp 等价——**这一步没验证**，是我方实现唯一需留意处（纯加法会过曝）。

## 9.5 A4 三层不对称 + 死参数

| 层 | 密度/衰减 | 上色方式 |
|---|---|---|
| 层 1（C1） | `c²(3-2c)` 平滑（`%1180/%1188/%1194`），再 `1 + C1.z*(...)` | 作为**乘子** |
| 层 2（C2） | `exp2(log2(clamp(...)) * F2.z)`（`%904/%915`） | `%952` 后与 `%90` 混合，`%996/%1008` 整向量 load |
| 层 3（C3） | 同层 2（`%910/%915`，共用同一 `exp2`） | 逐字 `%1030 = v75*v90.xyz + C3.xyz`（lerp 到 C3），`%1028` 整向量 load |

**只有层 1 走 smoothstep，层 2/3 走 pow + 朝自己颜色 lerp。**

本 program 内**从未被 load 的死参数**：`_FogParams1.w`、`_FogParams2.w`、`_FogParams3.w`、`_FogColorAndOpacity1.w`。
被读的：`C2.w`/`C3.w`（`%933/%938`，负号后进不透明度）、`D.w`（开关+减数）。
⇒ C# 的 `F1.w=DepthFogHeight / F2.w=HeightFogDepth / F3.w=HeightFog01Depth` 在 HLOD 像素阶段**是死参数**（要么给别的 shader 用，要么打包路径里没被消费）。

## 9.6 A5 `_MainLightColor` 的 pow 与 ML=0 后果

```
966   %1042 = _MainLightColor            ; 整向量
969   %1045 = v103 + (-ML)               ; v103 - ML
973   %1049 = _MainLightColor.y
975   %1052 = _MainLightColor.x
976   %1053 = (-ML.y) + ML.x             ; ML.x - ML.y
978   %1056 = _MainLightColor.w
986   %1064 = 1 / vec2(%162.xy)
1007  %1083 = log2(%1081)
1010  %1088 = _MainLightColor.z          <-- 幂
1011  %1090 = (%1085 * %1087)            ; * ML.z
1014  %1093 = exp2(%1091)                ; ==> pow(x, ML.z)
1018  %1099 = max(%1095, %1097)
```

完整形态：**`pow(clamp(<1/(F.x-F.y) 归一化>, 0, 1), _MainLightColor.z)`**，输入含 `v103 - ML.xyz` 与 `1/(ML.x - ML.y)`。

**ML 全零的后果（推断，有判据）**：`ML.x - ML.y = 0` → `%1053 = 0` → `1/那项` = **inf**；`pow(x, ML.z=0)` 底数<1 得 1、=0 未定义（GPU 常返 1 或 NaN）。⇒ 我方在内置 Forward 下不设这个 URP 专用量会导致 **NaN 黑块 / 方向项恒 1**。**动作：必须给 `_MainLightColor` 填非零安全值（主光颜色或 (1,1,1,1)），不能留 0。**

## 9.7 B 段未完成（卡点更清楚了，仍未解）

纹理段解析仍未修好。原因：反射表里 cbuffer 段与纹理段的记录**交错**（同名既出现 cbuffer 形状也出现纹理形状），按形状扫描必然把 cbuffer 记录吃成纹理并把游标带偏。
正解：**按段计数前缀推进**——尾部先有一串 `[u32 段类型][u32 条数]`，cbuffer 记录 = name+4dword，纹理记录 = name+4dword 但首 dword 恒 0、第三 dword 低字节恒 0x08。
下一步命令：改 `s11_tex.py` 为「先读段头、再按 条数×记录长 跳过」，用 `Elrond/Object`（已知 5/6/7/8/9/10 全对）当回归基准，再跑 HLOD/MultiLayer/Skybox/Water。
⑤⑥⑦⑧ 因此**仍是 §4 的状态**；⑥ 的负结果待复核（HLOD 8 个 program 只查了 p0，p1/p4/p5/p6/p7 与 p0 同构、p2/p3 是另一类 pass，需逐个查）。

## 9.8 C 段未完成

`Elrond/Skybox_C02`、`Elrond/Sky/Cloud_Mid` 的算术尚未扫（②③④）。文件都在 `apk/assets/shaders/MQ_TAAU_True_shaders/`，`s7_named.py` 可直接出命名反汇编；ACES 逆特征 = `log2/exp2` + 常数矩阵，云流动特征 = `_Time * _FlowSpeed` 后加到 UV。
下一步命令：`$PY s7_named.py` 后 grep `named_Skybox_C02_frag.txt` 里的 `exp2|log2|_Time|_FlowSpeed|_SunDisc`。
