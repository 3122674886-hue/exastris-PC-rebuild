import io
p = r"D:\Desktop\ExAstris\work\ghidra\Diag2.java"
s = io.open(p, encoding="utf-8").read()
old = """            boolean good = res != null && res.decompileCompleted();
            if (good) ok++; else decFail++;"""
new = """            boolean good = res != null && res.decompileCompleted();
            if (good) { ok++; } else {
                decFail++;
                println("RECREATE after " + i + " err=" + (res == null ? "null" : res.getErrorMessage()));
                try { di.dispose(); } catch (Exception e) { }
                di = new DecompInterface();
                di.openProgram(currentProgram);
            }"""
if old in s:
    s = s.replace(old, new)
    s = s.replace("DecompInterface di = new DecompInterface();", "DecompInterface di = new DecompInterface();")
    io.open(p, "w", encoding="utf-8").write(s)
    print("patched")
else:
    print("pattern not found")
