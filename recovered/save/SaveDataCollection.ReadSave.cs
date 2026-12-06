// assembly: Assembly-CSharp.dll
// RVA: 0x0287690C
// signature: public bool ReadSave(string savePath);
// source: disasm/Assembly-CSharp.dll.asm L1415582-L1415661 (pseudo: DECOMP FAILED)
// confidence: high
//
// Public entry point for loading a .save file: try the requested path, and if that fails
// fall back to the "work in progress" temp file next to it, promoting the temp file over
// the real one once it parses. This is the recovery behaviour that makes an interrupted
// save write survivable.
//
// Recovered body:
//     if (ReadSaveInternal(savePath)) return true;
//     string temp = SaveConfig.GetTempSaveFilePath(savePath);
//     if (File.Exists(temp) && ReadSaveInternal(temp))
//     {
//         SaveUtils.TryFileMove(temp, savePath, true, true);
//         return true;
//     }
//     return false;
//
// Evidence:
//     L02876994 bl 0x2876078   -> SaveDataCollection.ReadSaveInternal(string)
//     L028769C4 bl 0x2875B90   -> SaveConfig.GetTempSaveFilePath(string)   (x0 = savePath)
//     L028769D4 bl 0x3B27BA8   -> System.IO.File.Exists(string)
//     L028769E4 bl 0x2876078   -> ReadSaveInternal(temp)
//     L02876A24 bl 0x1DCBFB0   -> SaveUtils.TryFileMove(temp, savePath, true, true, null)
//     L02876A2C mov w20, wzr   -> return false
// iFix patch id 0x3bbe.

namespace GameSerialize.Save
{
    public class SaveDataCollection
    {
        // string m_savePath;             // +0x28
        // Stream readStream;             // +0x30

        public bool ReadSave(string savePath)
        {
            if (ReadSaveInternal(savePath))
                return true;

            string tempPath = SaveConfig.GetTempSaveFilePath(savePath);

            // UNVERIFIED: the two trailing `true` arguments are only visible as w2=1 / w3=1
            // in the call setup; their parameter names (overwrite / createDirectory) are guessed
            // from the SaveUtils.TryFileMove semantics, not read from the callee.
            if (System.IO.File.Exists(tempPath) && ReadSaveInternal(tempPath))
            {
                SaveUtils.TryFileMove(tempPath, savePath, true, true);
                return true;
            }

            return false;
        }
    }
}
