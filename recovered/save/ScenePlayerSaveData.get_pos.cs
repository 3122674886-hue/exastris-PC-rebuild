// assembly: Assembly-CSharp.dll
// RVA: 0x01DA5F00
// signature: public UnityEngine.Vector3 get_pos();
// source: disasm/Assembly-CSharp.dll.asm L1508613-L1508638 (no pseudo)
// confidence: high
//
// Mirror of set_pos: loads m_savePosition (+0x10..+0x18) and passes it through
// SceneCoordinate.GetScenePos() so callers always see a Unity world position.
//
// Evidence (L1505F44..L1505F58):
//     ldp s0, s1, [x19, #0x10] ; ldr s2, [x19, #0x18]    ; m_savePosition
//     mov x0, xzr ; b 0x1dd18d0                           ; tail-call SceneCoordinate.GetScenePos
// iFix patch id 0x630c.

namespace GameScene
{
    public class ScenePlayerSaveData
    {
        // UnityEngine.Vector3 m_savePosition;   // +0x10, stored scene-relative

        public UnityEngine.Vector3 get_pos()
        {
            return GameLogic.SceneCoordinate.GetScenePos(m_savePosition);
        }
    }
}
