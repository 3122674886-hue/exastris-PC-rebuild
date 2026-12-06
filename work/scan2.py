"""Locate the metadata buffer inside the game process using distinctive probes."""
import subprocess, sys, re

ADB = r"D:\MuMuPlayer\nx_main\adb.exe"
SER = "127.0.0.1:16384"
PID = sys.argv[1] if len(sys.argv) > 1 else "3083"
DEC = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat", "rb").read()
PROBES = [(off, DEC[off:off + 16]) for off in (0x100000, 0x200000, 0x800000, 0xC00000)]


def sh(cmd, timeout=900):
    return subprocess.run([ADB, "-s", SER, "shell", cmd], capture_output=True, timeout=timeout)


def maps():
    out = sh(f"cat /proc/{PID}/maps").stdout.decode("utf-8", "replace")
    regs = []
    for line in out.splitlines():
        m = re.match(r"([0-9a-f]+)-([0-9a-f]+)\s+(\S+)\s+(\S+)\s+(\S+)\s+(\d+)\s*(.*)$", line)
        if m:
            st, en, perms, off, dev, ino, name = m.groups()
            regs.append((int(st, 16), int(en, 16), perms, name.strip()))
    return regs


def read_mem(start, size):
    bs = 1 << 20
    if start % bs:
        bs = 4096
    skip = start // bs
    count = size // bs
    cmd = f"dd if=/proc/{PID}/mem bs={bs} skip={skip} count={count} 2>/dev/null"
    return subprocess.run([ADB, "-s", SER, "exec-out", cmd], capture_output=True, timeout=900).stdout


def main():
    regs = [r for r in maps() if "r" in r[2] and "w" in r[2] and r[1] - r[0] >= 1 << 20]
    total = sum(r[1] - r[0] for r in regs)
    print(f"rw regions {len(regs)} ({total >> 20} MB)")
    for st, en, perms, name in sorted(regs, key=lambda r: -(r[1] - r[0])):
        data = read_mem(st, en - st)
        if not data:
            print(f"  {st:#x} read failed")
            continue
        hits = []
        for off, probe in PROBES:
            i = data.find(probe)
            if i >= 0:
                hits.append((off, st + i))
        if hits:
            print(f"  MATCH region {st:#x}-{en:#x} {name[:30]} size={len(data)}")
            for off, addr in hits:
                print(f"    probe@{off:#x} -> mem {addr:#x}  (base {addr - off:#x})")
            return hits
        print(f"  {st:#x}-{en:#x} {len(data)>>20}MB miss")
    print("no match")
    return []


if __name__ == "__main__":
    main()
