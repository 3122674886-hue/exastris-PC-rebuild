// assembly: Assembly-CSharp.dll
// RVA: 0x1DD18D0
// signature: public static UnityEngine.Vector3 GetScenePos(UnityEngine.Vector3 worldPos);
// source: disasm/Assembly-CSharp.dll.asm L1938924-L1938969 (no pseudo)
// confidence: high
//
// Recovered by hand from the ARM64 disassembly. This is the inverse of GetWorldPos()
// and is what turns a saved (scene-local) player position back into a Unity world
// position when a save is loaded.
//
// Evidence (L1938948-L1938968):
//     adrp x8, 0x68c7000 ; ldr x8, [x8, #0x9b8]   ; static-fields handle of SceneCoordinate
//     ldr  x8, [x8]                                ; Il2CppClass*
//     ldr  x8, [x8, #0xb8]                         ; Il2CppClass::static_fields
//     ldp  s0, s1, [x8] ; ldr s2, [x8, #8]         ; s_worldOffset (x, y, z)
//     fadd s0, s10, s0 ; fadd s1, s9, s1 ; fadd s2, s8, s2
// i.e. result = worldPos + s_worldOffset, component-wise, with no IS_ENABLE test on
// this path (the only other path is the iFix hot-patch redirect, patch id 0x1e5).

namespace GameLogic
{
    public class SceneCoordinate
    {
        // static Vector3 s_worldOffset;  // written by SetSceneOffset, cleared by ResetSceneOffset
        // static bool IS_ENABLE;         // not consulted by GetScenePos/GetWorldPos

        public static UnityEngine.Vector3 GetScenePos(UnityEngine.Vector3 worldPos)
        {
            // UNVERIFIED: the static-field load goes through Il2CppClass::static_fields at
            // +0xB8 with no null check and no IS_ENABLE branch, so the offset is applied
            // unconditionally. Whether gameplay ever leaves s_worldOffset at zero outside
            // the rebuilt scenes is not provable from this function alone.
            return new UnityEngine.Vector3(
                worldPos.x + s_worldOffset.x,
                worldPos.y + s_worldOffset.y,
                worldPos.z + s_worldOffset.z);
        }
    }
}
