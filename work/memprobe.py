import ctypes, ctypes.wintypes as wt, os, subprocess, sys

class PMC(ctypes.Structure):
    _fields_ = [("cb", wt.DWORD), ("PageFaultCount", wt.DWORD),
                ("PeakWorkingSetSize", ctypes.c_size_t), ("WorkingSetSize", ctypes.c_size_t),
                ("QuotaPeakPagedPoolUsage", ctypes.c_size_t), ("QuotaPagedPoolUsage", ctypes.c_size_t),
                ("QuotaPeakNonPagedPoolUsage", ctypes.c_size_t), ("QuotaNonPagedPoolUsage", ctypes.c_size_t),
                ("PagefileUsage", ctypes.c_size_t), ("PeakPagefileUsage", ctypes.c_size_t)]

h = ctypes.windll.kernel32.GetCurrentProcess()
for libname, fn in (("psapi", "GetProcessMemoryInfo"), ("kernel32", "K32GetProcessMemoryInfo")):
    try:
        lib = ctypes.WinDLL(f"{libname}.dll")
        f = getattr(lib, fn)
        f.argtypes = [wt.HANDLE, ctypes.POINTER(PMC), wt.DWORD]
        f.restype = wt.BOOL
        c = PMC()
        c.cb = ctypes.sizeof(c)
        ok = f(h, ctypes.byref(c), c.cb)
        print(f"{libname}.{fn}: ok={ok} rss={c.WorkingSetSize/1048576:.1f}MB pagefile={c.PagefileUsage/1048576:.1f}MB")
    except Exception as e:
        print(f"{libname}.{fn}: {type(e).__name__} {e}")

try:
    out = subprocess.run(["tasklist", "/FI", f"PID eq {os.getpid()}", "/FO", "CSV", "/NH"],
                         capture_output=True, text=True, timeout=20)
    print("tasklist rc", out.returncode, out.stdout.strip()[:120], out.stderr.strip()[:80])
except Exception as e:
    print("tasklist:", type(e).__name__, e)
