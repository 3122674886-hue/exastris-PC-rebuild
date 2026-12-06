// assembly: Assembly-CSharp.dll
// RVA: 0x02303258
// signature: public static float get_defencePercentage();
// source: disasm/Assembly-CSharp.dll.asm L1732577-L1732633 (pseudo: absent) ; tail L023032BC-L02303320 read directly
// confidence: high
//
// IMPORTANT NEGATIVE RESULT: this is not a formula. The "defence percentage" the battle
// code uses is a single static float field, written once by SundryTableLoader from the
// config table and read back verbatim. The same shape applies to get_defenceLevelConstant
// (int) and get_Damage_Random (int). So the damage model's tunables live in the table,
// not in code — searching the disassembly for a formula here will not find one.
//
// Recovered body:
//     EnsureClassInitialized();
//     return s_defencePercentage;
//
// Evidence (tail of the function):
//     L023032F4 ldr x0,[x19]        -> the SundryTable class
//     L023032F8 ldrb w8,[x0,#0x133]; tbz / class-init check + call 0x15C85D0
//     L02303310 ldr x8,[x0,#0xb8]   -> static fields block
//     L02303318 ldr s0,[x8,#0x20]   -> the float at static offset 0x20
//     L0230331C ret                 -> returns it unchanged
// No arithmetic anywhere in the function; the rest of the body is the iFix guard and the
// type-initialisation boilerplate. The static offset (0x20) implies it is the third static
// field of SundryTable after the Id->row dictionary, i.e. one backing field per constant.

namespace Everlasting.Config
{
    public class SundryTable
    {
        private static System.Collections.Generic.Dictionary<uint, SundryTable> s_table; // +0x08
        // private static float s_defencePercentage;                                     // +0x20

        public static float defencePercentage
        {
            get { return s_defencePercentage; }
        }

        // UNVERIFIED: field name only; offset and "no computation" are confirmed.
        private static float s_defencePercentage;
    }
}
