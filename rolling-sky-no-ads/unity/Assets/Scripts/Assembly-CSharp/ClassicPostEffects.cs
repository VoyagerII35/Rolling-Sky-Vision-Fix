using UnityEngine;
using System.Collections.Generic;
// The original CameraPostEffectManager disables its high-end grain/retro effects.
// FilmGrain's low-end binding is GrayscaleEffect, not NoiseEffect. Retro is a
// deliberate no-op in this donor. ColorMonitor does run on Low and High quality.
// See analysis/classic-themes/ and analysis/expansion-themes/ for original GLES.
// CRT (scanlines + barrel bulge) is now a SEPARATE final pass.
[RequireComponent(typeof(Camera))]
public class ClassicPostEffects : MonoBehaviour
{
	private Material grayscaleMaterial;
	private Material greenMaterial;
	private Material colorMaterial;
	private Material crtMaterial;
	private bool grayscale;
	private bool green;
	private bool colorMonitor;
	private bool crt;
	// Camera prefab component 81, not ColorMonitor's source-code defaults.
	private Color monitorColor = new Color(1f, 0f, 0.8857936859130859f, 1f);
	private float monitorGreen = 0.5f;
	private float monitorBackground = 0.2f;
	private float monitorIntensity = 1f;
	// CRT tunables (the "retro bulge" from the reference video = _Curvature).
	private float crtCurvature = 0.12f;
	private float crtScanlineDensity = 200f;
	private float crtScanlineStrength = 0.18f;
	private float crtVignette = 0f; // leave 0; ColorMonitor already vignettes.
	private float crtIntensity = 1f;

	public static void ApplyTheme(bool initializing)
	{
		Camera camera = Camera.main;
		if (camera == null) return;
		ClassicPostEffects effect = camera.GetComponent<ClassicPostEffects>();
		// Menu scenes also use MaterialManager. Never attach a post effect there,
		// or on any of the accepted first five worlds.
		if (!LevelDesigner.IsClassicWorld || Object.FindObjectOfType<GameManager>() == null)
		{
			if (effect != null) effect.enabled = false;
			return;
		}
		bool quality = DeviceQualityChecker.QualityIsLow() || DeviceQualityChecker.QualityIsHigh();
		// The donor's initial/checkpoint setup calls FilmGrain for GreenMonitor;
		// normal transitions call GreenMonitor. Preserve that distinction.
		bool useGrayscale = quality && (LevelDesigner.FilmGrainEffect || (initializing && LevelDesigner.GreenMonitorEffect));
		bool useGreen = quality && !initializing && LevelDesigner.GreenMonitorEffect;
		bool useColor = quality && LevelDesigner.ColorMonitorEffect;
		bool useCrt = quality && LevelDesigner.ScanlinesEffect;

		if (effect == null && (useGrayscale || useGreen || useColor || useCrt))
			effect = camera.gameObject.AddComponent<ClassicPostEffects>();
		if (effect == null) return;

		effect.grayscale = useGrayscale;
		effect.green = useGreen;
		effect.colorMonitor = useColor;
		effect.crt = useCrt;

		if (useColor) effect.ConfigureColorMonitor(LevelDesigner.CurrentDonorThemeNumber);
		effect.enabled = (useGrayscale || useGreen || useColor || useCrt) && SystemInfo.supportsImageEffects;
		if ((useGrayscale || useGreen || useColor || useCrt) && !SystemInfo.supportsImageEffects)
			Debug.LogWarning("Classic1471: this platform does not support the donor camera image effects.");
	}

	private void ConfigureColorMonitor(int donorTheme)
	{
		// Exact CameraPostEffectManager.TurnOnColorMonitor overrides. Unlisted
		// themes retain component state, just as the donor does after TurnOff().
		if (donorTheme == 16 || donorTheme == 17 || donorTheme == 19 || donorTheme == 20)
		{
			monitorGreen = 0.43f;
			monitorBackground = 0f;
			monitorIntensity = donorTheme == 20 ? 0.75f : 0.679f;
			monitorColor = new Color(1f, donorTheme == 16 ? 63f / 85f : donorTheme == 19 ? 0.5568628f : donorTheme == 20 ? 0.30980393f : 0f, 0f, 1f);
		}
		if (donorTheme == 22)
		{
			monitorColor = new Color(1f, 69f / 85f, 0.47843137f, 1f);
			monitorGreen = 0.5f;
			monitorBackground = 0.054f;
			monitorIntensity = 0.5f;
		}
		if (donorTheme == 11 || donorTheme == 12)
		{
			crtCurvature = 0.12f;
			crtScanlineDensity = 200f;
			crtScanlineStrength = 0.18f;
			crtVignette = 0f; // leave 0; ColorMonitor already vignettes.
			crtIntensity = 1f;
		}
	}
	public static void TurnOff()
	{
		if (Camera.main == null) return;
		ClassicPostEffects effect = Camera.main.GetComponent<ClassicPostEffects>();
		if (effect != null) effect.enabled = false;
	}

	private static Material LoadEffect(string resource)
	{
		Shader shader = Resources.Load<Shader>("Classic1471/Themes/Shaders/" + resource);
		if (shader == null || !shader.isSupported)
		{
			Debug.LogError("Classic1471: missing or unsupported original-effect shader " + resource);
			return null;
		}
		Material material = new Material(shader);
		material.hideFlags = HideFlags.HideAndDontSave;
		return material;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (grayscale && grayscaleMaterial == null)
		{
			grayscaleMaterial = LoadEffect("ClassicGrayscale");
			if (grayscaleMaterial != null)
			{
				grayscaleMaterial.SetTexture("_RampTex", null);
				grayscaleMaterial.SetFloat("_RampOffset", 0f);
				grayscaleMaterial.SetFloat("_Flicker", 0.12f); // Stronger flicker
				grayscaleMaterial.SetFloat("_Weave", 3.0f); // Moderate shake
				// GATE SCRATCHES: Rare and faint
				grayscaleMaterial.SetFloat("_GateScratchIntensity", 0.25f);
				grayscaleMaterial.SetFloat("_GateScratchWidth", 0.0012f);
				grayscaleMaterial.SetFloat("_GateScratchDuration", 60f);
				// LOAD YOUR TEXTURES HERE
				Texture2D scratchTex = Resources.Load<Texture2D>("Classic1471/Themes/Textures/NoiseFilmGrain1");
				Texture2D dustTex = Resources.Load<Texture2D>("Classic1471/Themes/Textures/NoiseFilmGrain3");
				Texture2D heavyTex = Resources.Load<Texture2D>("Classic1471/Themes/Textures/NoiseFilmGrain2");
				if (scratchTex != null) grayscaleMaterial.SetTexture("_ScratchTex", scratchTex);
				if (dustTex != null) grayscaleMaterial.SetTexture("_DustTex", dustTex);
				if (heavyTex != null) grayscaleMaterial.SetTexture("_HeavyTex", heavyTex);
				// Set intensities
				grayscaleMaterial.SetFloat("_ScratchIntensity", 0.5f);
				grayscaleMaterial.SetFloat("_DustIntensity", 0.5f);
				grayscaleMaterial.SetFloat("_HeavyIntensity", 0.5f);
				// Set softness to hide blocks
				grayscaleMaterial.SetFloat("_TextureSoftness", 0.002f);
				grayscaleMaterial.SetFloat("_ScratchBlendMode", 1.0f);  // Multiplicative
				grayscaleMaterial.SetFloat("_DustBlendMode", 1.0f);
				grayscaleMaterial.SetFloat("_HeavyBlendMode", 1.0f);
			}
		}
		if (green && greenMaterial == null)
		{
			greenMaterial = LoadEffect("ClassicGreenMonitor");
			if (greenMaterial != null)
			{
				// Camera prefab 89 values, not GreenMonitor's source-code defaults.
				greenMaterial.SetFloat("_GreenIntensity", 0.5f);
				greenMaterial.SetFloat("_BackgroundIntensity", 0.2f);
				greenMaterial.SetFloat("_EffectIntensity", 1f);
			}
		}
		if (colorMonitor && colorMaterial == null) colorMaterial = LoadEffect("ClassicColorMonitor");
		if (crt && crtMaterial == null) crtMaterial = LoadEffect("ClassicCRT");

		if ((grayscale && grayscaleMaterial == null) || (green && greenMaterial == null) || (colorMonitor && colorMaterial == null) || (crt && crtMaterial == null))
		{
			Graphics.Blit(source, destination);
			enabled = false;
			return;
		}

		if (colorMonitor)
		{
			colorMaterial.SetColor("_MainColor", monitorColor);
			colorMaterial.SetFloat("_GreenIntensity", monitorGreen);
			colorMaterial.SetFloat("_BackgroundIntensity", monitorBackground);
			colorMaterial.SetFloat("_EffectIntensity", monitorIntensity);
		}
		if (crt)
		{
			crtMaterial.SetFloat("_Curvature", crtCurvature);
			crtMaterial.SetFloat("_ScanlineDensity", crtScanlineDensity);
			crtMaterial.SetFloat("_ScanlineStrength", crtScanlineStrength);
			crtMaterial.SetFloat("_Vignette", crtVignette);
			crtMaterial.SetFloat("_EffectIntensity", crtIntensity);
		}

		// Serialized camera component order: Grayscale, GreenMonitor, ColorMonitor, then CRT last.
		List<Material> chain = new List<Material>();
		if (grayscale) chain.Add(grayscaleMaterial);
		if (green) chain.Add(greenMaterial);
		if (colorMonitor) chain.Add(colorMaterial);
		if (crt) chain.Add(crtMaterial);

		if (chain.Count == 0) { Graphics.Blit(source, destination); return; }

		// Corrected ping-pong logic
		RenderTexture input = source;
		for (int i = 0; i < chain.Count; i++)
		{
			bool isLast = (i == chain.Count - 1);
			RenderTexture dest = isLast ? destination : RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
			Graphics.Blit(input, dest, chain[i]);
			if (!isLast)
			{
				if (input != source) RenderTexture.ReleaseTemporary(input);
				input = dest;
			}
		}
	}
	private void OnDisable()
	{
		if (grayscaleMaterial != null) Object.DestroyImmediate(grayscaleMaterial);
		if (greenMaterial != null) Object.DestroyImmediate(greenMaterial);
		if (colorMaterial != null) Object.DestroyImmediate(colorMaterial);
		if (crtMaterial != null) Object.DestroyImmediate(crtMaterial);
		grayscaleMaterial = null;
		greenMaterial = null;
		colorMaterial = null;
		crtMaterial = null;
	}
}
