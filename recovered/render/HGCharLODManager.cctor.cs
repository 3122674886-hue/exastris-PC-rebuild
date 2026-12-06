// assembly: Assembly-CSharp.dll
// RVA: 0x02EE2EB0
// signature: private static void .cctor();
// source: pseudo/Assembly-CSharp.dll.c L3065962-L3066000 (q=OK)
// confidence: medium
//
// The static LOD tuning constants, recovered literally. Four writes into the class static
// block, no arithmetic:
//     static+0x00 = <a freshly constructed collection>   (the list of tracked LOD groups)
//     static+0x08 = 0x40400000  = 3.0f
//     static+0x0c = 1
//     static+0x10 = 0           (a bool field, written as a byte)
//
// The 3.0f is the same static the recycler compares against (see
// HGCharLODManager._RecycleResource), so it is the per-group distance budget in whatever
// unit the accumulation uses. The int 1 and bool 0 are a count/flag pair (likely
// "max concurrent LOD loads" and "dirty").
//
// Evidence:
//     L02FE2ED0..L02FE2EE8  seven metadata-init calls (0x15C8520) for the classes used below
//     class-init check on the source class, then
//     `**(undefined8 **)(cls + 0xb8) = uVar4;`                 -> static+0 stored (object)
//     `*(undefined4 *)(cls_b + 0xb8 + 8) = 0x40400000;`        -> 3.0f
//     `*(undefined4 *)(cls_b + 0xb8 + 0xc) = 0x1;`             -> 1
//     `*(undefined1 *)(cls_b + 0xb8 + 0x10) = 0;`              -> false
// Two different class pointers appear (PTR_DAT_06a0e4d8 and the local puVar1): the first
// write belongs to the collection's own class, the three scalar writes to HGCharLODManager.
// The pseudo does not preserve which is which, hence "medium".

namespace HGLod
{
    public class HGCharLODManager
    {
        private static System.Collections.Generic.List<object> s_lodGroups;  // static+0x00
        private static float s_distanceBudget = 3.0f;                        // static+0x08
        private static int s_maxLoadsPerFrame = 1;                           // static+0x0c
        private static bool s_dirty;                                          // static+0x10

        static HGCharLODManager()
        {
            // UNVERIFIED: element type of the collection; the ctor call is a generic
            // List/Dictionary instantiation whose symbol did not resolve.
            s_lodGroups = new System.Collections.Generic.List<object>();
            s_distanceBudget = 3.0f;
            s_maxLoadsPerFrame = 1;
            s_dirty = false;
        }
    }
}
