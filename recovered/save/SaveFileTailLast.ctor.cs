// assembly: Assembly-CSharp.dll
// RVA: 0x02876004
// signature: public SaveFileTailLast();
// source: pseudo/Assembly-CSharp.dll.c L2214373-L2214395 (q=OK)
// confidence: high
//
// A brand-new save is stamped with the CURRENT save version and defaults to binary Odin
// encoding. This is the only place the version number enters a save that is written for the
// first time, so it decides which reader branch an old build will take.
//
// Recovered body:
//     this.version   = SaveConfig.NewstSaveVersion;   // +0x18
//     this.useBinary = true;                          // +0x1c
//     // everything else stays zeroed by the allocator
//
// Evidence:
//     bl GameSerialize.Save.SaveConfig::get_NewstSaveVersion  -> eax stored at +0x18
//     strb #1 -> [this+0x1c]                                  -> useBinary = true
//     the 16-byte aggregate return is the async/cctor plumbing artifact, not a real return
// Observed versions in the shipped saves are 4 (33 files) and 2 (1 file), so
// SaveConfig.NewstSaveVersion == 4 in this build. See recovered/save/SaveFileTailLast.Write.cs
// for the on-disk layout.

namespace GameSerialize.Save
{
    public class SaveFileTailLast
    {
        public long headerLength;               // +0x10
        public int version;                     // +0x18
        public bool useBinary;                  // +0x1c
        public bool useCompression;             // +0x1d
        public long fileSizeExceptTailLast;     // +0x20
        public long unixTimeStamp;              // +0x28
        public long Size;                       // +0x30

        public SaveFileTailLast()
        {
            this.version = SaveConfig.NewstSaveVersion;   // == 4 in this build
            this.useBinary = true;
        }
    }
}
