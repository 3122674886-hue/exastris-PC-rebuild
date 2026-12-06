// assembly: Assembly-CSharp.dll
// RVA: 0x0287A864
// signature: public void Write(System.IO.Stream stream, bool usePreUnixTimeStamp, long preUnixTimeStamp);
// source: disasm/Assembly-CSharp.dll.asm L1418190-L1418307 (pseudo: DECOMP FAILED)
// confidence: high
//
// Writes the fixed 30-byte save footer ("tail last") that terminates every .save file.
// This function is the reason the whole save format can be read without guessing: it
// fixes both the field order and the byte widths, and all four facts below were
// re-verified against the 34 sample files in tmp/ref/saves/*.save.
//
// Byte order actually emitted (little endian, trailing end of the file):
//     if (version >= 2)  long unixTimeStamp        // 8
//                        long headerLength         // 8   size of the module table
//                        int  version              // 4
//                        bool useBinary            // 1
//                        bool useCompression       // 1
//                        long fileSizeExceptTailLast // 8  == file length - 30
// Total = 30 bytes (22 when version < 2). Verified: for every sample file,
// fileSizeExceptTailLast == fileLength - 30, and (fileLength - 30 - headerLength) always
// lands exactly on the module table, which starts with byte 0x02 followed by int32 47.
//
// Evidence (key lines):
//     L0287A8FC ldp x9, x1, [x8, #0x1d8] / blr  -> stream.get_Position() -> this+0x20
//     L0287A910 bl 0x26c1fb4                     -> TimeUtils.get_UnixTimeStamp()
//     L0287A950 bl 0x38abd7c                     -> new BinaryWriter(stream, Encoding.Unicode, leaveOpen=true)
//     L0287A938 bl 0x3ccffb4                     -> Encoding.get_Unicode
//     L0287A96C writer.Seek(0, SeekOrigin.End)
//     L0287A990 writer.Write((long)unixTimeStamp)          [only if version >= 2]
//     L0287A9A8 writer.Write((long)headerLength)
//     L0287A9C0 writer.Write((int)version)
//     L0287A9D4 writer.Write((bool)useBinary)
//     L0287A9E8 writer.Write((bool)useCompression)
//     L0287AA00 writer.Write((long)fileSizeExceptTailLast)
//     L0287AA10 writer.Flush();  L0287AA2C b 0x38abf3c -> BinaryWriter.Dispose()

namespace GameSerialize.Save
{
    public class SaveFileTailLast
    {
        // long headerLength;          // +0x10
        // int  version;               // +0x18
        // bool useBinary;             // +0x1C
        // bool useCompression;        // +0x1D
        // long fileSizeExceptTailLast;// +0x20
        // long unixTimeStamp;         // +0x28
        // long Size;                  // +0x30 (bytes consumed by the footer)

        public void Write(System.IO.Stream stream, bool usePreUnixTimeStamp, long preUnixTimeStamp)
        {
            this.fileSizeExceptTailLast = stream.Position;

            if (!usePreUnixTimeStamp)
                preUnixTimeStamp = TimeUtils.UnixTimeStamp;

            this.unixTimeStamp = preUnixTimeStamp;

            using (var writer = new System.IO.BinaryWriter(stream, System.Text.Encoding.Unicode, true))
            {
                writer.Seek(0, System.IO.SeekOrigin.End);

                if (this.version >= 2)
                    writer.Write(this.unixTimeStamp);

                writer.Write(this.headerLength);
                writer.Write(this.version);
                writer.Write(this.useBinary);
                writer.Write(this.useCompression);
                writer.Write(this.fileSizeExceptTailLast);
                writer.Flush();
            }
        }
    }
}
