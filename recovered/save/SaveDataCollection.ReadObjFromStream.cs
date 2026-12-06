// assembly: Assembly-CSharp.dll
// RVA: 0x02876F64
// signature: private static object ReadObjFromStream(System.IO.Stream readStream, int offset, int length, bool useCompression, bool useBinary, System.IO.MemoryStream cacheStream, byte[] buffer);
// source: disasm/Assembly-CSharp.dll.asm L1416555-L1416722 (pseudo: DECOMP FAILED)
// confidence: high
//
// Reads ONE save module out of the in-memory .save image and deserialises it with
// Sirenix Odin's `SerializationUtility.DeserializeValueWeak`. This is the function that
// ties together the known on-disk facts: the file is an in-memory byte array whose
// per-module regions are independent zstd frames (each region starts with 28 b5 2f fd),
// and the object graph inside is Odin binary (or Odin JSON when useBinary is false).
//
// Recovered body:
//     readStream.Seek(offset, SeekOrigin.Begin);
//     if (!useCompression)
//         return SerializationUtility.DeserializeValueWeak(readStream, !useBinary);
//     using (var slice = new SubReadOnlyStream(readStream, offset, length, leaveOpen:true))
//     using (var zstd = new ZstandardStream(slice, CompressionMode.Decompress, leaveOpen:true))
//     {
//         cacheStream.SetLength(0);
//         int n;
//         while ((n = zstd.Read(buffer, 0, buffer.Length)) != 0)
//             cacheStream.Write(buffer, 0, n);
//     }
//     cacheStream.Seek(0, SeekOrigin.Begin);
//     return SerializationUtility.DeserializeValueWeak(cacheStream, !useBinary);
//
// Evidence:
//     L02877020 readStream.Seek(sxtw offset, SeekOrigin.Begin)
//     L02877154/L02877180  tbz useCompression -> tail-call 0x424b3e0 with w1 = !useBinary
//     L02877060 bl 0x28A6DD0 -> new SubReadOnlyStream(readStream, offset, length, leaveOpen:true)
//     L02877088 bl 0x4F28750 -> new ZstandardStream(slice, (CompressionMode)0 = Decompress, leaveOpen:true)
//     L028770A4 cacheStream.SetLength(0)  [vtable 0x308]
//     L028770C4 buffer.Length (+0x18) then zstd.Read(buffer, 0, len)      [vtable 0x318]
//     L028770F0 cacheStream.Write(buffer, 0, n)                            [vtable 0x338]
//     L02877134 cacheStream.Seek(0, Begin); L0287714C bl 0x424B3E0 DeserializeValueWeak
//     L028771BC/L028771D8 Stream.Dispose on zstd then on the slice
// Note the deliberate detail: the outer stream was already seeked to `offset`, and the
// slice is created relative to it, so `offset` is applied twice on purpose (the slice
// re-seeks), harmless but worth keeping if you re-implement byte-identically.

namespace GameSerialize.Save
{
    public class SaveDataCollection
    {
        private static object ReadObjFromStream(
            System.IO.Stream readStream,
            int offset,
            int length,
            bool useCompression,
            bool useBinary,
            System.IO.MemoryStream cacheStream,
            byte[] buffer)
        {
            readStream.Seek(offset, System.IO.SeekOrigin.Begin);

            if (!useCompression)
                return Sirenix.Serialization.SerializationUtility.DeserializeValueWeak(readStream, !useBinary);

            using (var slice = new Everlasting.Core.SubReadOnlyStream(readStream, offset, length, true))
            using (var zstd = new Zstandard.ZstandardStream(slice, System.IO.Compression.CompressionMode.Decompress, true))
            {
                cacheStream.SetLength(0);

                int read;
                while ((read = zstd.Read(buffer, 0, buffer.Length)) != 0)
                    cacheStream.Write(buffer, 0, read);
            }

            cacheStream.Seek(0, System.IO.SeekOrigin.Begin);
            return Sirenix.Serialization.SerializationUtility.DeserializeValueWeak(cacheStream, !useBinary);
        }
    }
}
