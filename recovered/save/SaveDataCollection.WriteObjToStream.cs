// assembly: Assembly-CSharp.dll
// RVA: 0x02877938
// signature: private static void WriteObjToStream(SaveData data, System.IO.Stream writeStream, bool useCompression, bool useBinary);
// source: disasm/Assembly-CSharp.dll.asm L1416440-L1416554 (pseudo: BAD - halt_baddata)
// confidence: low
//
// The write side of ReadObjFromStream: captures (data, writeStream, useBinary) into a
// compiler display class and hands the actual serialisation to the generated local
// function <WriteObjToStream>g__SerializeAndWrite|22_0 (RVA 0x02877BD0). When
// useCompression is on, a ZstandardStream in Compress mode is opened over writeStream
// first, so each module becomes its own zstd frame.
//
// What is certain from the instruction stream:
//   - the four parameters are captured together with a `bool` at display-class+0x18 and
//     a slot at +0x10 that receives the deserialised value (0x28779E0..L02877ACC)
//   - when useBinary, `new ZstandardStream(writeStream, (CompressionMode)0, leaveOpen:true)`
//     is created and the local function is called with it (L02877A74..L02877A84), then the
//     stream is disposed twice (vtable 0x278 + Stream.Dispose)
//   - otherwise the object is serialised to an in-memory buffer first via
//     SerializationUtility.DeserializeValueWeak (L02877AC4) and the local function is called
//     with the original writeStream (L02877AE0)
//
// WHY LOW CONFIDENCE: the body compares the FIRST ARGUMENT (w22 = low word of x22, set by
// `mov x22, x0`) against 1, 2 and 3 (L028779DC, L02877A00, L02877A44). A SaveData object
// reference cannot hold those values, so either the discarded-object/1-2-3 path belongs to a
// merged/identical method body that the dumper also mapped to this RVA, or `data` is not
// what the signature says. Do not implement from this file without re-checking against a
// second source; it is included because it documents the zstd-per-module write path.

namespace GameSerialize.Save
{
    public class SaveDataCollection
    {
        private static void WriteObjToStream(
            SaveData data,
            System.IO.Stream writeStream,
            bool useCompression,
            bool useBinary)
        {
            throw new System.NotImplementedException(
                "unverified: first-argument discriminant cmp w22,#1/#2/#3 vs a SaveData reference; " +
                "see header. Known-good part: modules are written through " +
                "<WriteObjToStream>g__SerializeAndWrite|22_0 (RVA 0x02877BD0), optionally wrapped in a " +
                "ZstandardStream(CompressionMode.Compress, leaveOpen:true).");
        }
    }
}
