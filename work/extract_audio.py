"""Extract the Wwise sound banks out of the APK, keeping the folder layout."""
import zipfile, os, time

APK = r"D:\Desktop\ExAstris\raw\base.apk"
OUT = r"D:\Desktop\ExAstris\out\media\audio"
PREFIX = "assets/Audio/GeneratedSoundBanks/"
zf = zipfile.ZipFile(APK)

targets = [n for n in zf.namelist() if n.startswith(PREFIX) and not n.endswith("/")]
print(f"sound bank files: {len(targets)}")
dirs = sorted({os.path.dirname(n)[len(PREFIX):] for n in targets})
print(f"subfolders ({len(dirs)}):", dirs[:12])
t0 = time.time()
done = 0
total = 0
for n in targets:
    rel = n[len(PREFIX):]
    dst = os.path.join(OUT, rel.replace("/", os.sep))
    info = zf.getinfo(n)
    if os.path.exists(dst) and os.path.getsize(dst) == info.file_size:
        done += 1
        total += info.file_size
        continue
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    with zf.open(n) as s, open(dst, "wb") as f:
        while True:
            c = s.read(1 << 20)
            if not c:
                break
            f.write(c)
    done += 1
    total += info.file_size
    if done % 2000 == 0:
        print(f"  {done}/{len(targets)} {total/1e6:.0f}MB {time.time()-t0:.0f}s", flush=True)
print(f"DONE {done} files {total/1e6:.0f}MB in {time.time()-t0:.0f}s -> {OUT}")
