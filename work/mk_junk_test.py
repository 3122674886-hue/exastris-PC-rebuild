import io
src = io.open(r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp2.java", encoding="utf-8").read()
src = src.replace("public class ExportDecomp2", "public class ExportDecomp3")
src = src.replace('int parts = Integer.parseInt(args[4]);',
                  'int parts = Integer.parseInt(args[4]);\n        int timeout = args.length > 5 ? Integer.parseInt(args[5]) : 5;')
src = src.replace("di.decompileFunction(f, 1, monitor)", "di.decompileFunction(f, timeout, monitor)")
io.open(r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp3.java", "w", encoding="utf-8").write(src)

# pick 30 junk rvas
import glob, re
hdr = re.compile(r"^// (.+?)  RVA 0x([0-9A-F]+)$")
junk = []
for p in glob.glob(r"D:\Desktop\ExAstris\out\il2cpp\pseudo\Assembly-CSharp.dll.c"):
    cur = None; body = []
    for line in io.open(p, "r", encoding="utf-8", errors="replace"):
        m = hdr.match(line)
        if m:
            if cur and ("halt_baddata" in "".join(body) or "Bad instruction" in "".join(body)):
                junk.append(cur[1])
                if len(junk) >= 30: break
            cur = (m.group(1), int(m.group(2), 16)); body = []
        elif cur:
            body.append(line)
    break
io.open(r"D:\Desktop\ExAstris\work\junk_test.txt", "w", encoding="utf-8").write("\n".join(hex(r) for r in junk))
print("junk picked", len(junk))
