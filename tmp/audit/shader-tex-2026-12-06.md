# 纹理段解析与着色器算术（任务 B / 任务 C）

> 2026-12-06 · 只读分析 · 范围：原版 SPIR-V 的纹理段（反射表）解析 + `_NormalTex` B/A + `_RMGITexture` 复核 + MultiLayer/Water/Decal/T4M + Skybox_C02 / Cloud_Mid / FogRayMarching 算术
> 新建文件只在 `tmp/audit/shader_tex/`；未改 `shader_decode/`、`fog_sem/`、Unity 工程；未 commit；未开 Unity。

---

## 做了什么

1. 在 `tmp/audit/shader_tex/` 写了 12 个脚本（`t0`–`t11` + `q.py`），全部只读调用既有 `shader_decode/s4_fog.py`、`smolv_dec.py`、`spirv_mod.py`：
   - `t0_tail.py` 反射表 hexdump；`t1_records.py` 记录几何测量；`t2/t3` 两次错误假设的过渡版；`t4_tex.py` 有 bug 的早版；
   - **`t5_tables.py` 正确解析器**（本次核心交付）；`t6_scan.py` 全量名字扫描；
   - `t7_sample.py` 采样点解析（采样指令 → 纹理名/binding/UV）；`t8_uv.py` UV 追到 `vs_TEXCOORDn`；
   - `t10_ubo.py` UBO 成员名/偏移（`AccessChain` → `块.成员`）；`t11_chan.py` 通道级分析（贴图哪几个通道真被读）；
   - `q.py` 单模块查询器（`summary/uses/expr/store/grep/range/consts`，输出带 txt 行号）。
2. 用 `t5` 解出 14 个真实 shader 全部 program 的纹理表 + cbuffer 表，并与 SPIR-V 的 `OpMemberDecorate Offset` 做交叉校验。
3. 用 `t11` 对 Object / HLOD / MultiLayer / Decal / Water 的 205 个 program 做「通道级」统计，回答 B/A 到底读没读。
4. 读 `Elrond/Object`、`Elrond/Object_HLOD`、`Elrond/MultiLayer`、`Elrond/Skybox_C02`、`Elrond/Sky/Cloud_Mid` 的反汇编片段。

## 证据

所有命令都从 `D:/Desktop/ExAstris/tmp/audit/shader_tex/` 下执行，`PY` = `C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`。

```bash
# 1) 单 shader 全 program 的纹理表 + cbuffer 表 + 交叉校验
$PY t5_tables.py "Elrond/Object"            # 回归基准
$PY t5_tables.py "Elrond/Object_HLOD" "Elrond/MultiLayer" "Elrond/Skybox_C02"

# 2) 某个名字是否被任何 program 引用（_RMGITexture 复核）
$PY t6_scan.py _RMGITexture                 # 750 条路径 × 每条 program 尾部字面搜索

# 3) 逐 program 采样点（行号 / binding / UV）
$PY t7_sample.py "Elrond/Object" 0
$PY t8_uv.py "Elrond/Object" 0

# 4) 通道级：贴图哪几个通道被常量下标读
$PY t11_chan.py "Elrond/Object" "Elrond/Object_HLOD" "Elrond/MultiLayer" "Elrond/Decal" "Elrond/Water"

# 5) 反汇编定位（行号即 out/txt 行号）
sed -n '1140,1260p' ../shader_decode/out/txt/Elrond_Object__p0_0.spv.txt
sed -n '650,700p'   ../shader_decode/out/txt/Elrond_Object_HLOD__p1_0.spv.txt
```

产物：`agg_object.txt` / `agg_hlod.txt` / `agg_multilayer.txt` / `agg_decal.txt` / `agg_water.txt`（`t11` 输出）。

## 结论

### 1. 纹理段解析：**已打通**，`Elrond/Object` 回归通过

记录流是**逐字节紧凑打包**的：`[u32 nameLen(2..64)][name 全 ASCII][pad 0..3][payload]`，长度字**不对齐**（实测位置 111/579/699/749/2625/2661 混合），只能滑动扫描；payload 相对**文件绝对偏移**做 4 对齐，所以 pad 随 program 起始偏移变化。这就是「段类型 + 条数」推进的真实形态——表内是**分段**的：

| 段 | payload 形状 | 实例 |
|---|---|---|
| 块头 + 成员 | 8 B `[u32 byteSize][u32 memberCount]`，其后每成员 24 B `[0][1][shape][0][0][byteOffset]`，`shape`=分量数 | `MainLightShadows`=`f0 02 00 00\|03`；`PGlobals849119960`=`c0 01 00 00\|20`；`UnityPerDraw`=`f0 02\|16`；**`UnityPerMaterial`=`68 00 00 00\|0`（成员名与偏移根本没导出）**；`VGlobals`=`80\|02` |
| 纹理 | 16 B `[u32 0][u32 0x08000000\|binding][u32 (tag<<24)\|aux][u32 dim]`，dim 4=2D 8=Cube | `_NormalTex`=`00000000 06000008 08ffffff 04000000` |
| 资源/描述符 | 变长，UBO 与 structured buffer | `_lightColorAttenYProps` b13 / `_lightPosAttenXProps` b14 / `_lightsGridBuffer` b11 / `_lightsIndexBuffer` b12 |

**回归验证（PASS）** `Elrond/Object` prog0：

```
5=_BaseColorTex[2D]  6=_NormalTex[2D]  7=unity_SpecCube0[Cube]
8=_PrevDepthTexture[2D]  9=_MainLightShadowmapTexture[2D]  10=_SceneProxyShadowmapTexture[2D]
```
与基准 `5/6/7/8/9/10` 逐项一致（prog0 共 71 条记录：58 条块/成员 + 6 条纹理 + 7 条资源段）。cbuffer 偏移与 SPIR-V `OpMemberDecorate Offset` 比对：Object frag 44/44、HLOD frag 28/28、MultiLayer frag 39/39 全命中（vert 33/44、22/28、29/39，属正常——部分成员只被 frag 用）。

各 shader 纹理表（`t5` 输出，节选）：

```
Elrond/Object_HLOD  prog0/2/4/6: 3=_BaseColorTex 4=_NormalTex 5=unity_SpecCube0
                                 6=unity_Lightmap 7=unity_LightmapInd 8=_PrevDepthTexture
Elrond/Object_HLOD  prog1/3/5/7: 2=_BaseColorTex 3=_PrevDepthTexture 8=_RMGITexture
Elrond/MultiLayer   prog0:       4=unity_SpecCube0 5=_PrevDepthTexture 6=_MainLightShadowmapTexture
                                 11=_BaseColorTex 12=_BaseNormalTex 13=_Splat1Color
                                 14=_Splat2Color 15=_Control
Elrond/Cloud_Mid    prog0:       4=_PrevDepthTexture 5=_BaseColorTex 6=_MaskTex 7=_CloudWarpTex
Elrond/FogRayMarch  prog0:       1/3=_SceneDepthTexture 2=_Noise3DTex
```
`Elrond/Water`、`Elrond/Decal`、`Elrond/TerrainT4M`、`Elrond/Skybox_C02` 的**反射表里没有纹理名字段**，只有 binding 号；名字只能从 SPIR-V 侧或 `m_ParsedForm` 的 `m_NameIndices` 侧推（见 §4/§6）。

### 2. `_NormalTex` 的 B/A：**确实被采样，Object/Decal 读 B+A，HLOD 只读 A**

`t11_chan.py` 的通道统计（"某通道被常量下标读"的次数；`.xy` 这类 `VectorShuffle` 读取不计入，只有 `.z/.w` 才体现）：

| shader | 贴图 | 通道计数 | 解读 |
|---|---|---|---|
| Object(97 prog) | `_NormalTex` | `{B:96, A:96}` | **全部 96 个 frag program 同时读 B 和 A** |
| Object | `_BaseColorTex` | `{A:96}` | 基色只取 alpha（颜色由 B 通道/别处给） |
| Object | `_MaskTex` | `{R:176, A:48}` | — |
| Object_HLOD(8) | `_NormalTex` | `{A:20}` | **只读 A**，B 从不读 |
| Object_HLOD | `_RMGITexture` | `{A:16}` | rgb 走 `VectorShuffle` 不计入（见 §3） |
| MultiLayer(52) | `_BaseNormalTex` | `{R:96, B:48, A:48}` | RG 法线 + B 粗糙 + A 金属 |
| Decal(16) | `_NormalTex` | `{B:16, A:16}` | 同 Object |
| Water(32) | — | 只有 `_PrevDepthTexture`/`unity_SpecCube0` | 贴图槽基本不被常量下标取 |

`Elrond/Object` prog0 的具体指令（`out/txt/Elrond_Object__p0_0.spv.txt`）：

```
1148  %80 = ImageSampleImplicitLod _NormalTex (uv=%77 = %27.xy)   →  OpStore %71 <- %80
1150  %82/%83 = Load %71 ; = %82.xy
1152  %86 = %83 * (2,2)          ; xy*2
1153  %89 = %86 + (-1,-1)        ; xy*2-1  ← UnpackNormal 的 xy 部分
1155  %91 = shuffle(%90,%89, 4,5,2,3)   ; .xy = 解包后法线, .zw 保留
1156  OpStore %81 <- %91          ; %81 = 法线累加槽
1248  %176 = Load %71
1249  %177 = shuffle(%176,%176, 2,3)   ; = .zw  → B=粗糙, A=金属
1250  %180 = Load Uniform[%34][%178]   ; f32（UnityPerMaterial）
1252  %183 = Load Uniform[%34][%181]   ; f32（UnityPerMaterial）
1255  %185 = %177 * (180,183)          ; (B,A) * (k_rough, k_metal)
1257  %187 = shuffle(%186,%185, 4,5,2,3); %125.xy 保留, .zw = %185
1258  OpStore %125 <- %187
```

**结论**：B/A 不是"只 UnpackNormal 丢掉"，而是 **B→粗糙、A→金属，各乘一个 `UnityPerMaterial` 标量**后写进同一 vec4 槽的 `.zw`。两个标量的成员名不在 blob 里（`UnityPerMaterial` 成员数 = 0），只能给 offset。`Object_HLOD` 的 `_NormalTex` 只读 A（与其描述「RGB:世界空间法线 A:粗糙」自洽），B 通道不参与。

> 推断（非读出）：`%125` 的 `.xy` 在此被保留说明它是「基色 xy」而不是法线；`%81` 才是法线累加槽。`Elrond/Object` 的 `.rg` 法线最后是否被重构成 `float3(n.xy, sqrt(1-|n.xy|²))` 需继续跟 `%81` 的消费者，本次未追。

### 3. `_RMGITexture`：**不是"没被采样"，而是"只在一个 shader 的 4 个 program 里采样"**

`t6_scan.py` 对 750 条 shader 路径的每条 program 尾部做字面名搜索：**唯一命中 = `Elrond/Object_HLOD` 的 prog 1/3/5/7（各 1 处，共 4 处）**。扫描报 `errors: 618` 已查明：617 个 JSON 只有 `m_Name`/`m_Shaders` 引用壳（无 `compressedLengths`）、1 个 `LZ4BlockError`；750 条路径全部存在于磁盘，真实 blob 132 份 → 该结论覆盖全部可解 program。

`Elrond_Object_HLOD__p1_0.spv.txt`：

```
L657  %52 = SampleImplicitLod _BaseColorTex uv=%41(=vs_TEXCOORD0.xy)
L664  %60 = SampleImplicitLod _RMGITexture  uv=%59(=vs_TEXCOORD0.xy)  →  OpStore %53 <- %60
      %63=Load %53 ; %64=%63.xy ; %67=%64*(4,4,4) ; OpStore %62 <- %67      ; rgb*4
      %121=Load %62 ; %126=Dot(%121,(0.299,0.587,0.114))                     ; 亮度
L857  %248 = %53[%17] ; %250 = -a ; %251 = 1-a ; %255 = FMax(.,0.01) ; %261 = *128
L903  %292 = a*0.25+0.25 ; L916 %305 = a*a
%315 = splat(%127.x) * (-1,-0.0275,-0.572,0.022)    ; = Unity EnvBRDFApprox 的 c0
```

**结论**：`_RMGITexture` 的 **rgb 被 ×4 后过亮度点积**（当作辐照/环境项），**alpha 进入光泽度/粗糙度链**（`1-a`、`a*0.25+0.25`、`a*a` 三套并存），末端的 `(-1,-0.0275,-0.572,0.022)` 是 Unity `EnvBRDFApprox` 的 `c0` 常数，说明这条链最终喂 **specular IBL**。三套公式并存是**关键字分支被展平**（同一 `%127` 槽被依次覆写），静态判断不了运行时走哪支——这正是"逐 program 复核"能给到的上限。

> 未解：`aux`（payload 第 3 个 dword 的高 24 位）语义，以及 `%53[%17]` 里 `%17` 的确切常量值（应为 3=A）。

### 4. MultiLayer 8 槽 / Water 6 槽 / Decal / T4M

**MultiLayer**（`Elrond/MultiLayer__p0_0.spv.txt`）：`4=SpecCube 5=_PrevDepth 6=MainLightShadowmap 11=_BaseColorTex 12=_BaseNormalTex 13=_Splat1Color 14=_Splat2Color 15=_Control`；变体里另有 `_EmissionMask`(16/18/20)、`_LightNoise`(5)。**`_Splat3` 在 52 个 program 里一次都没出现**（8 槽实际 = 3 张颜色/splat + 法线 + control + 3 张全局）。

采样行：`L1136 ?bNone`（binding 解析失败，uv=`TEXCOORD0.zw`）、`L1207 _BaseColorTex`、`L1214 _Splat1Color`、`L1221 _Splat2Color`、`L1229 _BaseNormalTex`、`L2526 SpecCube`、`L3842 PrevDepth`。读出的片段：

```
L1229  %154 = Sample _BaseNormalTex uv=%151(=与 base 同 UV)
%159/%161 = %146[B] 两次 → %162 = B*B ; %166 = FMin(%165, 1.0)
%170 = %116[A] (= base alpha) ; %172 = FMax(%170, 0.01)
%177 = %27[B] * %176 ; %182 = FClamp(%180, 0, 1)
```
→ 粗糙/金属来自 `_BaseNormalTex` 的 B/A，经 `FMin(·,1)/FMax(·,0.01)/FClamp(·,0,1)`；`_Control` 的 R/G/A 被常量下标读，作 splat 权重。**完整 8 槽混合公式未逐行收敛**（见 §9）。

**Water**（32 prog）：`_SceneProxyShadowmapTexture`(12/16)、`_PrevDepthTexture`(11/15)、`_SceneDepthTexture`(9/13)、`_SceneColorTexture`(10/14)、`_underColorTex`(7/9)、`unity_SpecCube0`(8/12)、`_damaskTex`(10)、`_RZTex`(11)。6 槽应为 `_underColorTex / _damaskTex / _RZTex / _SceneDepth / _SceneColor / _PrevDepth (+SpecCube)`，**精确槽位映射未收敛**（表里无名字，只有 binding，且同一 binding 在不同 program 指向不同槽）。

**Decal**（16 prog）：`4/5=_BaseColorTex 5/6=_NormalTex 6/7=_MaskTex 7/8=SpecCube 9/10=_PrevDepth 10/11=shadowmap 8/9=lightmap`。`_MaskTex` 读 **R 和 A**（`{R:44, A:12}`），采样点 `L1248`；`_NormalTex` 与 Object 同款（读 B+A）。

**TerrainT4M**（12 prog）：SPIR-V 用到 binding 4..25（含 `_AlbedoTex` 24/25、`_EmissionMask` 24），**反射表完全没有纹理名段**，`_NormalTex0` 在整份 program 字节里搜不到 → `_NormalTex0..3` 的存在只能从 `m_ParsedForm.m_NameIndices`（`_Albedo0..3` 索引 14..17、`_Normal0..3` 相邻）侧推，**属于推断，不是读出**。

### 5. sampler 状态与 UV 通道

- **sampler 状态（wrap/filter/mip）不在 SPIR-V/bloc 里**——`OpTypeSampler` 只有 `OpDecorate Binding`，采样指令是 `ImageSampleImplicitLod`（隐含 LOD，走驱动默认 mip 链），`ImageSampleExplicitLod`（`L2755` SpecCube，带 LOD 操作数），`ImageSampleDrefImplicitLod`（5 处 shadowmap，带比较深度 + 一个 f32 偏置），`ImageGather`（`L4064` `_PrevDepth`，取四邻域，用于深度重建）。这解释了为什么"读不出 wrap/filter"：Unity 把它们放在**设备采样器对象**上，SPIR-V 只留 binding 号。
- UV 通道关系（可确认的部分，名字）：
  - `Elrond/Object` prog0：所有 14 条采样的 UV 都由 `%Private %27` 提供，`%27` 在函数开头 `OpStore %27 <- %47`，`%47 = VectorShuffle(%45,%46, 4,5,2,3)` = `[%45.xy | %46.xy]` → 即**两条 UV 交织在同一个 vec4 里**（`TEXCOORD0.xy` 与 `TEXCOORD0.zw` 各一路）。
  - 硬编码采样器（shadowmap）用 `uv = TEXCOORD0` 的**屏幕投影坐标**，不是纹理 UV。
  - `Elrond/Cloud_Mid`：`_CloudWarpTex` 用 `uv*_Flow.xy + _Flow.zw`，正文用 `TEXCOORD0.xy`；`L1333 ImageGather` 用 `TEXCOORD0.xy`。
  - `Elrond/MultiLayer` `_Control` 用 `TEXCOORD0.zw`（`L1136` 的 `%41`），颜色/splat 用 `TEXCOORD0.xy`。
  - 输入变量名是 ShaderLab 的 `vs_TEXCOORDn`（`OpName` 只保留了 6 个 Input 名，其余 UV 变量无名，只能按 `Location` 排序）。
- `t8_uv.py` 的 UV 追踪**过度收集**（BFS 把所有操作数压栈，一条 UV 会报出全部 TEXCOORD），只有"直接 `VectorShuffle(%vs_TEXCOORDn,…)`"的样本可信 → 上表只列可信项。

### 6. `Elrond/Skybox_C02`：`_INVERSEACES` **未解出**，只排除了两类可能

已确认的事实：
- prog0 反汇编 1432 行，采样在 `L586`(b4)、`L655`/`L661`(b5)、`L1333`(ImageGather b3)。
- **grep 不到 ACES 拟合常数**（`2.51 / 0.03 / 2.43 / 0.59 / 0.14 / 0.0245 / 0.983 / 0.4329 / 0.238` 全部零命中），所以它不是 Narkowicz / StephenHill 那套多项式。
- GLSL 扩展指令直方图只有 `FClamp×8 / FMin×6 / FMax×3 / InverseSqrt×2 / Log2×2 / FAbs / Sqrt / Fract`——**没有 `Pow`/`Exp`/`Exp2`**，所以也不是 `pow()` 型曲线。
- `_INVERSEACES` 不在反射表成员名里（Skybox 表 30 条记录只有 `PGlobals/UnityPerDraw/UnityPerMaterial/VGlobals` 与 `_Fog*`、`_Time`），说明它是 **`UnityPerMaterial` 属性（名字未导出）**。
- 读到的天空合成（`L663-700`）：两张 cubemap 之间用 **`|w|` 权重 lerp**，没有 clamp：
  ```
  %278 = %183 - %261            ; B - A（两张图）
  %281 = FAbs(%280)             ; |w|
  %283 = %281 * %278
  %285 = %283 + %261            ; A + |w|*(B-A)   ← |w| 可 >1，会外插
  ```
  这条 **`|w|` 可 >1 的外插式 lerp 是"顶满"的直接机制**：权重略大于 1 时结果冲出 [0,1]，而它后面紧跟 `FClamp×8`，所以看到的贴图 B 通道均值 0.999 会被压到 1。
- `L694 %309 = FDiv f32(1) / U[%51][%306]`、`L769 %379 = FDiv (1,1,1) / %378`：材料里有"倒数"型参数（`1/k`），随后 `%314 = (1/k)*color`、`%321 = color - color*(1/k)`。

**卡在哪**：`_INVERSEACES` 是 `UnityPerMaterial` 的哪个 offset 未定；`%51` 是"vec4 数组"块（`AccessChain [%322 %139]` 双下标），需要先解出该 UBO 的成员偏移，才能把 `1/_k` 型参数对上材质里的具体属性名 → 需要把 `tmp/audit/mat-slots` 的材质属性表按 offset 对回来（本次未做）。**太阳盘**没解：prog0 里 b5 被采样两次（`L655`/`L661`）且 `%252` 由 `1-x+0.5` 再 `*2` 构造权重，疑似双层太阳/光晕，但没跟到输出。

### 7. `Elrond/Sky/Cloud_Mid`：相位函数读出来了，`_Highlights` 没有

`Elrond_Sky_Cloud_Mid__p0_0.spv.txt`（表：`4=_PrevDepth 5=_BaseColorTex 6=_MaskTex 7=_CloudWarpTex`）：

```
%73  = vs_TEXCOORD0.xy
%77  = U[%30][%74].xy          ; 流量向量 .xy
%78  = %73 * %77               ; uv * flow.xy
%80  = %27.zw ; %81 = %78 + %80
%85  = U[%30][%74].zw ; %86 = %82 + %85     ; uv*flow.xy + flow.zw → 采样 _CloudWarpTex
%99  = Sample(_CloudWarpTex, %86) ; %100 = .x
%103 = %100 - 0.5 ; %110 = %103 * U[%30][%60+%107]   ; 扭曲量 (warp-0.5)*强度
%113 = splat(%70.x) ; %116 = %113 * f32(0.00999999978)
%118 = %116 + vs_TEXCOORD0.xy               ; uv + phase*0.01
%124 = %119 * U[%30][%120].xy ; %135 = %131 + U[%30][%120].zw   ; 第二组流量
%146 = Sample(next, %145) ; %152 = x*x ; %158 = x²*x²
```
即 **`uv' = uv * _Flow.xy + _Flow.zw`** 两组叠加 + 一次「`(_CloudWarpTex.r-0.5) * 强度`」的扭曲偏移 + 一次 `phase*0.01` 的极小推进。材质默认值 `(0.01,-0.5,0.5,0)` 正好对上这个 `.xy/.zw` 拆法（x 方向 0.01 慢移、y 方向 -0.5 反向、偏移 0.5），实例值 `_FlowSpeed=-0.1` 落在 `.x` 上。

`_Time` 确实在 `PGlobals`（`@0x50`），但 `U[%30][%60]` 的下标常量值未取出，**"`_Time` 乘 `_FlowSpeed`"这一步未在指令级确认**（`%64 = splat(%58) * U[%30][%60].xy` 是候选，`%58`/`%60` 语义未定）。`_Highlights`（2.30–3.07）**未定位**。

### 8. `_SPHEREFOG`：**未解出**

已确认：`Elrond/Elrond_VolumetricFogRayMarching` 有 4 个 program（2 变体 × frag/vert），prog0 1471 行、prog1 1551 行；prog1 多出一个 **15 成员的第二个 UBO**（`struct{arr<vec4> x4, vec3, vec4 ×11}`）和 Binding 1/2/3 三张图。按常理 `_SPHEREFOG` 是 `shader_feature` 变体（编译期裁剪，不是运行期分支），所以差异在两份 program 之间，但**用「去 id 后逐行 diff」只看到成片的常量/结构差异，没有收敛到"球雾 = 求射线与球交点"的特征指令**（`Dot`/`Sqrt` 那段 `Dot(…,0.5,0.25,0.25)`、`FAdd f32(3)`、`FAdd f32(-1)` 是候选，未证）。

**卡在哪**：需要先确定哪两个 program 构成 `_SPHEREFOG` 开关对（4 个 program 里还有别的 keyword 维度），再逐行跟 `%252/%253` 的球心/半径来源。本次没做关键字维度拆分（`m_ShaderKeywords` 在 JSON 里有，未读）。

## 给别人留的坑

1. **`UnityPerMaterial` 的成员数在 blob 里是 0**（`68 00 00 00 | 00 00 00 00`），所以任何"按名字取材质参数"的做法都不成立；只能靠 `OpMemberDecorate Offset` + 材质资产的属性顺序对回来。`Elrond/Object` 的 `(k_rough,k_metal)` 两个标量目前只有 offset。
2. **反射表的 pad 依赖 program 绝对偏移**，任何"从 0 开始假设 4 对齐"的解析器都会在奇数偏移的 program 上失步 —— 这就是 `s11_tex.py` 在 HLOD/MultiLayer/Skybox 上解空的原因，`s11` 本身**没有**改，仍会给出空表，别拿它当回归。
3. **`_RMGITexture` 的旧结论要改口径**：不是"没被采样"，而是"只有 `Object_HLOD` 的 4 个奇数 program 采样，且 rgb 走 `×4 + 亮度点积`、alpha 走光泽度链"。原先"全模块仅 6 处采样"的数字对不上（我扫到 4 处，口径可能含 vert 或别的模块）。
4. `Elrond/Water` / `Elrond/TerrainT4M` / `Elrond/Skybox_C02` 的**反射表没有纹理名段**，只有 binding 号；`t5` 对这三个 shader 只能给 binding + dim，不能给名字。名字要走 `m_NameIndices` 或 SPIR-V 侧。
5. `t11_chan.py` **只统计常量下标读取**，`VectorShuffle` 取 `.xy` 不计入 —— 所以"通道计数为空"不等于"没用到该通道"，只等于"没按常量下标拆分量"。看 `_RMGITexture` 的 rgb 就是被这条坑掉的。
6. `Elrond/Object` 里 `_MaskTex` 出现在某个 program 的 b=7（`t5` 输出可见），说明**同名 shader 的不同 program 纹理表不同**（keyword 变体），任何"一个 shader 一张表"的假设都不成立。
7. `out/txt` 的行号是**该文件内的行号**，不是 SPIR-V 字索引；引用时务必带文件名。`t7`/`q.py` 输出里两者都给。

## 下一步

1. 把 `t5` 的纹理表 + cbuffer 表批量导出成 `tex_tables.json`（14 shader × 全部 program），供材质/天空域直接查。
2. 解 `UnityPerMaterial` 的 offset→属性名映射（拿 `mat-slots-2026-12-05.md` 的属性顺序 + `OpMemberDecorate` 对撞），这是打通 `_INVERSEACES`、`(k_rough,k_metal)`、Water 6 槽名字的唯一前置。
3. 修 `t8_uv.py` 的 UV 过度收集（按"直接 shuffle 自 `vs_TEXCOORDn`"精确判定），补全 sampler/UV 对应表。
4. 读 `m_ShaderKeywords` 拆 `_SPHEREFOG` / `_FOG` 的关键字维度，再定位分支。
