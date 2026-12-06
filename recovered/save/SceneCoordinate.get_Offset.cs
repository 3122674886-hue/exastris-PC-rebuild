// assembly: Assembly-CSharp.dll
// RVA: 0x1DD175C
// signature: public static UnityEngine.Vector3 get_Offset();
// source: disasm/Assembly-CSharp.dll.asm L1938829-L1938861 (no pseudo)
// confidence: high
//
// Plain static-field getter for SceneCoordinate.s_worldOffset; the same instruction
// sequence (Il2CppClass + 0xB8 -> static_fields -> ldp/ldr) is repeated verbatim in
// GetScenePos/GetWorldPos, which confirms the field layout rather than a property call.
// iFix patch id: 0xd0e.
//
// Counterpart setters recovered for context:
//   SetSceneOffset(Vector3 offset)  RVA 0x1DD17DC  -> s_worldOffset = offset (60 insns)
//   ResetSceneOffset()              RVA 0x1DD1A38  -> s_worldOffset = Vector3.zero (19 insns)
// (not translated here; see INDEX.md "next targets").

namespace GameLogic
{
    public class SceneCoordinate
    {
        // static Vector3 s_worldOffset;   // ctor zero-initialises it (SceneCoordinate..ctor RVA 0x1DD1A80)

        public static UnityEngine.Vector3 get_Offset()
        {
            return s_worldOffset;
        }
    }
}
