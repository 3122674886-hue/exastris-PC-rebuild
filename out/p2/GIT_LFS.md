# Git / Git LFS 怎么管这份数据

本仓（`D:\harnessworking\exastris`）在 2026-12-01 建了 git 仓库，规则写在 `.gitattributes` 和 `.gitignore` 里。这里说清楚为什么这么分，以及你要改的时候动哪一行。

## 一句话结论

**代码、文档、索引进普通 git；原始素材和解包产物默认不入库**，真要入库时走 Git LFS，`.gitattributes` 已经按扩展名配好了。

## 为什么默认不把 `raw/` 和 `out/assets/` 放进仓库

| 目录 | 体积 | 说明 |
|---|---|---|
| `raw/base.apk` | 1.34 GB | 商店下载的原包 |
| `raw/files/` | 4.9 GB | 游戏自己的热更新目录 |
| `out/assets/` | 6.2 GB / 136.7 万文件 | 从上面两者解出来的素材 |

三个加起来快 12 GB、140 万个文件。放进 LFS 不是不能放，但每次 clone 都得拉全量、且内容都是腾讯的版权素材，仓库只应保存"能重新生成它们的方法"和"比对的指纹"（`out/p2/` 里的索引和 md5）。

`out/p2/` 里的东西加起来只有几百 MB，且是纯派生数据，属于可入库范围（`.sqlite` 走 LFS）。

## 目录规则速查

```
raw/            忽略（可重新下载，版权素材）
out/assets/     忽略（可用 work/export.py 从 raw/ 重解）
out/p2/scan/    忽略（中间产物，p2_scan.py 可重跑）
out/media/      入库时走 LFS（.ogg/.mp4 已配）
out/p2/*.sqlite 入库时走 LFS
work/*.py       普通 git
*.md            普通 git
```

## 如果你确实要把素材入库

```powershell
cd D:\harnessworking\exastris
git lfs install                     # 每台机器一次
# 打开 .gitignore，删掉 /raw/ 和 /out/assets/ 两行
git add .gitattributes
git add raw out/assets
git commit -m "assets: track extracted bundles via LFS"
```

先估算 LFS 用量（本机实测）：

```powershell
git lfs track "raw/**" "out/assets/**"   # 只是看规则，不用真加
```

仓库托管端要开 LFS 配额；GitHub 免费额度 1 GB 存储 / 1 GB 月流量，这份数据远远超，需要自建 Gitea/GitLab + 本地 LFS 存储，或者干脆不托管、只在本机留 `.git`。

## 只提交小文件（推荐做法）

```powershell
cd D:\harnessworking\exastris
git add .gitattributes .gitignore
git add *.md work/*.py 启动浏览器.cmd
git add out/p2/bundles.jsonl out/p2/assets.jsonl out/p2/report.txt out/p2/sources.json
git commit -m "P2: unity identity + provenance + dedup index (M1)"
```

`out/p2/exastris.sqlite`（约 1.2 GB，含全部 137 万文件行）体积大但可用 `p2_build.py` 重建，所以按需 `git add`（LFS 会接住）。

## 校验：仓库里的索引对不对

```powershell
# 每行是 文件路径 / bundle / 来源 / md5，可用来自查任意一个文件
python work\p2_query.py file artres/characters/animal/al_1002/al_1002_idle
python work\p2_query.py bundle assets/artres/characters/animal/al_1002/ac_al_1002.controller.ab
```

`out/p2/sources.json` 记了热更新版本号（`versionId`）和 `base.apk` 的 sha256，换客户端版本时用它判断索引是否过期。
