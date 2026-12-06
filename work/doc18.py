p = r"D:\Desktop\ExAstris\TECHNICAL.md"
t = open(p, encoding="utf-8").read()
sec = """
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

"""
if "## 18. 从运行中的进程里提取完整元数据" not in t:
    open(p, "w", encoding="utf-8").write(t.rstrip() + "\n" + sec)
    print("appended section 18")
else:
    print("present")
