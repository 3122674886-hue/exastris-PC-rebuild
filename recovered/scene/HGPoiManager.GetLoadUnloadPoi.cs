// assembly: Assembly-CSharp.dll
// RVA: 0x02EEC258
// signature: public virtual sealed void GetLoadUnloadPoi(UnityEngine.Vector3 viewPos, System.Collections.Generic.List<string> loadPoiList, System.Collections.Generic.List<string> unloadPoiList, bool autoCreateList, bool isTeleport);
// source: pseudo/Assembly-CSharp.dll.c L3083539-L3083747 (q=OK) + callee resolution
// confidence: high
//
// The whole POI streaming policy in one loop. Every POI/HLOD volume is classified by
// HGPoi.UpdatePoi, and the answer is mapped to "load/unload the low-detail asset" and
// "load/unload the HLOD asset" by calling the same helper twice with an explicit bool.
// The view position is converted from scene space to world space first, so the POI bounds
// and the coordinate spaces in the save file agree.
//
// Recovered body:
//     Vector3 world = SceneCoordinate.GetWorldPos(viewPos);   // 0x1ED1984
//     if (this.poiList == null) return;
//     foreach (HGPoi poi in this.poiList)                      // this.poiList at +0x18
//     {
//         switch (poi.UpdatePoi(world))
//         {
//         case HGPoiShowType.None:  // 0
//             AddLoadUnload(poi.path,     false, ...);
//             AddLoadUnload(poi.pathHlod, false, ...);
//             break;
//         case HGPoiShowType.Poi:   // 1
//             AddLoadUnload(poi.path,     true,  ...);
//             AddLoadUnload(poi.pathHlod, false, ...);
//             break;
//         case HGPoiShowType.Hlod:  // 3
//             AddLoadUnload(poi.path,     false, ...);
//             AddLoadUnload(poi.pathHlod, true,  ...);
//             break;
//         }
//     }
//
// Evidence: the three arms are literal in the pseudo —
//     iVar2 = HGPoi.UpdatePoi(poi, world);                       // bl 0x2EEB6F4
//     if (iVar2 == 0) { Help(poi+0x10, 0); Help(poi+0x18, 0); }
//     else if (iVar2 == 1) { Help(poi+0x10, 1); Help(poi+0x18, 0); }
//     else if (iVar2 == 3) { Help(poi+0x10, 0); Help(poi+0x18, 1); }
// where poi+0x10 = HGPoi.path and poi+0x18 = HGPoi.pathHlod, and Help is the generic
// helper at RVA 0x2EED1C4 (its mangled name in rva2sym.tsv is a generic signature that the
// dumper could not parse). Only the three enumerated HGPoiShowType values exist, so None
// is the fallthrough.
//
// NOT verified: the helper's exact parameter list. The call sets x0=this, x1=path,
// w2=the bool, x3=loadPoiList, x4=unloadPoiList, x5=&locals where locals holds
// autoCreateList/isTeleport. Names below follow that positional reading.

using System.Collections.Generic;
using GameLogic;

namespace HGLod
{
    public class HGPoiManager
    {
        // List<HGPoi> poiList;   // +0x18

        public void GetLoadUnloadPoi(
            UnityEngine.Vector3 viewPos,
            List<string> loadPoiList,
            List<string> unloadPoiList,
            bool autoCreateList,
            bool isTeleport)
        {
            UnityEngine.Vector3 worldPos = SceneCoordinate.GetWorldPos(viewPos);

            if (this.poiList == null)
                return;

            foreach (HGPoi poi in this.poiList)
            {
                HGPoiShowType kind = poi.UpdatePoi(worldPos);
                switch (kind)
                {
                    case HGPoiShowType.None:
                        this.AddToLoadUnload(poi.path, false, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        this.AddToLoadUnload(poi.pathHlod, false, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        break;

                    case HGPoiShowType.Poi:
                        this.AddToLoadUnload(poi.path, true, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        this.AddToLoadUnload(poi.pathHlod, false, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        break;

                    case HGPoiShowType.Hlod:
                        this.AddToLoadUnload(poi.path, false, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        this.AddToLoadUnload(poi.pathHlod, true, loadPoiList, unloadPoiList, autoCreateList, isTeleport);
                        break;
                }
            }
        }

        // UNVERIFIED: this is RVA 0x2EED1C4, a generic helper whose signature the dumper
        // mangled; the name and parameter list are reconstructed from the six live-in
        // registers only. Behaviour inferred from the call sites: it appends `path` to
        // loadPoiList or unloadPoiList (creating the lists when autoCreateList is set).
        private void AddToLoadUnload(string path, bool load, List<string> loadPoiList, List<string> unloadPoiList, bool autoCreateList, bool isTeleport)
        {
            throw new System.NotImplementedException("unverified: body at RVA 0x2EED1C4 was not translated");
        }
    }
}
