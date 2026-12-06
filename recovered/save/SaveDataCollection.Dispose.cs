// assembly: Assembly-CSharp.dll
// RVA: 0x02877318
// signature: public virtual sealed void Dispose();
// source: disasm/Assembly-CSharp.dll.asm L1416052-L1416075 (pseudo: DECOMP FAILED)
// confidence: high
//
//     Dispose() => Reset();
//
// Nothing else. The iFix guard (patch id 0x3bcc) is the only code before the tail branch to
// Reset (0x028763E4); there is no partial-cleanup logic here.

namespace GameSerialize.Save
{
    public class SaveDataCollection : System.IDisposable
    {
        public void Dispose()
        {
            this.Reset();
        }
    }
}
