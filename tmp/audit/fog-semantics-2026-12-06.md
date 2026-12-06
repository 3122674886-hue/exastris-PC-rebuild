# Fog semantics pinned to shader level (Elrond/Object_HLOD p0 fragment)

Date: 2026-12-06. Scope: read-only. Owner of this note: agent "fog-sem".
Source of truth: `D:\Desktop\ExAstris\tmp\audit\shader_decode\out\txt\Elrond_Object_HLOD__p0_0.spv.txt`
(all following `L####` line numbers are lines of THAT file) and `Elrond_Object_HLOD__p0_1.spv.txt` (vertex).
Scripts: `D:\Desktop\ExAstris\tmp\audit\fog_sem\` (new files only). Nothing under `shader_decode\` was modified.

## 0. How to reproduce

```
cd /d/Desktop/ExAstris/tmp/audit/fog_sem
PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
$PY f7_facts.py            # two UBO member tables (offset + reflection name) + ClearPar use-def
$PY f2_fogloads.py Elrond/Object_HLOD 0 0   # every fog-slot load with its root var
$PY f9_byid.py Elrond/Object_HLOD 0 861,863,920,923  # raw operands of one instruction by result id
$PY f13_consist.py         # per-program fog load signature for 6 shaders
```
Known traps that cost time here (add to the上一轮 list):
- `spirv_mod` `Inst.w` includes the opcode word: `w[1]` = **result type**, `w[2]` = **result id**, `w[3]` = first operand. `OpTypePointer`'s pointee is `w[3]`, not `w[2]`.
- `OpAccessChain`/`OpLoad` take the pointer in `w[3]`; `OpVariable` takes the storage class in `w[3]`.
- A result-id index built over *all* instructions is poisoned by `OpBranchConditional` (its `w[2]` is a label id), so `%883` looked like an `OpVariable`. Filter to ops that actually produce a result.
- Any symbolic evaluator over Private vars is unsound here: glslang stores **each component through its own `OpAccessChain` result id**, so a per-pointer `env` map is keyed by chain id, not by variable. Do not trust it; read the listing.

## 1. Which UBO each global comes from (the §7-pit-8 question)

The fragment declares **6 `Uniform` (storage class 2) variables**:

| root | set/binding | struct | members | role |
|---|---|---|---|---|
| `%47` | 1 / 0 | `%45` | **25** | the real per-object `PGlobals` |
| `%467` | 1 / 1 | `%465` | **31** | a second `PGlobals` (same struct name, different layout) — only `unity_SpecCube0_SH*` is read from it in this stage |
| `%1603 %1747 %1784 %1821` | 0/9,0/10,0/11,0/12 | — | 1 | structured buffers |

`%47` (25 members, offsets from `OpMemberDecorate Offset`; **names come from the Unity reflection table keyed by byte offset**, because the SPIR-V has no `OpMemberName`):

```
[ 0] 0x000  (no name)                arr<vec4 x 4>
[ 1] 0x040  _ZBufferParams           vec3   <-- used as the CAMERA POSITION, see §3
[ 2] 0x050  _ScalePercentageBias
[ 3] 0x060  _tempDimX
[ 4] 0x070  _NEGATIVEFLIM
[ 5] 0x080  _MainLightPosition
[ 6] 0x090  _SceneScreenParams       f32
[ 7] 0x0a0  _WorldSpaceCameraPos
[ 8] 0x0b0  _tempDimY                 i32
[ 9] 0x0b4  unity_MatrixV            i32
[10] 0x0c0  _CurveKeyPars1
[11] 0x0d0  _DarkenColor
[12] 0x0e0  _CurveKeyPars0            f32
[13] 0x0e4  _FogClearPar              f32
[14] 0x0f0  _Exposure
[15] 0x100  _ProjectionParams         f32
[16] 0x104  _CurveKeyMid              f32
[17] 0x110  _FogParams2
[18] 0x120  _FogColorAndOpacity2
[19] 0x130  _FogParams3
[20] 0x140  _FogColorAndOpacity3
[21] 0x150  _MainLightColor
[22] 0x160  _FogDirAndPow
[23] 0x170  _FogParams1
[24] 0x180  _FogColorAndOpacity1
```
`%467` (31 members) carries `_FogParams2`@0x110, `_FogColorAndOpacity2`@0x120, `_FogParams3`@0x130,
`_FogColorAndOpacity3`@0x140, `_MainLightColor`@0x150, `_FogDirAndPow`@0x160, `_FogParams1`@0x170,
`_FogColorAndOpacity1`@0x180 as well — i.e. **both structs contain the 8 fog slots at identical offsets**, which is exactly why a name→variable map double-counts.

**Verdict (fact): every fog-slot `OpAccessChain` in this module roots at `%47`. 29 loads, no exception.**
The only fog-name access rooted elsewhere is one whole-vector `OpLoad vec4 %47/%467[17]` (`_FogColorAndOpacity1`) at `L1315`-region, used solely to shuffle `.xy` in a duplicated early pass; the curve itself never reads it.

Mapping of the notation used below (all from `%47`):

| symbol | member | offset | components actually read |
|---|---|---|---|
| `F1` | 23 | 0x170 `_FogParams1` | `.x`(L1580) `.y`(L1557) — `.z/.w` never |
| `F2` | 17 | 0x110 `_FogParams2` | `.y`(L1557) `.x`(L1580) `.z`(L1621) |
| `F3` | 19 | 0x130 `_FogParams3` | whole vec4 (L1562) → `.y .w`; `.x`(L1587) `.z`(L1628) |
| `C1` | 24 | 0x180 `_FogColorAndOpacity1` | `.x`(L1755) `.y`(L1745) `.z`(L1916) — `.w` never |
| `C2` | 18 | 0x120 `_FogColorAndOpacity2` | `.w`(L1655) + whole vec4 (L1711/1752) |
| `C3` | 20 | 0x140 `_FogColorAndOpacity3` | `.w`(L1660) + whole vec4 (L1734/1762) |
| `D`  | 22 | 0x160 `_FogDirAndPow` | `.w`(L1959/2038) + whole vec4 (L2064/2074) |
| `ML` | 21 | 0x150 `_MainLightColor` | whole (L1965) → `.y .w .x .z` |

So the `C1.x - C1.y` / `C1.z*(...)+1` curve **is** `_FogColorAndOpacity1`. It is not a foreign struct and it is not dead code — but see §6 for why using a colour as (start, end, strength) is suspicious.

## 2. The three fog layers, as written in SPIR-V

Common inputs (`h` defined in §3):
```
d      = %103.y                                  ; 3D camera distance (see §3, type-verified vec3 dot)
wY     = %103.x  = vs_TEXCOORD3.y                ; world height, L1569-L1572
c2     = (d  - F2.y) / (F2.x - F2.y)
c3     = (wY - F3.y) / (F3.x - F3.y)
dpm    = 1 - d / F3.w                            ; computed L1601, then DISCARDED (see §7)
f2     = clamp( max(0,   pow(clamp(c2,0,1), F2.z)) + 1 - C2.w, 0, 1)
f3     = clamp( max(dpm, pow(clamp(c3,0,1), F3.z)) + 1 - C3.w, 0, 1)   ; dpm slot is undef in practice
```
Instruction proof: `L1596-1598` `1/(F2.x-F2.y, F3.x-F3.y, -F3.w)`; `L1601` `%886 = that * (d-F2.y, wY-F3.y, d-F3.w)`;
`L1614-1637` `log2`→`*F.z`→`exp2`; `L1639-1640` `%883.w = 0`; `L1642` `(%883.w,%883.z)=(0,·)`; `L1645` `max(...)` with `%922 = (%123.x,%123.y) = (c2^F2.z, c3^F3.z)`;
`L1651` `+ (1,1)`; `L1655/1660` `-C2.w`, `-C3.w`; `L1677` `clamp(...,0,1)`.

**Layer A — `_FogColorAndOpacity2` (HeightFog)**
```
A = mix(C2.rgb, sceneRGB, f2)
```
proof `L1711-1723`: `%999 = scene - C2.rgb`, `%1006 = f2 * %999`, `%1010 = %1006 + C2.rgb`.
Note: as the *second* argument is the scene colour, `f2 = 1` means **no fog**, `f2 = 0` means full `C2`.

**Layer B — `_FogColorAndOpacity3` (HeightFog01)**
```
t75 = min(1 - clamp(1 - d/F1.y, 0, 1) + clamp(t + 1 - D.w, 0, 1), 1)          ; L1681-1729, L1857-1880
  where t = max( clamp(1 - d/ML.w, 0, 1),
                 pow( clamp((wY - ML.y)/(ML.x - ML.y), 0, 1), ML.z) )          ; L1781-1856
B   = mix(C3.rgb, A, t75)
```
proof `L1734-1766`: `%1019 = A - C3.rgb`, `%1026 = t75 * %1019`, `%1030 = %1026 + C3.rgb`.
`t75` is a **scalar applied to all three channels**; with `D.w = 0` and `ML.w = 1e7`, `t = 1` and `t75 = 1`, so `B = A`.

**Layer C — direction fog (branch)**
```
t      = (see above)                                    ; same scalar
fogRGB = mix(D.xyz, B, t)                               ; L2106-2118  %1128 = B - D.xyz, %1132 = t*that, %1136 = + D.xyz
result = (0 < D.w) ? fogRGB : B                          ; OpBranchConditional at L1889
```
`D.xyz` is the **start point of the lerp**, not a sun direction. (This independently confirms §9.)

**Final composite — a LERP, not an add**
```
c      = clamp((-PGlobals.m0[1].z - C1.y) / (C1.x - C1.y), 0, 1)   ; L1738-1786
a      = 1 + C1.z * (c*c*(3 - 2*c) - 1)                            ; L1790-1802
outRGB = mix(sceneRGB, result, a)                                  ; L1905-1922, L1963-1968
```
proof: `%1208 = -scene + fog` (i.e. `fog - scene`), `%1212 = a * %1208`, `%1215 = + scene`.
`%552` — the quantity §9 left open — **is that difference vector `fog - scene`**, not 1 and not a colour:
`L1905 %1205 = scene.xyz`, `L1906 %1206 = -scene`, `L1907 %1207 = load %123`, `L1208 %1208 = %1206 + %1207`, stored into `%552`; `L1910 %1210 = vec3(a)`, `L1912 %1212 = %1210 * %1211` with `%1211 = load %552`, `L1915 %1215 = %1212 + scene`.
⇒ **`out = mix(scene, fog, a)` — there is no `scene + fog*1` anywhere, so the "1 gives overexposure" worry is void.** `a` is in `[1 - C1.z, 1]`.

## 3. What `h` is (vertex-stage evidence)

`h = vs_TEXCOORD3.y`. In `Elrond_Object_HLOD__p0_1.spv.txt`:
```
L151  OpStore %vs_TEXCOORD3 <- %97
      %96  = OpLoad vec4 from %9
      %97  = VectorShuffle %96 %96 0 1 2          ; = %9.xyz
```
`%9` is built at `L85-L123` as `m3.xyz + m0.xyz*vpos.x + m1.xyz*vpos.y + m2.xyz*vpos.z` out of a `Uniform` array (`unity_ObjectToWorld`) ⇒ `%9.xyz = worldPos`.
⇒ **`h = worldPos.y` — the absolute world height, NOT camera-relative.** C# does not need to push a camera height for `h`.

The fragment then builds two scalars (`L800-L819`):
```
%94 = -vs_TEXCOORD3                       ; = -worldPos
%97/%98 = %47[1]                          ; vec3, reflected name _ZBufferParams
%99 = %94 + %98                           ; = <member1> - worldPos
%90 = (%99.x, %99.y, ...)
%108 = dot(%90.xy, %90.xy)  -> %103.x
%113 = sqrt(%103.x)         -> %103.y     ; L813-L819
```
so `%103.y = length(<member1> - worldPos)` — a **full 3D distance** (type-verified: `%105`/`%107` are `vec3`, `%108 = Dot` over 3 lanes; `%120 = %90.xyz / d` is the normalised view vector) — and `%103.x` is later overwritten with `vs_TEXCOORD3.y` (`L1569-1572`), i.e. `worldY`.
- FACT: `%103.x = worldPos.y` (used by the F3 band and by the direction-fog lerp amplitude).
- FACT: `%103.y = length(<member1> - worldPos)` (3 lanes, not xz-only).
- **INFERENCE (high): `<member1>` is the camera position**, because it is subtracted from a world position and the norm of the difference is then used as a fog distance, and because `1 - d/ML.w`/`1 - d/F3.w` read naturally as depth ratios. But the reflection table names member 1 `_ZBufferParams` (and types it `vec3`), and `_WorldSpaceCameraPos` is separately listed at 0xa0. **Conclusion: the name table for members 0..16 is unreliable (shifted or occluded); only the 8 fog offsets 0x110..0x180 are independently confirmed by the C# `PropertyToID` cross-check.** Do not consume other member names from this table without re-checking.

## 4. Is the direction-fog / `_MainLightColor` code inside the branch?

Basic blocks of the fragment (`f4_out.py --map`): blk8 `%683` = `L1721-L2080` (**the whole fog body**), ends at `L2081` `OpBranchConditional %1137 ? %1140 : %1143` (text at `L1889` — the disassembly is not in address order). blk9 `%1140` = `L2082-L2084` (true arm), blk10 `%1143` = `L2086-L2089` (false arm), blk11 `%1141` = merge.

Everything — `D.w` compare, `ML` load, the whole `1/(ML.x-ML.y)` normalisation, the `log2/exp2` pow, the `%1128/%1132/%1136` lerp — sits in **blk8, i.e. BEFORE the branch, unconditionally executed**.

**Answer to the question asked:**
- With `D.w = 0` (c01 daytime) the false arm `%1143` runs and `%1139 = %90.xyz` (= `B`), so the `mix(D.xyz, B, t)` value is **computed and thrown away**; `D.xyz` never reaches the output.
- `_MainLightColor` **is** loaded and *is* used — but only into `t`, which only feeds that discarded value. So with `D.w = 0` it **cannot affect the image**.
- Caveat worth knowing: because it is unconditional, a degenerate `ML` (`ML.x == ML.y`) still produces `inf/NaN` in `%1064` on every pixel. IEEE-wise the NaN is confined to the dead value and the branch discards it, but on some drivers NaN propagation through stores can bite. **Recommendation stands: push a non-degenerate `_MainLightColor` (`ML.x != ML.y`, `ML.w != 0`) even in day scenes.** `ML.z` is the pow exponent.

## 5. Dead / ineffective parameters

Verified by use-def, not by grep:
| parameter | verdict |
|---|---|
| `F1.w` (`DepthFogHeight`) | **dead** — `F1` is only ever loaded whole (`L1683`,`L1689`) and only `.xy` is extracted (`L1685`,`L1691`) |
| `F2.w` (`HeightFogDepth`) | **dead** — only `.x .y .z` are loaded |
| `F3.w` (`HeightFog01Depth`) | **read but ineffective** — used at `L1601` to build `1 - d/F3.w`, then the `VectorShuffle` at `L1603` takes only `%886.xy` and drops `.z`, so the term never reaches `f3`. Also `%883.z` is never initialised ⇒ that `max()` slot is **undefined**. |
| `C1.w` (`DepthFogOpacity`) | **dead** — `C1` is loaded per component (`.x .y .z`), never as a whole vec4 in this stage, and `.w` is never addressed |
| `_FogClearPar` (0xE4) | **dead** — exactly one `OpAccessChain` to member 13 in the whole fragment, its `OpLoad %668` at `L1362`, and `%668` has **zero uses** (only `L349` declaration and `L1362` load contain the token) |
| `C2.w`, `C3.w`, `D.xyz`, `D.w`, `ML.x/.y/.z/.w` | all used |
Corrections to §3.4/§9.5 of the previous report: **`F3.w` is not dead code, it is dead *data*** (it is read; its result is then discarded by a shuffle and its `max()` slot is undefined). It should still be treated as "not to be implemented".

## 6. Numeric anomaly: with the c01 daytime set, this shader is a no-op

Plugging the documented c01 day values (F1=(0,6000,10,10000), C1=(0.114,0.227,0.896,0.3), F2=(0,-643.5,4,1000), C2=(0.231,0.364,1.0,0.887), F3=(400,0,1,1000), C3=(0.23,0.36,1.0,**0.0**), D=(1e7,1e7,0,0)) into the expressions above:
- `c2 = (d + 643.5)/643.5 >= 1` for every `d >= 0` ⇒ `f2 = 1` ⇒ `A = scene`.
- `C3.w = 0` ⇒ `f3 = 1` and `t = 1`, `t75 = 1` ⇒ `B = A = scene`.
- `D.w = 0` ⇒ `result = B`.
- `out = mix(scene, scene, a) = scene`, whatever `a` is.
So the reconstruction says **the fog pass does nothing at c01 daytime**. That is either (a) a real property of these parameters (the haze in the reference frames comes from the skybox / `VolumetricFogRayMarching`, not from this pass), or (b) the parameter→slot mapping in the C# packer is off for the *HeightFog* pair.
The decisive observable: `f2` is the only term that can lift the veil, and it is `clamp(max(0, pow(clamp((d-F2.y)/(F2.x-F2.y))), F2.z) + 1 - C2.w)`. With `F2.x = 0 > F2.y = -643.5` the ratio is always `>= 1`; to make `f2 < 1` the *end* value must be **greater** than the *start* value (e.g. `F2.x = -643.5, F2.y = 0`, or a positive end). **Action for the implementer: do not copy the (start,end) order blindly — either swap `F2.x/F2.y` or verify against a screenshot; if the current shader already produces the look, its implicit `f2` must be < 1, which means its own `F2` ordering already differs from this reading.**

## 7. Composite tail (`%1226` → `Output[0]`)

`L1989` onward is **not a dither and not gamma**; it is a colour grade + luma curve:
```
x     = clamp(sceneRGB, 0, 1)
k     = (1 - x)
g     = k^10 * (0.0200, 0.0250, 0.0335)          ; L1989-L2002: k*k, ^4, ^8, * (1-x)
c1    = g - outRGB                                ; L2010
c1    = c1 * (<member15 = 0x100 _ProjectionParams, f32>) + outRGB   ; L2015-L2022
out  *= 1 + <member14 = 0x0f0 _Exposure>.w * (<_Exposure>.xyz - 1)  ; L2027-L2043
luma  = dot(out, (0.299, 0.587, 0.114))           ; L2048
out   = ... min(luma*luma, 1) driven saturation/curve  ; L2053-L2066
```
Then a completely separate tail (`L2190-L2299`) belongs to a *different* output path: `1/vs_TEXCOORD15.x` normalisation against `%47[%625,3]` / `%47[%625,2]`, an `ImageGather`, two `Select`-based alpha thresholds, and finally
```
%1507 = dot(%733.xy, (0.00784313772, 0.00392156886))   ; L2283
%1512 = %1509 + %1511                                   ; L2288  -> OpStore %1508[0]
```
where **`%1508` is `ptr<Output,f32>` (a scalar target)** while the vec4 colour target is `%1377` (`OpStore %1377[3] <- %15` at `L2291`). ⇒ `Output[0] = %1509 + %1511` is the **1/255-scaled alpha/coverage channel**, not the RGB result. **Fog never touches it.** Anyone implementing "the tail" from `%1512` would be implementing the wrong target.

## 8. Per-program consistency (this is where a single formula breaks)

`f13_consist.py` prints, per program, the ordered list of fog-slot loads. Counts:

| shader | programs | load counts | verdict |
|---|---|---|---|
| `Elrond/Object_HLOD` | 8 | p0-p3 = **29**, p4-p7 = **28** | arithmetic identical; the only difference is one extra whole-vec `_FogColorAndOpacity1` load (the `%467` duplicate). Two distinct signatures, `[[0,1,2,3],[4,5,6,7]]`. |
| `Elrond/Object` | 50 | **22 / 28 / 29 / 30 / 33 / 34** | **not uniform.** Six distinct signatures; e.g. p1/p3/p5... end with `ML.1 F1.v ML.0 F1.0 ML.2 F1.2` (a `_MainLightColor * _FogParams1` variant), p13/p15... (22 loads) have no `_FogDirAndPow` whole-vector reads at all, p24+ add a second `C1.v`. |
| others | — | see script output | not yet classified |

⇒ **Do not implement one fog function and assume it covers all passes.** At minimum there are (a) a full variant (dir fog + 3 layers), (b) a variant without direction fog, (c) a variant whose direction term is driven by `_FogParams1` instead of `_FogDirAndPow`. The full variant in §2 is the HLOD one; when porting, fingerprint the target program first with `f13_consist.py`.

Note a conflict with the previous round's §9: it stated HLOD `p2/p3` only touch `_FogColorAndOpacity1` once. My per-program count says p2/p3 carry the full 29-load set. One of the two measurements is wrong; the raw list (`f2_fogloads.py Elrond/Object_HLOD 2 0`) decides it in one command.

## 9. Not read out (and where it stopped)

1. **`%47[1]` (`0x40`, reflected name `_ZBufferParams`, type `vec3`) true identity.** Behaviour says camera position; the name table says otherwise. Stopped at: no other read of that slot exists in this stage, and the reflection table has no second candidate at 0x40.
2. **`%47[0][1][2]` (`0x18`)**, the value that drives the `a` curve. Member 0 is an unnamed `arr<vec4 x 4>`; nothing in the module names it, so `c`'s input is "some matrix element", not a named uniform. If C# never writes 0x18, `c` is whatever the previous pass left there.
3. **`%883.z`** is read at `L1642` but never written after the shuffle at `L1603` dropped `%886.z` ⇒ the `max()` slot feeding `f3` is **undefined behaviour**; in practice 0.
4. Level B (reflection texture-section parser) and Level C (Skybox_C02 / Cloud_Mid arithmetic) from the parent's list: **not started.** Time went into nailing the fog maths. Nothing is known about `_NormalTex` B/A, `_RMGITexture`, MultiLayer's 8 slots, Water's 6 slots, `_INVERSEACES`, cloud flow, or the sun disc beyond what the previous report already recorded.
5. `Elrond/Elrond_VolumetricFogRayMarching` `_SPHEREFOG`: not inspected this round.

## 10. What the shader implementation should do, in one block

```hlsl
float  d   = length(_WorldSpaceCameraPos - posWS);         // 3D distance
float  h   = posWS.y;                                     // absolute world height
float  c2  = (d  - F2.y) / (F2.x - F2.y);
float  c3  = (h  - F3.y) / (F3.x - F3.y);
float  f2  = saturate(max(0,  pow(saturate(c2), F2.z)) + 1 - C2.w);
float  f3  = saturate(max(0,  pow(saturate(c3), F3.z)) + 1 - C3.w);   // 1-d/F3.w term is discarded by the original
float3 A   = lerp(C2.rgb, scene, f2);
float  t   = max(saturate(1 - d / ML.w),
                 pow(saturate((h - ML.y) / (ML.x - ML.y)), ML.z));
float  tt  = min(1 - saturate(1 - d / F1.y) + saturate(t + 1 - D.w), 1);
float3 B   = lerp(C3.rgb, A, tt);
float3 fog = (D.w > 0) ? lerp(D.xyz, B, tt) : B;
float  c   = saturate((-m0_1_z - C1.y) / (C1.x - C1.y));   // m0_1_z = cbuffer offset 0x18
float  a   = 1 + C1.z * (c * c * (3 - 2 * c) - 1);
return lerp(scene, fog, a);
```
Guard: `F2.x != F2.y`, `F3.x != F3.y`, `C1.x != C1.y`, `ML.x != ML.y`, `ML.w != 0`, `F1.x != 0`, `F1.y != 0` — the original divides by all of them without protection.
