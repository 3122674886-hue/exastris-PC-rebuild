// assembly: Assembly-CSharp.dll
// RVA: 0x02303CE8
// signature: public static int get_Damage_Random();
// source: disasm/Assembly-CSharp.dll.asm L1733280-L1733332 (pseudo: none)
// confidence: high
//
// Same shape as get_defencePercentage: a static config field read verbatim, no arithmetic.
// The value is the damage roll's random range width (or the +/- spread) pulled from the
// Sundry config table by SundryTableLoader.
//
// Recovered body:
//     EnsureClassInitialized();
//     return s_damageRandom;      // static block + 0x54
//
// Evidence:
//     L02303DA0 ldr x8,[x0,#0xb8]   -> SundryTable static fields block
//     L02303DA8 ldr w0,[x8,#0x54]   -> int at static offset 0x54
//     L02303DB0 ret                 -> returned unchanged
// (The other exit, L02303D40 b 0x1646E68, is the iFix patched tail call.)
//
// CROSS-REFERENCE worth keeping: get_defencePercentage reads static+0x20 (float) and this
// reads static+0x54 (int). Static offsets therefore map the config table's field order, and
// any "where is the damage formula" question is answered by: it is not in code, it is a
// table of scalars, one static field each.

namespace Everlasting.Config
{
    public class SundryTable
    {
        private static int s_damageRandom;   // static+0x54

        public static int Damage_Random
        {
            get { return s_damageRandom; }
        }
    }
}
