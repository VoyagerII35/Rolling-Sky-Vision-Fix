// Standalone CRT pass: barrel distortion (the "bulge") + scanlines + black bezel.
// Applied as the FINAL render pass so it warps the fully composited image.
Shader "Hidden/Classic1471/CRT"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Curvature ("Curvature (Bulge)", Range(0, 0.5)) = 0.12
        _ScanlineDensity ("Scanline Density", Float) = 200
        _ScanlineStrength ("Scanline Strength", Range(0, 0.5)) = 0.18
        _Vignette ("Vignette", Range(0, 1)) = 0
        _EffectIntensity ("Effect Intensity", Range(0, 1)) = 1
    }
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed _Curvature;
            fixed _ScanlineDensity;
            fixed _ScanlineStrength;
            fixed _Vignette;
            fixed _EffectIntensity;

            float4 frag(v2f_img input) : SV_Target
            {
                float4 original = tex2D(_MainTex, input.uv);

                // 1. Barrel distortion: push UVs outward from center => screen bulges toward viewer.
                float2 centered = input.uv - 0.5;
                float r2 = dot(centered, centered);
                float2 warped = centered * (0.95 + _Curvature * r2) + 0.5;

                float4 color = tex2D(_MainTex, warped);

                // 2. Black bezel where the warp samples outside the texture (the rounded screen edge).
                // float2 inside = step(float2(0, 0), warped) * step(warped, float2(1, 1));
                // color.rgb *= inside.x * inside.y;

                // 3. Scanlines (follow the curvature, like a real tube).
                float sl = 0.5 + 0.5 * sin(warped.y * _ScanlineDensity * 6.28318530718);
                color.rgb *= 1.0 - _ScanlineStrength * sl;

                // 4. Optional extra vignette (keep at 0 if the ColorMonitor already provides one).
                color.rgb *= 1.0 - _Vignette * r2 * 2.0;

                return lerp(original, color, _EffectIntensity);
            }
            ENDCG
        }
    }
    Fallback Off
}