# HLOD 光照链审计 — `Elrond/Object_HLOD` 雾前颜色（只读）

域：B 材质光照 ｜ 性质：只读 SPIR-V 审计，不改任何既有脚本/产物，不开 Unity，不 commit

---

## 2026-12-06 10:40  p0 的雾前颜色 = 4 个加法项（含逐灯循环），无 SH、无 lightmap-ST、无 triplanar

**做了什么**

- 新建只读工具目录 `tmp/audit/hlod_light/`：`hl_common.py`（模块/常量/UBO 成员名/描述符绑定/表达式渲染）、`hl_ssa.py`（块级内存 SSA，含 phi）、`hl_lin.py`（把一个值的依赖锥展平成三地址行，每行带 SPIR-V 字偏移 `wNNNN` 与反汇编行号 `LNNNN`）、`hl8_dump.py`（输出锥存 `out_<模块>.txt`）、`hl11_stores.py`（Private 变量 store map）、`hl12_scene.py`/`hl14_scene.py`（任意模块任意 id 的锥）。
- 用 `sPirvMod`（`tmp/audit/shader_decode/spirv_mod.py`）直接读 `out/*.spv`（二进制，不是 txt），对 `Elrond/Object_HLOD__p{0..7}_0` 做全量 uniform/纹理读取清单，再对 p0 的雾前颜色做完整锥展平，对 p1 的关键项做定点追踪。
- 没有修改 `shader_decode/`、`fog_sem/` 下任何文件；没有跑 `work/` 下会落盘的脚本。

**证据**（命令都可复现）

```bash
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"
cd D:/Desktop/ExAstris/tmp/audit/hlod_light
$PY hl13_reads.py Elrond_Object_HLOD__p0_0 ... Elrond_Object_HLOD__p7_0   # 每个 prog 的 uniform/纹理读取清单
$PY hl14_scene.py Elrond_Object_HLOD__p1_0 67 447 165 415               # p1 定点锥
$PY hl8_dump.py  Elrond_Object_HLOD__p1_0                               # p1 输出锥 out_*.txt
```

- 反汇编文本：`tmp/audit/shader_decode/out/txt/Elrond_Object_HLOD__p0_0.spv.txt`（2299 行）、`..._p1_0.spv.txt`
- 锥文件：`tmp/audit/hlod_light/out_Elrond_Object_HLOD__p0_0.txt`（467 行）、`out_Elrond_Object_HLOD__p1_0.txt`（617 行）、`cone_p1_0_*.txt`
- 材质：`out/assets/hot/assets/res/maps/c01/hlod/c01_poi_crablair_1_hlod/hlod1/prefab/p_rock_hlod_01_rock_hlod.prefab/M_Rock_HLOD_01_Rock_3893066096821161924.json`
- 着色器资产：`out/assets/apk/assets/shaders/unnamed_-7953139951501615686.json`（pathID −7953139951501615686，`m_ParsedForm.m_Name = "Elrond/Object_HLOD"`）

**结论**：部分成 —— p0（lightmap 组的代表）雾前颜色已完整读出并可写成伪代码；p1（RMGI 组的代表）的关键乘法结构已钉死，但 `%114/%127` 这两个**复用型 Private 变量**的最深一层语义还差一步展开（见文末卡点）。**HLOD 岩石不是 unlit**，但也**不是常规 PBR 重打光**：漫反射能量来自烘焙纹理（lightmap 或 `_RMGITexture`），太阳只贡献一项"方向着色的高光加法项"，另有逐灯循环是真的动态点光。

**给别人留的坑**

1. `Elrond/Object_HLOD` 的 8 个 fragment **不是同一份代码换一次 vec4 读取**：opcode 序列长度 1684…1979，尾部长公共后缀只有 16–25 条。真正的分界是**纹理集合**：偶数 prog 有 6 个采样（含 lightmap 对 + SpecCube + 法线 + 深度 gather），奇数 prog 只有 3 个采样（BaseColor / PrevDepth / **RMGITexture**），且奇数 prog 的表里**没有 `_NormalTex`、没有 `unity_Lightmap`、没有 `unity_SpecCube0`**。
2. UBO 名字表只对 `%47`（set1/b0）与 `%467`（set1/b1）有效。p2/p3/p6/p7 用的是另一组 UBO id（`%48`+`%214`、`%210`、`%59`+`%227`、`%223`），member 名要靠"按 offset 对齐"重新映射，本次没做。
3. `OpLoad` 出来的私有变量在锥里是叶子，所以"某变量在这一行是什么值"必须查 **reaching def**（本文所有 `%NNN @ LNNNN` 都是 reaching def，不是同名变量的第一次赋值）。
4. 材质带 `_RMGITexture` 绑定 **不等于** 该变体真的采样它 —— 变体选择由关键字决定，而关键字→program 索引的表**不在可读资产里**（见 §7）。

**下一步**：把关键字→program 映射补出来（需要 bundle 里的 variant key 表或运行时抓帧），再按 rock 材质真正走的那一组把伪代码固化成重建用的 shader。

---

## 1（问题①）雾前 scene 是怎么算出来的 —— p0 完整运算链

雾合成起点（与雾报告一致）：`%63` 的 `.xyz` 在 `L1724 w7126` 被读成 `scene`，`L1729 w7982` 做 `fogColour − scene`。`%63.xyz` 的最后一次写入是 **`L1555 w7135`（`OpStore %63 <- %846`）**，所以 `%846` 就是"雾前颜色"。

### 1.1 输入（采样）

| 变量 | 纹理（binding） | UV | 行号 |
|---|---|---|---|
| `%27` | b3 `_BaseColorTex` | `vs_TEXCOORD0.xy`，bias = UBO47[6]`_SceneScreenParams` | `w3502 L765` |
| `%53` | b4 `_NormalTex` | `vs_TEXCOORD0.xy`，同 bias | `w3545 L774` |
| `%139` | b6 `unity_Lightmap` | `vs_TEXCOORD2`（**无 ST 变换**） | `w3908 L845` |
| `%156` | b7 `unity_LightmapInd` | `vs_TEXCOORD2`（**无 ST 变换**） | `w3974 L858` |
| `%444` | b5 `unity_SpecCube0` | 半角向量方向，显式 `lod` | `w5399 L1160` |
| `%1417` | b8 `_PrevDepthTexture` | 4 邻域 `ImageGather` | `w10247 L2199` |

sampler：b2（`%34`）给大部分 2D 采样，b0（`%446`）给 cubemap，b1（`%1419`）给 gather。

注意：b8 的 gather 在 `L2199`，**晚于雾合成起点 `L1560`**，因此它**不参与雾前颜色**（它服务于雾/屏幕空间那一段，具体用途本次未展开）。所以真正进雾前链的只有 b3/b4/b5/b6/b7 五个采样。

### 1.2 伪代码（每行都给 reaching def 行号）

```
# ---- 基础 ----
base   = tex(b3 _BaseColorTex, uv0).rgba                                # L765
nrm    = normalize( tex(b4 _NormalTex, uv0).rgb*2-1 )                   # L774 → L781(.rgb 写入) → L829(normalize)
lm     = tex(b6 unity_Lightmap,    uv1).rgb                             # L845
lmInd  = tex(b7 unity_LightmapInd, uv1)                                 # L858
cube   = tex(b5 unity_SpecCube0, halfVec, lod=(1-base.a)*8)             # L1160

# ---- 太阳项：只有方向、没有颜色 ----
ndl    = saturate( dot(nrm, _NEGATIVEFLIM.xyz) )                        # L833(w3853) → L838(w3875 saturate)
occ    = lmInd.a                                                        # L858
k      = min(ndl, occ)                                                  # L869(w4025)
k1     = min(occ, 1.0)                                                  # L873(w4051 FMin)

# ---- 高光叶 (Blinn-Phong 形状，靠 exp2/log2 拼) ----
h1     = (1-base.a)*128                                                 # L1000(w4654)
h2     = exp2( log2( saturate(dot(nrm, halfVec)) ) * h1 )               # L1004(w4671) / L1012(w4705)
hi     = ((1-base.a)*4.59 + 4.59) * h2                                  # L1020(w4739)
hi    *= (base.a*0.25 + 0.25)                                           # L1035(w4804)

# ---- 反照率：alpha 参与的 lerp（不是直出） ----
albedo = 0.04 + base.a*(base.rgb - 0.04)                                # L1039(w4824) → L1044(w4848) → L1045(w4853)
albedoA= albedo*AB.xxx + splat( clamp(albedo.g*50,0,1)*AB.y )            # L1128(w5247)  AB=EnvBRDFApprox c0/c1

# ---- 环境反射项 ----
luma   = (0.299,0.587,0.114)
lumaSum= dot(k*?, luma) + dot(lm*4.59, luma)                            # L887(w4110) / L892(w4131)
refl   = (cube / dot(cube,luma)) * splat( max(...) )                    # L1186–L1200(w5591)

# ---- 雾前 scene（4 个加法项，最后一次写入 L1555） ----
scene  = albedoA * splat(hi) * _MainLightPosition.xyz * k1              # L1228(w5725) 与 L1537(w7043)
       + Σ_lights  colorL * ndlL * (1 - d²/r²)² / d²                    # 循环 L1396–L1519(w6979)
       + vec3(lmInd.r*2-1) * ((1-base.a)*base.rgb) * (lm*4.59)          # L1541(w7054) → L1546(w7089)
       + albedoA * splat(lumaSum) * refl                                 # L1550(w7100) → L1555(w7135)
```

逐项补充（都可复核）：

- 第一项：`%519 = splat(%269_hi) * %177_albedoA`（`L1219–1222`），`%523 = UBO47[member 5].xyz = _MainLightPosition.xyz`（`%188` 常量值 5，`L1225–1226`），`%524 = %520*%523`（`L1228`）；`%173 = FMin(…,1)`（`L873`）；`L1537` 处 `%826 = %823*vec3(%824)`、`%828 = %826 + %827`。**注意这里是加法进 scene，不是乘在漫反射上**。
- 第二项：循环头 `%681`（`w6361`），条件 `%685`（`w6369`），体 `%682`，出口 `%683`（`w7002`）。索引来自 b9 `%652`（`%656/%663` 两次取 = 条数 + 位域指针，`BitFieldInsert` 在 `w6570` 附近）；每盏灯：`pos = b12 %709[i]`、`col = b11 %739[i]`，`d² = dot(pos−posWS)`，`ndl = saturate(dot(N, normalize(pos−posWS)))`，衰减 `(1−d²/r²)² / d²`（`r` = 灯 vec4 的 w），再乘 `1/_FogClearPar`，累加进 `%678`（`L1519 w6979`）。
- 第三项：`%162 @ L1234 = %526*%528`，其中 `%526 = splat(lmInd.r*2−1)`、`%528 = (1−base.a)*base.rgb`；再乘 `%150 = lm.rgb*4.59`（`L852 w3954`）。**这就是 Unity 的 "方向 lightmap / 非方向 lightmap" 展平写法，乘了 `4.59` 说明贴图编码约 `1/0.218`。**
- 第四项：`%185 @ L1200 = %497*%498`，`%497 = splat(%167=lumaSum)`，`%498 = Load(%185=refl)`。

### 1.3 与"我方错误做法"的关系（推断，非读取）

我方现在 `lm = (sun*(0.15+0.85*ndl) + hemiAmb) * _LMColor * _LMGlobal`，再乘 baked 贴图。读出来的原版 p0 里**没有任何 `_LMColor/_LMGlobal` 类 uniform，也没有 hemiAmb/ambient 常量项**（`_NEGATIVEFLIM` 只进 `dot`，`_MainLightPosition.xyz` 只做一项方向着色加法）。判据：p0 的 uniform 读取清单里除了 `_MainLightPosition`/`_NEGATIVEFLIM`/`_MainLightColor`（雾用）之外，没有任何光照强度/颜色类条目的读取。**所以"二次打光"确实是我们自己加的，不是原版行为。**

---

## 2（问题②）有没有动态光照项 —— 有，但只有三种，且各在各的位置

| 项 | p0（lightmap 组） | 奇数 prog（RMGI 组，p1 为例） | 用在哪 |
|---|---|---|---|
| `_MainLightPosition`（UBO47 member 5） | 用：`L1228` 作为 `vec3` 乘进第一项 | 用：`w3403/w4803/w4910` 各一次，全部在雾前（`idx < 6300`） | **表面**（方向着色），不是散射 |
| `_NEGATIVEFLIM`（member 4） | 用：`dot(nrm,·)` `L833` | 用：`w3311/w3478/w3845`，其中 `w3407` 附近 `dot(TEXCOORD4.xy, negSun.xy)` → `FClamp` → `FMin(base.a, ndl)` | **表面** ndl |
| `_MainLightColor`（member 21） | **只在雾里**：`L1774 w8223` + `L1782 w8264`（luma 曲线 `Log2(...)*_MainLightColor.z`） | **同样只在雾里**：`L1645 w7635` | 雾的颜色曲线 |
| `unity_SHAr/SHAg/SHAb/SHBb` | **0 次读取** | 0 次 | — |
| `unity_Lightmap`/`LightmapInd`（b6/b7） | **用**（见 §1） | **不采样**（不在纹理表里） | 表面漫反射能量 |
| `unity_LightmapST` | **不读** | 不读 | 采样直接用 `vs_TEXCOORD2`，无 scale/offset |
| `unity_ProbesOcclusion` | **0 次** | 0 次 | — |
| 逐灯循环（b9/b10/b11/b12 SSBO） | **有**（`L1396–L1519`） | **有**（`L1186–L1371`：`1/_FogClearPar`、`(1−d²/r²)²/d²`） | 表面，加法 |

**回答"是不是 unlit"：不是。** 明确证据：

1. p0 有 `dot(nrm, _NEGATIVEFLIM)`（`L833`）与逐灯 `saturate(dot(N, L))`（循环体）；
2. p0 的漫反射能量来自 `unity_Lightmap`，不是贴图直出（`L1546`）；
3. 奇数 prog 的漫反射能量来自 `_RMGITexture`（§3），也不是贴图直出。

但也要说清另一半：**太阳的颜色 `_MainLightColor` 一次都没进表面颜色**，表面上的"太阳"只体现为 `_MainLightPosition.xyz` 这个方向向量做乘法 —— 这不是物理太阳光，是"用光方向给某个加法项着色"的廉价写法。

---

## 3（问题③）`_RMGITexture` 被用在哪

**p0：完全没采样。** p0 的 6 个采样绑定是 b3/b4/b5/b6/b7/b8，纹理表里没有 `_RMGITexture`（表：`3=_BaseColorTex 4=_NormalTex 5=unity_SpecCube0 6=unity_Lightmap 7=unity_LightmapInd 8=_PrevDepthTexture`）。

**奇数 prog（p1/p3/p5/p7）：采样 1 次，rgb 进漫反射合成，a 进高光。** p1 逐条：

```
%60 = tex(b8 _RMGITexture, uv0)          # L661  w3123
%67 = Load(%53).xyz * 4                  # L668  w3143   ( %53 <- %60 )
Store %62 <- %67                         # L668
...
%447 = Load(%27=base).xyz * %120         # L1054 w4952/w4957   ( %442 <- %447 )
...
%760 = Load(%442) ; %761 = Load(%62)     # L1373/L1374
%762 = %760 * %761                       # L1377 w6316   ← RMGI.rgb*4 与 base.rgb 逐分量相乘
%764 = %762 + %114                       # L1377
Store %62 <- %764
```

所以：**`_RMGITexture.rgb × 4` 是作为一个乘性因子，与 `base.rgb` 相乘后加进雾前颜色的** —— 它在合成/漫反射里，**不只在 specular**。父线程"只进高光"的怀疑，就 rgb 通道而言不成立。

`_RMGITexture.a`：走光泽度链（父线程已读到的 `1-a` → `FMax(·,0.01)*128`、`a*0.25+0.25`、`a*a` 三套并存 = 关键字展平），末端在 `L925` 附近 `splat(x)*(−1,−0.0275,−0.572,0.022)` = `EnvBRDFApprox` 的 c0 —— 这一段与 p0 的 `L1069 w4969` 是同一套常数，确认是 **specular AB 项**。

（推断，判据：`%67 = rgb*4` 的 `4` 与 p0 里 `unity_Lightmap.rgb*4.59` 的 `4.59` 是同一类"贴图编码反线性化"写法；`0.04 + a*(x−0.04)` 的 lerp 在两组里都出现。⇒ RMGI 在这条链里扮演的是 **"p0 里 unity_Lightmap 的角色"**，即烘焙光照能量，而不是 albedo。）

---

## 4（问题④）alpha 怎么用

`_BaseColorTex.a`（p0，`%27.a`）四处用途，全部读出：

1. `albedo = 0.04 + a*(rgb − 0.04)`（`L1039–1045 w4824/w4848/w4853`）—— 把 a 当"贴图 rgb 的可信度"做 lerp，向 0.04 收缩。这是 HLOD 贴图 alpha 只有 10.23% > 128 的直接解释：**它是一张覆盖率/置信度遮罩，不是不透明度**。
2. `(1−a)` 进高光形状：`(1−a)*128`（`L1000`）、`(1−a)*4.59+4.59`（`L1020`）、`cube` 的 LOD `= a*8`（`L1024 w4756`）。
3. `(1−a)*base.rgb`（`L1056 w4904`，存 `%340`）单独乘 `lmInd` 与 `lm*4.59`（`L1541`）—— 即 **a 越大，lightmap 那项越弱**。
4. `a*0.25+0.25`（`L1035`）—— 高光的下限抬升。

奇数 prog：`%146 = splat(base.a)` 乘 `_NEGATIVEFLIM`（`L742–750`），以及 `%118 = FMin(base.a, saturate(ndl))`（`L711–713`）—— 与 p0 的 `min(ndl, lmInd.a)` **结构完全对应，只是把 `lmInd.a` 换成了 `base.a`**。

**输出 alpha**：`_BaseColorTex.a` 不直接写进颜色目标的 alpha；颜色目标 `%1377`（`L2063` 一带）与标量 alpha 目标 `%1512`（雾报告）都来自雾链。

---

## 5（问题⑤）`_NormalTex` 在 HLOD 里用了吗

- **even 组：用了，而且影响光照。** `%53 = tex(b4, uv0)`（`L774`）→ `rgb*2−1`（`L781 w3581`，注意是**直接 2x−1，没有 UnpackNormal 的 DXT5nm swizzle，也没有 TBN/tangent 变换**）→ `normalize`（`L829`）→ `dot(nrm, _NEGATIVEFLIM)`（`L833`）与逐灯 `dot(N, L)`。⇒ 属性描述"RGB:世界空间法线"得到证实：**顶点切线不参与，法线当世界空间法线直接用**。
- `_NormalTex.a`（=粗糙）：`1−a` 进高光指数与 LOD（§4.2），`L1000/L1017/L1024/L1035`。
- **odd 组：根本不采样 `_NormalTex`**（纹理表里没有），法线来自插值器 `vs_TEXCOORD4`（`L694 w6962` 读 `.xy` 做 `dot(·, negSun.xy)`，`L155` 读 `.xyz` 参与归一化）。

**所以"69 个材质没有 `_NormalTex` 槽"与 odd 组自洽**：那一条链本来就不读法线贴图。（这条同时是 §7 判断材质走哪一组的证据之一。）

---

## 6（问题⑥）有没有 triplanar / 世界坐标投影

**没有。** 证据：

1. 8 个 fragment 里 `OpDPdx`/`OpDPdy`/`OpFwidth`/`OpFract` 的出现次数都是 **0**（全模块扫，见 `hl13`/opcode 统计）。triplanar 必然要 ddx/ddy 或 `frac(worldPos)`。
2. 所有采样的 UV 都来自插值器：`vs_TEXCOORD0.xy`（base/normal/RMGI）、`vs_TEXCOORD2`（lightmap）、以及半角向量方向（SpecCube）。没有任何一条 UV 由 `posWS` 的 `abs/normalize/frac` 组合出来。
3. `posWS` 只在逐灯循环里用于算距离/方向（`dot(d,d)`、`normalize`），从不参与 UV。
4. UBO 里也没有 `_TriScale` 一类成员可读（member 名表已交叉验证到 0x110..0x180 八个雾槽 + 0x40 相机位置）。

⇒ 我方 `_TriScale`/triplanar 是自创的；原版是**网格 uv0 直采**，与"贴图按网格 uv0 烘"的判断一致，也与 `FullFac_D/Extra_D` 的 `WrapU=1 Clamp` 自洽（U 不可平铺）。

---

## 7（问题⑦）p1..p7 与 p0 的光照链是否一致

**不一致，而且分界不是"只差一次 `_FogColorAndOpacity1` 读取"。**

| prog | 采样数 | 纹理表（另一条线） | uniform 根 |
|---|---|---|---|
| p0 | 6 | `3=_BaseColorTex 4=_NormalTex 5=unity_SpecCube0 6=unity_Lightmap 7=unity_LightmapInd 8=_PrevDepthTexture` | `%47`(+`%467`) |
| p1 | 3 | `2=_BaseColorTex 3=_PrevDepthTexture 8=_RMGITexture` | `%47`(+`%383`) |
| p2 | 6 | 同 p0 | `%48`+`%214` |
| p3 | 3 | 同 p1 | `%210` |
| p4 | 6 | 同 p0 | `%47` 变体 |
| p5 | 3 | 同 p1 | `%47` 变体 |
| p6 | 6 | 同 p0 | `%59`+`%227` |
| p7 | 3 | 同 p1 | `%223` |

- 采样点字偏移：p0 `[3502,3545,3908,3974,5399]`+gather；p2 `[4162,4205,4521,4587,6004]`+gather；p4 `[3535,3578,3941,4007,5419]`+gather；p6 `[4208,4251,4577,4643,6148]`+gather；p1 `[3089,3123,9169]`；p3 `[3828,3862,9902]`；p5 `[3141,3175,9169]`；p7 `[3893,3927,10258]`。
- **fog 骨架一致**（与雾报告同）：p0/p1 都用 `_FogParams1/2/3`、`_FogColorAndOpacity1/2/3`、`_FogDirAndPow`、`_CurveKey*`、`_Exposure`、`_ProjectionParams`，且 `_MainLightColor.z` 只在 luma 曲线里（p0 `L1828`、p1 `L1645`）。
- **真正的变体差异 = 表面光照链**：even 组用 lightmap（能量）+ 法线贴图 + SpecCube 环境反射；odd 组用 `_RMGITexture`（能量）+ 插值器法线、**完全没有环境反射贴图**。
- opcode 尾部公共后缀：p1/p3/p4/p5/p7 = 25 条，p2/p6 = 16 条 ⇒ 各组尾部也不完全相同，**不能一句话概括成"只差一次 vec4 读"**。本次没有逐条 diff p2/p6 的尾部（它们用另一组 UBO id，名字没解出来，见卡点）。

### 7.1 rock 材质实际走哪一组 —— 事实 / 推断 / 缺什么

**事实**（`M_Rock_HLOD_01_Rock`）：

```
m_ShaderKeywords = "_HLOD_FULLFACTORBAKE"     # 只有一个关键字
m_LightmapFlags  = 4                          # EmissiveIsBlack
_BaseColorTex  -> 已绑定
_NormalTex     -> m_Texture.m_PathID = 0      # 空槽
_RMGITexture   -> 已绑定
```

**事实**（着色器 pass 的关键字表，`m_NameIndices`）：`_HQ:0, _HLOD_FULLFACTORBAKE:1, _ENABLE_UPSAMPLE:2, _LOD_FADE_CROSSFADE:3, SRP_INSTANCING_ON:4, _MQ:5, _LQ:6, _DEBUG_VIEW:7`；同一 pass 序列化了 **48** 个 subprogram 变体，而 blob 里只有 **8** 份不同的 fragment 字节码（`index.json` 里 HLOD 共 16 条 = 8 frag + 8 vert）。变体表里**没有** `m_KeywordIndices`/`m_Variants` 字段，`index.json` 也没有关键字字段。

**推断（置信度中高，判据写下）**：rock 走 **p1/p3/p5/p7 这一组（RMGI 组）**。判据三条：

1. 材质绑了 `_RMGITexture`，而 `_RMGITexture` 这个属性**只**出现在奇数组的纹理表里（偶数组连声明都没有）；
2. 材质 `_NormalTex` 是空槽，而奇数组**根本不采样** `_NormalTex`（偶数组会采，且会拿默认 `bump`）；
3. `_HLOD_FULLFACTORBAKE` 的字面含义 = "光照因子已全量烘焙"，正对应奇数组"用材质自带烘焙图 `_RMGITexture` 替掉 unity_Lightmap、并丢掉法线/反射探针"的做法。

**缺什么 / 为什么不能算事实**：`_HLOD_FULLFACTORBAKE` 是 bit1，若变体索引就是这 3 个 bit 的二进制位掩码，那 `_HLOD_FULLFACTORBAKE` 单独在 = index 2 = **p2 = 偶数组**，与上面推断相反。48 个变体 / 8 份字节码说明变体键不是简单位掩码。**要定案必须拿到 variant key 表**（bundle 里的 `ShaderVariantCollection` 或运行时 `ShaderUtil`/抓帧），本次资产里读不到 —— 记为卡点，不用猜测填补。

---

## 8（问题⑧）`Elrond/Object`（非 HLOD）的差异 —— 未做

时间用在上面的 p0 完整追链与 p1 定点追踪上，`Elrond/Object` 只用了另一条线已有的结论（96 个 frag prog、14 条采样、UV 来自同一 `%Private`、`_NormalTex` 的 B/A 都读、法线手写 `xy*2−1` 无 UnpackNormal、`shuffle(%176,%176,2,3)` 取 `.zw` 乘两个 UnityPerMaterial 标量写 `%125.zw`）。**同一段雾前链本次没有读**，不写推断。

---

## 卡点（读不出 + 卡在哪）

1. **关键字 → program 索引**：不可读。`unnamed_-7953139951501615686.json` 的 pass 里 48 个 subprogram 只带 `m_BlobIndex` + `m_Channels` + `m_ShaderRequirements`，没有关键字列表；`out/index.json` 只有 `{shader, prog, k, prefix, smol_len, spirv_len, file}`。卡在"变体键不在这些资产里"。
2. **p1 的 `%114` / `%127` 最深一层**：这两个 Private 变量在整个 p1 里被复用（`%62` 11 次 store、`%127` 10 次、`%114` 多次），雾前合成是 `scene = %442·(4·RMGI) + %114 + splat(%127.x)·%257`（`L1364–L1390`），其中 `%114` 自身又是 `%114 += %435·%114.x + %595` 的自指累加（`L1366–L1372`）。再深一层需要把"按块 + 按循环迭代"的内存 SSA 做到定值（当前 `hl_ssa` 只做到按块 phi），**卡在循环内自指累加的定值**。
3. **p2/p3/p6/p7 的 UBO 成员名**：它们的 UBO id 是 `%48/%214/%210/%59/%227/%223`，名字表只对 `%47/%467` 建过。要按 `OpMemberDecorate Offset` 对齐才能复用雾槽名，本次没做。
4. **UnityPerMaterial 成员名**：blob 里块头是 `68 00 00 00 | 00 00 00 00`，没导出成员名（与另一条线同结论）。p1 的 `%120`、`%435` 用的 `vec4[%130]` 这类"材质色/标量"因此停留在偏移级。
