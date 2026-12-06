r"""Add an EXA_FRAME=<substring> helper to ShowScene so a sub-area can be framed by name.

The node dump only stores local transforms, so aiming a camera at the pool or a
staircase by hand burns whole renders.  EXA_FRAME unions the bounds of every renderer
whose name matches and writes an EXA_CAMS value before the camera list is parsed.
"""
import io
import os

P = r'D:\tools\test\scene\proj\ExportedProject\Assets\Editor\ShowScene.cs'

BLOCK = '''        // EXA_FRAME=<substring>: frame every renderer whose name matches.  The node list
        // only stores local positions, so aiming at a sub-area by hand wastes renders.
        {
            string frame = System.Environment.GetEnvironmentVariable("EXA_FRAME");
            if (!string.IsNullOrEmpty(frame))
            {
                Bounds fb = default(Bounds); bool has = false;
                foreach (var r in Object.FindObjectsOfType<Renderer>())
                {
                    if (r.name.IndexOf(frame, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!has) { fb = r.bounds; has = true; } else fb.Encapsulate(r.bounds);
                }
                if (has)
                {
                    float fs = Mathf.Max(fb.size.x, fb.size.z, 1f);
                    Vector3 eye = fb.center + new Vector3(0f, fb.size.y * 0.5f + fs * 0.30f, -fs * 1.05f);
                    System.Environment.SetEnvironmentVariable("EXA_CAMS",
                        eye.x.ToString("F2") + "," + eye.y.ToString("F2") + "," + eye.z.ToString("F2") + ",180,12");
                    Debug.Log("[SHOW] frame=" + frame + " center=" + fb.center + " size=" + fb.size);
                }
                else Debug.LogWarning("[SHOW] frame=" + frame + " matched no renderer");
            }
        }

        var c = b.center;'''


def main():
    s = io.open(P, encoding='utf-8').read()
    if 'EXA_FRAME' in s:
        print('already patched')
        return
    # drop a half-applied earlier attempt if it is still there
    start = s.find('        // EXA_FRAME=<substring>')
    if start >= 0:
        end = s.find('        var camGo = new GameObject("ShowCam");', start)
        if end > start:
            s = s[:start] + s[end:]
            print('removed previous attempt')
    old = '        var c = b.center;'
    if old not in s:
        raise SystemExit('anchor not found')
    s = s.replace(old, BLOCK, 1)
    io.open(P, 'w', encoding='utf-8', newline='\n').write(s)
    print('patched', os.path.basename(P))


if __name__ == '__main__':
    main()
