"""Dump a mapping of libil2cpp.so from the running process and diff it against the file."""
import subprocess, sys, os

ADB = r"D:\MuMuPlayer\nx_main\adb.exe"
SER = "127.0.0.1:16384"
PID = "3083"
FILE = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
OUT = r"D:\Desktop\ExAstris\work\mem_code"


def dump(start, size, dest):
    bs = 4096
    skip = start // bs
    count = size // bs
    cmd = f"dd if=/proc/{PID}/mem bs={bs} skip={skip} count={count} 2>/dev/null"
    p = subprocess.run([ADB, "-s", SER, "exec-out", cmd], capture_output=True, timeout=1800)
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    open(dest, "wb").write(p.stdout)
    return len(p.stdout)


def main():
    start = int(sys.argv[1], 0)
    size = int(sys.argv[2], 0)
    name = sys.argv[3] if len(sys.argv) > 3 else "seg"
    dest = os.path.join(OUT, f"{name}_{start:x}.bin")
    n = dump(start, size, dest)
    print(f"dumped {n} bytes -> {dest}")
    mem = open(dest, "rb").read()
    f = open(FILE, "rb").read()
    m = min(len(mem), len(f))
    diffs = [(i, mem[i], f[i]) for i in range(m) if mem[i] != f[i]]
    print(f"compared {m} bytes, differing {len(diffs)}")
    if diffs:
        print("first 8:", [(hex(i), hex(a), hex(b)) for i, a, b in diffs[:8]])
        # cluster into ranges
        ranges = []
        cur = [diffs[0][0], diffs[0][0]]
        for i, _, _ in diffs[1:]:
            if i - cur[1] <= 64:
                cur[1] = i
            else:
                ranges.append(tuple(cur))
                cur = [i, i]
        ranges.append(tuple(cur))
        print("diff ranges:", len(ranges))
        for a, b in ranges[:12]:
            print(f"  {a:#x}-{b:#x} ({b-a+1})")


if __name__ == "__main__":
    main()
