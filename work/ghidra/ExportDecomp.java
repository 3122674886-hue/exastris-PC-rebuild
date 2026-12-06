// Export C pseudocode for a slice of IL2CPP methods (bulk mode).
// args: 0 = map tsv, 1 = output file, 2 = start index, 3 = end index
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.SourceType;
import java.io.*;
import java.util.*;

public class ExportDecomp extends GhidraScript {
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String tsv = args[0];
        String outPath = args[1];
        int start = Integer.parseInt(args[2]);
        int end = Integer.parseInt(args[3]);

        List<long[]> rvas = new ArrayList<>();
        List<String[]> meta = new ArrayList<>();
        try (BufferedReader br = new BufferedReader(new FileReader(tsv))) {
            String line;
            while ((line = br.readLine()) != null) {
                if (line.isEmpty()) continue;
                String[] p = line.split("\t");
                rvas.add(new long[]{Long.parseLong(p[0].substring(2), 16)});
                meta.add(new String[]{p[1], p[2]});
            }
        }
        long t0 = System.currentTimeMillis();
        println("rows=" + rvas.size() + " slice=" + start + ".." + end);

        DecompInterface di = new DecompInterface();
        di.toggleCCode(true);
        di.toggleSyntaxTree(false);
        di.openProgram(currentProgram);

        PrintWriter pw = new PrintWriter(new BufferedWriter(new FileWriter(outPath)));
        int done = 0, failed = 0, skipped = 0;
        long sumDis = 0, sumFn = 0, sumDec = 0;
        long imageBase = currentProgram.getImageBase().getOffset();
        println("imageBase=0x" + Long.toHexString(imageBase));
        int stop = Math.min(end, rvas.size());
        for (int i = start; i < stop; i++) {
            long rva = rvas.get(i)[0];
            String label = meta.get(i)[0];
            String asm = meta.get(i)[1];
            Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(imageBase + rva);
            if ("#SKIP".equals(label)) { skipped++; continue; }
            long nxt = (i + 1 < rvas.size()) ? rvas.get(i + 1)[0] : rva + 0x400;
            long len = nxt - rva;
            if (len < 4) len = 4;
            if (len > 0x800) { skipped++; pw.println("/* " + asm + "  |  " + label + "  |  RVA 0x" + Long.toHexString(rva) + "  |  SKIPPED: size " + len + " > 0x800 */\n"); continue; }
            Address endAddr = a.add(len - 1);
            Function f = getFunctionAt(a);
            if (f != null) { skipped++; continue; }
            long tA = System.currentTimeMillis();
            try {
                AddressSet body = new AddressSet(a, endAddr);
                ghidra.app.cmd.disassemble.DisassembleCommand d =
                    new ghidra.app.cmd.disassemble.DisassembleCommand(a, body, true);
                d.applyTo(currentProgram, monitor);
            } catch (Exception e) { }
            long tB = System.currentTimeMillis();
            sumDis += (tB - tA);
            try {
                String safe = label.replaceAll("[^A-Za-z0-9_.$]", "_");
                if (safe.length() > 180) safe = safe.substring(0, 180);
                f = createFunction(a, safe);
            } catch (Exception e) { f = null; }
            if (f == null) { failed++; continue; }
            long tC = System.currentTimeMillis();
            sumFn += (tC - tB);
            try {
                DecompileResults res = di.decompileFunction(f, 2, monitor);
                if (res != null && res.decompileCompleted()) {
                    pw.println("/* " + asm + "  |  " + label + "  |  RVA 0x" + Long.toHexString(rva) + " */");
                    pw.println(res.getDecompiledFunction().getC());
                    pw.println();
                    done++;
                } else {
                    failed++;
                    pw.println("/* " + asm + "  |  " + label + "  |  RVA 0x" + Long.toHexString(rva)
                        + "  |  DECOMP FAILED: " + (res == null ? "null" : res.getErrorMessage()) + " */\n");
                    di.dispose();
                    di = new DecompInterface();
                    di.toggleCCode(true);
                    di.toggleSyntaxTree(false);
                    di.openProgram(currentProgram);
                }
            } catch (Exception e) {
                failed++;
                try {
                    di.dispose();
                    di = new DecompInterface();
                    di.toggleCCode(true);
                    di.toggleSyntaxTree(false);
                    di.openProgram(currentProgram);
                } catch (Exception e2) { }
            }
            sumDec += (System.currentTimeMillis() - tC);
            if ((i - start) % 200 == 0 && i > start) {
                println("T n=" + (i - start) + " dis=" + sumDis + "ms fn=" + sumFn + "ms dec=" + sumDec + "ms");
            }
            if ((i - start) % 500 == 0 && i > start) {
                long el = (System.currentTimeMillis() - t0) / 1000;
                println("progress " + (i - start) + " done=" + done + " failed=" + failed + " skipped=" + skipped
                        + " elapsed=" + el + "s rate=" + String.format("%.1f", (i - start) / (double) Math.max(1, el)) + "/s");
                pw.flush();
            }
        }
        pw.close();
        long el = (System.currentTimeMillis() - t0) / 1000;
        println("SLICE DONE done=" + done + " failed=" + failed + " skipped=" + skipped + " elapsed=" + el + "s");
    }
}
