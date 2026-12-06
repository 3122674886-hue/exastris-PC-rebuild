// assembly: Assembly-CSharp.dll
// RVA: 0x1DD1984
// signature: public static UnityEngine.Vector3 GetWorldPos(UnityEngine.Vector3 scenePos);
// source: disasm/Assembly-CSharp.dll.asm L1938970-L1939015 (no pseudo)
// confidence: high
//
// SceneCoordinate.GetWorldPos / GetScenePos are a +/- rebase pair around the static
// Vector3 s_worldOffset. Every save-time position goes through this pair (see
// ScenePlayerSaveData.set_pos / get_pos), so the on-disk "pos" vector is *not* a Unity
// world position - it is world position minus the active scene offset.
//
// Evidence (L1939000-L193901C):
//     static_fields -> ldp s0,s1,[x8] / ldr s2,[x8,#8]        ; s_worldOffset
//     fsub s0, s10, s0 ; fsub s1, s9, s1 ; fsub s2, s8, s2
// i.e. result = scenePos - s_worldOffset (component-wise). iFix patch id 0x259.

namespace GameLogic
{
    public class SceneCoordinate
    {
        // static Vector3 s_worldOffset;
        // static bool IS_ENABLE;   // not read on this path

        public static UnityEngine.Vector3 GetWorldPos(UnityEngine.Vector3 scenePos)
        {
            // UNVERIFIED: unconditional subtraction, see GetScenePos.cs for the reasoning.
            return new UnityEngine.Vector3(
                scenePos.x - s_worldOffset.x,
                scenePos.y - s_worldOffset.y,
                scenePos.z - s_worldOffset.z);
        }
    }
}
