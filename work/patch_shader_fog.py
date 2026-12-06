r"""Add distance fog to the custom ExAstris shaders.

Unity's built-in fog is multi_compile per material and the exported shaders never opt
in, so RenderSettings.fog is a no-op for them.  This inserts a distance term driven by
globals that ShowScene sets from RenderSettings each frame:

    _ExaFogDensity  (float)  exponential-squared density
    _ExaFogColor    (float4) the sky's horizon colour

    python work/patch_shader_fog.py [--dry]
"""
import argparse
import io
import os

PROJ = r'D:\tools\test\scene\proj\ExportedProject\Assets\Shaders'

PROPS = """            float _ExaFogDensity;
            float4 _ExaFogColor;
"""

FOG_LINE = """                // aerial perspective: fog has to be applied by hand because these
                // shaders never opted into Unity's fog multi_compile
                {
                    float d = distance(_WorldSpaceCameraPos, i.posWS);
                    float f = 1.0 - exp(-(_ExaFogDensity * d) * (_ExaFogDensity * d));
                    col = lerp(_ExaFogColor.rgb, col, saturate(1.0 - f));
                }
"""

TARGETS = [
    ('ExAstrisBakeryLit.shader', 'float3 posWS : TEXCOORD5;', 'i.posWS',
     '                return fixed4(col, 1);'),
]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--dry', action='store_true')
    a = ap.parse_args()
    for name, need, _, ret in TARGETS:
        path = os.path.join(PROJ, name)
        s = io.open(path, encoding='utf-8').read()
        if '_ExaFogDensity' in s:
            print('already patched:', name)
            continue
        if need not in s:
            print('skip (no posWS):', name)
            continue
        # declare the globals right after the existing sky tint declaration
        anchor = '            float4 _SkyTint;'
        if anchor not in s:
            anchor = '            float _LMGlobal;'
        s = s.replace(anchor, anchor + '\n' + PROPS.rstrip('\n'), 1)
        if ret not in s:
            raise SystemExit('return anchor missing in ' + name)
        s = s.replace(ret, FOG_LINE + ret, 1)
        if a.dry:
            print('would patch', name)
            continue
        io.open(path, 'w', encoding='utf-8').write(s)
        print('patched', name)


if __name__ == '__main__':
    main()
