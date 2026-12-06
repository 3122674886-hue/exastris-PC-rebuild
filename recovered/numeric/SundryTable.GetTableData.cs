// assembly: Assembly-CSharp.dll
// RVA: 0x02302FDC
// signature: public static Everlasting.Config.SundryTable GetTableData(uint id);
// source: disasm/Assembly-CSharp.dll.asm L1732429-L1732484 (pseudo: absent for this method)
// confidence: high
//
// The one accessor every balance constant in the game goes through. `SundryTable` is a plain
// config row (Id, constant, parameter) and the whole table is a static
// Dictionary<uint, SundryTable> initialised by SundryTableLoader. Miss => null, no throw.
//
// Recovered body:
//     SundryTable row;
//     if (s_table == null) ThrowNullReference();      // the ldr x0,[x8,#8]; cbz path
//     return s_table.TryGetValue(id, out row) ? row : null;
//
// Evidence:
//     L02303050..L02303074  static-field preamble: class from 0x6918000+0xf40, static block
//                           at [type+0xb8], field at +0x8 -> the dictionary (first static field)
//     L0230307C cbz x0, 0x23030b4  -> null dictionary => runtime NullReferenceException
//     L02303088 x2 = sp+8          -> out parameter slot
//     L02303094 bl 0x4AB120C       -> Dictionary<uint,SundryTable>.TryGetValue
//     L023030A0 csel x0, x8, xzr, ne -> row when true, null when false
//     iFix patch id 0x6b2d.

namespace Everlasting.Config
{
    public class SundryTable
    {
        // uint Id; string constant; string parameter;

        private static System.Collections.Generic.Dictionary<uint, SundryTable> s_table;

        public static SundryTable GetTableData(uint id)
        {
            SundryTable row;
            return s_table.TryGetValue(id, out row) ? row : null;
        }
    }
}
