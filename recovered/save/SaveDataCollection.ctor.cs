// assembly: Assembly-CSharp.dll
// RVA: 0x02877CB0
// signature: public SaveDataCollection();
// source: disasm/Assembly-CSharp.dll.asm L1416723-L1416754 (pseudo: 20 lines, construct-only)
// confidence: medium
//
// Allocates the two footer objects and leaves the collections null until a read or write
// primes them: note that Reset() (RVA 0x028763E4) calls saveDataDic.Clear() unconditionally,
// so a fresh SaveDataCollection would throw if Reset were called before a load.
//
// Recovered body:
//     this.fileTail     = new SaveFileTail();        // +0x10
//     this.fileTailLast = new SaveFileTailLast();    // +0x18
//
// Evidence:
//     two `bl 0x15C85EC` (il2cpp_codegen_object_new) calls on the classes behind
//     0x68EF000+0xEA0 and 0x6916000+0xD90, each followed by its ctor;
//     static-init guards (0x15C8520) for exactly those two classes
//     (SaveFileTail's own ctor is not in the RVA table, so its body is empty anyway)
//
// UNVERIFIED: which of the two classes maps to which field; the order of the two allocations
// suggests fileTail then fileTailLast, matching declaration order in dump.cs, but the class
// pointers were not resolved against the class table.

namespace GameSerialize.Save
{
    public class SaveDataCollection : System.IDisposable
    {
        private SaveFileTail fileTail;          // +0x10
        private SaveFileTailLast fileTailLast;  // +0x18
        private System.Collections.Generic.Dictionary<int, SaveData> saveDataDic;  // +0x20
        private string m_savePath;                                                 // +0x28
        private System.IO.Stream readStream;                                       // +0x30

        public SaveDataCollection()
        {
            this.fileTail = new SaveFileTail();
            this.fileTailLast = new SaveFileTailLast();
        }
    }
}
