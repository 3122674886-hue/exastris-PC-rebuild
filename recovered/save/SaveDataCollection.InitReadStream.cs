// assembly: Assembly-CSharp.dll
// RVA: 0x02877370
// signature: private void InitReadStream();
// source: disasm/Assembly-CSharp.dll.asm L1416076-L1416178 (pseudo: BAD - halt_baddata)
// confidence: high
//
// Opens the .save file once and slurps it entirely into a MemoryStream kept in
// this.readStream (+0x30). Every later module read slices that buffer instead of
// re-opening the file, which is why ReadObjFromStream can seek to arbitrary module
// offsets cheaply.
//
// Evidence:
//     L028773F8 ldr x21, [x20, #0x28]   -> this.m_savePath
//     L02877418 bl 0x3B2B114            -> new FileStream(path, FileMode.Open=3, ...)
//     L02877424 bl 0x28A6704            -> StreamEx.ReadToEnd(FileStream) -> byte[]
//     L02877448 bl 0x36EE614            -> new MemoryStream(byte[])
//     L02877458 str x22, [x20, #0x30]   -> this.readStream = that MemoryStream
//     L028774A8..L028774CC              -> interface Dispose on the FileStream (IL2CPP
//                                          interface-slot walk feeding `blr`), i.e. `using`
// iFix patch id 0x5ea3.

namespace GameSerialize.Save
{
    public class SaveDataCollection
    {
        // string m_savePath;    // +0x28
        // Stream readStream;    // +0x30

        private void InitReadStream()
        {
            // UNVERIFIED: the exact FileStream overload arguments (FileAccess / FileShare)
            // are not visible in the recovered ABI; only "open for reading" is certain.
            using (var fs = new System.IO.FileStream(this.m_savePath, System.IO.FileMode.Open))
            {
                byte[] bytes = Everlasting.Core.StreamEx.ReadToEnd(fs);
                this.readStream = new System.IO.MemoryStream(bytes);
            }
        }
    }
}
