// Alpha-blended variant for the decal / leaking-wall materials (`_ALPHA_ON` in the
// original keyword set).  They carry their own mask in the albedo alpha, and the opaque
// BakeryLit shader turns them into solid slabs that hide the plaza floor underneath.
//
// Kept as a *separate* shader instead of driving Blend/ZWrite from material properties:
// the property-driven state commands silently dropped the whole station in this project.
Shader "ExAstris/BakeryDecal"
{
    Properties
    {
        _MainTex ("Albedo (RGBA)", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _LMAtlas ("Lightmap Atlas", 2D) = "white" {}
        _LMRect ("Lightmap Scale+Offset (sx,sy,ox,oy)", Vector) = (1,1,0,0)
        _LMColor ("Lightmap Color", Color) = (1,1,1,1)
        _LMIntensity ("Lightmap Intensity", Float) = 1
        _AlphaBoost ("Alpha Boost", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull [_Cull]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _LMAtlas;
            float4 _LMRect;
            float _LMSwap;
            float4 _Color;
            float4 _LMColor;
            float _LMIntensity;
            float _LMGlobal;
            float _AlphaBoost;
            float4 _ExaFogColor;
            float _ExaFogDensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 uvLM : TEXCOORD1;
                float3 posWS : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                float4 lmr = lerp(_LMRect, float4(_LMRect.zw, _LMRect.xy), _LMSwap);
                o.uvLM = lmr.zw + v.uv2 * lmr.xy;
                o.posWS = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 tex = tex2D(_MainTex, i.uv) * _Color;
                float3 lm = tex2D(_LMAtlas, i.uvLM).rgb * _LMColor.rgb * _LMIntensity * _LMGlobal;
                float3 col = tex.rgb * lm;
                float a = saturate(tex.a * _AlphaBoost);

                float d = distance(_WorldSpaceCameraPos, i.posWS);
                float f = 1.0 - exp(-(_ExaFogDensity * d) * (_ExaFogDensity * d));
                col = lerp(_ExaFogColor.rgb, col, saturate(1.0 - f));
                return fixed4(col, a * saturate(1.0 - f * 0.0));
            }
            ENDCG
        }
    }
    Fallback Off
}
