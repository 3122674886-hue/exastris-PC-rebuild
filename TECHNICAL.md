# 来自星尘（Ex Astris）数据搬迁与 PC 端复现 —— 技术记录

> 目标：把 MuMu 模拟器里《来自星尘》的安装包与全部热更新数据**完整搬出**，在 PC 上实现**可浏览、可查看**的本地复现，并如实说明"原生可玩移植"为什么做不到。
>
> 本文所有结论都对应 `work/` 下可重跑的脚本，不依赖任何已删除的中间产物。

---

## 0. 一句话结论

| 项 | 结论 |
|---|---|
| 数据完整性 | APK ⊕ 热更新 = **19,500 个 AssetBundle，零缺失**；`files_list.json` 里 31,289 条清单项，下载态 12,303 条 md5 全部正确（bad=0），其余 18,986 条逐条命中 APK 内同名文件 |
| 资产可解性 | 全部 bundle 可解，产出 **1,389,707 个资源文件 / 8.95 GB**（贴图 11,370、模型 1,267、骨骼动画与类型树 JSON 906,059、原始字节 447,800、音频 11,068、视频 29、文本 819、字体 16） |
| 原生 PC 可玩 | **不可行**（IL2CPP arm64 AOT，无 x86_64 库、无 Managed DLL；官方明确"暂无 PC 版本"） |
| 实际交付 | 全量解包资产 + 本地 PC 浏览器（模型可转、贴图可看、音频视频可播、脚本对象保留原始字节） |

---

## 1. 环境与取数

- MuMu 模拟器 6.8.18，安装于 `D:\MuMuPlayer`，实例 `vms/MuMuPlayer-15.0-0`（Android 15, x86_64 + arm64 翻译层）。
- 实例磁盘 `data.vdi` 8.7 GB，ext4，7-Zip 无法直读 → 必须开机走 adb。
- 启动：`D:\MuMuPlayer\nx_main\MuMuManager.exe control -v 0 launch`；adb：`D:\MuMuPlayer\nx_main\adb.exe`，`adb connect 127.0.0.1:16384`（VBox NAT 转发）。
- **无 root**（`su` 不存在，`/data/data` 不可读）→ 只能取 `/sdcard/Android/data/<pkg>/` 与 APK 本体。

两路取数（均可复现）：

```bash
# 1) 安装包
adb shell pm path com.hypergryph.exastris     # -> /data/app/.../base.apk
adb pull /data/app/.../base.apk raw/base.apk  # 1,337,814,582 B
# sha256 7e1d2cd4bfc3467bdfb1d5fc5cd165336eaee7f6564265363cec279b0eb7cbb0

# 2) 热更新全量（4.9 GB / 12,335 文件）
adb exec-out 'cd /sdcard/Android/data/com.hypergryph.exastris/files && tar cf - files' > raw/files.tar
```

> 注意：adb.exe 是 Windows 程序，设备侧路径不要经过 MSYS 路径转换（`MSYS_NO_PATHCONV=1`）。

---

## 2. 完整性校验

`files_list.json`（热更新清单，`versionId = 20241223213635oDdvGf`，platform `Android`）：

- 14 个 `zipDatas`（整包补丁），31,289 条 `fileDatas`（单文件，含 md5 / size / 下载路径）。
- 校验脚本 `work/verify.py`、`work/verify2.py`：
  - 已下载态 12,303 条 → **md5 全对，bad = 0**；
  - 其余 18,986 条在 `files/` 里不存在 → 逐条在 APK 内 `assets/<同名>` 找到，**不在任何来源的 = 0**。

结论：**APK + 热更新 = 完整内容**，不存在缺件。这也是后面敢说"全量搬出来"的依据。

---

## 3. 游戏技术画像

| 项 | 值 |
|---|---|
| 包名 | `com.hypergryph.exastris` |
| 版本 | versionName 1.3.0 / versionCode 4，minSdk 24，targetSdk 30 |
| ABI | `primaryCpuAbi = arm64-v8a`，**只有 arm64-v8a** 的 19 个 .so |
| 引擎 | Unity **2020.3.45f1**，**IL2CPP** |
| 关键库 | `libil2cpp.so` 113.9 MB、`libunity.so` 25.1 MB、`libmain.so` 10 KB |
| Managed DLL | **一个都没有**（IL2CPP 构建的典型特征） |
| 音频中间件 | Wwise（`libAkSoundEngine.so`，`GeneratedSoundBanks` 876 MB） |
| 风控/统计 | `libCrashSight.so`、`libtprt.so`、`libmsaoaidsec.so` 等 |
| 数据组织 | 55 个游戏程序集（`Assembly-CSharp`、`GameBase`、`Everlasting.Core`、腾讯 `IFix` 热修复、`Hypergryph.DownloadSDK` …） |

> `ScriptingAssemblies.json` 列出 154 个程序集，全部以 IL2CPP 形式编译进 `libil2cpp.so`。

---

## 4. AssetBundle 容器：UnityFS v8，未加密

所有 bundle 头都是：

```
55 6e 69 74 79 46 53 00     "UnityFS\0"
00 00 00 08                 version = 8
"5.x.x"                     player version
"2020.3.45f1"               engine version
<size int64 BE>
<compressedBlocksInfoSize u32>
<uncompressedBlocksInfoSize u32>
<flags u32>
```

实测 `flags = 0x243`：`0x40` (BlocksAndDirectoryInfoCombined) + `0x200` (padding) + 压缩算法字段 3（LZ4HC）。
**blocksInfo 用标准 LZ4 正常解压**，解开后是 block 表 + 目录节点：

```
block: uncompressedSize, compressedSize, flags = 5   ← 关键
node : offset, size, flags, name = "CAB-<hash>"
```

block 数据紧跟在 blocksInfo 之后（16 字节对齐处），长度正好到文件尾。

### ★ 关键发现：block flags = 5 的 LZ4 变体

标准 LZ4 block 的 token 是 `(literal_len << 4) | (match_len - 4)`。
这个游戏用的是**半字节互换**版本：

- **literal 长度在低半字节**：`tok & 0x0F`
- **match 长度在高半字节**：`(tok >> 4) & 0x0F`，再 `+4`，到 15 继续按 255 延伸
- offset 仍是 2 字节小端

验证方式：解出的字节数**恰好等于** block 的 `uncompressedSize`，且解出的 SerializedFile 里能读到真实资产路径（`Assets/ArtRes/Env/C02/...`、`Assembly-CSharp.dll`、`HG.Elrond.LevelStreaming`）。

抽样：热更新 28/28、APK 内 12/12，**全部 bundle 的 block flags 都是 5**，无一例外。
（标准 LZ4 / LZMA / zlib / raw-deflate / bz2 / brotli 全文件暴力尝试均失败；payload 熵 7.56 bit/byte 但含可读 ASCII → 不是加密，是压缩变体。）

实现见 `work/exa_ab.py`：

```python
def lz4_swap_decompress(buf, usize):  # token 高/低半字节对调
    ...
# 接管 UnityPy：
def install():
    from UnityPy.files.BundleFile import BundleFile
    orig = BundleFile.decompress_data
    def patched(self, *a, **kw):
        if (int(self.flags) & 0x3F) == 5:   # 走自写解码
            ...
    BundleFile.decompress_data = patched
```

### SerializedFile v22 头部（大端）

```
[0:4]   metadataSize u32      [4:8]  fileSize u32
[8:12]  version u32 = 22      [12:16] dataOffset u32
[16]    endian                [17:20] reserved
```

若前三个 u32 全为 0，则改用 64 位字段：`u64 metadataSize@20`、`u64 fileSize@28`、`u64 dataOffset@36`。

用 APK 内的明文文件反推确认（`assets/bin/Data/globalgamemanagers` 350,716 B、`level0` 5,232 B：meta=741 / file=5232 / dataOffset=4096），与 bundle 内解出的头部完全同构。

---

## 5. 为什么 MonoBehaviour 只能存原始字节

UnityPy 读取对象依赖 **TypeTree**（类型树）。这个构建**所有 bundle 都没有 TypeTree**（`tree: NO`），IL2CPP 发布时的标准做法。

结果：
- 纯 C++ 侧的类（`Mesh`、`Texture2D`、`Material`、`Sprite`、`Font`、`TextAsset`、`AnimationClip` 的曲线数据 …）UnityPy 内置了结构定义，能读；
- `MonoBehaviour`、`ParticleSystem`、`ParticleSystemRenderer`、`CanvasRenderer` 这类**字段布局由游戏程序集决定**的对象，没有类型树就无从得知字段边界。

补类型树的正规办法是 **Il2CppDumper 系列**：用 `libil2cpp.so` + `global-metadata.dat` 生成 dummy DLL，再喂给 UnityPy 的 `TypeTreeGenerator`。

**这条路在这个游戏上被堵住了**：`global-metadata.dat` 被加密。

```
真实文件头：94 43 72 12 18 4b 9e ec ...
标准 magic：AF 1B B1 FA（0xFAB11BAF）
→ magic = 0x12724394 ≠ 0xFAB11BAF
```

进一步分析（`work/meta_fix.py`、`work/meta_pages*.py`）：

- 从 offset 8 起整片 `^0x66`，可以得到**完全自洽的 v24 元数据头**（(offset,size) 交替，且每段 `next = offset + size` 严丝合缝）；
- 但**正文是混合的**：有的 4 KB 页是明文（`13 00 00 00 b9 4f 01 00`），有的是 `^0x66` 密文，从 4 MB 开始呈"每 64 KB 有 4 个连续页（16 KB）密文"的周期；
- 按页解密后喂给 `TypeTreeGeneratorAPI`，仍在 `Fatal Exception initializing LibCpp2IL!` 处失败——而隔离实验证明**失败点在 ELF 解析阶段**（用 4 字节垃圾当 metadata 也是同样的错、同样 0.1 s 内失败）。

放弃静态解密的理由：失败点在 ELF 而非 metadata；静态文件是明文/密文混合、规则不明；无 root 无法内存 dump；而**除 MonoBehaviour 之外的内容已经全部可读**。

后续若要补：MuMu 设置里开 root → dump 进程内存里已解密的 metadata；或用 Ghidra 分析 arm64 ELF 找解密例程（REA 的 Ghidra 通道在 Windows **只接受 PE**，不吃 ELF，所以这一段是用独立 Ghidra 12.1.4 + JDK 25 做的排查，未走 REA）。

> 影响面：`MonoBehaviour` 里装的是数值表、任务/道具配置、UI 逻辑引用。这些对象的**原始序列化字节已全量落盘**（`.raw`），字段名暂时不可读，但数据一个字节没丢。

---

## 6. 导出管线

`work/export.py`（单文件、可断点续跑）：

- 输入：热更新 `raw/files/Download/ab/**`（12,274 个）+ APK 内 `assets/ab/**`（7,226 个）= **19,500**；
- 完成情况：**19,499 个成功 + 1 个 skip（看门狗判定卡死）= 19,500**，`work/status.py` 实时核对；
- 输出：`out/assets/<hot|apk>/<bundle 相对路径>/<bundle 名>/<对象名>_<pathId>.<ext>`；
- 按类型分派：`Texture2D/Sprite/Cubemap → PNG`、`Mesh → OBJ`、`TextAsset → txt`、`Font → ttf`、`AudioClip → wav`、其余 `read_typetree() → json`；
- **失败即落原始字节**（`<name>_<pid>.raw`），保证"搬出来"不丢数据；
- 每个 bundle 结束时写 `.done` 标记，重跑自动跳过。

工程细节（都是踩过的坑）：

| 问题 | 处理 |
|---|---|
| 沙箱禁止命名管道，`multiprocessing.Pool` 直接 `WinError 5` | 改**进程级分片** `--shard k --shards n` |
| 长进程内存膨胀，一度把整机虚拟内存吃满崩溃 | 每 20 个 bundle 强制 `gc.collect()`；`--budget` 控制单进程处理量 |
| 无类型树的类去解析会读到垃圾长度字段，单包 7 秒且吃几 GB | 对 `MonoBehaviour / ParticleSystem / ParticleSystemRenderer / CanvasRenderer / AnimationClip / AnimatorController` **直接落原始字节**，速度回到 ~0.2 秒/包 |
| 个别包把进程卡死 | 60–90 秒看门狗：超时写 `.skip` 并 `os._exit(7)`，不阻塞队列 |

统计脚本 `work/stats.py`、目录索引 `work/catalog.py`、抽样质检 `work/qa_sample.py`。

### 资产目录

`assets/ab/ab.json` 不是标准 JSON，是 Json.NET `TypeNameHandling` 对象图（`$id/$type/$rlength/$rcontent/$k/$v`，还有裸 token `"comparer": $iref:3`）。修复后得到 `out/catalog.json`：

- `assetPathArray` — 19,493 个 bundle 路径
- `assetPathInAbPathDict` — 28,369 条「资产路径 → bundle 索引」
- `abDependenciesDict` — 14,414 条「bundle → 依赖列表」

---

## 7. 音频：Wwise → Ogg

- APK 内 `assets/Audio/GeneratedSoundBanks/` 共 **11,490 个文件 / 876 MB**，其中 **11,068 个 `.wem`**，分 6 个子目录（`Android`、`Android/Chinese`、`Android/Chinese/cn`、`Android/Japanese`、`Android/Japanese/jp`、`Android/rb`）。
- `.wem` 是 Wwise 的 RIFF/WAVE 封装（fmt chunk 0x42 字节），**不是**可直接播放的 Ogg。
- 转换器：`ww2ogg-ts@0.2.0`（npm 安装包，本地离线运行）。**必须带 packed codebooks**，否则报 `external codebooks required`。

```js
const { convertWwiseRiffToOgg, getPackedCodebooks } = require(".../ww2ogg-ts/dist/index.js");
const codebooks = getPackedCodebooks("standard");
convertWwiseRiffToOgg(bytes, { sourceName, codebooks, codebooksName: "packed_codebooks.bin (bundled)" });
```

- 结果：**11,068 / 11,068 成功，0 失败，864 MB**，单进程 158 秒。

> 为什么不用 vgmstream：`github.com` 与 `objects.githubusercontent.com` 在本机网络下不通（`WinError 10060`），而 `registry.npmjs.org` 可用。

## 8. 视频

`Download/Video/{Skill,PV}` 共 **29 个 mp4 / 455 MB**，原样拷入 `out/media/video/`。

---

## 9. PC 端浏览器

`out/viewer/` 是纯静态站点（无构建、无依赖安装）：

- **三栏**：目录树 / 虚拟滚动列表（139 万项不卡） / 预览面板；
- 预览按类型分派：PNG 看图、**OBJ 用 three.js 现场渲染**（轨道旋转、自动取景、线框切换）、`ogg/wav` 播放、`mp4` 播放、`json/txt/shader` 文本、`raw/bin` 十六进制；
- 索引：`work/make_index.py` 扫描 `out/assets` + `out/media` 生成 `out/viewer/data/index.json`（manifest）+ 12 个 `s*.json.gz` 分片（合计 21.6 MB gz）。单文件索引 139 万项约 143 MB，浏览器一次 `JSON.parse` 太重，所以**必须分片**；
- 启动：双击仓库根的 `启动浏览器.cmd`（内部调用 `work/serve.py`，多线程 HTTP，只在 127.0.0.1:8777 监听）。

> 注意：`three@0.187` 的 ESM 被拆成 `three.module.js` + `three.core.js` 两个文件，缺后者会导致整个模块图加载失败、页面永远停在"加载索引中"。两个文件都必须放在 `out/viewer/vendor/`。

> 虚拟列表的滚动高度靠 `#spacer` 撑起，它**必须在滚动容器 `#list` 内部**；放在外面会把 `#list`（`flex:1`）挤成 0 高，列表恒为空。

three.js 0.187.0，`three.module.js` + `OrbitControls.js` 已本地化到 `out/viewer/vendor/`，importmap 直连，离线可用。

---

## 10. 复现步骤

```bash
# 0) 依赖：python 3.12 + 已解好的 pylibs（UnityPy 1.25.4 等，见 work/getwheels*.py）
#    以及 node（音频转换）

# 1) 取数（模拟器开机、adb connect 之后）
python work/get_apk.py          # 拉 APK
python work/get_files_tar.py    # 拉热更新 tar 并解包

# 2) 校验
python work/verify2.py          # md5 + 与 APK 交叉比对

# 3) 解包（可多进程分片，断点续跑）
python work/export.py --todo-only --shard 0 --shards 3 --tag run1

# 4) 音频
python work/extract_audio.py
node work/wem2ogg.js 0 1

# 5) 目录 + 索引
python work/catalog.py
python work/make_index.py

# 6) 浏览
# 双击 启动浏览器.cmd
```

---

## 11. 已知限制

1. **没有 MonoBehaviour 字段名** —— 数值/配置表以 `.raw` 原始字节存在，需要 metadata 解密才能结构化。
2. **部分 Mesh 的 OBJ 会失败**（约 15%），原因是 UnityPy 内置的 2020.3 typetree 与该工程有字段漂移（`EOFError: read_str out of bounds`），失败对象的原始字节同样保留。
3. **AnimationClip 只有原始字节**（曲线数据可用，但需要类型树才能解析成关键帧）。
4. 贴图里 `.tga` 源文件解出来是 PNG（解码后重编码），不是原始 TGA 字节。
5. 浏览器是"资产查看器"，不是游戏运行时：没有场景加载、没有玩法逻辑。
6. **浏览器最终版的画面未能在本机截图验证**：本机 Chrome 在 DSH 沙箱内起不来（`mojo platform_channel Check failed: 拒绝访问 (0x5)` —— 沙箱禁止命名管道；崩溃前先报 `crashpad_client_win.cc:431 OpenProcess 拒绝访问`），而 REA 的 `capture_browser_scenario`（Playwright）在连续三次成功后开始固定超时（每次挂起约 30 分钟）。已验证的是：HTTP 全链路（index.html / style.css / app.js / three.module.js / three.core.js / index.json / 分片 / 真实资产）全部 200 且内容正确、`node --check` 通过、HTML↔JS↔CSS 的 id/class 引用零缺失，以及上一版截图确认的页面骨架（顶栏计数、类型 chips、目录树、表头统计）渲染正常。列表空白的原因（`#spacer` 在滚动容器外把 `#list` 挤成 0 高）已定位并修好，但**新截图缺失**，这一条按"未验证"记账。

---

## 12. 关于"用 REA 移植到 PC"

REA（Reverse Engineer Anything）在本项目里承担的是 **APK 侧静态分析**：

- `inspect_android_package` — 包名/权限/SDK/类与资源计数（2,362 个 Java 类、19,433 个资源条目）；
- `search_android_classes` / `inspect_android_class` / `trace_android_references` — 壳层与 SDK 调用链；
- `binary_session` — 确认 Ghidra 12.1.4 + JDK 25 可用。

但 REA 的原生反编译通道在 Windows 上**只接受 PE**（x86 / x86-64 / ARMNT / ARM64），不接受 ELF，所以 `libil2cpp.so` 的深入分析走的是独立 Ghidra。这是工具边界，不是配置问题。

**"移植到 PC 可玩"的结论**：不可行。原因不是缺资源，而是缺**可执行代码**：

- 游戏逻辑在 `libil2cpp.so` 里，是 **arm64 AOT 机器码**，无法重编译成 x64；
- 没有任何 x86_64 版本的原生库，也没有 Managed DLL 可以重定向到桌面 .NET；
- 官方立场（2024-01 与客服页）："《来自星尘》上线安卓与 iOS 平台，**暂无 PC 版本**，如需在 PC 平台体验可以前往官网下载 MuMu 模拟器专版。"

所以本项目的交付是「**数据层的 PC 复现**」：资产全部在 PC 上、脱离模拟器可读可看可播。真要"在 PC 上玩"，现实选项只有三条：

1. 继续用 MuMu 官方专版（官方指定路径，体验最好）；
2. 等官方 PC 版；
3. 用这批资产从零写一个同人运行时（引擎重实现，工作量以人年计，且涉及版权，不建议）。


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

**泛型实例**：`Il2CppGenericClass` 的第一个 8 字节在本作是 **Il2CppType\* 指针**（不是 v24 文档里的 typedef 索引，值落在数据段 VA 范围内，如 0x69A0000），按 `> 0x100000 视为指针` 分流后，`List<AkRoomPortalEx>` 这类签名才能正确还原；泛型实参从 `context.class_inst` → `Il2CppGenericInst{argc, argv}` 取。

**仍缺**：方法体（RVA/汇编）与字段访问修饰符（这两项在 metadata 里没有，需要 CodeRegistration 与方法指针表）。


---

## 16. 方法指针（RVA）与反汇编

`Il2CppCodeRegistration` 里没有直接的全局方法表（v24.5 把 methodPointers 下放到**每个程序集的 codegen module**），所以按结构找模块数组：

- 在 RW 段扫"指向模块结构的指针"：模块结构形如 `{ const char* name; s64 count; u64* methodPointers; ... }`，要求 count 在 8..60000 且 methodPointers 前 8 项都落在代码段。
- 命中的数组起点 **va 0x6C8FE48**，共 **104 项**（= images 数），**按程序集名字母序排列**。
- 校验：104 个模块的 `methodPointerCount` 多重集合与 104 个 image 的方法数**完全一致**（每个值唯一）。

模块 ↔ image 匹配策略：① 按名字（80 个可读，模块名字符串在 .so 里是明文 C 串）；② 按唯一方法数（17 个）；③ 按字母序夹逼（6 个）；失败 1 个（`Ak.Wwise.Api.WAAPI.dll`，152 个方法）。

**结果**：`125,980` 个方法中

| 类别 | 数量 |
|---|---|
| 有 RVA（指向代码段） | **112,502** |
| 无函数体（指针为 0：abstract/interface/PInvoke） | 13,305 |
| 未映射（模块没匹配上） | 173 |

**代码保护情况**（全量反汇编实测）：85,766 个方法成功反汇编（明文 ARM64），**26,736 个落在 TPRT 保护字节里**（首条指令即 `.byte`，与 `0x1561000` 处现象一致）——即约 76% 方法体明文、24% 加密。抽样 2,000 个时估的 82.9%/17.1% 偏低，以全量为准。

**产出**：`work/rva.py`（RVA 表，含 `out/il2cpp/methods.tsv`）、`work/disasm.py`（按 RVA 或整程序集反汇编，`bl` 目标自动标注成 `Type::Method`）、`out/il2cpp/disasm/<assembly>.asm`。

`dump.cs` 里每个方法现在都带 `// 0x060001F6 slot 65535 RVA 0x03B69CD4` 一行。

## 17. 字符串字面量（16,769 条，88% 可还原）

metadata 里的字面量段有两块：`stringLiteral`（表，每条 8 字节 `{u32 length; u32 dataIndex}`）与 `stringLiteralData`（UTF-8 字节流）。本作的偏移是 `256 / 134152` 与 `134408 / 464052`，即 **16,769 条字面量**。

用 `work/make_strings2.py` 导出到 `out/il2cpp/strings.txt`（Tab 分隔 `index / length / text`）：

| 类别 | 条数 |
|---|---|
| 正常文本（含 192 条中文） | 14,608 |
| 非 UTF-8 二进制 | 113 |
| **无法还原** | **2,048** |

那 2,048 条正好是表内索引 **480..2527**，落在第 0 个 64 KiB 块的 `[0x1000, 0x5000)` 窗口里。这个窗口 **熵 7.99、`0x66` 占比 0.006**，是真正的强加密（不是 XOR-0x66），只能由 TPRT 保护的运行时例程在内存里解，静态拿不到。全文件同类窗口统计：`xor0x66=177`、`cipher=1`、`plain=67` —— 只有这一个窗口是密文。

**代码侧回连失败（记录，避免重做）**：尝试把 `mov w0, #imm` 后面紧随的 `bl` 参数当字面量索引，扫描 Assembly-CSharp 得到 11,941 处站点，但查表结果是 `'klo'` / `'FBW'` / `'F5?52#+FD'` 这类垃圾 —— 假设错误，那些 imm 是 type/method 索引，不是字面量索引。另：`metadataUsages` 计数为 0（本作不生成 usage 表）；字面量**不在 .so 里**（搜 `AkRoomManagerEx`、`PlayerController`、`Load failed` 全 0 命中），所以只能停在 metadata 侧。

查询工具：`python work/strings.py 942` 直接按索引取文本。

## 18. 从运行中的进程里提取完整元数据（root 路线，2026-11-30 打通）

### 18.1 MuMu 怎么开 root（关键：`adb root` 是第二步）
1. 图形界面：模拟器右上角菜单 → 设置中心 → 其他 → **ROOT 权限 → 开启** → 保存 → 重启模拟器。
   命令行等价：`MuMuManager.exe setting -v 0 -k root_permission -val true`，然后**整机冷启动**（不是热重启）。
2. **再执行 `adb root`**，等 2–3 秒后 `adb shell id` 才会变成 `uid=0(root)`。
   - 配置里 `root_permission: "true"` 只是允许 adbd 提权，**不会自动给 root shell**；漏掉这一步就会一直看到 `uid=2000(shell)`，误判成"该镜像没有 root"。
   - `adb root` 的输出是 `restarting adbd as root`；之后 adbd 会短暂断开，需要 `adb wait-for-device`。
3. 开机后 `getenforce` 是 `Permissive`，SELinux 不拦（日志里 `permissive=1` 的 avc 记录可以忽略）。
4. `MuMuManager.exe sh -v 0 -c "id"` 也能直接拿到 `uid=0(root) context=u:r:nemuinit:s0`，是另一条旁路。

### 18.2 定位并抓取元数据（`work/scan2.py` + `work/pull_meta.py`）
- 元数据在内存里的位置不是 `mmap` 的 APK 文件，而是 **`/dev/zero (deleted)` 的匿名共享段**，大小 **16,097,280 B**（按页对齐后的 16,095,028）。只按 `""` / `[anon:libc_malloc]` / `[anon:scudo]` 过滤会**全部漏掉**，必须扫描所有 `rw` 段。
- 定位用"唯一探针"：从静态解密的文件里取 4 段 16 字节（偏移 `0x100000`、`0x200000`、`0x800000`、`0xC00000`，在整份文件里各只出现 1 次），在内存里找命中点，`base = 命中地址 - 探针偏移`。本次 base = **0x7b15b43ab000**。
- 抓取：`adb exec-out "dd if=/proc/<pid>/mem bs=4096 skip=<base/4096> count=<4096+> 2>/dev/null"` → `work/mem_meta/global-metadata.dat`。
- 结果：与静态版逐字节比对，只有 **72 段 / 34,547 字节**不同，集中在 `0x0-0x4`（sanity 被运行时置 0）和 `0x1000-0x5000`（那段强加密窗口）。其余 16.06 MB 完全一致 —— 说明静态解密的 177 个 XOR 窗口判断是对的。
- **字面量从 14,721 条补齐到 16,769 条（100%）**，含 202 条中文；`out/il2cpp/strings.txt` 已用内存版重新生成（`work/make_strings3.py`）。

### 18.3 复现命令
```bash
adb root && adb wait-for-device
PID=$(adb shell pidof com.hypergryph.exastris)
python work/scan2.py $PID      # 打印 base
python work/pull_meta.py $PID  # 抓 16 MB 到 work/mem_meta/
python work/make_strings3.py   # 重建 strings.txt
```

## 19. 运行时解出 TPRT 加密的方法体（覆盖率 76% → 99.99%）

**原理**：TPRT 把方法体加密在文件里，运行时按需解密。解密后的指令落在进程的**私有映射**里（`libil2cpp.so` 的 `r--p` 段，offset 0），所以 `/proc/<pid>/mem` 读出来就是明文，而磁盘上的文件仍是密文。

**步骤**（`work/dump_code.py` + `work/disasm_mem.py`）：
1. 从 `maps` 找 `libil2cpp.so` 的 `r--p` 段（本次 `0x400023200000-0x400029779000`，`0x6579000` = 101.3 MB，file offset 0）。
2. `adb exec-out "dd if=/proc/<pid>/mem bs=4096 skip=<start/4096> count=<size/4096>"` 抓 101 MB 到 `work/mem_code/guest_400023200000.bin`。
3. 与磁盘文件逐字节比：**有 4,570 个 4 KiB 页不同（17.9 MB）**，差异集中在 `0x??1000-0x??4FFF` 这种每 64 KiB 块内 16 KiB 的窗口 —— 和 metadata 的加密窗口是同一套排布；另有一处 `0x1a378-0x28ba7`（59 KB）是动态链接器改写的 `.dynsym/.rela`，与代码无关。
4. `work/disasm_mem.py` 用"页级混合镜像"反汇编：页不同就用内存副本，页相同就用文件字节；每条方法标注 `[mem]` 表示代码来自运行时段。

**结果**：

| 指标 | 文件版 | 内存版 |
|---|---|---|
| 成功反汇编 | 85,766 | **112,501** |
| 仍为乱码 | 26,736 | **1** |
| Assembly-CSharp | 30,561（10,111 乱码） | **40,672（0 乱码）** |
| 产物体积 | 161.4 MB | 215.9 MB |

- 28,118 个方法来自内存副本（含全部 10,111 个原先加密的游戏主逻辑方法）。
- 抽样检查（如 `Microsoft.CodeAnalysis.EmbeddedAttribute::.ctor` @ RVA 0x268D494）是合法的尾调用 `mov x1, xzr; b 0x38a39f8`，不是垃圾。

**注意**：同一份 `libil2cpp.so` 在 maps 里出现两次（`0x400023200000` 与 `0x7b1473070000`），两处都是 `r--p`；执行实际发生在翻译层 `[anon:Mem_0x20000000]`（`rwxp`）。取第一处即可，内容和执行用的源码一致。

