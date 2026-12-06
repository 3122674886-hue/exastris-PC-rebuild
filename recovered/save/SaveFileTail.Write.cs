// assembly: Assembly-CSharp.dll
// RVA: 0x0287A734
// signature: public void Write(System.IO.Stream stream, GameSerialize.Save.SaveFileTailLast tailLast, bool useBinary);
// source: disasm/Assembly-CSharp.dll.asm L1417841-L1417913 (pseudo present but BAD: "halt_baddata" after the prologue)
// confidence: high
//
// Appends this SaveFileTail (the module table: Dictionary<int, SaveModuleInfo>) to the end
// of the stream and records its byte length in tailLast.headerLength. That length is what
// makes the table findable on load: fileLength - 30 (footer) - headerLength = table start.
//
// Evidence:
//     L0287A7C0 cbz x20 -> null stream check (throw helper 0x15c85f4)
//     L0287A7D8 stream.Seek(0, SeekOrigin.End)
//     L0287A7E8 ldp x9,x1,[x8,#0x1d8] -> stream.get_Position()  (x23 = tableStart)
//     L0287A7F8 strb w8,[x19,#0x1c]   -> tailLast.useBinary = useBinary
//     L0287A820 bl 0x4260fc8          -> Serialize(this, stream, !useBinary, null, <generic MethodInfo>)
//     L0287A82C stream.get_Position() -> end
//     L0287A838 str x8,[x19,#0x10]    -> tailLast.headerLength = end - tableStart
//
// The callee at 0x4260fc8 has no entry in methods.tsv (it is a generic instantiation /
// adjustor thunk, the class-name in the .asm is only "..."): its exact name is unknown,
// but its arity and argument use identify it as the shared reflective serializer that
// SaveFileTailLast uses too (it writes the UTF-16 type/field metadata observed at the
// head of the module table, e.g. "GameSerialize.Save.SaveFileTail, Assembly-CSharp").

namespace GameSerialize.Save
{
    public class SaveFileTail
    {
        // System.Collections.Generic.Dictionary<int, GameSerialize.Save.SaveModuleInfo> moduleInfos;  // +0x10

        public void Write(System.IO.Stream stream, SaveFileTailLast tailLast, bool useBinary)
        {
            if (stream == null)
                throw new System.NullReferenceException();

            stream.Seek(0, System.IO.SeekOrigin.End);
            long tableStart = stream.Position;

            tailLast.useBinary = useBinary;

            // UNVERIFIED: callee symbol. Signature recovered from argument setup only:
            //   Serialize(object graph, Stream stream, bool useJson, object unused, MethodInfo)
            // The `!useBinary` inversion is literal in the disassembly (`mvn w8, w22; and w2, w8, #1`).
            Serializer.Serialize(this, stream, !useBinary);

            tailLast.headerLength = stream.Position - tableStart;
        }
    }
}
