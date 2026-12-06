// assembly: Assembly-CSharp.dll
// RVA: 0x028763E4
// signature: public void Reset();
// source: disasm/Assembly-CSharp.dll.asm L1416179-L1416221 (pseudo: DECOMP FAILED)
// confidence: high
//
// Tears the collection back down to "never loaded": drops every cached module object, drops
// the path, and closes the in-memory view of the file. It does NOT touch the file itself.
//
// Recovered body:
//     this.saveDataDic.Clear();          // +0x20, throws NRE if the dict is still null
//     this.m_savePath = null;            // +0x28
//     if (this.readStream != null) this.readStream.Dispose();   // +0x30
//     this.readStream = null;
//
// Evidence:
//     L02876448 ldr x0,[x19,#0x20] ; cbz -> the dictionary; the null case branches to the
//                                        runtime throw helper 0x15C85F4 (no guard, plain call)
//     L0287645C bl 0x4935438             -> Dictionary<int,SaveData>.Clear()
//     L02876464 str xzr,[x19,#0x28]      -> m_savePath = null
//     L02876460 ldr x0,[x19,#0x30] ; cbz -> readStream
//     L02876474 bl 0x47064E8             -> Stream.Dispose
//     L02876478 str xzr,[x19,#0x30]      -> readStream = null
// iFix patch id 0x3bc0.
// Note fileTail (+0x10) / fileTailLast (+0x18) are deliberately left alone, so a Reset
// collection keeps the parsed footer and can be re-read from the same file.

namespace GameSerialize.Save
{
    public class SaveDataCollection
    {
        private System.Collections.Generic.Dictionary<int, SaveData> saveDataDic;  // +0x20
        private string m_savePath;                                                 // +0x28
        private System.IO.Stream readStream;                                       // +0x30

        public void Reset()
        {
            this.saveDataDic.Clear();
            this.m_savePath = null;

            if (this.readStream != null)
                this.readStream.Dispose();

            this.readStream = null;
        }
    }
}
