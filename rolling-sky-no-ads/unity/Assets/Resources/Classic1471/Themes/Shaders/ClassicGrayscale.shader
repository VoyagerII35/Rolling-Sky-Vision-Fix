// Cross-platform translation of daf9781cad112c75d0008dfa8d76c639:1's GLES
// subprogram, NOT recovered authoring source. Ramp default behavior must be
// checked in Unity 2017: donor component's serialized textureRamp is null.
// 80s film grain, flicker, and scratches + PHYSICAL SCRATCH TEXTURES
// with PER-FRAME RANDOM ROTATION/FLIPPING.
// UPDATED: Added subtle texture overlays WITHOUT rotation to prevent screen tearing.
Shader "Hidden/Classic1471/Grayscale Effect"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_RampTex ("Base (RGB)", 2D) = "grayscaleRamp" {}
		// TEXTURE SLOTS FOR FILM ARTIFACTS
		_ScratchTex("Film Scratches (RGB)", 2D) = "black" {}
		_DustTex("Film Dust (RGB)", 2D) = "black" {}
		_HeavyTex("Heavy Dirt/Scratches (RGB)", 2D) = "black" {}
		_Flicker("Projector Flicker", Range(0, 0.5)) = 0.12
		_Weave("Gate Weave/Shake (px)", Range(0, 8)) = 3.5
		// Vertical Gate Scratch Controls
		_GateScratchIntensity("Gate Scratch Brightness", Range(0, 1)) = 0.2
		_GateScratchWidth("Gate Scratch Width (px)", Range(0.0005, 0.005)) = 0.0012
		_GateScratchDuration("Gate Scratch Duration (frames)", Range(10, 120)) = 40
		// Texture Controls with Multiplicative Blending Controls
		_TextureSoftness("Texture Softness", Range(0, 0.005)) = 0.002
		_ScratchIntensity("Scratch Overlay Strength", Range(0, 2)) = 0.08
		_DustIntensity("Dust Overlay Strength", Range(0, 2)) = 0.05
		_HeavyIntensity("Heavy Dirt Strength", Range(0, 2)) = 0.4
		// Scroll Speeds (Simulates film moving through projector)
		_ScratchSpeed("Scratch Scroll Speed", Float) = 0.03
		_DustSpeed("Dust Scroll Speed", Float) = 0.05
		_HeavySpeed("Heavy Dirt Scroll Speed", Float) = 0.02
		// Multiplicative Blending Controls
		// 0 = additive (brighten), 1 = multiplicative (darken)
		_ScratchBlendMode("Scratch Blend (0=add, 1=mult)", Range(0, 1)) = 1.0
		_DustBlendMode("Dust Blend (0=add, 1=mult)", Range(0, 1)) = 1.0
		_HeavyBlendMode("Heavy Blend (0=add, 1=mult)", Range(0, 1)) = 1.0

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
			sampler2D _RampTex;
			sampler2D _ScratchTex;
			sampler2D _DustTex;
			sampler2D _HeavyTex;
			half _RampOffset;
			float _Flicker;
			float _Weave;
			float _GateScratchIntensity;
			float _GateScratchWidth;
			float _GateScratchDuration;
			float _TextureSoftness;
			float _ScratchIntensity;
			float _DustIntensity;
			float _HeavyIntensity;
			float _ScratchSpeed;
			float _DustSpeed;
			float _HeavySpeed;
			float _ScratchBlendMode;
			float _DustBlendMode;
			float _HeavyBlendMode;

			float Hash1(float n) { return frac(sin(n) * 43758.5453123); }
			float Hash3(float2 p, float z) { return frac(sin(dot(p, float2(127.1, 311.7)) + z * 74.7) * 43758.5453123); }

			// HELPER: Randomly rotates (0, 90, 180, 270) and flips UVs per frame
			float2 RotateAndFlipUV(float2 uv, float seed)
			{
				// Generate random rotation index (0 to 3) and flip flags
				float rotIdx = floor(Hash1(seed * 1.1) * 4.0);
				bool flipX = Hash1(seed * 2.3) > 0.5;
				bool flipY = Hash1(seed * 3.7) > 0.5;

				// Apply flips first
				if (flipX) uv.x = 1.0 - uv.x;
				if (flipY) uv.y = 1.0 - uv.y;

				// Apply 90-degree rotations around center (0.5, 0.5)
				float2 center = float2(0.5, 0.5);
				uv -= center;

				if (rotIdx == 1.0) uv = float2(-uv.y, uv.x); // 90 deg CW
				else if (rotIdx == 2.0) uv = float2(-uv.x, -uv.y); // 180 deg
				else if (rotIdx == 3.0) uv = float2(uv.y, -uv.x); // 270 deg CW

				uv += center;
				return uv;
			}

			fixed4 frag(v2f_img input) : SV_Target
			{
				float frame = floor(_Time.y * 60.0 + 0.5);

				// 1. Gate weave / shake.
				float2 jitter = (float2(Hash1(frame * 1.7), Hash1(frame * 2.3)) - 0.5) * (_Weave / _ScreenParams.xy);
				float2 uv = input.uv + jitter;

				fixed4 color = tex2D(_MainTex, uv);

				// 2. Donor ramp grayscale.
				fixed lum = dot(color.rgb, unity_ColorSpaceLuminance.rgb);
				color.rgb = tex2D(_RampTex, half2(lum + _RampOffset, 0.5h)).rgb;

				// 3. PROCEDURAL BOILING GRAIN (The "Static" feel) (Now removed)

				// 4. Projector flicker.
				color.rgb *= 1.0 - _Flicker * (Hash1(frame * 3.7) - 0.5) * 2.0;

				// 5. VERTICAL GATE SCRATCHES (Procedural lines - no textures needed)
				float gateSeed = floor(frame / _GateScratchDuration);
				float gateHash = Hash1(gateSeed * 7.13);

				if (gateHash > 0.7)
				{
					float scratchX = Hash1(gateSeed * 13.7);
					float scratchBright = Hash1(gateSeed * 29.3) * 0.5 + 0.2;
					float dist = abs(uv.x - scratchX);
					float scratchLine = smoothstep(_GateScratchWidth, 0.0, dist);
					color.rgb += scratchLine * scratchBright * _GateScratchIntensity;
				}

				// 6. TEXTURE OVERLAYS WITH SOFTNESS FIX (ADDITIVE BLENDING FOR WHITE SCRATCHES)

				// Scratch Layer
				float2 scratchUV = float2(uv.x, uv.y + _Time.y * _ScratchSpeed);
				// Add subtle rotation based on frame
				float scratchRot = Hash1(frame * 0.1) * 6.28; // Random rotation 0-360 degrees
				float2 scratchCenter = float2(0.5, 0.5);
				scratchUV -= scratchCenter;
				float cosR = cos(scratchRot);
				float sinR = sin(scratchRot);
				scratchUV = float2(
					scratchUV.x * cosR - scratchUV.y * sinR,
					scratchUV.x * sinR + scratchUV.y * cosR
					);
				scratchUV += scratchCenter;

				fixed4 scratchSample = tex2D(_ScratchTex, scratchUV, 0, _TextureSoftness);

				// MULTIPLICATIVE BLENDING: Darkens the image where texture is white
				// ADDITIVE BLENDING: Brightens the image where texture is white
				// Blend mode controlled by _ScratchBlendMode (0=additive, 1=multiplicative)
				float scratchBlend = lerp(
					scratchSample.r * _ScratchIntensity,  // Additive: add brightness
					1.0 - scratchSample.r * _ScratchIntensity,  // Multiplicative: reduce brightness
					_ScratchBlendMode
				);
				color.rgb *= scratchBlend;

				// Dust Layer
				float2 dustUV = float2(uv.x + _Time.y * 0.02, uv.y + _Time.y * _DustSpeed);
				float dustRot = Hash1(frame * 0.15 + 100.0) * 6.28;
				float2 dustCenter = float2(0.5, 0.5);
				dustUV -= dustCenter;
				cosR = cos(dustRot);
				sinR = sin(dustRot);
				dustUV = float2(
					dustUV.x * cosR - dustUV.y * sinR,
					dustUV.x * sinR + dustUV.y * cosR
					);
				dustUV += dustCenter;

				fixed4 dustSample = tex2D(_DustTex, dustUV, 0, _TextureSoftness);

				float dustBlend = lerp(
					dustSample.r * _DustIntensity,
					1.0 - dustSample.r * _DustIntensity,
					_DustBlendMode
				);
				color.rgb *= dustBlend;

				// Heavy Dirt Layer
				float2 heavyUV = float2(uv.x, uv.y + _Time.y * _HeavySpeed);
				float heavyRot = Hash1(frame * 0.08 + 200.0) * 6.28;
				float2 heavyCenter = float2(0.5, 0.5);
				heavyUV -= heavyCenter;
				cosR = cos(heavyRot);
				sinR = sin(heavyRot);
				heavyUV = float2(
					heavyUV.x * cosR - heavyUV.y * sinR,
					heavyUV.x * sinR + heavyUV.y * cosR
					);
				heavyUV += heavyCenter;

				fixed4 heavySample = tex2D(_HeavyTex, heavyUV, 0, _TextureSoftness);

				float heavyBlend = lerp(
					heavySample.r * _HeavyIntensity,
					1.0 - heavySample.r * _HeavyIntensity,
					_HeavyBlendMode
				);
				color.rgb += heavySample.rgb * _HeavyIntensity;

				return fixed4(saturate(color.rgb), 1.0);
			}
			ENDCG
		}
	}
	Fallback Off
}
