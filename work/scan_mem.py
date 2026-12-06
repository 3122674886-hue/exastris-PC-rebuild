"""Scan every readable region of the game process for the decrypted metadata magic, on-device."""
import subprocess, sys, re

ADB = r"D:\MuMuPlayer\nx_main\adb.exe"
SER = "127.0.0.1:16384"
PID = sys.argv[1] if len(sys.argv) > 1 else "3083"
PAT = "$'\\xaf\\x1b\\xb1\\xfa\\x18\\x00\\x00\\x00'"


def sh(cmd, timeout=600):
    return subprocess.run([ADB, "-s", SER, "shell", cmd], capture_output=True, timeout=timeout)


def maps():
    out = sh(f"cat /proc/{PID}/maps").stdout.decode("utf-8", "replace")
    regs = []
    for line in out.splitlines():
        m = re.match(r"([0-9a-f]+)-([0-9a-f]+)\s+(\S+)\s+(\S+)\s+(\S+)\s+(\d+)\s*(.*)$", line)
        if not m:
            continue
        st, en, perms, off, dev, ino, name = m.groups()
        st, en = int(st, 16), int(en, 16)
        regs.append((st, en, perms, name.strip()))
    return regs


def main():
    regs = maps()
    cands = [r for r in regs if "r" in r[2] and r[1] - r[0] >= 1 << 20]
    print("regions:", len(cands), "total MB", sum(r[1] - r[0] for r in cands) >> 20)
    for st, en, perms, name in sorted(cands, key=lambda r: -(r[1] - r[0])):
        size = en - st
        # search in chunks of 512 MB max
        pos = st
        while pos < en:
            n = min(en - pos, 512 << 20)
            skip = pos // 4096
            count = n // 4096
            cmd = (f"dd if=/proc/{PID}/mem bs=4096 skip={skip} count={count} 2>/dev/null | "
                   f"grep -abo -m1 {PAT}")
            r = sh(cmd)
            out = r.stdout.decode("utf-8", "replace").strip()
            if out:
                rel = int(out.split(b":")[0] if isinstance(out, bytes) else out.split(":")[0])
                addr = pos + rel
                print(f"HIT {addr:#x}  region {st:#x}-{en:#x} {perms} {name}")
                return addr
            pos += n
        print(f"  {st:#x}-{en:#x} {perms:4s} {size>>20:5d}MB {name[:40]} miss")
    print("not found")
    return None


if __name__ == "__main__":
    main()
