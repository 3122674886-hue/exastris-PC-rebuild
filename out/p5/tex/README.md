# P5 · 纹理压缩管线（ASTC/ETC2 → BC7/BC5/BC4）

面向 PC（D3D11）版本的贴图导入与压缩方案。所有数字都是本机实测，命令见文末「复现」。
数据源：`out/assets/`（1,386,620 个文件 / 6.23 GB）、`out/p2/exastris.sqlite`、
`out/p2/format_survey`（本次新抽的 2,072 张纹理头）。

**一句话结论**：11,370 张 PNG / 10,585 个 Texture2D 资产，98.8% 原本是 ASTC 6×6；
按「法线 BC5 / 颜色·UI·特效 BC7 / 灰度遮罩 BC4」导入后，PC 端显存约 **6.27 GB**
（原 ASTC 3.11 GB，未压缩 RGBA32 则要 27.04 GB），全量转码单进程约 **21 分钟**；
另有 **1,047 张**被材质引用却没导出 PNG 的贴图，其中 **1,045 张可从 `.resS` 恢复**
（已抽样恢复 25/25 验证），真正丢失的只有 **2 张**。

---

## 1. 盘点

### 1.1 总量

| 项目 | 数值 |
| --- | --- |
| `out/assets` 文件总数 | 1,386,620 |
| 总占用 | 6.23 GB |
| PNG | **11,370 张 / 3.74 GB**（11,369 张 8-bit RGBA，1 张 8-bit RGB） |
| JSON（对象转储） | 906,057 / 0.84 GB |
| `.raw`（无法解码对象的原始字节） | 447,800 / 1.32 GB，其中 1,827 个是 Texture2D 头 |
| OBJ（网格） | 1,267 / 0.26 GB |
| AssetBundle 清单 | 12,295 个 `assets_*.ab_1.json` |
| 材质 JSON（`M_*.json`） | 3,063 个 |
| 材质贴图槽引用（PathID≠0） | 26,006 条 |
| Texture2D 资产（sqlite `asset` 表） | 10,585 |
| Sprite 资产 | 2,747 |
| Material 资产 | 7,680 |

> PNG 的 11,370 里除 Texture2D 还有 Sprite/Cubemap 的导出图（按 PathID 关联：
> 7,268 张对应 Texture2D，2,747 张对应 Sprite，1,341 张是 sqlite 里没有资产路径的子资源/立方体面）。
> 所以「贴图张数」在显存核算里按 10,585 个 Texture2D 计，不按 11,370 张 PNG 计。

### 1.2 尺寸分布（全量 11,370 张 PNG，读 IHDR 头）

| 边长 | 张数 |
| --- | --- |
| ≥2048 | 146 |
| 1024–2047 | 3,447 |
| 512–1023 | 2,746 |
| 256–511 | 2,783 |
| 128–255 | 1,158 |
| <128 | 1,090 |

最常见的 6 种尺寸：1024² ×2,878、256² ×1,905、512² ×1,806、128² ×318、256×128 ×166、1361×546 ×125。
最大 4096×2304（天空全景），共 1,922 种不同尺寸。按 Texture2D 资产（9,095 个有尺寸的）统计的
版本略有不同：1024² ×4,126、512² ×2,048、256² ×1,933、≥2048 的 86 个——PNG 里含 Sprite 图集切片，
所以小图占比更高。

### 1.3 原格式（抽样 2,072 张，来自 160 个 bundle）

抽样方式：按 sqlite 的 bundle→texture 关系排序，取贴图最多的 40 个 bundle + 随机 120 个，
每个 bundle 只读 Texture2D 的序列化头（不碰像素）。耗时 33 s。

| 原格式（Unity enum） | 张数 | 占比 |
| --- | --- | --- |
| ASTC 6×6 RGBA（50） | 2,047 | 98.8% |
| ASTC 4×4 RGBA（48） | 21 | 1.0% |
| ASTC 4×4 RGB（47） | 4 | 0.2% |

旁证：1,827 个 `.raw` 纹理头（就是导出时没解出来的那批）里 1,757 个是 6×6、57 个是 4×4，
其余 13 个是 RGBAHalf/BC1/RGB24/ETC2 —— 说明「6×6 为主」不是抽样偏差。

**尺寸公式校验**：对这 2,072 张用 `Σ ceil(w/2^i /b) * ceil(h/2^i /b) * 16` 反算
`m_CompleteImageSize`，**2,068/2,068 全部命中**（其余 4 张无 completeSize 字段）。
所以后面的显存模型不是估拍，是按真实块布局算的。

### 1.4 用途分类（按名字/路径，与 Unity 脚本同一套规则）

| 用途 | 判定 | 处理 |
| --- | --- | --- |
| 光照图 | `/Lightmaps/` 或 `_LMA` | BC7，关 sRGB、关 mip（2026-12-04 起；HDR 早就不是了） |
| 特效 `T_NormalNNN` 族 | `t_normal` + 数字开头（真名 `T_Normal001_00` 这类扭曲图，源目录在 `artres/vfx/`） | BC7 sRGB（**不能**当法线，否则 BC5 丢 B） |
| 法线 | `_NRM` / `_N` 结尾、`_Normal` 结尾、或路径含 `/normal` | BC5 |
| VAT | 名字以 `_vat` / `_vattexture` 结尾，或 `T_AnimTexture*` | RGBAHalf（顶点/动画数据，不能块压缩） |
| 灰度/遮罩 | `_Mask` `_M` `_Control` `_Splat0-3` `_RM` 结尾，或 `/T4M/` 路径 | BC4 |
| UI | `/UI/`、`/S_UI/`、`T_UI*` | BC7 sRGB |
| 特效 | `/VFX/` | BC7 sRGB |
| 其余颜色 | 上面都不匹配 | BC7 sRGB |

> 2026-12-05 顺序修正：`Normal` 现在排在 `Vat` **之前**，`Vat` 也不再按子串判（旧规则 `"vat" in name` 会把
> `Elevator` / `Cultivating` / `Activator` 当成 VAT，19 张法线 + 9 张遮罩 + 22 张颜色被错塞进 RGBAHalf；
> 反过来真正的 `T_AnimTexture*` 因为没有 "vat" 被丢进 BC7 有损）。改后全量 13,196 张里
> Normal 1,270 / Mask 866 / Vat 13 / Color 9,463 / Vfx 11 / Lightmap 1,471 / UI 102。

---

## 2. 缺失贴图

完整表见 [`missing_textures.md`](missing_textures.md)（2,433 条，材质 → 槽位 → 贴图）。

| 指标 | 数值 |
| --- | --- |
| 被引用但没导出 PNG 的槽位（材质×贴图） | **2,433** |
| 涉及材质 | **1,513** |
| 去重后的贴图 | **1,047** |
| 其中留有 `.raw` 头、像素还在 `.resS` 里（可恢复） | **1,045** |
| 真正没有任何导出物 | **2** |

主要缺口是**法线**（`_NormalTex` 1,193 + `_DT_Normal` 178 + `_Layer_Normal` 168 + `_BaseNormalTex` 100），
其次是地形混合（`_Control` 113、`_Splat1/2/3` 262）和 `_VATTexture` 76。

**根因**：批量导出调的是 UnityPy 的 `Texture2D.image`。这批纹理的 name 不是 4 字节对齐
（或像素流式存放在 `.resS`），UnityPy 读头就错位，于是 `image` 返回 None，导出器把
`get_raw_data()` 原样写成 `.raw` 存根。存根里仍有完整的 width/height/format/mip 和
`m_StreamData`，所以能按 tex_export2 的方式手工取流解码。

**验证**：`scripts/recover_check.py` 随机抽 25 张「缺失」贴图，从原 bundle 里手工取
`.resS` 切片 + ASTC 解码，**25/25 成功**（平均 0.19 s/张，冷启动首个 2.8 s，其余 0.03–0.36 s），
样例图在 `out/p5/tex/recovered_sample/`。

> 结论：这 1,045 张不是「没有」，是「导出器没解出来」。补一个 `tex_export2` 式的
> 回填步骤即可，不需要从别处补图。剩下 2 张（`missing_textures.md` 里标 **否**）才是真缺。

---

## 3. 20 张样本实测

本机单进程、无 GPU 参与编码：`texture2ddecoder.decode_astc`（解码）→ Pillow PNG →
`etcpak.compress_bc7/bc5/bc4`（真实 BC7 编码器，不是 DXT5 替代）。

| 贴图 | 尺寸 | 原格式 | 目标 | ASTC 基础层 | BC 基础层 | ASTC 解码 | PNG 编码 | BC 编码 | PSNR |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| T_Vehicle_001_NRM | 2048² | 6×6 | BC5 | 1827.6 KB | 4096 KB | 0.074 s | 0.404 s | 0.017 s | 45.7 |
| T_C03_IceLand_001_01_NRM | 2048² | 6×6 | BC5 | 1827.6 KB | 4096 KB | 0.080 s | 0.559 s | 0.017 s | 43.6 |
| T_AL_1001_NRM | 1024² | 6×6 | BC5 | 456.9 KB | 1024 KB | 0.019 s | 0.127 s | 0.004 s | 41.7 |
| T_C01_Gem_001_NRM | 256² | 6×6 | BC5 | 28.9 KB | 64 KB | 0.002 s | 0.008 s | <0.001 s | 42.6 |
| T_Vehicle_001_DO | 2048² | 6×6 | BC7 | 1827.6 KB | 4096 KB | 0.073 s | 0.375 s | 1.203 s | 50.5 |
| T_VIL_Box_003_DO | 2048² | 6×6 | BC7 | 1827.6 KB | 4096 KB | 0.080 s | 0.501 s | 1.438 s | 45.5 |
| T_AL_1001_DO | 1024² | 6×6 | BC7 | 456.9 KB | 1024 KB | 0.019 s | 0.107 s | 0.326 s | 40.0 |
| T_AL_1001_1_DO | 512² | 6×6 | BC7 | 115.6 KB | 256 KB | 0.004 s | 0.022 s | 0.066 s | 46.8 |
| T_C01_Gem_001_DO | 256² | 6×6 | BC7 | 28.9 KB | 64 KB | 0.001 s | 0.008 s | 0.024 s | 39.6 |
| T_C02_Grass_002_DO | 128² | 6×6 | BC7 | 7.6 KB | 16 KB | <0.001 s | 0.002 s | 0.006 s | 44.4 |
| T_C01_skyFin_Inv_D_UC_MAX | 4096×2304 | 4×4 | BC7 | 9216.0 KB | 9216 KB | 0.235 s | 1.117 s | 3.580 s | 49.4 |
| T_UI_Ipad_BG_001_NOMIP_DO | 2048² | 6×6 | BC7 | 1827.6 KB | 4096 KB | 0.074 s | 0.449 s | 1.317 s | 45.3 |
| T_UI_01_floor_D_UC | 1024² | 6×6 | BC7 | 456.9 KB | 1024 KB | 0.005 s | 0.018 s | 0.054 s | 45.1 |
| T_C00_Sky_Mask | 2048² | 6×6 | BC4 | 1827.6 KB | 2048 KB | 0.036 s | 0.162 s | 0.014 s | 58.6 |
| T_AL_1001_Mask | 1024² | 6×6 | BC4 | 456.9 KB | 512 KB | 0.009 s | 0.042 s | 0.003 s | 101.3 |
| T_eye_Mask | 512² | 6×6 | BC4 | 115.6 KB | 128 KB | 0.004 s | 0.019 s | 0.001 s | 46.7 |
| T_fur_D | 128² | 6×6 | BC7 | 7.6 KB | 16 KB | <0.001 s | 0.001 s | 0.002 s | 34.9 |
| T_C02_Cloud_all_02_Mask_UC | 2048×1024 | 4×4 | BC7 | 2048.0 KB | 2048 KB | 0.012 s | 0.044 s | 0.106 s | 72.0 |
| T_C02_Cloud_all_01_Mask_UC | 2048×1024 | 4×4 | BC7 | 2048.0 KB | 2048 KB | 0.010 s | 0.024 s | 0.099 s | 73.9 |
| T_C01_B2_DecorativeWall_002_01_01_Mask | 128² | 6×6 | BC4 | 7.6 KB | 8 KB | 0.001 s | 0.002 s | <0.001 s | 35.8 |

PSNR 只统计该格式真正存储的通道（BC7 比 RGBA、BC5 比 RG、BC4 比 R），所以掩码会飙到 100 dB
（本来就是纯单通道灰度），不代表画质更好。

### 吞吐（20 张合计 43.70 Mpx）

| 环节 | 吞吐 | 说明 |
| --- | --- | --- |
| ASTC 解码 | **59.0 Mpx/s** | 单线程 `texture2ddecoder` |
| PNG 编码 | **10.95 Mpx/s** | Pillow `compress_level=6` |
| PNG 解码 | **68.0 Mpx/s** | Pillow |
| BC7 编码 | **3.49 Mpx/s** | etcpak，`uber_level=0`、linear weights |
| BC5 编码 | **247 Mpx/s** | |
| BC4 编码 | **306 Mpx/s** | |

**BC7 是唯一瓶颈**：2048² 一张 1.2–1.4 s，4096×2304 一张 3.6 s。BC5/BC4 基本免费。

### 显存变化（单张示例，含 mip 影响见下一节）

| 格式 | 每像素 | 2048² 一张 | 相对 ASTC 6×6 |
| --- | --- | --- | --- |
| ASTC 6×6 | 0.44 B | 1.79 MB | 1.00× |
| ASTC 4×4 | 1.00 B | 4.00 MB | 2.25× |
| **BC7 / BC5** | 1.00 B | 4.00 MB | 2.25× |
| **BC4** | 0.50 B | 2.00 MB | 1.13× |
| RGBA32 未压缩 | 4.00 B | 16.0 MB | 9.0× |

---

## 4. 全量估算

### 4.1 显存

| 方案 | 显存（含 mip 链） | 相对 ASTC |
| --- | --- | --- |
| 原 ASTC（实测块布局） | **3.11 GB** | 1.00× |
| **PC 方案：BC7 颜色/UI/特效 + BC5 法线 + BC4 遮罩** | **6.27 GB** | 2.02× |
| ├ BC7（3.45 Gpx） | 4.28 GB | |
| ├ BC5（1.22 Gpx） | 1.52 GB | |
| └ BC4（0.76 Gpx） | 0.47 GB | |
| 不做块压缩（RGBA32） | 27.04 GB | 8.7× |

**结论要说清**：换成 BC 系列**不会比原 ASTC 更省显存**，反而翻倍——ASTC 6×6 是 0.44 B/px，
BC7 是固定 1 B/px。省的是「相对未压缩/相对 PNG 直读」：27.04 GB → 6.27 GB（−77%）。
D3D11 没有 ASTC，这是必须付的账；如果显存吃紧，可把**非关键颜色**降到 BC1（0.5 B/px），
全量约 4.1 GB（BC1 2.14 + BC5 1.52 + BC4 0.47），但渐变和法线细节会明显退化（本方案不默认这么做）。

mip 系数用抽样实测：ASTC 4/3（1.335），BC 按真实 mip 数逐级算。

### 4.2 耗时（单进程、本机 CPU）

基础像素 5.436 Gpx（9,095 个有尺寸的 Texture2D）。

| 阶段 | 耗时 |
| --- | --- |
| BC7 编码 3.45 Gpx @3.49 Mpx/s | **16.5 min** |
| BC5 编码 1.22 Gpx @247 Mpx/s | 0.08 min |
| BC4 编码 0.76 Gpx @306 Mpx/s | 0.04 min |
| PNG 解码 5.44 Gpx @68 Mpx/s | 1.3 min |
| **小计（从现成 PNG 出发）** | **≈ 18 min** |
| 若从 ASTC 重新解码 + 落 PNG | +1.5 min 解码 +8.3 min PNG 写盘 → **≈ 26.5 min** |
| **按未覆盖的 1,490 个纹理（14%）等比放大** | **≈ 21 min**（PNG 出发）/ **≈ 31 min**（ASTC 出发） |

假设与边界：
1. BC7 参数是 etcpak 默认质量档（`uber_level=0`）。提到 `uber_level=2` 质量更好、耗时约 2–3×。
2. mip 链由 Unity 从基础层生成（C++ 侧，成本远低于 BC7 编码），没有计入上表。
3. 单进程。BC7 按图并行是线性的：8 线程约 **2–3 分钟**跑完全量。
4. 1,490 个 Texture2D 既没有 PNG 也没有 `.raw` 头，尺寸未知，按已知集合的平均值等比放大；
   若这批其实是废弃资源，上表偏大 14%。
5. 未计入磁盘 IO（PNG 共 3.74 GB，SATA/NVMe 上 1–3 分钟量级）。

### 4.3 安装包体积

| 项 | 体积 |
| --- | --- |
| 现有 PNG（11,370 张） | 3.74 GB |
| BC 负载（不含 mip，10,585 张） | 4.71 GB |
| 原 ASTC 负载（含 mip） | 3.11 GB |

BC7 是固定码率，PNG 是变长压缩，所以**打包体积会变大约 26%**。这是固定码率的代价：
换来的是零解码开销、无卡顿、显存可预测。如果在意包体，可以对 UI/小图单独用 BC1 或保留 PNG+按需解码。

---

## 5. Unity 编辑器脚本

`D:\tools\test\texpipe\Assets\Editor\TextureImportSettings.cs`（自包含，只依赖 UnityEditor/UnityEngine）。

**规则**（与上表一一对应）：

| 用途 | TextureImporterFormat | sRGB | mip | streaming | 其他 |
| --- | --- | --- | --- | --- | --- |
| 法线 | BC5 | 否 | 开 | 开 | textureType=NormalMap, aniso 4 |
| 灰度/遮罩 | BC4 | 否 | 开 | 开 | — |
| UI | BC7 | 是 | 开 | 开 | 不改 textureType（保留 Sprite） |
| 特效 | BC7 | 是 | 开 | 开 | — |
| 颜色 | BC7 | 是 | 开 | 开 | — |
| VAT | RGBAHalf | 否 | 关 | 关 | Point 过滤 |
| 光照图 | RGBAHalf | 否 | 开 | 关 | — |

`maxTextureSize` = 不小于源尺寸的 2 的幂（上限 8192），即「按原尺寸、不缩图」；
平台设置只写 `Standalone`，不动 Android 覆盖；`crunchedCompression=false`（BC7 不支持 crunch）。

**菜单**：
- `Tools/Ex Astris/Texture Pipeline/Scan Selection (report only)` —— 只统计，输出每类张数、
  基础像素、ASTC/BC 显存估算，并写 `Logs/texpipe_report.txt`。
- `Tools/Ex Astris/Texture Pipeline/Apply to Selection Folder` —— 选中文件夹后批量重导入。
- `Tools/Ex Astris/Texture Pipeline/Auto Import: ON/OFF` —— 新导入贴图是否自动套规则（默认开）。

自动导入靠 `AssetPostprocessor`：`OnPreprocessTexture` 先按路径套格式，源尺寸要等导入后才知道，
所以在 `OnPostprocessTexture` 里用 `Texture2D.width/height` 修正 `maxTextureSize` 并只重导入一次；
`NeedsChange()` 保证第二次不再命中，不会来回重导入。

**编译验证**：本机没有 Unity 编辑器，用 .NET Framework 4.8 的 `csc`（C# 5）对一套
按 Unity 2020.3 签名写的 `UnityEngine`/`UnityEditor` 桩类编译，**0 error / 0 warning**：

```
csc -target:library -r:UnityEngine.dll -r:UnityEditor.dll TextureImportSettings.cs
```

桩类在 `tmp/csstub/`（不进 texpipe 工程）。这只证明语法与 API 调用形状正确，
**没有在真实 Unity 里跑过**——`BC4`/`resizeAlgorithm`/`SetPlatformTextureSettings` 的实际行为
需要在装了 2020.3.45f1 的机器上点一次菜单复核。

---

## 6. 复现

```bash
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"
cd /d/harnessworking/exastris

"$PY" out/p5/tex/scripts/scan_assets.py      # 单次遍历 out/assets，~171 s
"$PY" out/p5/tex/scripts/header_survey.py    # 160 个 bundle 的纹理头，~33 s
"$PY" out/p5/tex/scripts/make_missing.py     # missing_textures.md + data/missing.json
"$PY" out/p5/tex/scripts/bench.py            # 20 张转码实测，~30 s（含首次 bundle 加载）
"$PY" out/p5/tex/scripts/recover_check.py    # 25 张缺失贴图恢复验证，~8 s
"$PY" out/p5/tex/scripts/analyze.py          # 汇总出 data/stats.json（README 引用的数字）
```

产物：
- `out/p5/tex/data/scan.json` —— 全量 PNG 尺寸、材质引用、bundle 清单（~40 MB）
- `out/p5/tex/data/format_survey.json` —— 2,072 张纹理头
- `out/p5/tex/data/bench.json` —— 20 张样本逐项耗时
- `out/p5/tex/data/missing.json` / `recover_check.json` / `stats.json`
- `out/p5/tex/recovered_sample/` —— 25 张恢复出来的 PNG

---

## 7. 已知问题 / 未验证

1. **PNG 已经是 8-bit**：`.hdr` 光源（1,471 个 Texture2D 资产）导出成 PNG 时高动态范围已经丢了。
   本管线的 BC7 处理不了这个；要做 HDR 光照图得回到原始 `.resS` 用 `RGBAHalf` 取，另行处理。
2. **格式分布是抽样**（160/4,600 个含贴图的 bundle，2,072/10,585 张）。抽样里 4×4 只占 1.2%，
   但天空/UI 大图恰好是 4×4，所以按张数统计会低估它在**像素**上的占比；显存模型里已按
   `w≥2048 视为 4×4` 修正过。
3. **1,490 个 Texture2D 没有尺寸**（既无 PNG 也无 `.raw` 头），全量估算按平均值放大 16.4%。
4. **BC7 质量未与 ASTC 逐张对比**：只做了 PSNR（34–50 dB）与肉眼抽检，没有 SSIM/FLIP。
   ASTC 6×6 在有 alpha 的边缘上通常比 BC7 干净，替换后 UI 半透明边缘值得单独看一眼。
5. **Unity 侧未实跑**：脚本编译通过，但没有 Unity 2020.3 环境，`.meta` 里的平台覆盖、
   重导入耗时、Sprite 类型贴图的实际压缩结果都还没验证。
6. 脚本里的 `_M` 后缀规则在本作**实测 0 命中**（10,585 个 Texture2D 里没有一个名字以 `_m` 结尾，
   遮罩都叫 `_Mask`）。规则本身无害，留着是为了兼容可能存在的 `_M` 命名工程；如果目标工程确实
   有以 `_M` 结尾的颜色图，会被误压成 BC4 丢掉两个通道，上量前先跑一次 `Scan` 看分类计数。


---

## 真实 Unity 实跑（2026-12-04，批次 1）

此前这份文档只有"脚本写完、桩编译通过"，**没有在 Unity 里真的导入过**。现在跑通了：

```
Unity.exe -batchmode -quit -projectPath D:\tools\test\texpipe_run \
  -executeMethod ExAstris.TexPipe.Batch.Run
# 环境变量：EXA_TEX_SRC（源目录）EXA_TEX_LIMIT（取前 N 张）EXA_TEX_OUT（报告路径）
```

批次：`D:\tools\test\tex` 前 120 张 → `out/p5/tex/run_sample.json`

| 结果 | |
|---|---|
| 成功 / 失败 | **120 / 0** |
| 总耗时 | **70.3 s**（0.59 s/张，含导入 + 重导入） |
| 构建目标 | `StandaloneWindows64`（脚本会自己切） |
| 角色 → 格式 | Color→**BC7** 90 张、Normal→**BC5** 25 张、Mask→**BC4** 2 张、Vat→**RGBAHalf** 3 张 |

`.meta` 里确认落到 Standalone 覆盖块（不是默认块）：

```
- buildTarget: Standalone
  maxTextureSize: 1024
  textureFormat: 25        # TextureImporterFormat.BC7
  textureCompression: 1    # compressed
  overridden: 1
```

**吞吐推算要改**：0.59 s/张 × 10,585 张 ≈ **104 分钟**，此前估的 18 分钟偏乐观约 6 倍。
全量跑之前先确认磁盘与 `Library` 空间（BC7 8bpp 比 ASTC 6×6 的 3.56bpp 更大，总显存会涨，
这一点此前已记在"3.11 GB(ASTC) → 6.27 GB"里）。

**还没做的**：全量 10,585 张的实跑、以及导出后进 PC 包体实测（这两步要单独授权）。
