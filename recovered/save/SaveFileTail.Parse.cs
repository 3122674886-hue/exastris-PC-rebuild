// assembly: Assembly-CSharp.dll
// RVA: 0x02876838
// signature: public static GameSerialize.Save.SaveFileTail Parse(System.IO.Stream stream, GameSerialize.Save.SaveFileTailLast tailLast);
// source: disasm/Assembly-CSharp.dll.asm L1417786-L1417840 (pseudo: DECOMP FAILED)
// confidence: high
//
// Locates and reads the module table. The offset arithmetic is the whole point of the
// format and is reproduced exactly:
//
//     stream.Seek(-(tailLast.headerLength + tailLast.Size), SeekOrigin.End);
//     return Deserialize<SaveFileTail>(stream, useJson: !tailLast.useBinary);
//
// i.e. the table sits immediately before the footer: [module data][module table][footer].
// tailLast.Size is the footer's own byte length (30 for the samples), tailLast.headerLength
// the table length.
//
// Evidence:
//     L028768AC cbz x19 / cbz x20                -> null checks (tailLast, stream)
//     L028768B8 ldr x9, [x19, #0x10]             -> tailLast.headerLength
//     L028768BC ldr x10, [x19, #0x30]            -> tailLast.Size
//     L028768CC add x8, x10, x9 ; L028768D0 neg x1, x8 ; w2 = 2
//     L028768D8 blr vtable[0x2f8]                -> stream.Seek(-(headerLength + Size), SeekOrigin.End)
//     L028768E0 ldrb w8, [x19, #0x1c]            -> tailLast.useBinary, then eor w1, w8, #1
//     L02876904 b 0x425f784                      -> tail-call Deserialize<SaveFileTail>(stream, useJson)
//
// The callee 0x425f784 is not in methods.tsv (generic instantiation thunk); it is the
// counterpart of the serializer used by SaveFileTail.Write, so the body of the table is
// the reflective encoding of Dictionary<int, SaveModuleInfo> (UTF-16 type and field names
// were confirmed in tmp/ref/saves/AutoSaveFile0.save at offset 12446).

namespace GameSerialize.Save
{
    public class SaveFileTail
    {
        public static SaveFileTail Parse(System.IO.Stream stream, SaveFileTailLast tailLast)
        {
            if (tailLast == null || stream == null)
                throw new System.NullReferenceException();

            long tableLength = tailLast.headerLength + tailLast.Size;
            stream.Seek(-tableLength, System.IO.SeekOrigin.End);

            // UNVERIFIED: callee symbol; recovered as the Deserialize counterpart of
            // SaveFileTail.Write's serializer, with the same `!useBinary` inversion.
            return Serializer.Deserialize<SaveFileTail>(stream, !tailLast.useBinary);
        }
    }
}
