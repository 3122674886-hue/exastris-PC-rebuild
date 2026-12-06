import urllib.request, os, time
u = "https://api.adoptium.net/v3/binary/latest/21/ga/windows/x64/jdk/hotspot/normal/eclipse"
dest = r"D:\Desktop\ExAstris\work\jdk21.zip"
total = 205447663
for attempt in range(12):
    have = os.path.getsize(dest) if os.path.exists(dest) else 0
    if have >= total:
        break
    req = urllib.request.Request(u, headers={"User-Agent": "curl", "Range": f"bytes={have}-"})
    try:
        with urllib.request.urlopen(req, timeout=60) as r, open(dest, "ab") as f:
            while True:
                chunk = r.read(1 << 20)
                if not chunk: break
                f.write(chunk)
    except Exception as e:
        print("attempt", attempt, "at", os.path.getsize(dest), type(e).__name__)
        time.sleep(2)
print("final size", os.path.getsize(dest), "/", total)
