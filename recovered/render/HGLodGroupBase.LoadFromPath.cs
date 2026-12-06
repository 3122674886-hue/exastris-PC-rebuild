// assembly: Assembly-CSharp.dll
// RVA: 0x02EEAB5C
// signature: public HGLodGroupBase.Handle LoadFromPath(string path, string name?);  (return type is a 4-word struct; see note)
// source: pseudo/Assembly-CSharp.dll.c L3082210-L3082265 (q=OK)
// confidence: low
//
// This is an async kickoff: the body builds a compiler state machine on the stack and hands
// it to UniTask's builder, so the real work lives in the generated MoveNext, which Ghidra did
// not recover. What IS readable is a static default-table initialisation that happens in the
// "patch missing" error path:
//     static float  <- 0x3F000000 (0.5f)
//     static int/float at +4 <- 0
//
// The 0.5f is almost certainly the LOD group's default screen-height / fade ratio used when
// a group has not been configured. Do not read more into it than that.
//
// Evidence:
//     L02EEAB9C mov w0,#0x12de; bl 0x1AD65FC     -> iFix IsPatched(0x12de) guard
//     L02EEAC2C mov w0,#0x12de; bl 0x1AD66CC     -> GetPatch; null => fall into the default path
//     in the null path: `**(undefined4 **)(clsstack + 0xb8) = 0x3f000000;`
//                       `*(undefined4 *)(clsstack + 0xb8 + 4) = 0;`
//     otherwise the patched delegate is invoked with (this, path, name)
//     the tail copies auStack_a0/98/90 into param_1[0..2]  -> returns the 4-word async struct
// The function returns a struct by hidden pointer (param_1), which is why the recovered
// prototype has no visible return type.

namespace HGLod
{
    public class HGLodGroupBase
    {
        private static float s_defaultRatio = 0.5f;   // static+0, 0x3F000000
        private static float s_defaultExtra;          // static+4, 0

        public HGLodGroupBase.Handle LoadFromPath(string path, string name)
        {
            throw new System.NotImplementedException(
                "unverified: body is an async state machine (UniTask builder at RVA 0x2A8ED88); " +
                "only the static defaults 0.5f / 0 are recovered. See header.");
        }
    }
}
