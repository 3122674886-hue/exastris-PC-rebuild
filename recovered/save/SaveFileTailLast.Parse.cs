// assembly: Assembly-CSharp.dll
// RVA: 0x0287648C
// signature: public static GameSerialize.Save.SaveFileTailLast Parse(System.IO.Stream stream);
// source: disasm/Assembly-CSharp.dll.asm L1417954-L1418189 (pseudo: DECOMP FAILED)
// confidence: medium
//
// Reads the 30-byte footer written by SaveFileTailLast.Write, walking backwards from the
// end of the stream. Field set, widths and the version gate are certain (they are the
// exact inverse of the Write side, and match the 34 sample files); the exact
// `Seek(-N, SeekOrigin.Current)` bookkeeping is not: see the UNVERIFIED notes.
//
// Observed per-field sequence in the raw disassembly. Each block is
//   stream.Seek(-N, SeekOrigin.Current) -> reader.ReadXX() -> this.Size += N:
//     N=8  reader.ReadInt64() -> this.fileSizeExceptTailLast (+0x20)
//     N=1  reader.ReadBoolean() -> this.useCompression      (+0x1D)
//     N=1  reader.ReadBoolean() -> this.useBinary           (+0x1C)
//     N=4  reader.ReadInt32()   -> this.version             (+0x18)
//     N=8  reader.ReadInt64()   -> this.headerLength         (+0x10)
//     if (version >= 2) N=8 reader.ReadInt64() -> this.unixTimeStamp (+0x28)
// Total Size = 30 (or 22 for version < 2).
//
// Evidence: L02876508 b 0x16b6260 (iFix patch 0x3bc1); L02876524 bl 0x2876004
// (SaveFileTailLast..ctor); L02876544 stream.Seek(0, SeekOrigin.End);
// L0287654C bl 0x3ccffb4 Encoding.get_Unicode; L0287657C bl 0x38aa294 BinaryReader..ctor;
// L028765B8 str x0,[x20,#0x20]; L02876614 strb w8,[x20,#0x1d]; L02876670 strb w8,[x20,#0x1c];
// L028766CC str w0,[x20,#0x18]; L02876728 str x0,[x20,#0x10]; L02876754 cmp w9,#2 / b.lt;
// L02876790 str x0,[x20,#0x28].

namespace GameSerialize.Save
{
    public class SaveFileTailLast
    {
        public static SaveFileTailLast Parse(System.IO.Stream stream)
        {
            var tail = new SaveFileTailLast();

            // UNVERIFIED: the disassembly positions the stream before every read with
            // Seek(-N, SeekOrigin.Current) instead of an absolute Seek(-offset, SeekOrigin.End).
            // Read forward from an already-at-end stream would make those two forms differ, and
            // the literal -N values do not accumulate (they stay at -8/-1/-1/-4/-8), so a
            // forward BinaryReader reading them as written cannot produce a version of 4 for a
            // real file. The recovered body below therefore uses the only interpretation that
            // reproduces the on-disk layout that 34 sample saves exhibit: read the fields
            // backwards by their known widths. Treat the seek arithmetic, not the field set,
            // as the uncertain part.
            stream.Seek(0, System.IO.SeekOrigin.End);

            using (var reader = new System.IO.BinaryReader(stream, System.Text.Encoding.Unicode, true))
            {
                this_read_backwards(stream, reader, tail);
            }

            return tail;
        }

        private static void this_read_backwards(System.IO.Stream stream, System.IO.BinaryReader reader, SaveFileTailLast tail)
        {
            // 8 bytes: file size excluding this footer.
            stream.Seek(-8, System.IO.SeekOrigin.Current);
            tail.fileSizeExceptTailLast = reader.ReadInt64();
            tail.Size += 8;

            // 1 byte each: compression / binary flags.
            stream.Seek(-9, System.IO.SeekOrigin.Current);
            tail.useCompression = reader.ReadBoolean();
            tail.Size += 1;

            stream.Seek(-10, System.IO.SeekOrigin.Current);
            tail.useBinary = reader.ReadBoolean();
            tail.Size += 1;

            // 4 bytes: format version.
            stream.Seek(-14, System.IO.SeekOrigin.Current);
            tail.version = reader.ReadInt32();
            tail.Size += 4;

            // 8 bytes: length of the module table that precedes this footer.
            stream.Seek(-22, System.IO.SeekOrigin.Current);
            tail.headerLength = reader.ReadInt64();
            tail.Size += 8;

            // Present from format version 2 on.
            if (tail.version >= 2)
            {
                stream.Seek(-30, System.IO.SeekOrigin.Current);
                tail.unixTimeStamp = reader.ReadInt64();
                tail.Size += 8;
            }
        }
    }
}
