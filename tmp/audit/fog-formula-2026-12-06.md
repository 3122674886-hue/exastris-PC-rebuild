# 原版雾打包公式手翻（HeightFog 22 参数 → 8 个 shader 全局量）

> 域 B（材质/光照/天空）· 只读分析 · 2026-12-06
> 输入：`out/il2cpp/dump.cs`、`out/il2cpp/methods.tsv`、`out/il2cpp/disasm/`、`work/native/libil2cpp.so`、
> `tmp/audit/scene_light/profiles_values.json`、`tmp/audit/mat_attr/mats_full.json` + `out/assets/apk/assets/shaders/**`
> 产物脚本：`tmp/audit/fog_formula/`（README 见本文末）

## 2026-12-06 09:40 公式已全部读出：函数体 0x2B52510，8 个 SetGlobalVector 的 16 条写入全部手翻完毕，无一处依赖猜测

**做了什么**

1. 从 `out/il2cpp/methods.tsv` 拿到目标函数：
   ```
   60826  0x06000A96  0x2B52510  Unity.RenderPipelines.Universal.Runtime.dll  UpdateHeightFogPrameters
   ```
   `dump.cs:276643` 同一个 RVA（`// 0x06000A96  slot 65535  RVA 0x02B52510`）。
2. 反汇编文件的组织方式：`out/il2cpp/disasm/<assembly>.asm`，**一个方法一段**，头行 `// 0x06000A96  <Type>::<Method>  (RVA 0x2B52510)`，指令行 `    02B52510  sub  sp, sp, #0xf0`。**坑：`work/disasm.py` 的 `limit_insn=400`，每个方法只落到 400 条指令**，本方法真实长度 520 条，asm 里在 `0x2B52B4C` 处被截断——所以新建 `tmp/audit/fog_formula/dis_one.py`（capstone + `bl` 目标按 `out/il2cpp/recover/rva2sym.tsv` 标注）直接从 `libil2cpp.so` 的 `rva:` 段重新反汇编了 `0x2B52510 + 0x820` 字节，落盘 `fog_formula/fog_func.asm`（520 条，完整）。
   **该 .so 的文件偏移 == RVA**（直接 `d[rva:end]` 即可），所以不需要算 section 偏移。
3. 同法反汇编并确认了 4 个小函数：`get_Instance`(0x181BFF0)、`get_WorldOffset`(0x181C168)、`HeightFog.IsActive`(0x182BCE4)、`HeightFog..ctor`(0x182BEB4)。
4. 全 URP 反汇编扫描（`fog_formula/scan_ids.py`）：84 个方法引用 `GRNShaderConstants` 的 TypeInfo，**只有 `UpdateHeightFogPrameters` 一个方法写雾的 8 个 ID**；`0x2B52510` 的调用点只有 1 处（`<>c__DisplayClass9_0::<CreateRenderPass>b__1` @ RVA 0x3675B70，不透明前向 pass 的每帧执行体）。该类另有 `Material m_HeightFogMaterial` / `Shader heightFogPS` 两个字段（dump.cs），那是体积雾全屏 pass 用的（**推断**，本轮未查它推什么）。

**证据**（关键指令，地址取自 `fog_formula/fog_func.asm`）

- 属性 ID 的来路：
  ```
  02B5264C  ldr   x0, [x20, #0x168]     ; x20 = this; this->m_heightFogComponent
  02B52660  add   x20, x20, #0x168      ; x20 = &this->m_heightFogComponent（之后 [x20] 就是组件）
  02B52710  ldr   x8, [x20]             ; 组件
  02B52718  ldr   x8, [x8, #0x68]       ; 组件->DepthFogColor（Color 参数对象）
  02B52720  ldr   x9, [x8]              ; 参数对象的 vtable
  02B5272C  ldp   x10, x1, [x9, #0x1f8] ; 虚调用 slot 0x1f8 = getter，返回值在 s0
  ...
  02B52A60  adrp  x20, 0x6932000        ; x20 改指 GRNShaderConstants 的 TypeInfo 变量
  02B52A64  ldr   x20, [x20, #0xda0]
  02B52A90  ldr   x8, [x20]             ; klass
  02B52AA0  ldr   x8, [x8, #0xb8]       ; klass->static_fields
  02B52AB4  ldr   w1, [x8, #0x190]      ; _FogParams1 的属性 ID（缓存在静态 int 里）
  02B52ACC  bl    0x32479a8             ; CommandBuffer.SetGlobalVector(int, Vector4)
  ```
  8 次调用用的静态偏移依次是 `0x190 / 0x194 / 0x198 / 0x19C / 0x1A0 / 0x1A4 / 0x1A8 / 0x1AC`，读它的指令地址：
  `02B52AB4 / 02B52AEC / 02B52B14 / 02B52B38 / 02B52B5C / 02B52B7C / 02B52BA0 / 02B52D00`。
- 名字↔偏移的锚定：`GRNShaderConstants` 的 **.cctor 就在 `0x317A6CC`**，同样读 `0x6932000+0xda0`（`scan_ids.py` 的输出里排第二行），证明那张表就是这个 TypeInfo。类内字段全是 `int`、按声明顺序 4 字节排（`dump.cs:270319` 起），从 `SI_FOG_PARAMS1` 起数到偏移正好 `0x190`（第 100 个字段），8 个字段连续 → 一一对齐：
  | 静态字段（dump.cs 行） | 偏移 | 对应全局量 |
  |---|---|---|
  | `SI_FOG_PARAMS1` (270521) | 0x190 | `_FogParams1` |
  | `SI_FOG_COLOR_OPACITY1` (270523) | 0x194 | `_FogColorAndOpacity1` |
  | `SI_FOG_PARAMS2` (270525) | 0x198 | `_FogParams2` |
  | `SI_FOG_COLOR_OPACITY2` (270527) | 0x19C | `_FogColorAndOpacity2` |
  | `SI_FOG_PARAMS3` (270529) | 0x1A0 | `_FogParams3` |
  | `SI_FOG_COLOR_OPACITY3` (270531) | 0x1A4 | `_FogColorAndOpacity3` |
  | `SI_FOG_DIR_COL` (270533) | 0x1A8 | `_FogDirAndPow` |
  | `SI_FOG_CLEAR_PAR` (270535) | 0x1AC | `_FogClearPar` |
  （C# 侧名 `SI_FOG_DIR_COL` 与 shader 属性名 `_FogDirAndPow` 不一致；属性名字符串在 .cctor 里由 `ldr x1,[...]` + `PropertyToID` 传入，字面量下标解析没做——见"读不出"。但 8 个偏移连续对齐 + 语义自洽，映射可信。）
- 字段偏移的交叉验证：
  - `HeightFog.IsActive` 的体是 `ldr x0,[x19,#0x38]` 后虚调用 `get_value` ⇒ **`FogEnabled` 在 +0x38**，`HeightFog` 实例布局从 0x38 起，与上一轮手工布局一致：
    `0x38 FogEnabled / 0x40 DepthFogOpacity / 0x48 DepthFogStart / 0x50 DepthFogEnd / 0x58 DepthFogPow / 0x60 DepthFogHeight / 0x68 DepthFogColor / 0x70 HeightFogOpacity / 0x78 HeightFogStart / 0x80 HeightFogEnd / 0x88 HeightFogPow / 0x90 HeightFogDepth / 0x98 HeightFogDepthFar / 0xA0 HeightFogColor / 0xA8 HeightFog01Opacity / 0xB0 HeightFog01Start / 0xB8 HeightFog01End / 0xC0 HeightFog01Pow / 0xC8 HeightFog01Depth / 0xD0 HeightFog01DepthFar / 0xD8 HeightFog01Color / 0xE0 FogClearParam`
  - 函数里五次 `ldr sN, [x0, #0x14]`（`x0` = `GRPCommunicator.get_Instance()` 的返回值）＝**WorldOffset.y**：`get_WorldOffset` 的体是 `ldp s0,s1,[x0,#0x10]; ldr s2,[x0,#0x18]`（x@0x10 / **y@0x14** / z@0x18；`s_Instance` 是 static 所以不占实例偏移）。
  - 组件来源：`SetupComponent` 里 `VolumeManager.get_instance()`(0x3991B20) → `[stack+0x10]`（`VolumeStack.components` 字典，`dump.cs:187540`）→ `GetComponent<HeightFog>()`(0x4531E64 泛型实例化，dump.cs 无独立 RVA) → 存 `this+0x168`。**⇒ 读到的是 VolumeManager 已经把 18 个 Volume 混合完的 stack 值**，混合不在这个函数里。

**结论**

### A. 22 个参数 → 8 个 uniform 的完整映射（逐项）

所有运算只有 **4 个 `fadd`**（WorldOffset.y 加到 3 组高度 + DepthFogHeight），其余全是直搬。**没有**除法 / pow / exp / clamp / 归一化 / 单位换算 / 乘 prio / 乘 weight。

| # | uniform（float4） | .x | .y | .z | .w |
|---|---|---|---|---|---|
| 1 | `_FogParams1` | `DepthFogStart` | `DepthFogEnd` | `DepthFogPow` | `DepthFogHeight + WorldOffset.y` |
| 2 | `_FogColorAndOpacity1` | `DepthFogColor.r` | `.g` | `.b` | `DepthFogOpacity` |
| 3 | `_FogParams2` | `HeightFogStart + WorldOffset.y` | `HeightFogEnd + WorldOffset.y` | `HeightFogPow` | `HeightFogDepth` |
| 4 | `_FogColorAndOpacity2` | `HeightFogColor.r` | `.g` | `.b` | `HeightFogOpacity` |
| 5 | `_FogParams3` | `HeightFog01Start + WorldOffset.y` | `HeightFog01End + WorldOffset.y` | `HeightFog01Pow` | `HeightFog01Depth` |
| 6 | `_FogColorAndOpacity3` | `HeightFog01Color.r` | `.g` | `.b` | `HeightFog01Opacity` |
| 7 | `_FogDirAndPow` | `HeightFogDepthFar` | `HeightFog01DepthFar` | **恒 0** | **恒 0** |
| 8 | `_FogClearPar` | `FogClearParam.x` | `.y` | `.z` | `.w`（原样直搬） |

覆盖 22 个参数中的 21 个（`FogEnabled` 不入口径，只当开关）。逐条指令证据：
`02B52A8C fadd s3,s15,s12`（DepthFogHeight+W.y）→ 写入 `_FogParams1.w`；`02B52A98 fadd s12,s0,s1`（HeightFogStart+W.y，`s1` 来自 `[sp,#0x60]`＝WorldOffset.y）、`02B52AAC fadd s8,s0,s8`（HeightFogEnd+W.y）；
`02B52ABC fadd s9,s0,s9`（HeightFog01Start+W.y）、`02B52AC4 fadd s13,s0,s13`（HeightFog01End+W.y）。
`_FogDirAndPow` 的 .z/.w 来自栈槽 `[x29-0x68]`/`[x29-0x64]`，**全函数只有 `02B52644 stp s2,s3,[x29,#-0x68]` 从 `Vector4.get_zero()` 写过一次**（已 grep 该函数全部 `-0x68/-0x64` 引用确认），永远 0。

c01 两个 profile 代入后的真实值：

| uniform | `_1_01` 日间 | `_1_05` 夜间 |
|---|---|---|
| `_FogParams1` | (0, 6000, 10, 10000) | (0, 1168, 10, 10000) |
| `_FogColorAndOpacity1` | (0.11414, 0.22651, 0.89623, 0.3) | (0.04151, 0.07201, 1.0, 0.3) |
| `_FogParams2` | (0, −643.5, 4, 1000) | (0, −244.4, 4, 20) |
| `_FogColorAndOpacity2` | (0.23113, 0.36395, 1.0, 0.887) | (0.16078, 0.17647, 0.47059, 0.695) |
| `_FogParams3` | (400, 0, 1, 1000) | (400, 0, 1, 1000) |
| `_FogColorAndOpacity3` | (0.23, 0.36, 1.0, **0.0**) | (0.23, 0.36, 1.0, **0.0**) |
| `_FogDirAndPow` | (1e7, 1e7, 0, 0) | (40, 1e7, 0, 0) |
| `_FogClearPar` | (0,0,0,0) | (0,0,0,0) |

（WorldOffset.y 按 0 计；`PP_C01_POI_RailwayStation_CG_01` 只有 `HeightFogOpacity=0.695`，其余同日间。数据源 `tmp/audit/scene_light/profiles_values.json`，`_FogParams3`/`_FogColorAndOpacity3` 全部 `ov=0`，取的是 VolumeParameter 默认值。）
**注意 `_FogColorAndOpacity3.a = 0` ⇒ c01 只有 2 层雾在起作用**，第三层（HeightFog01）在站体是死参数。

### B. 非活动分支（`FogEnabled=false`）

`02B5264C` 拿 `m_heightFogComponent`，`02B5265C tbz w0,#0 → 0x2B52BB8`：不活动时 8 个全局量**全写 0**（栈上 Vector4 全由 `Vector4.get_zero` 初始化，`02B52BB8` 起 8 次 `SetGlobalVector`）。即"关雾 = 全 0"，不是恢复默认雾。

### C. uniform 维度

**8 个全部是 float4。** 依据：8 次调用全是 `CommandBuffer.SetGlobalVector(int, Vector4)`（`0x32479A8`，`dump.cs:141495`），没有一次 `SetGlobalFloat`/`SetGlobalColor`；`_FogClearPar` 的源字段本身就是 `Vector4`。shader 资产侧拿不到类型（`m_ParsedForm` 里只有 `m_PropInfo`/`m_SubShaders(m_Passes/m_Tags/m_LOD)`，**没有 `m_ConstantBuffers`**，被导出/剥离了），所以维度只能由推入侧判定——这是硬证据。

### D. 下标 1/2/3 的语义：三层雾，不是三个 Volume

三条判据：
1. **只读一个组件**：`m_heightFogComponent` 是 `VolumeManager.stack.GetComponent<HeightFog>()` 的单一对象，不是 3 个 Volume；Volume 的 prio 4/5/10/20 叠加在 VolumeManager 里已经混完（这正是"读 stack 值"的含义）。
2. **每组字段互斥**：`_FogParams1` 只吃 `DepthFog*`，`_FogParams2` 只吃 `HeightFog*`，`_FogParams3` 只吃 `HeightFog01*`，字段前缀与下标 1:1。
3. **写入顺序**：8 次调用的 ID 严格按 `0x190,0x194,0x198,0x19C,0x1A0,0x1A4,0x1A8,0x1AC` 递增，即 Params1/Color1/Params2/Color2/Params3/Color3/Dir/Clear 交错。
⇒ 语义是 **①深度雾（distance fog）②高度雾（height fog）③高度雾 01（第二层高度雾）**。

### E. shader 侧线索（只到字符串层）

- 6 个目标 shader 的 lz4 解压 blob **全都含 8 个名字**：`Elrond/Object`、`Elrond/Object_HLOD`、`Elrond/MultiLayer`、`Elrond/Skybox_C02`、`Elrond/Sky/Cloud_Mid`、`Elrond/Elrond_VolumetricFogRayMarching`；另外 `Decal / Scene/Rock / Scene_Effect / Water / TerrainT4M / StreamWater` 也都有。⇒ **雾在"逐物体前向"和"体积雾 raymarch"两条链上共用同一组全局量**，这反过来支持"这 8 个量描述的是雾场本身，不是某种屏幕空间后处理参数"。
- `Elrond_VolumetricFogRayMarching` 的 blob 额外含 `_SPHEREFOG`；`Billboard` / `Object_Light` 两个 shader **完全不含雾**（不参与雾）。
- 变体关键字线索（从 `out/assets/apk/assets/shaders/**` 的 shader variant 列表里读到）：
  `_HEIGHT_FOG`、`_HIGHQUALITY_RAYMARCHING`、`_CLOUD_INTERIOR`、`_ENABLE_UPSAMPLE`、`_SPHEREFOG` —— 例如
  `{"keywords": "_CLOUD_INTERIOR _ENABLE_UPSAMPLE _HEIGHT_FOG", "passType": 0}`
  ⇒ 体积雾 shader 用 `_HEIGHT_FOG` 开关"高度雾分支"，`_SPHEREFOG` 是球雾分支。**逐物体 shader 的雾块没有关键字开关**（blob 里没有 `_HEIGHT_FOG`，8 个名字无条件出现）。
- **读不出公式**：blob 是 Unity 打包的 program 容器（头 16 字节 `04 00 00 00 34 00 00 00 ac 28 00 00 00 00 00 00`＝版本/子块表），不是裸 SPIR-V。`Elrond_VolumetricFogRayMarching` 解压后 42,436 B，**全文件搜不到 SPIR-V magic `0x07230203`**（`spv.py` 已验），唯一像代码的痕迹是偏移 198 处的 `GLSL.std.450` 字样（`Object_HLOD` 在偏移 246）⇒ 没法按 SPIR-V 指令流反推。`m_ParsedForm` 里的 `m_PropInfo` 只有 23 个材质属性（没有雾全局量），`m_ConstantBuffers` 不存在。**结论：shader 侧"怎么用"在这份产物里读不出，只能靠参数名+数值反推，见下面的落地建议（属推断）。**

### F. 落地实现建议（`ExAstrisBakeryLit.shader`，内置管线）

现状：`ExAstrisBakeryLit.shader:508-514` 是手写的单指数雾
`float f = 1.0 - exp(-(_ExaFogDensity*d)*(_ExaFogDensity*d)); col = lerp(_ExaFogColor.rgb, col, saturate(1.0-f));`
（`_ExaFogDensity` @ `:72`，`_ExaFogColor` @ `:73`，声明 @ `:190-191`）。这段可以整体替换成下面两层。

**(1) uniform 声明**（放进 Forward pass 的 CGPROGRAM，与已有全局量同级；**沿用原版名字**，这样将来真接 URP 时同一套 C# 代码不用改）：

```hlsl
// 与原版同名：x=start y=end z=pow w=height(+WorldOffset.y)
float4 _FogParams1;             // 深度雾
float4 _FogColorAndOpacity1;    // rgb 颜色, a 不透明度
float4 _FogParams2;             // 高度雾
float4 _FogColorAndOpacity2;
float4 _FogParams3;             // 高度雾 01（c01 的 a=0，白给）
float4 _FogColorAndOpacity3;
float4 _FogDirAndPow;           // x/y = 两层高度雾的 DepthFar, z/w 恒 0
float4 _FogClearPar;            // c01 全 0
// 兼容旧旋钮：0=用新公式，1=退回单指数（先留着做 A/B）
float  _ExaFogLegacy;
```

**(2) 片元里的混合**（放在 `:508` 那个块的位置，`i.posWS` 已有）：

```hlsl
float3 ExaApplyFog(float3 col, float3 posWS)
{
    float3 ro   = _WorldSpaceCameraPos;
    float  dist = distance(ro, posWS);
    float  y    = posWS.y;

    // ---- 层1：深度雾 -------------------------------------------------------
    // 参数含义（推断，但唯一自洽的读法）：start/end 是视距区间，pow 是曲线指数
    float e1 = max(_FogParams1.y - _FogParams1.x, 1e-4);
    float t1 = saturate((dist - _FogParams1.x) / e1);
    t1 = pow(t1, max(_FogParams1.z, 1e-4));
    // .w = DepthFogHeight（10000 / 20）：**shader 里怎么用它完全没读到**，
    // 我的猜测是"高度上限"，日间 w=10000 时恒等于 1（无影响），先不加，见"坑"3
    // t1 *= saturate((_FogParams1.w - y) * rcp(max(_FogParams1.w, 1e-4)));
    col = lerp(col, _FogColorAndOpacity1.rgb, saturate(t1 * _FogColorAndOpacity1.a));

    // ---- 层2/3：高度雾（结构相同，只有 far 通道不同）------------------------
    // t = pow( saturate((y-end)/(start-end)), pow ) * 距离衰减
    // far = _FogDirAndPow.x（层2）/ .y（层3）；depth = _FogParamsN.w
    for (int L = 0; L < 2; L++)
    {
        float4 P  = (L == 0) ? _FogParams2 : _FogParams3;
        float4 CO = (L == 0) ? _FogColorAndOpacity2 : _FogColorAndOpacity3;
        float  far = (L == 0) ? _FogDirAndPow.x : _FogDirAndPow.y;
        if (CO.a <= 0.0) continue;                     // c01 层3 的 a=0，直接跳过

        float span = max(P.x - P.y, 1e-4);             // start 在 end 之上
        float h    = pow(saturate((y - P.y) / span), max(P.z, 1e-4));
        float far1 = max(far - P.w, 1e-4);
        float att  = saturate((far - dist) / far1);    // 见"坑"4：这一项是推断
        col = lerp(col, CO.rgb, saturate(h * att * CO.a));
    }
    return col;
}
```
调用点：把 `:510-514` 那个 `{ ... }` 换成 `col = ExaApplyFog(col, i.posWS);`（`_ExaFogLegacy` 为 1 时走旧分支）。

**(3) C# 每帧要推的量**（我们没 URP render pass，所以自己写个 `MonoBehaviour` / `ExaSceneRuntime` 里的静态方法）：

```csharp
// 一次算好，逐帧无成本（雾参数是 Volume 混合结果，只随相机所在 Volume 变）
static void PushFog(HeightFogSnapshot f, float worldOffsetY)
{
    // f 直接来自 profiles_values.json 解析出的 22 个字段（见 tmp/audit/scene_light/vol_parse.py 的 LAYOUT）
    Shader.SetGlobalVector("_FogParams1", new Vector4(f.DepthFogStart, f.DepthFogEnd,
                                                      f.DepthFogPow, f.DepthFogHeight + worldOffsetY));
    Shader.SetGlobalVector("_FogColorAndOpacity1", new Vector4(f.DepthFogColor.r, f.DepthFogColor.g,
                                                      f.DepthFogColor.b, f.DepthFogOpacity));
    Shader.SetGlobalVector("_FogParams2", new Vector4(f.HeightFogStart + worldOffsetY,
                                                      f.HeightFogEnd + worldOffsetY,
                                                      f.HeightFogPow, f.HeightFogDepth));
    Shader.SetGlobalVector("_FogColorAndOpacity2", new Vector4(f.HeightFogColor.r, f.HeightFogColor.g,
                                                      f.HeightFogColor.b, f.HeightFogOpacity));
    Shader.SetGlobalVector("_FogParams3", new Vector4(f.HeightFog01Start + worldOffsetY,
                                                      f.HeightFog01End + worldOffsetY,
                                                      f.HeightFog01Pow, f.HeightFog01Depth));
    Shader.SetGlobalVector("_FogColorAndOpacity3", new Vector4(f.HeightFog01Color.r, f.HeightFog01Color.g,
                                                      f.HeightFog01Color.b, f.HeightFog01Opacity));
    Shader.SetGlobalVector("_FogDirAndPow", new Vector4(f.HeightFogDepthFar, f.HeightFog01DepthFar, 0f, 0f));
    Shader.SetGlobalVector("_FogClearPar",   f.FogClearParam);   // 纯 Vector4
    // FogEnabled==false 时把上面 8 个全部推 0（照抄 0x2B52BB8 分支）
}
```
- **`worldOffsetY`**：原版把 chunk 的 `WorldOffset.y` 加到 3 组高度上。我们重建的站体若落在世界原点附近，推 0；若沿用原 chunk 偏移就推同一个值。**这一项必须实测**（见"坑"2）。
- Volume 叠加要我们自己做：18 个 Volume 全 `isGlobal=false`，URP 的语义是"相机在触发盒内→weight 1，靠近边界按 `blendDistance` 衰减，再按 prio 由低到高逐参数混合"。落到 c01 就是：**每帧取相机所在的 POI Volume（`_1_01` 白天 / `_1_05` 夜间 / `CG_01`）**，边界处线性过渡。最省事的做法是按相机 XZ 分四块查表（`tmp/audit/scene_light/volumes_c01.json` 有触发盒），不用真写 URP 的混合器。
- 颜色是**线性值直搬**（`SetGlobalVector` 不做 sRGB→Linear）。工程若是 Linear 色彩空间就直接用；Gamma 空间要先换算。原版 URP 是 Linear。

### G. 读不出 / 局限（必须有话说清）

1. **shader 侧消费公式读不出。** blob 不是裸 SPIR-V（无 magic），`m_ParsedForm` 无 `m_ConstantBuffers`，程序里没有函数名/类型/常量表。所以"`_FogParams1.z` 在 shader 里是 `pow` 的指数还是 `1/end` 的缩放"这类语义**只能靠参数名与数值反推**。上面 §F 的写法是**推断**，事实部分是 §A 的打包。
2. **`SI_FOG_DIR_COL` → `_FogDirAndPow` 的字符串对应没做字面量解析**（.cctor 里 `PropertyToID` 的字符串字面量下标要解 `global-metadata.dat` 的 metadata usage 表，本轮没做）。未解析的理由是：8 个偏移连续 + 语义自洽 + 名字唯一对应（`_FogParams1..3` 与 `_FogColorAndOpacity1..3` 的下标天然对得上，剩下两个槽位只剩 `_FogDirAndPow`/`_FogClearPar`），所以映射可信度足够。要 100% 确证得解 usage 表。
3. **`FogClearParam` 的用途未知**（c01 全 0，原版直搬 4 分量，shader 里怎么用没读到）。大概率是"相机进入某类空间时清雾"的额外参数，建议先不实现。
4. **`HeightFog..ctor` 的默认值没逐条读**（体太长，要手工读 22 个 `VolumeParameter` 的 stp 序列）。不影响结论：未 override 的字段直接用 `profiles_values.json` 里的 `m_Value`，那正是资产里存的值（也是 URP 混合时的输入）。

**给别人留的坑**

1. **`work/disasm.py` 400 条指令截断**：任何超过 400 条指令的方法在 `out/il2cpp/disasm/*.asm` 里都是**残缺的**，别拿它当"函数只有这么长"的证据。用 `tmp/audit/fog_formula/dis_one.py <rva> <size> <out>` 重打。
2. **WorldOffset.y 不能想当然**：日间 `HeightFogEnd=-643.5` 是"chunk 本地高度 + WorldOffset.y"，加了偏移后雾面会整体上/下移。先用 0 试，再拿参考帧比雾线高度（站台地面附近），差多少就补多少。
3. **`_FogParams1.w`（DepthFogHeight=10000）**：shader 里怎么用它**完全没读到**，别硬凑。日间 w=10000、夜间 w=10000（`_1_05` 也是 10000），如果它是"高度上限"，两种机位都恒等于 1（等于没作用），所以**建议先完全不实现这一项**；§F 的代码里已经把它注释掉了。真正有值的是 `HeightFogDepth`（日 1000 / 夜 20），那是层 2 的。
4. **`HeightFogDepth`/`DepthFar` 的配对我给的是"满值距离/消失距离"**（`saturate((far-dist)/(far-depth))`）：日间 `Depth=1000, Far=1e7` ⇒ 恒 1，日夜两种读法等价；夜间 `Depth=20, Far=40` 才会有区别（另一种读法是"从 depth 开始起雾、到 far 满"）。**夜间是唯一能区分两种读法的场景**，去 `_1_05` 机位实拍一次就能定。
5. 旧旋钮 `_ExaFogDensity` 的材质分布是 161 个材质 0.0028 / 9 个 0.00028（上一轮结论），换公式后**这套 per-material 值就废了**，`EXA_FOG` 环境变量那条路要一起改。改之前先备份 `.mat` 分布，别再来一次"回退靠 .orig.png"。
6. 雾色直搬是**线性值**，别在 shader 里再 `pow(2.2)`。

**下一步**

按 §F 落一版到 `ExAstrisBakeryLit.shader` + C# 推 8 个全局量，先在 `_1_01` 日间机位和参考帧比"崖壁 R−B / 远景 lum"，再用 `_1_05` 夜间机位判定 `DepthFar` 的两种读法；`FogClearParam` 与层 3 暂不实现。

---

### 附：`tmp/audit/fog_formula/` 里的脚本

| 文件 | 作用 |
|---|---|
| `dis_one.py` | capstone 反汇编任意 RVA 区间，`bl` 目标按 `rva2sym.tsv` 标注。用法 `<rva> <size> <out.asm>` |
| `fog_func.asm` | `UpdateHeightFogPrameters` 全函数（0x2B52510 + 0x820，520 条指令） |
| `getinstance.asm` / `getworldoffset.asm` / `isactive.asm` / `ctor.asm` | 上面几个小函数的反汇编 |
| `scan_ids.py` | 扫全部 `out/il2cpp/disasm/*.asm`，找引用 `GRNShaderConstants` TypeInfo 的方法 + `0x2B52510` 的调用点 |
| `blob_fog.py` | 解压 shader blob（lz4）抽 ASCII 串并按 fog 过滤；`<name> all` 打全部串 |
| `spv.py` | 尝试按 SPIR-V 解析 blob（**失败**，找不到 magic；留作以后换产物时复用） |
