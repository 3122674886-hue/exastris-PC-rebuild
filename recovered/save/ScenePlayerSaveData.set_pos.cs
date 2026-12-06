// assembly: Assembly-CSharp.dll
// RVA: 0x01DA5E60
// signature: public void set_pos(UnityEngine.Vector3 value);
// source: disasm/Assembly-CSharp.dll.asm L1508572-L1508612 (no pseudo)
// confidence: high
//
// ScenePlayerSaveData is the "ScenePlayer" save module (GameSerialize.Save.SaveDataSource
// .ScenePlayer). The property `pos` is NOT a plain field store: it rebases the Unity world
// position into scene-local coordinates before it is serialised.
//
// Evidence (L1505ECC..L1505EE4):
//     mov v0/v1/v2 <- value
//     mov x0, xzr ; bl 0x1dd1984          ; SceneCoordinate.GetWorldPos(Vector3)
//     stp s0, s1, [x19, #0x10]            ; m_savePosition.x/y
//     str s2,    [x19, #0x18]             ; m_savePosition.z
// Class layout confirms the offsets: m_savePosition (0x10), dir (0x1C), leaderRoleId (0x28)
// - only the first 12 bytes are written here. iFix patch id 0xce1.

namespace GameScene
{
    public class ScenePlayerSaveData
    {
        // UnityEngine.Vector3 m_savePosition;   // +0x10
        // UnityEngine.Vector3 dir;              // +0x1C (not touched here)
        // uint leaderRoleId;                    // +0x28 (not touched here)

        public void set_pos(UnityEngine.Vector3 value)
        {
            // The disassembly calls SceneCoordinate.GetWorldPos(value) and stores the result,
            // i.e. the save file keeps the scene-relative position, matching get_pos()
            // which calls GetScenePos() on the way back out.
            m_savePosition = GameLogic.SceneCoordinate.GetWorldPos(value);
        }
    }
}
