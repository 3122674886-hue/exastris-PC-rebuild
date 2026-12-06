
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
