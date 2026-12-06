// assembly: Assembly-CSharp.dll
// RVA: 0x01DCEEA4
// signature: public bool GetCurrentLodLevel();
// source: disasm/Assembly-CSharp.dll.asm L274540-L274565 (pseudo: none)
// confidence: high
//
//     public bool GetCurrentLodLevel() => !SceneChangeParamManager.IsInHQLODCases(this);
//
// The inversion is literal: the callee's result is folded with MVN + AND #1, i.e. `!x`.
// So wherever this is used it means "am I NOT in a high-quality LOD case" — the boolean
// polarity is the opposite of the predicate's name, which is the easy place to get it wrong
// when re-implementing battle-field / scene exposure decisions.
//
// Evidence:
//     L01DCEEBC bl 0x1AD65FC   -> iFix IsPatched(0x7f1)
//     L01DCEEE4 b  0x162E488  -> GetPatch delegate tail call (patched path)
//     L01DCEEEC bl 0x1DCEDDC  -> SceneChangeParamManager.IsInHQLODCases(this)
//     L01DCEEF4 mvn w8,w0 ; and w0,w8,#1   -> return !result
// Note the callee receives `this` in x1 (not x0) because it is a static method taking the
// manager as an explicit argument.

namespace GameLogic
{
    public class SceneChangeParamManager
    {
        public bool GetCurrentLodLevel()
        {
            return !SceneChangeParamManager.IsInHQLODCases(this);
        }
    }
}
