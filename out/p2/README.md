# P2 补课完成报告（M1：GUID 资产库 / 去重 / 来源清单 / Git LFS）

> 生成时间：2026-12-01 20:45 · 对应 HANDOVER.md 第 3 节与 M1 里程碑
> 输入：`raw/base.apk` + `raw/files/`（热更新）+ `out/assets/`（已解包产物）
> 产物：`out/p2/`（索引与报告）、仓库根 `.gitattributes` / `.gitignore`、`work/p2_*.py`

## 一句话

HANDOVER 里 P2 缺的四样（Unity GUID、去重、来源清单、Git LFS）已经落地三样半：**来源清单完整可查、去重做完并量化、GUID 用确定性派生方案补齐并说明了为什么做不到"原始 GUID"、LFS 规则与仓库已建**。剩下半样是"GUID 不是原版"，这一点在物理上无解，下面第 4 节给证据。

## 1. 数字总表

| 项 | 结果 | 说明 |
|---|---|---|
| AssetBundle | **19,500**（热 12,274 + APK 7,226） | 全部解析成功，0 失败；catalog 少查了 7 个纯 shader bundle，已补 |
| 序列化对象 | **1,366,822** | 每个带 pathID / classID / 类名 |
| container 资产 | **61,180** 条 / **55,839** 个不同路径 | Unity 里"能被 Resources/AssetBundle.LoadAsset 直接取"的资产 |
| 解包文件 | **1,367,118** | 加上 19,502 个 `.done/.skip` 标记正好 1,386,620，与旧文档口径对上了 |
| 文件↔bundle 挂接 | **1,367,116 / 1,367,118 = 100.0%** | 剩 2 个是 `out/assets/hot/test/` 里早期手工试跑的残留 |
| 跨 bundle 依赖 | 14,581 个 bundle 有外部引用，**134,148 / 134,536 = 99.7%** 已解析到具体 bundle | 靠 CAB 名反查，比 catalog 的 bundle 级依赖细一层 |
| 重复文件 | **3,322 组 / 35,358 个文件 / 215.7 MB** | 见第 5 节构成 |
| 同名资产冲突 | **905** 个路径出现在多个 bundle，其中 **458** 个内容不同 | 见第 4.2 节，主要是画质档 shader |
| 来源校验 | 19,500 个 bundle 全部对上 `files_list.json` 的 md5 与 size，**size 不符 0 个** | 热更新版本 `20241223213635oDdvGf` |

## 2. 交付物清单

| 文件 | 体积 | 内容 | 怎么用 |
|---|---|---|---|
| `out/p2/exastris.sqlite` | 1.31 GB | 主索引：bundle / object / asset / dep / cab / file 六张表 | `python work\p2_query.py ...` 或自己 SQL |
| `out/p2/files.tsv.gz` | 59 MB | 137 万文件一行的来源清单（路径 / bundle / 来源 / pathID / 扩展名 / 大小 / md5 / 重复指向） | 想拿去做别的事，解压直接读 TSV |
| `out/p2/assets.jsonl` | 24 MB | container 资产 + 派生 GUID | 一行一个资产，可直接 grep |
| `out/p2/bundles.jsonl` | 4.2 MB | 19,500 个 bundle 的一行摘要 | 看某个 bundle 有几个对象/几条外部依赖 |
| `out/p2/dups.json` | 4.9 MB | 3,322 组重复文件，每组给"保留谁、哪些可回收" | `p2_dedup_apply.py` 据此做硬链接 |
| `out/p2/conflicts.json` | 1.3 MB | 905 个同名资产，标明哪份胜出、哪些是旧副本 | 重建 Unity 工程时的人工裁决单 |
| `out/p2/sources.json` | 2 KB | 热更新版本号、`base.apk` 的 sha256(7e1d2cd4…) 与大小 | 换版本时判断索引是否过期 |
| `out/p2/report.txt` | 1 KB | 上述核心数字的纯文本快照 | 贴进别处的备忘 |
| `out/p2/GIT_LFS.md` | 8 KB | git/LFS 的规则与命令 | 见第 6 节 |
| `.gitattributes` / `.gitignore` | — | 仓库规则（二进制走 LFS，`raw/` 与 `out/assets/` 默认忽略） | 已 `git init` 并提交首个版本 |

脚本（全部可重跑，都在 `work/`）：

| 脚本 | 作用 |
|---|---|
| `work/p2_scan.py` | 多进程扫全部 bundle，吐 pathID/classID/CAB/container 到 `out/p2/scan/*.jsonl`（6 进程 86 秒扫完 19,493 个） |
| `work/p2_scan_disk.py` | 补扫 catalog 里没有但磁盘上有的 bundle（7 个 shader 包） |
| `work/p2_build.py` | 汇总成 sqlite：`scan` / `files` / `link` / `hash` / `report` / `export` 六个步骤，`all` 一把跑完 |
| `work/p2_query.py` | 查库：`asset` / `guid` / `file` / `bundle` / `stats` |
| `work/p2_dups.py` | 导出重复组 `dups.json` |
| `work/p2_conflicts.py` | 导出同名资产裁决单 `conflicts.json` |
| `work/p2_sources.py` | 写 `sources.json`（版本号 + APK sha256） |
| `work/p2_fillmd5.py` | 给"重复组之外"的 container 资产补 md5（14,270 个） |
| `work/p2_dedup_apply.py` | 按 `dups.json` 做硬链接回收空间，默认 dry-run，`--apply` 才动手 |

## 3. 怎么用（三条命令）

```powershell
cd D:\harnessworking\exastris

# 1) 某个模型到底在哪个 bundle、对应哪个文件、md5 是多少
python work\p2_query.py file artres/characters/animal/al_1002/al_1002_idle

# 2) 某个 bundle 有几个对象、依赖谁、被谁依赖
python work\p2_query.py bundle assets/artres/characters/animal/al_1002/ac_al_1002.controller.ab

# 3) 想回收 215 MB 重复空间（先 dry-run 看清单）
python work\p2_dedup_apply.py            # 只看
python work\p2_dedup_apply.py --apply    # 真做：给重复文件建硬链接，内容不变
```

## 4. 关键发现

### 4.1 Unity GUID 在包里真的不存在

HANDOVER 原来写的是"要靠 AssetRipper 逆推"。这次把 19,500 个 bundle 全解析了一遍，结论更硬：

- 每个 SerializedFile 的 `m_Externals` 里确实有 `FileIdentifier`，字段是 `(path, guid, type)`。
- 但 **`guid` 实测恒为 16 个 0 字节**，`type` 恒为 0，`path` 形如 `archive:/CAB-<md5>/CAB-<md5>`。
- 也就是说包里只有"路径字符串 + pathID"，没有任何一处存过原版 `.meta` 里的 GUID。IL2CPP 构建会把编辑器期 GUID 抹掉，这不是本作的特殊处理。

所以现在的方案是**确定性派生**，写进 `assets.jsonl` 的 `guid` 字段：

```
资产：guid = md5("exastris:asset:" + asset_path.lower())        # 32 位十六进制
对象：guid = md5("exastris:obj:" + bundle + ":" + path_id)      # 没有 container 路径的对象
```

好处是同一条资产路径永远得到同一个 GUID，重建工程时引用不会乱；坏处是它跟官方工程对不上（本来也对不上）。**如果以后真跑 AssetRipper**：它会给导出的 `.meta` 自己生成一套 GUID，两套并行不冲突——因为两边都能按 `asset_path` 对齐，`assets.jsonl` 就是那个对齐表。

### 4.2 905 个同名资产：其实主要是 6 套画质档 shader

`conflicts.json` 里 458 个"同名但内容不同"的，按类分布是 `ShaderVariantCollection 320 / Shader 138`。看具体路径就明白了：

```
Assets/Shaders/Effect/HG_BlackBlade.shader
  apk  78181  assets/shaders.ab              (默认档)
  apk  75676  assets/shaders/HQ_TAAU_False_shaders.ab
  apk  75669  assets/shaders/HQ_TAAU_True_shaders.ab
  apk  75676  assets/shaders/LQ_TAAU_False_shaders.ab
  ...  MQ_*
```

同一份 shader 按 LQ/MQ/HQ × TAAU 开关编译了 6 个变体，各自进了不同 bundle。这不是"脏数据"，是画质档；重建工程时要挑一档（建议 HQ_TAAU_True，画质优先）或者干脆保留六套、用 `ShaderVariantCollection` 选。裁决规则已写进 `conflicts.json` 的 `rule` 字段：**热更新覆盖 APK，同源内按 bundle 路径字典序取第一个**。

### 4.3 依赖图比 catalog 细一层

`out/catalog.json` 的 `abDependenciesDict` 只有 bundle 级别的依赖。这次把每个 SerializedFile 的 `m_Externals` 解出来、再用 CAB 名反查所属 bundle，得到 **134,148 条对象级依赖边**（覆盖 14,581 个 bundle）。这对 P4 有用：以后重建 prefab 时，"这个材质引用哪个 bundle 的哪个 pathID"能直接查到，不用靠猜。

99.7% 能解析；剩下 388 条指向的 CAB 不在 19,500 个里（大概是 Build 期被剔除/合并的包），列在数据库 `dep` 表里 `dep_bundle IS NULL` 的位置。

### 4.4 去重：215.7 MB，构成很集中

| 类型 | 重复文件数 | 可回收 |
|---|---|---|
| `.json` | 28,862 | 95.6 MB |
| `.png` | 243 | 117.6 MB |
| `.raw` | 6,248 | 1.9 MB |
| `.obj` | 5 | 0.5 MB |

- `.json` 的大头是 shader 变体集合（6 套档位内容相同的部分）和一批字段全为 0 的 MonoBehaviour 小文件（如 82,090 个 56 字节的 `HGLodGroup`）。
- `.png` 只有 243 个但占一半空间：`rv_maptravel/map1..4.png` 这类大图在 APK 与热更新里各有一份。
- 真正的"同网格多份"很少（`.obj` 只有 5 个），说明导出时按 bundle 拆目录已经天然避开了大部分重复。

## 5. 复现步骤

```powershell
$py = "C:\Users\ASUS\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe"

& $py work\p2_scan.py 6                 # 86 s，写 out/p2/scan/shard_*.jsonl
& $py work\p2_scan_disk.py              # 2 s，补 catalog 漏的 7 个 bundle
& $py work\p2_build.py scan             # 4 s，汇总 bundle/object/asset/dep
& $py work\p2_build.py files            # 27 s，137 万文件入表
& $py work\p2_build.py link             # 秒级，资产↔文件挂接
& $py work\p2_build.py hash             # 19 min（见下），算 md5 并标记重复
& $py work\p2_build.py report export    # 报表 + bundles/assets/files.tsv.gz
& $py work\p2_dups.py ; & $py work\p2_conflicts.py ; & $py work\p2_sources.py
```

**注意 Python 版本**：`pylibs` 是 cp312 二进制（UnityPy 1.25.4 + `_brotli.cp312`），必须用上面这个 DSH 自带 3.12；系统里的 3.14 会报 `ModuleNotFoundError: No module named '_brotli'`。除 `p2_scan*.py` 外，`p2_build/dups/conflicts/query` 只用标准库，3.9+ 都能跑。

**注意杀软**：`hash` 那一步要开 130 万个文件，Defender 实时保护会跟在后面每个文件扫一遍，实测把速度压到 ~1,400 文件/秒、并让 `MsMpEng.exe` 冲到 70% CPU。要么忍 19 分钟，要么把 `D:\harnessworking\exastris` 加进排除项（管理员权限）后重跑，能快好几倍。

## 6. Git / LFS

已 `git init` 并提交首个版本（文档 + 脚本 + 索引）。规则：

- 普通 git：`*.md`、`work/*.py`、`out/p2/*.jsonl`、`report/sources/dups/conflicts`。
- Git LFS：`.png/.tga/.obj/.wav/.raw/.ttf/.ab/.apk/.so/.dll/.zip/.sqlite` 等二进制（规则在 `.gitattributes`）。
- 默认忽略：`raw/`（11 GB 原始下载）与 `out/assets/`（6.2 GB 解包产物）——两者都能用 `work/export.py` 重建，且是腾讯版权素材。要入库时删掉 `.gitignore` 里那两行、`git lfs install` 后 `git add`，LFS 会自动接管。

细节见 `out/p2/GIT_LFS.md`。

## 7. 局限与下一步

1. **GUID 是派生的，不是原版**（第 4.1 节）。P4 里如果必须跟官方资产引用完全一致，这条路走不通；如果只是"重建一个能跑的同人工程"，够用。
2. **`.raw` 仍然是 447,800 个原始字节**：这次只给它们补了身份和来源，没解密。它们要等 M3（TypeTree 转换器）才能变成可读对象——这是 P4 的关键路径，不在这轮范围内。
3. **1,366,822 个对象里只有 61,180 个进了 container**：其余是子资产（Mesh、Texture、Transform…），它们有 GUID 和 bundle 归属，但没有 Unity 资产路径；重建时靠父级 prefab/scene 的引用带出来。
4. **`out/media/`（音频/视频 2.1 GB）没进本次索引**：它们的来源在 `raw/files/Audio`、`raw/files/Video` 和 APK 的 `assets/` 下，结构和 AB 不同；如果要，下一轮用同样的 `files_list.json` md5 校验方式补一份。
5. **2 个 `.skip` 标记** 对应的 bundle（`ani_hero_04_scene_assisteyes.fbx.ab`、`p_itemmesh_um_prince.prefab.ab`）曾触发导出超时看门狗，但后来又成功导出了（10 / 812 个文件），标记是残留，可以删。
