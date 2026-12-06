// assembly: Assembly-CSharp.dll
// RVA: 0x01A621F8
// signature: public static int get_defenceLevelConstant();
// source: pseudo/Assembly-CSharp.dll.c L310183-L310202 (q=OK)
// confidence: high
//
// The "defence level constant" the battle maths divides by is ALSO a static scalar, but note
// the owning class: `SundryTableLoader`, not `SundryTable`. So there are two static blocks:
//   - SundryTableLoader  holds the values as loaded from the config table (this one, +0x118)
//   - SundryTable        exposes them as properties from its own statics (+0x20, +0x54, ...)
// i.e. the loader copies table -> statics at boot, and the getters are pure field reads.
//
// Recovered body:
//     EnsureClassInitialized();
//     return s_defenceLevelConstant;      // SundryTableLoader static block + 0x118
//
// Evidence:
//     ldr x2,[cls+0xb8]  -> SundryTableLoader static fields
//     ldr w0,[x2,#0x118] -> int
//     ret
// No arithmetic, no table lookup at call time.

namespace Everlasting.Config
{
    public class SundryTableLoader
    {
        private static int s_defenceLevelConstant;   // static+0x118

        public static int defenceLevelConstant
        {
            get { return s_defenceLevelConstant; }
        }
    }
}
