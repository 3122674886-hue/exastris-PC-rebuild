import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;

public class Diag extends GhidraScript {
    public void run() throws Exception {
        String[] args = getScriptArgs();
        long rva = Long.parseLong(args[0].substring(2), 16);
        int n = Integer.parseInt(args[1]);
        long base = currentProgram.getImageBase().getOffset();
        Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(base + rva);
        Address end = a.add(n - 1);
        ghidra.app.cmd.disassemble.DisassembleCommand d =
            new ghidra.app.cmd.disassemble.DisassembleCommand(a, new AddressSet(a, end), true);
        d.applyTo(currentProgram, monitor);
        println("--- disassembly from " + a);
        Instruction ins = getInstructionAt(a);
        int c = 0;
        while (ins != null && c < 14) {
            println(ins.getAddress() + "  " + ins.toString());
            ins = ins.getNext();
            c++;
        }
        Function f = getFunctionAt(a);
        if (f == null) { f = createFunction(a, null); }
        println("function=" + (f == null ? "null" : f.getName()) + " body=" + (f == null ? "-" : f.getBody().toString()));
        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        DecompileResults res = di.decompileFunction(f, 60, monitor);
        println(res.decompileCompleted() ? res.getDecompiledFunction().getC() : "DECOMP FAILED");
    }
}
