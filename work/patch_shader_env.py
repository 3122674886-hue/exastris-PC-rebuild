r"""Give the Bakery shader a real environment instead of one flat global tint.

Every gameplay material is metallic = 1 with roughness 1 (verified on
`M_C01_GeneralBluekFloor_001_01`: `_Metallic 1.0`, `_Roughness 1.0`), so the metal
branch is the whole look of the station.  It used `_SkyTint`, a single colour, which
flattens every surface into "albedo x constant" and throws the baked page away.

This samples the reconstructed sky panorama along the reflection vector instead, with a
roughness-driven blur (mip level), so a tiled floor picks up sky blue and a marble wall
picks up the horizon gradient.

    python work/patch_shader_env.py [--dry]
"""
import argparse
import io
import os

PROJ = r'D:\tools\test\scene\proj\ExportedProject\Assets\Shaders'

DECL = """            sampler2D _EnvPano;
            float _EnvMip;
"""

OLD = """                float3 env = _SkyTint.rgb * (0.70 + 0.30 * saturate(R.y));"""

NEW = """                // _EnvPano is the reconstructed sky (equirect); sampling it along the
                // reflection vector keeps the baked albedo but puts the sky back into the
                // metal term.  Roughness 1 blurs it, hence the mip bias.
                float3 env;
                {
                    float3 rr = normalize(R);
                    float2 euv = float2(atan2(rr.x, rr.z) * 0.15915494 + 0.5,
                                        0.5 + asin(clamp(rr.y, -1.0, 1.0)) * 0.31830989);
                    float3 sky = tex2Dlod(_EnvPano, float4(euv, 0, _EnvMip)).rgb;
                    // below the horizon the panorama is haze; keep its brightness but pull
                    // it towards the ground tint so floors do not glow
                    sky = lerp(sky * 0.55 + _SkyTint.rgb * 0.25, sky, saturate(rr.y * 3.0));
                    env = lerp(_SkyTint.rgb * (0.70 + 0.30 * saturate(R.y)), sky, _EnvMix);
                }"""


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--dry', action='store_true')
    a = ap.parse_args()
    path = os.path.join(PROJ, 'ExAstrisBakeryLit.shader')
    s = io.open(path, encoding='utf-8').read()
    if '_EnvPano' in s:
        print('already patched')
        return
    if OLD not in s:
        raise SystemExit('env anchor missing')
    s = s.replace(OLD, NEW, 1)
    anchor = '            float4 _SkyTint;'
    s = s.replace(anchor, anchor + '\n' + DECL.rstrip('\n'), 1)
    # _EnvMix: 0 = old flat tint, 1 = panorama
    s = s.replace('            float _MetalBoost;', '            float _MetalBoost;\n            float _EnvMix;', 1)
    if a.dry:
        print('would patch')
        return
    io.open(path, 'w', encoding='utf-8').write(s)
    print('patched', path)


if __name__ == '__main__':
    main()
