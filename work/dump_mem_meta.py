"""Find the decrypted global-metadata.dat inside the running game process and pull it out."""
import subprocess, sys, re, os

ADB = r"D:\MuMuPlayer\nx_main\adb.exe"
SER = "127.0.0.1:16384"
PID = sys.argv[1] if len(sys.argv) > 1 else "3083"
OUT = r"D:\Desktop\ExAstris\work\mem_meta"
MAGIC = b"\xaf\x1b\xb1\xfa\x18\x00\x00\x00"
SIZE = 16095028


def adb_shell(cmd):
    return subprocess.run([ADB, "-s", SER, "shell", cmd], capture_output=True)


def sh(cmd):
    r = adb_shell(cmd)
    return r.stdout.decode("utf-8", "replace")


def maps():
    text = sh(f"cat /proc/{PID}/maps")
    regs = []
    for line in text.splitlines():
        m = re.match(r"([0-9a-f]+)-([0-9a-f]+)\s+(\S+)\s+([0-9a-f]+)\s+(\S+)\s+(\d+)\s*(.*)$", line)
        if not m:
            continue
        st, en, perms, off, dev, ino, name = m.groups()
        st, en = int(st, 16), int(en, 16)
        regs.append({"start": st, "end": en, "size": en - st, "perms": perms, "name": name.strip()})
    return regs


def dump(start, size):
    bs = 4096
    skip = start // bs
    count = size // bs + 1
    cmd = f"dd if=/proc/{PID}/mem bs={bs} skip={skip} count={count} 2>/dev/null"
    p = subprocess.run([ADB, "-s", SER, "exec-out", cmd], capture_output=True)
    return p.stdout


def main():
    os.makedirs(OUT, exist_ok=True)
    regs = maps()
    cands = [r for r in regs if "r" in r["perms"] and "w" in r["perms"] and r["name"] in ("", "[anon:libc_malloc]", "[anon:scudo]")
             and r["size"] >= 8 * 1024 * 1024]
    cands.sort(key=lambda r: -r["size"])
    print("rw candidates:", len(cands), "total MB", sum(r["size"] for r in cands) / 1048576)
    for r in cands[:40]:
        print("  %#x-%#x %6.1f MB" % (r["start"], r["end"], r["size"] / 1048576))

    for r in cands:
        data = dump(r["start"], r["size"])
        i = data.find(MAGIC)
        if i < 0:
            print("  scan %#x (%d MB): miss" % (r["start"], r["size"] // 1048576))
            continue
        # dd skip alignment: data[0] corresponds to start
        hit = r["start"] + i
        print("  HIT at %#x (region %#x, offset %d)" % (hit, r["start"], i))
        # dump exact 16 MB from hit
        bs = 4096
        skip = hit // bs
        count = SIZE // bs + 2
        p = subprocess.run([ADB, "-s", SER, "exec-out",
                            f"dd if=/proc/{PID}/mem bs={bs} skip={skip} count={count} 2>/dev/null"],
                           capture_output=True)
        blob = p.stdout
        j = blob.find(MAGIC)
        print("  second pass offset", j, "bytes", len(blob))
        if j >= 0:
            body = blob[j:j + SIZE]
            path = os.path.join(OUT, "global-metadata.dat")
            open(path, "wb").write(body)
            print("  wrote", path, len(body), "magic", body[:4].hex())
            return 0
    print("not found")
    return 1


if __name__ == "__main__":
    sys.exit(main())

