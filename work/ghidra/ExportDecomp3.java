// Decompile an explicit list of method indices (interleaved across parts).
// args: 0 = map tsv, 1 = out file, 2 = index list file, 3 = part, 4 = parts
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import java.io.*;
import java.util.*;

public class ExportDecomp3 extends GhidraScript {
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String tsv = args[0], outPath = args[1], listPath = args[2];
        int part = Integer.parseInt(args[3]);
        int parts = Integer.parseInt(args[4]);
        int timeout = args.length > 5 ? Integer.parseInt(args[5]) : 5;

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
        List<Integer> todo = new ArrayList<>();
        try (BufferedReader br = new BufferedReader(new FileReader(listPath))) {
            String line;
            while ((line = br.readLine()) != null) {
                line = line.trim();
                if (line.isEmpty()) continue;
                todo.add(Integer.parseInt(line));
            }
        }
        long t0 = System.currentTimeMillis();
        println("rows=" + rvas.size() + " todo=" + todo.size() + " part=" + part + "/" + parts);

        DecompInterface di = new DecompInterface();
        di.toggleCCode(true);
        di.toggleSyntaxTree(false);
        di.openProgram(currentProgram);

        PrintWriter pw = new PrintWriter(new BufferedWriter(new FileWriter(outPath)));
        int done = 0, failed = 0, skipped = 0, n = 0;
        long imageBase = currentProgram.getImageBase().getOffset();
        for (int t = part; t < todo.size(); t += parts) {
            int i = todo.get(t);
            n++;
            long rva = rvas.get(i)[0];
            String label = meta.get(i)[0];
            String asm = meta.get(i)[1];
            Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(imageBase + rva);
            if ("#SKIP".equals(label)) { skipped++; continue; }
            Function f = getFunctionAt(a);
            if (f != null) { skipped++; continue; }
            long nxt = (i + 1 < rvas.size()) ? rvas.get(i + 1)[0] : rva + 0x400;
            long len = nxt - rva;
            if (len < 4) len = 4;
            if (len > 0x800) { skipped++; continue; }
            try {
                AddressSet body = new AddressSet(a, a.add(len - 1));
                ghidra.app.cmd.disassemble.DisassembleCommand d =
                    new ghidra.app.cmd.disassemble.DisassembleCommand(a, body, true);
                d.applyTo(currentProgram, monitor);
            } catch (Exception e) { }
            try {
                String safe = label.replaceAll("[^A-Za-z0-9_.$]", "_");
                if (safe.length() > 180) safe = safe.substring(0, 180);
                f = createFunction(a, safe);
            } catch (Exception e) { f = null; }
            if (f == null) { failed++; continue; }
            try {
                DecompileResults res = di.decompileFunction(f, timeout, monitor);
                if (res != null && res.decompileCompleted()) {
                    pw.println("/* " + asm + "  |  " + label + "  |  RVA 0x" + Long.toHexString(rva) + " */");
                    pw.println(res.getDecompiledFunction().getC());
                    pw.println();
                    done++;
                } else {
                    failed++;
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
            if (n % 500 == 0) {
                long el = (System.currentTimeMillis() - t0) / 1000;
                println("progress n=" + n + " done=" + done + " failed=" + failed + " skipped=" + skipped
                        + " elapsed=" + el + "s rate=" + String.format("%.1f", n / (double) Math.max(1, el)) + "/s");
                pw.flush();
            }
        }
        pw.close();
        println("PART DONE done=" + done + " failed=" + failed + " skipped=" + skipped
                + " elapsed=" + ((System.currentTimeMillis() - t0) / 1000) + "s");
    }
}
