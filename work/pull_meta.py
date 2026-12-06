import subprocess, os
ADB = r"D:\MuMuPlayer\nx_main\adb.exe"
SER = "127.0.0.1:16384"
PID = "3083"
BASE = 0x7b15b43ab000
SIZE = 16095028
bs = 4096
skip = BASE // bs
count = SIZE // bs + 2
cmd = f"dd if=/proc/{PID}/mem bs={bs} skip={skip} count={count} 2>/dev/null"
blob = subprocess.run([ADB, "-s", SER, "exec-out", cmd], capture_output=True, timeout=600).stdout
print("dumped", len(blob))
out = r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat"
os.makedirs(os.path.dirname(out), exist_ok=True)
open(out, "wb").write(blob[:SIZE])
print("wrote", out, "header", blob[:8].hex(), "version", int.from_bytes(blob[4:8], "little"))
