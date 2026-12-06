import io
p = r"D:\Desktop\ExAstris\work\ghidra\ExportDecomp.java"
s = io.open(p, encoding="utf-8").read()
s = s.replace("int done = 0, failed = 0, skipped = 0;", "int done = 0, failed = 0, skipped = 0;\n        long sumDis = 0, sumFn = 0, sumDec = 0;")
s = s.replace("""            try {
                AddressSet body = new AddressSet(a, endAddr);""", """            long tA = System.currentTimeMillis();
            try {
                AddressSet body = new AddressSet(a, endAddr);""")
s = s.replace("""            } catch (Exception e) { }
            try {
                String safe""", """            } catch (Exception e) { }
            long tB = System.currentTimeMillis();
            sumDis += (tB - tA);
            try {
                String safe""")
s = s.replace("""            if (f == null) { failed++; continue; }
            try {
                DecompileResults res""", """            if (f == null) { failed++; continue; }
            long tC = System.currentTimeMillis();
            sumFn += (tC - tB);
            try {
                DecompileResults res""")
s = s.replace("""            if ((i - start) % 500 == 0 && i > start) {""", """            sumDec += (System.currentTimeMillis() - tC);
            if ((i - start) % 200 == 0 && i > start) {
                println("T n=" + (i - start) + " dis=" + sumDis + "ms fn=" + sumFn + "ms dec=" + sumDec + "ms");
            }
            if ((i - start) % 500 == 0 && i > start) {""")
io.open(p, "w", encoding="utf-8").write(s)
print("instrumented")
