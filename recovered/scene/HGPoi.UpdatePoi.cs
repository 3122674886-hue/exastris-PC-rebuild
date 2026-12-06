// assembly: Assembly-CSharp.dll
// RVA: 0x02EEB6F4
// signature: public HGPoiShowType UpdatePoi(UnityEngine.Vector3 viewPos);
// source: pseudo/Assembly-CSharp.dll.c (q=OK, 173 lines) + disasm/Assembly-CSharp.dll.asm L233229-L233313
// confidence: high
//
// Per-frame decision for one POI / HLOD volume: is the viewer inside it, near enough to it,
// or outside? The three-answer enum is what the streaming manager keys off.
//
//     enum HGPoiShowType { None = 0, Poi = 1, Hlod = 3 }   // dump.cs:403484
//
// Recovered body (instruction-exact, in evaluation order):
//     if (orientedBounds.Contains(viewPos))            return HGPoiShowType.Poi;
//     Vector3 c = orientedBounds.get_center();
//     float dx = viewPos.x - c.x, dy = ..., dz = ...;
//     if (dx*dx + dy*dy + dz*dz > hlodDistance * hlodDistance) return HGPoiShowType.None;
//     if (hlodUnloadOrientedBoundsList != null)
//     {
//         HGPoiShowType result = HGPoiShowType.Hlod;
//         foreach (OrientedBounds b in hlodUnloadOrientedBoundsList)
//             if (b.Contains(viewPos)) result = HGPoiShowType.None;   // any hit disables HLOD
//         return result;
//     }
//     return HGPoiShowType.Hlod;
//
// Evidence (disasm):
//     L02EEB7D4 bl 0x2AA24C4  -> OrientedBounds.Contains(&orientedBounds, viewPos)
//     L02EEB7DC orr w19,wzr,#1                     -> return 1
//     L02EEB7EC bl 0x2AA2114  -> OrientedBounds.get_center() -> s0,s1,s2
//     L02EEB7F0 ldr s3,[x19,#0x24]                 -> hlodDistance
//     L02EEB814 fmul s1,s3,s3 ; fcmp ; b.ls       -> if (distSq > hlodDistance^2) return 0
//     L02EEB828 ldr x0,[x19,#0x48] ; cbz          -> the unload-bounds list
//     L02EEB840 bl 0x4C372EC                      -> List<OrientedBounds>.GetEnumerator()
//     L02EEB860 orr w19,wzr,#3                     -> default result = Hlod
//     L02EEB890 bl 0x2AA24C4 ; L02EEB898 csel w19,wzr,w19,ne -> hit => None
//     L02EEB8A4 bl 0x2AC32CC  -> MoveNext ; L02EEB8BC bl 0x2AC32C8 -> Dispose
//
// CAVEAT (why the +0x48 offset is flagged): the dump.cs field list for HGPoi stops at
// orientedBounds (+0x28) and hlodUnloadOrientedBoundsList (+0x30), yet the loads here use
// +0x24 for hlodDistance (consistent) and +0x48 for the list (inconsistent by 0x18 = three
// Vector3/float fields). Either the field list is incomplete or the list is a different
// member. The list element size is 0x24+0x0c reads (q0/q1 with a +0xc reload), i.e. an
// OrientedBounds-like 36-byte struct, which matches OrientedBounds, so the *role* of the
// list is solid even though its name/offset is not.

namespace GameLogic
{
    public enum HGPoiShowType
    {
        None = 0,
        Poi = 1,
        Hlod = 3,
    }

    public class HGPoi
    {
        public string path;                              // +0x10
        public string pathHlod;                          // +0x18
        public float chunkHlodDistance;                  // +0x20
        public float hlodDistance;                       // +0x24
        public UnityEngine.OrientedBounds orientedBounds;// +0x28
        // UNVERIFIED: offset +0x48 observed in code, dump.cs names it hlodUnloadOrientedBoundsList
        public System.Collections.Generic.List<UnityEngine.OrientedBounds> hlodUnloadOrientedBoundsList;

        public HGPoiShowType UpdatePoi(UnityEngine.Vector3 viewPos)
        {
            if (this.orientedBounds.Contains(viewPos))
                return HGPoiShowType.Poi;

            UnityEngine.Vector3 center = this.orientedBounds.center;
            float dx = viewPos.x - center.x;
            float dy = viewPos.y - center.y;
            float dz = viewPos.z - center.z;

            if (dx * dx + dy * dy + dz * dz > this.hlodDistance * this.hlodDistance)
                return HGPoiShowType.None;

            if (this.hlodUnloadOrientedBoundsList != null)
            {
                HGPoiShowType kind = HGPoiShowType.Hlod;
                foreach (UnityEngine.OrientedBounds bounds in this.hlodUnloadOrientedBoundsList)
                {
                    if (bounds.Contains(viewPos))
                        kind = HGPoiShowType.None;   // any unload volume hit wins
                }
                return kind;
            }

            return HGPoiShowType.Hlod;
        }
    }
}
