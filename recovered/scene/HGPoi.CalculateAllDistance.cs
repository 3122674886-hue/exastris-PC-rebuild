// assembly: Assembly-CSharp.dll
// RVA: 0x02EEB924
// signature: public void CalculateAllDistance();
// source: pseudo/Assembly-CSharp.dll.c L3082636-L3082674 (q=OK) + disasm/Assembly-CSharp.dll.asm L233314-L233355
// confidence: high
//
// Fills HGPoi.hlodDistance (+0x24) once, at load time. Note this is NOT a function of the
// viewer: it is the distance of the POI's oriented-bounds centre from the world origin plus
// a per-POI chunk offset. The streaming manager adds the viewer-relative part elsewhere
// (see HGPoi.UpdatePoi, which compares squared distances against this value).
//
// Recovered body:
//     if (string.IsNullOrEmpty(this.pathHlod)) { this.hlodDistance = 0f; return; }
//     Vector3 c = this.orientedBounds.center;
//     this.hlodDistance = c.magnitude + this.chunkHlodDistance;
//
// Evidence (disasm, exact):
//     L02EEB970 ldr x0, [x19, #0x18]        -> this.pathHlod
//     L02EEB978 bl 0x470D87C                -> String.IsNullOrEmpty
//     L02EEB980 str wzr, [x19, #0x24]       -> hlodDistance = 0
//     L02EEB990 bl 0x2AA218C                -> OrientedBounds.get_center -> Vector3 in s0/s1/s2
//     L02EEB99C stp s0,s1,[sp] / str s2,[sp,#8]
//     L02EEBA4 bl 0x363D420                 -> Vector3.get_magnitude
//     L02EEBA8 ldr s1, [x19, #0x20]         -> chunkHlodDistance
//     L02EEBAC fadd s0, s0, s1 ; L02EEBB0 str s0, [x19, #0x24]
// The pseudo shows the same code plus dead `CONCAT44(param_2, uVar3)` locals; there is no
// viewPos parameter in either listing, so the stray float args are register noise.
// Field order comes from dump.cs (HGPoi: path, pathHlod, chunkHlodDistance, hlodDistance,
// orientedBounds, hlodUnloadOrientedBoundsList) -> 0x10/0x18/0x20/0x24/0x28/0x30.

namespace GameLogic
{
    public class HGPoi
    {
        // string path;                                    // +0x10
        // string pathHlod;                                // +0x18
        // float chunkHlodDistance;                        // +0x20
        // float hlodDistance;                             // +0x24
        // UnityEngine.OrientedBounds orientedBounds;      // +0x28
        // List<UnityEngine.OrientedBounds> hlodUnloadOrientedBoundsList; // +0x30

        public void CalculateAllDistance()
        {
            // UNVERIFIED (semantics only): the value is |orientedBounds.center| relative to
            // world origin, so it is only meaningful if the POI bounds are authored in the
            // same space as the origin. The arithmetic itself is fully confirmed.
            if (string.IsNullOrEmpty(this.pathHlod))
            {
                this.hlodDistance = 0f;
                return;
            }

            UnityEngine.Vector3 center = this.orientedBounds.center;
            this.hlodDistance = center.magnitude + this.chunkHlodDistance;
        }
    }
}
