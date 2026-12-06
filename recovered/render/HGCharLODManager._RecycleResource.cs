// assembly: Assembly-CSharp.dll
// RVA: 0x02EE25F4
// signature: private void _RecycleResource(float distanceDelta);   (second arg is the manager)
// source: pseudo/Assembly-CSharp.dll.c L3063740-L3063836 (q=BAD, body readable despite the flag)
// confidence: medium
//
// The LOD "distance budget" recycler for characters. Two parallel lists live on the manager:
// the groups (+0x30) and a per-group accumulated float (+0x38). Walking BACKWARDS (that is
// what tells you it removes entries), each group either gets evicted or has the frame's
// distance delta added to its accumulator.
//
// Recovered shape:
//     var groups = this.groups;            // +0x30, List<T>
//     if (groups == null) return;
//     int n = groups.Count;                // List._size is +0x18
//     if (n < 1) return;
//     var acc = this.acc;                  // +0x38, List<float>  (parallel array)
//     for (int i = n - 1; i >= 0; --i)
//     {
//         var g = groups[i];
//         if (!Keep(g))            { RemoveAt(i); continue; }   // first test
//         float d = acc[i];
//         if (s_recycleDistance < d) { RemoveAt(i); continue; } // 3.0f from .cctor
//         acc[i] = d + distanceDelta;
//     }
//
// Evidence:
//     L02FE2604 ldr x5,[x2,#0x30] ; cbz -> groups
//     L02FE2614 ldr w2,[x5,#0x18]        -> Count (List._size)
//     L02FE2634 uVar9 = groups._items[n-1+i]            (List._items is +0x10)
//     L02FE2650 bl 0x2BA1BF4             -> predicate on the group; false => RemoveAt
//     L02FE2664 ldr x5,[x2,#0x38]        -> the parallel float list
//     L02FE269C ldr s, [items + 4*(i+n-1)]   ... ldr s0,[static+0x8] ; fcmp
//                                        -> if (staticFloat < acc[i]) RemoveAt  (recycle)
//     L02FE26CC bl 0x4E9F11C             -> List<float> set_Item(i, f + distanceDelta)
//     bounds checks call 0x39DB620 (throw helper), i.e. real List<T> indexing
// The static float compared against is static+0x8, which HGCharLODManager..cctor sets to
// 0x40400000 = 3.0f. So: an entry whose accumulator exceeded 3.0 is recycled this frame.
//
// NOT verified: the predicate at 0x2BA1BF4 (symbol missing from rva2sym) — it is the
// per-group "may still be used" test, not necessarily named Keep.

namespace HGLod
{
    public class HGCharLODManager
    {
        private static float s_recycleDistance = 3.0f;   // static+0x8, set in .cctor

        private System.Collections.Generic.List<object> groups;      // +0x30
        private System.Collections.Generic.List<float> accumulated;   // +0x38

        private void _RecycleResource(float distanceDelta)
        {
            var groups = this.groups;
            if (groups == null)
                return;

            int count = groups.Count;
            if (count < 1)
                return;

            var acc = this.accumulated;
            for (int i = count - 1; i >= 0; --i)
            {
                if (!LodGroupStillUsesResource(groups[i]))
                {
                    groups.RemoveAt(i);
                    continue;
                }

                float d = acc[i];
                if (s_recycleDistance < d)
                {
                    groups.RemoveAt(i);
                    continue;
                }

                acc[i] = d + distanceDelta;
            }
        }

        // UNVERIFIED: RVA 0x2BA1BF4; name and exact semantics reconstructed.
        private static bool LodGroupStillUsesResource(object group)
        {
            throw new System.NotImplementedException("unverified: predicate at 0x2BA1BF4");
        }
    }
}
