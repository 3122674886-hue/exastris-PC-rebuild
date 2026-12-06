// assembly: Assembly-CSharp.dll
// RVA: 0x01EB9518
// signature: public Cysharp.Threading.Tasks.UniTask SetEnvHLODShow(bool show, System.Threading.CancellationToken token);
// source: pseudo/Assembly-CSharp.dll.c L716062-L716147 (q=OK)
// confidence: low
//
// INCLUDED AS A NEGATIVE RESULT, on purpose. Like every other POISubEnvironment method with a
// UniTask return, the recoverable body is nothing but the compiler-generated async prologue:
// it allocates the state machine on the stack, stashes the arguments into it, and calls
// AsyncUniTaskMethodBuilder.Start. The actual logic lives in the generated MoveNext, which is
// a separate method Ghidra did not decompile usefully, so there is no body to translate here.
//
// What the prologue DOES tell you (useful for re-implementation):
//     - the method is a coroutine: it awaits, so "set HLOD visibility" is not instantaneous
//     - it captures: this (param_1), the bool `show` (param_2, stored as a byte into the
//       state machine at bStack_60), and param_3 (the CancellationToken / state)
//     - it goes through the iFix dispatcher first (patch id 0x5c15), and when a patch exists
//       the whole method is replaced by a DynamicInvoke of the patched delegate
//     - the builder is AsyncUniTaskMethodBuilder (`func_0x029aee8c` == Start), and the
//       return value is the builder's Task property (the `plStack_70`/`lStack_68` pair that
//       the tail reads from the builder's static source, or MoveNext-awaited task)
//
// The same shape appears in POISubEnvironment.ForceUpdateHLOD (0x01EB7CEC),
// HGPoiManager.<UpdatePoiNoTask>g__LoadStream|7_0 (0x02EEC528) and
// HGLodGroupBase.LoadFromPath (0x02EEAB5C) — i.e. the entire streaming/scene-loading layer of
// this game is async and is the systematic blind spot of this recovery pass.

namespace HGLod
{
    public class POISubEnvironment
    {
        public Cysharp.Threading.Tasks.UniTask SetEnvHLODShow(bool show, System.Threading.CancellationToken token)
        {
            throw new System.NotImplementedException(
                "unverified: async state machine; only the prologue (captures this/show/token, " +
                "builder Start at RVA 0x029AEE8C, iFix patch id 0x5c15) is recoverable.");
        }
    }
}
