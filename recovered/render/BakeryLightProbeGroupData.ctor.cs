// assembly: Assembly-CSharp.dll
// RVA: 0x02A89C50
// signature: public BakeryLightProbeGroupData(string path, UnityEngine.OrientedBounds obb);
// source: pseudo/Assembly-CSharp.dll.c L2052701-L2052832 (q=OK)
// confidence: medium
//
// Bakes the light-probe volume for one Bakery probe group: takes the authored OrientedBounds
// and INFLATES it by the group's padding (the two float parameters), then converts the result
// into the runtime bounds stored on the object. This is directly useful for the lightmap
// rebuild work: the probe volume the game actually samples is not the authored box, it is the
// authored box grown on every axis by the padding, with a random phase added.
//
// Recovered shape:
//     this.+0x20 = Random.<something>()         // per-instance seed / offset
//     this.+0x24 = padA;  this.+0x28 = padB;    // the two float ctor params
//     base..ctor();
//     this.+0x10 = path;
//     center = obb.get_center();
//     extents = obb.get_extents();              // 0x2BA2150
//     Vector3 inflated(center + rnd, padA*3 + ..., padB*3 + ...);
//     ... build bounds into this.+0x2c .. this.+0x40 (four Vector3/float stores)
//     this.+0x2c..0x40 = new OrientedBounds(center, size);
//
// Evidence:
//     L..0373CCBC -> a float from Unity's Random (0x373xxxx block is UnityEngine.Random.*)
//     stores to this+0x20 / +0x24 / +0x28 / +0x10 (path)
//     bl 0x2BA2114 -> OrientedBounds.get_center, bl 0x2BA2150 -> get_extents
//     bl 0x333CB58 -> 7-argument float helper (Vector3/Bounds construction with out struct)
//     bl 0x2BA1FA0 -> OrientedBounds..ctor-ish (out, in)
//     the four `CONCAT44` stores at +0x2c/+0x34/+0x38/+0x40 are the struct field writes
//
// WHY MEDIUM: the pseudo keeps the float maths but loses the call targets inside the
// 0x373xxxx block (UnityEngine.Random range) and the exact meaning of padA/padB (the code
// adds them twice, so they behave like a half-extent contribution rather than a plain bias).
// Do not treat the arithmetic below as byte-exact; the padding semantics are the finding.

namespace Managers
{
    public class BakeryLightProbeGroupData
    {
        public BakeryLightProbeGroupData(string path, UnityEngine.OrientedBounds obb)
        {
            throw new System.NotImplementedException(
                "unverified: probe-volume inflation formula. Confirmed: ctor seeds a random float at +0x20, " +
                "stores the two padding floats at +0x24/+0x28, stores path at +0x10, and derives an " +
                "OrientedBounds at +0x2c..+0x40 from obb.get_center()/get_extents() plus the padding.");
        }
    }
}
