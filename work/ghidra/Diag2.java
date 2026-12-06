// Diagnose per-method pipeline for a small sample.
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.SourceType;
import java.io.*;
import java.util.*;

public class Diag2 extends GhidraScript {
    public void run() throws Exception {
        String[] a = getScriptArgs();
        String tsv = a[0];
        int start = Integer.parseInt(a[1]);
        int count = Integer.parseInt(a[2]);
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
        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        long base = currentProgram.getImageBase().getOffset();
        int ok = 0, fnNull = 0, decFail = 0;
        for (int i = start; i < start + count && i < rvas.size(); i++) {
            long rva = rvas.get(i)[0];
            long nxt = (i + 1 < rvas.size()) ? rvas.get(i + 1)[0] : rva + 0x400;
            long len = nxt - rva;
            if (len < 4) len = 4;
            if (len > 0x4000) len = 0x4000;
            Address ad = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(base + rva);
            Address end = ad.add(len - 1);
            long t = System.currentTimeMillis();
            int insBefore = 0;
            try {
                ghidra.app.cmd.disassemble.DisassembleCommand d =
                    new ghidra.app.cmd.disassemble.DisassembleCommand(ad, new AddressSet(ad, end), true);
                d.applyTo(currentProgram, monitor);
            } catch (Exception e) { println("dis-ex " + e); }
            long tDis = System.currentTimeMillis() - t;
            Function f = getFunctionAt(ad);
            boolean existed = f != null;
            if (f == null) { try { f = createFunction(ad, null); } catch (Exception e) { f = null; } }
            long tFn = System.currentTimeMillis() - t;
            if (f == null) { fnNull++; println(i + " rva=0x" + Long.toHexString(rva) + " FUNC NULL dis=" + tDis + "ms"); continue; }
            println("BEFORE " + i + " 0x" + Long.toHexString(rva) + " body=" + f.getBody().getNumAddresses());
            long t2 = System.currentTimeMillis();
            DecompileResults res = null;
            try { res = di.decompileFunction(f, 20, monitor); } catch (Exception e) { }
            long tDec = System.currentTimeMillis() - t2;
            boolean good = res != null && res.decompileCompleted();
            if (good) { ok++; } else {
                decFail++;
                println("RECREATE after " + i + " err=" + (res == null ? "null" : res.getErrorMessage()));
                try { di.dispose(); } catch (Exception e) { }
                di = new DecompInterface();
                di.openProgram(currentProgram);
            }
            if (i < start + 12 || !good) {
                println(i + " rva=0x" + Long.toHexString(rva) + " existed=" + existed
                    + " body=" + f.getBody().getNumAddresses()
                    + " dis=" + tDis + "ms fn=" + (tFn - tDis) + "ms dec=" + tDec + "ms ok=" + good
                    + (good ? "" : " msg=" + (res == null ? "null" : res.getErrorMessage())));
            }
        }
        println("SUMMARY ok=" + ok + " funcNull=" + fnNull + " decFail=" + decFail);
    }
}
