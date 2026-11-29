using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppTMPro;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Karma.Modules;

public static class KarmaLoadingScreen
{
	private sealed class FlameLayer
	{
		public string Name;

		public float Rate;

		public float Noise;

		public float Spread;

		public int Max;

		public (float, float) Life;

		public (float, float) Size;

		public (float, float) Rise;

		public bool Stretch;

		public Gradient Colors;

		public AnimationCurve Shrink;
	}

	public static bool Enabled = true;

	public static bool MusicEnabled = true;

	private static float _nextScan;

	private static Transform _ui;

	private static readonly HashSet<IntPtr> _skinned = new HashSet<IntPtr>();

	private static readonly HashSet<IntPtr> _musicSet = new HashSet<IntPtr>();

	private static bool _dumped;

	private static readonly List<Transform> _roots = new List<Transform>();

	private static float _nextBgScan;

	private static bool _templateDone;

	private static float _nextTemplate;

	private static Material _flameMat;

	private const float Outline = 0.9f;

	private static readonly string[] StoneWords = new string[12]
	{
		"rock", "stone", "cliff", "island", "ground", "boulder", "pebble", "cobble", "mound", "path",
		"slab", "floor"
	};

	private static readonly string[] ColorTextures = new string[6] { "Main", "Albedo", "Base", "Diffuse", "Emiss", "Color" };

	private static readonly string[] DataTextures = new string[16]
	{
		"Bump", "Normal", "Mask", "Metallic", "Occlusion", "Height", "Parallax", "Rough", "Smooth", "Detail",
		"Noise", "Flow", "Lightmap", "DFG", "LUT", "Ramp"
	};

	private static readonly Dictionary<IntPtr, Texture2D> _reHued = new Dictionary<IntPtr, Texture2D>();

	private const float LogoHeight = 420f;

	private static Material _barMat;

	private static Sprite _fill;

	private static Sprite _border;

	private static AudioSource _music;

	private static float _musicFade;

	private static bool _wasLoading;

	private static float _nextLoadCheck;

	private static bool _loading;

	private static GameObject _bg;

	private static float _nextBgFind;

	private static readonly string[] BackgroundNames = new string[2] { "DefaultLoadingScreen(Clone)", "LoginNightLoadingScreen_BuildCopy(Clone)" };

	private static readonly List<RectTransform> _logos = new List<RectTransform>();

	private static float _logoAngle;

	private static float _logoSmooth;

	private static float _logoPeak;

	private static float _logoPrev;

	private static float _logoBeat;

	private static Color Accent
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return ColorScheme.ParseColor(Config.TextColor);
		}
	}

	public static bool IsLoading => LoadingUp();

	public static void OnUpdate()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LoadingMusics.Pump();
		}
		catch
		{
		}
		if (!Enabled)
		{
			return;
		}
		try
		{
			AnimateLogos();
		}
		catch
		{
		}
		try
		{
			AbyssLoadingScreen.Tick();
		}
		catch
		{
		}
		try
		{
			Music();
		}
		catch
		{
		}
		try
		{
			SkinTemplate();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] loading screen template: " + ex.Message);
			_templateDone = true;
		}
		bool flag = LoadLikely();
		if (Time.unscaledTime >= _nextBgScan && (flag || !_templateDone || Config.AbyssLoading))
		{
			_nextBgScan = Time.unscaledTime + (flag ? 0.25f : 2f);
			try
			{
				GameObject bg = FindBackground();
				if ((Object)(object)bg != (Object)null)
				{
					SilenceVrchatMusic(bg);
				}
				if ((Object)(object)bg != (Object)null && (Object)(object)bg.transform.Find("[Karma]") == (Object)null)
				{
					new GameObject("[Karma]").transform.SetParent(bg.transform, false);
					if (Config.AbyssLoading)
					{
						Guard("abyss", () =>
						{
							AbyssLoadingScreen.Attach(bg);
						});
					}
					else
					{
						Guard("background", () =>
						{
							SkinBackground(bg.transform);
						});
					}
					if (MusicEnabled)
					{
						Guard("music", () =>
						{
							SetMusic(bg.transform);
						});
					}
				}
			}
			catch
			{
			}
		}
		if (Time.unscaledTime < _nextScan)
		{
			return;
		}
		_nextScan = Time.unscaledTime + 0.5f;
		try
		{
			Scan();
		}
		catch (Exception ex2)
		{
			MelonLogger.Warning("[Karma] loading screen: " + ex2.Message);
		}
	}

	private static void SkinTemplate()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (_templateDone || Config.AbyssLoading || Time.unscaledTime < _nextTemplate)
		{
			return;
		}
		_nextTemplate = Time.unscaledTime + 5f;
		foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
		{
			if ((Object)(object)t == (Object)null || (Object)(object)t.parent != (Object)null)
			{
				continue;
			}
			string name = ((Object)t).name;
			if (name.EndsWith("(Clone)") || Array.IndexOf(BackgroundNames, name + "(Clone)") < 0)
			{
				continue;
			}
			_templateDone = true;
			if ((Object)(object)t.Find("[Karma]") != (Object)null)
			{
				break;
			}
			new GameObject("[Karma]").transform.SetParent(t, false);
			Stopwatch stopwatch = Stopwatch.StartNew();
			Guard("template", () =>
			{
				SkinBackground(t);
			});
			if (MusicEnabled)
			{
				Guard("template music", () =>
				{
					SilenceVrchatMusic(((Component)t).gameObject);
				});
			}
			MelonLogger.Msg($"[Karma] loading screen: skinned the {name} template ({stopwatch.ElapsedMilliseconds} ms), every load starts themed");
			break;
		}
	}

	private static void SilenceVrchatMusic(GameObject bg)
	{
		foreach (AudioSource componentsInChild in bg.GetComponentsInChildren<AudioSource>(true))
		{
			if (!((Object)(object)componentsInChild == (Object)null) && ((Behaviour)componentsInChild).enabled)
			{
				componentsInChild.Stop();
				((Behaviour)componentsInChild).enabled = false;
			}
		}
	}

	public static void OnSceneLoaded(string sceneName)
	{
		_nextScan = 0f;
	}

	public static void Reshuffle()
	{
		_musicSet.Clear();
		_nextScan = 0f;
	}

	private static Transform UserInterface()
	{
		if ((Object)(object)_ui != (Object)null)
		{
			return _ui;
		}
		try
		{
			VRCUiManager val = VRCUiManager.Method_Internal_Static_get_VRCUiManager_PDM_0();
			if ((Object)(object)val != (Object)null)
			{
				Transform val2 = ((Component)val).transform;
				int num = 0;
				while ((Object)(object)val2 != (Object)null && num < 4)
				{
					if (((Object)val2).name == "UserInterface")
					{
						_ui = val2;
						break;
					}
					num++;
					val2 = val2.parent;
				}
				if ((Object)(object)_ui == (Object)null)
				{
					_ui = ((Component)val).transform;
				}
			}
		}
		catch
		{
		}
		if ((Object)(object)_ui == (Object)null)
		{
			try
			{
				GameObject val3 = GameObject.Find("UserInterface");
				if ((Object)(object)val3 != (Object)null)
				{
					_ui = val3.transform;
				}
			}
			catch
			{
			}
		}
		return _ui;
	}

	private static void Scan()
	{
		Transform val = UserInterface();
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		List<Transform> roots = _roots;
		if (roots.Count == 0 || roots.Exists((Transform t) => (Object)(object)t == (Object)null))
		{
			roots.Clear();
			foreach (Transform componentsInChild in ((Component)val).GetComponentsInChildren<Transform>(true))
			{
				if (!((Object)(object)componentsInChild == (Object)null) && ((Object)componentsInChild).name == "LoadingPopup")
				{
					roots.Add(componentsInChild);
				}
			}
			if (roots.Count == 0)
			{
				return;
			}
		}
		if (!_dumped)
		{
			_dumped = true;
			Dump(roots);
		}
		foreach (Transform r in roots)
		{
			if ((Object)(object)r == (Object)null || !((Component)r).gameObject.activeInHierarchy)
			{
				continue;
			}
			Guard("panel", () =>
			{
				SkinPanel(r);
			});
			if (MusicEnabled)
			{
				Guard("music", () =>
				{
					SetMusic(r);
				});
			}
		}
	}

	private static void Guard(string what, Action a)
	{
		try
		{
			a();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] loading screen " + what + ": " + ex.Message);
		}
	}

	private static Transform FindDeep(Transform root, string name)
	{
		foreach (Transform componentsInChild in ((Component)root).GetComponentsInChildren<Transform>(true))
		{
			if ((Object)(object)componentsInChild != (Object)null && ((Object)componentsInChild).name == name)
			{
				return componentsInChild;
			}
		}
		return null;
	}

	private static void SkinBackground(Transform root)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		Color accent = Accent;
		if (((Object)root).name.StartsWith("LoginNight"))
		{
			Guard("night", () =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				SkinNight(root, accent);
			});
			return;
		}
		foreach (Transform componentsInChild in ((Component)root).GetComponentsInChildren<Transform>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null || ((Object)componentsInChild).name.IndexOf("SkyCube", StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			MeshRenderer component = ((Component)componentsInChild).GetComponent<MeshRenderer>();
			if (!((Object)(object)component == (Object)null))
			{
				try
				{
					((Renderer)component).material.SetColor("_Tint", Color.black);
				}
				catch
				{
				}
				try
				{
					((Renderer)component).material.SetColor("_Color", Color.black);
				}
				catch
				{
				}
			}
		}
		Transform val = FindDeep(root, "mainFrame");
		if ((Object)(object)val != (Object)null)
		{
			MeshRenderer component2 = ((Component)val).GetComponent<MeshRenderer>();
			Shader val2 = Shader.Find("Standard");
			if ((Object)(object)component2 != (Object)null && (Object)(object)val2 != (Object)null)
			{
				((Renderer)component2).material = new Material(val2);
				((Renderer)component2).material.color = Color.black;
				((Renderer)component2).material.SetFloat("_Metallic", 1f);
				((Renderer)component2).material.SetFloat("_Glossiness", 1f);
			}
		}
		foreach (Light componentsInChild2 in ((Component)root).GetComponentsInChildren<Light>(true))
		{
			if ((Object)(object)componentsInChild2 != (Object)null)
			{
				componentsInChild2.color = Color.white;
			}
		}
		foreach (ReflectionProbe componentsInChild3 in ((Component)root).GetComponentsInChildren<ReflectionProbe>(true))
		{
			if ((Object)(object)componentsInChild3 != (Object)null)
			{
				componentsInChild3.mode = (ReflectionProbeMode)1;
			}
		}
		SkinParticles(root, accent);
	}

	private static Color HueMap(Color c, float accentHue, float value = 1f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		float num = default;
		float num2 = default;
		float num3 = default;
		Color.RGBToHSV(c, ref num, ref num2, ref num3);
		if (num2 < 0.08f)
		{
			return new Color(c.r * value, c.g * value, c.b * value, c.a);
		}
		float num4 = accentHue + (num - 0.5f) * 0.2f;
		Color result = Color.HSVToRGB(num4 - Mathf.Floor(num4), num2, num3 * value, true);
		result.a = c.a;
		return result;
	}

	private static void HueMapFast(ref byte r8, ref byte g8, ref byte b8, float accentHue)
	{
		float num = (float)(int)r8 / 255f;
		float num2 = (float)(int)g8 / 255f;
		float num3 = (float)(int)b8 / 255f;
		float num4 = Math.Max(num, Math.Max(num2, num3));
		float num5 = Math.Min(num, Math.Min(num2, num3));
		float num6 = num4 - num5;
		if (!(num4 <= 0f) && !(num6 / num4 < 0.08f))
		{
			float num7 = num6 / num4;
			float num8;
			if (num4 == num)
			{
				num8 = (num2 - num3) / num6 / 6f;
			}
			else
			{
				num8 = ((num4 != num2) ? (((num - num2) / num6 + 4f) / 6f) : (((num3 - num) / num6 + 2f) / 6f));
			}
			if (num8 < 0f)
			{
				num8++;
			}
			float num9 = accentHue + (num8 - 0.5f) * 0.2f;
			float num10 = (num9 - (float)Math.Floor(num9)) * 6f;
			float num11 = num10 - (float)Math.Floor(num10);
			float num12 = num4 * (1f - num7);
			float num13 = num4 * (1f - num7 * num11);
			float num14 = num4 * (1f - num7 * (1f - num11));
			switch ((int)num10 % 6)
			{
			case 0:
				num = num4;
				num2 = num14;
				num3 = num12;
				break;
			case 1:
				num = num13;
				num2 = num4;
				num3 = num12;
				break;
			case 2:
				num = num12;
				num2 = num4;
				num3 = num14;
				break;
			case 3:
				num = num12;
				num2 = num13;
				num3 = num4;
				break;
			case 4:
				num = num14;
				num2 = num12;
				num3 = num4;
				break;
			default:
				num = num4;
				num2 = num12;
				num3 = num13;
				break;
			}
			r8 = (byte)(num * 255f + 0.5f);
			g8 = (byte)(num2 * 255f + 0.5f);
			b8 = (byte)(num3 * 255f + 0.5f);
		}
	}

	private static void SkinNight(Transform root, Color accent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		float hue = default;
		float num = default;
		float num2 = default;
		Color.RGBToHSV(accent, ref hue, ref num, ref num2);
		foreach (Light componentsInChild in ((Component)root).GetComponentsInChildren<Light>(true))
		{
			if ((Object)(object)componentsInChild != (Object)null)
			{
				componentsInChild.color = HueMap(componentsInChild.color, hue);
			}
		}
		foreach (Renderer componentsInChild2 in ((Component)root).GetComponentsInChildren<Renderer>(true))
		{
			if ((Object)(object)componentsInChild2 == (Object)null || ((Object)componentsInChild2).name.StartsWith("[Karma]"))
			{
				continue;
			}
			bool fog = ((Object)componentsInChild2).name.IndexOf("Fog", StringComparison.OrdinalIgnoreCase) >= 0;
			foreach (Material m in (Il2CppArrayBase<Material>)(object)componentsInChild2.materials)
			{
				if ((Object)(object)m == (Object)null)
				{
					continue;
				}
				Guard("material " + ((Object)m).name, () =>
				{
					ReHue(m, hue, fog ? 0.45f : 1f, textures: true);
				});
				if (IsStone(componentsInChild2, m))
				{
					Guard("stone " + ((Object)m).name, () =>
					{
						TintStone(m, hue);
					});
				}
			}
		}
		foreach (ParticleSystem componentsInChild3 in ((Component)root).GetComponentsInChildren<ParticleSystem>(true))
		{
			if (!((Object)(object)componentsInChild3 == (Object)null) && !((Object)componentsInChild3).name.StartsWith("[Karma]"))
			{
				float value = ((((Object)componentsInChild3).name.IndexOf("Fog", StringComparison.OrdinalIgnoreCase) >= 0) ? 0.45f : 1f);
				MainModule main = componentsInChild3.main;
				main.startColor = ReHue(main.startColor, hue, value);
				ColorOverLifetimeModule colorOverLifetime = componentsInChild3.colorOverLifetime;
				if (colorOverLifetime.enabled)
				{
					colorOverLifetime.color = ReHue(colorOverLifetime.color, hue, 1f);
				}
			}
		}
		AddKarmaParticles(root, accent, FlameMaterial());
		Guard("flames", () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			AddCrackFlames(root, accent, hue);
		});
	}

	private static void AddCrackFlames(Transform root, Color accent, float hue)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		Material val = FlameMaterial();
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		float num = hue - 0.1f;
		float num2 = num - Mathf.Floor(num);
		Color item = Color.Lerp(accent, Color.white, 0.65f);
		Color item2 = Color.HSVToRGB(num2, 0.9f, 0.9f);
		FlameLayer flameLayer = new FlameLayer();
		flameLayer.Name = "[Karma] FlameBed";
		flameLayer.Rate = 7f;
		flameLayer.Max = 300;
		flameLayer.Life = (1.2f, 2.2f);
		flameLayer.Size = (0.55f, 1f);
		flameLayer.Rise = (0.03f, 0.15f);
		flameLayer.Noise = 0.1f;
		flameLayer.Spread = 0.25f;
		flameLayer.Colors = Fade((c: accent, t: 0f), (c: item2, t: 1f), 0.35f);
		flameLayer.Shrink = Curve((0f, 0.7f), (0.4f, 1f), (1f, 0.8f));
		FlameLayer flameLayer2 = flameLayer;
		flameLayer = new FlameLayer();
		flameLayer.Name = "[Karma] Flames";
		flameLayer.Rate = 28f;
		flameLayer.Max = 1200;
		flameLayer.Life = (0.45f, 1f);
		flameLayer.Size = (0.18f, 0.42f);
		flameLayer.Rise = (0.8f, 1.7f);
		flameLayer.Noise = 0.4f;
		flameLayer.Spread = 0.15f;
		flameLayer.Stretch = true;
		flameLayer.Colors = Fade((c: item, t: 0f), (c: accent, t: 0.35f), (c: item2, t: 1f), 0.9f);
		flameLayer.Shrink = Curve((0f, 0.6f), (0.2f, 1f), (1f, 0f));
		FlameLayer flameLayer3 = flameLayer;
		flameLayer = new FlameLayer();
		flameLayer.Name = "[Karma] Embers";
		flameLayer.Rate = 2.5f;
		flameLayer.Max = 150;
		flameLayer.Life = (1.5f, 3f);
		flameLayer.Size = (0.03f, 0.07f);
		flameLayer.Rise = (1.2f, 2.6f);
		flameLayer.Noise = 0.9f;
		flameLayer.Spread = 0.1f;
		flameLayer.Colors = Fade((c: item, t: 0f), (c: accent, t: 0.5f), (c: item2, t: 1f), 1f);
		flameLayer.Shrink = Curve((0f, 1f), (1f, 0.2f));
		FlameLayer flameLayer4 = flameLayer;
		foreach (MeshRenderer componentsInChild in ((Component)root).GetComponentsInChildren<MeshRenderer>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null || !((Object)componentsInChild).name.StartsWith("Stone_") || (Object)(object)((Component)componentsInChild).transform.parent == (Object)null || ((Object)((Component)componentsInChild).transform.parent).name != "Paths" || (Object)(object)((Component)componentsInChild).transform.Find("[Karma] Flames") != (Object)null)
			{
				continue;
			}
			MeshFilter component = ((Component)componentsInChild).GetComponent<MeshFilter>();
			if (!((Object)(object)component == (Object)null) && !((Object)(object)component.sharedMesh == (Object)null))
			{
				Bounds bounds = component.sharedMesh.bounds;
				Vector3 lossyScale = ((Component)componentsInChild).transform.lossyScale;
				float perimeter = 1.8f * (bounds.size.x * Mathf.Abs(lossyScale.x) + bounds.size.z * Mathf.Abs(lossyScale.z));
				FlameLayer[] array = new FlameLayer[3] { flameLayer2, flameLayer3, flameLayer4 };
				foreach (FlameLayer l in array)
				{
					Emitter(componentsInChild, bounds, perimeter, l, val);
				}
			}
		}
	}

	private static Gradient Fade((Color c, float t) a, (Color c, float t) b, float alpha)
	{
		return Fade(a, a, b, alpha);
	}

	private static Gradient Fade((Color c, float t) a, (Color c, float t) m, (Color c, float t) b, float alpha)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Gradient val = new Gradient();
		val.SetKeys(Il2CppStructArray<GradientColorKey>.op_Implicit(new GradientColorKey[3]
		{
			new GradientColorKey(a.c, a.t),
			new GradientColorKey(m.c, m.t),
			new GradientColorKey(b.c, b.t)
		}), Il2CppStructArray<GradientAlphaKey>.op_Implicit(new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(alpha, 0.12f),
			new GradientAlphaKey(alpha * 0.65f, 0.6f),
			new GradientAlphaKey(0f, 1f)
		}));
		return val;
	}

	private static AnimationCurve Curve(params (float t, float v)[] keys)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		AnimationCurve val = new AnimationCurve();
		for (int i = 0; i < keys.Length; i++)
		{
			(float, float) tuple = keys[i];
			val.AddKey(tuple.Item1, tuple.Item2);
		}
		return val;
	}

	private static void Emitter(MeshRenderer slab, Bounds b, float perimeter, FlameLayer l, Material mat)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected Obj, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(l.Name);
		val.SetActive(false);
		val.transform.SetParent(((Component)slab).transform, false);
		val.layer = ((Component)slab).gameObject.layer;
		ParticleSystem val2 = val.AddComponent<ParticleSystem>();
		MainModule main = val2.main;
		main.loop = true;
		main.prewarm = true;
		main.playOnAwake = true;
		main.simulationSpace = (ParticleSystemSimulationSpace)1;
		main.scalingMode = (ParticleSystemScalingMode)2;
		main.startSpeed = new MinMaxCurve(0f);
		main.startLifetime = new MinMaxCurve(l.Life.Item1, l.Life.Item2);
		main.startSize = new MinMaxCurve(l.Size.Item1, l.Size.Item2);
		main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		main.maxParticles = l.Max;
		ShapeModule shape = val2.shape;
		shape.shapeType = (ParticleSystemShapeType)16;
		shape.position = new Vector3(b.center.x, b.max.y - b.size.y * 0.15f, b.center.z);
		shape.scale = new Vector3(b.size.x * 0.9f, 0f, b.size.z * 0.9f);
		shape.randomPositionAmount = l.Spread;
		val2.emission.rateOverTime = new MinMaxCurve(Mathf.Clamp(perimeter * l.Rate, 5f, (float)l.Max * 0.8f / l.Life.Item2));
		VelocityOverLifetimeModule velocityOverLifetime = val2.velocityOverLifetime;
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
		velocityOverLifetime.x = new MinMaxCurve(-0.05f, 0.05f);
		velocityOverLifetime.y = new MinMaxCurve(l.Rise.Item1, l.Rise.Item2);
		velocityOverLifetime.z = new MinMaxCurve(-0.05f, 0.05f);
		NoiseModule noise = val2.noise;
		noise.enabled = true;
		noise.frequency = 1.5f;
		noise.scrollSpeed = MinMaxCurve.op_Implicit(1f);
		noise.strength = new MinMaxCurve(l.Noise);
		ColorOverLifetimeModule colorOverLifetime = val2.colorOverLifetime;
		colorOverLifetime.enabled = true;
		colorOverLifetime.color = new MinMaxGradient(l.Colors);
		SizeOverLifetimeModule sizeOverLifetime = val2.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, l.Shrink);
		ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
		((Renderer)component).material = mat;
		if (l.Stretch)
		{
			component.renderMode = (ParticleSystemRenderMode)1;
			component.velocityScale = 0.1f;
			component.lengthScale = 1.4f;
		}
		val.SetActive(true);
	}

	private static int SceneLayer(Transform root)
	{
		Renderer componentInChildren = ((Component)root).GetComponentInChildren<Renderer>(true);
		if (!((Object)(object)componentInChildren != (Object)null))
		{
			return ((Component)root).gameObject.layer;
		}
		return ((Component)componentInChildren).gameObject.layer;
	}

	private static Material FlameMaterial()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_flameMat != (Object)null)
		{
			return _flameMat;
		}
		Shader val = null;
		string[] array = new string[6] { "Legacy Shaders/Particles/Additive", "Particles/Additive", "Mobile/Particles/Additive", "Particles/Standard Unlit", "Sprites/Default", "UI/Default" };
		for (int i = 0; i < array.Length; i++)
		{
			val = Shader.Find(array[i]);
			if ((Object)(object)val != (Object)null)
			{
				break;
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		Texture2D val2 = new Texture2D(64, 64, (TextureFormat)4, true);
		((Texture)val2).wrapMode = (TextureWrapMode)1;
		Color32[] array2 = new Color32[4096];
		for (int j = 0; j < 64; j++)
		{
			for (int k = 0; k < 64; k++)
			{
				float num = ((float)k + 0.5f) / 64f * 2f - 1f;
				float num2 = ((float)j + 0.5f) / 64f * 2f - 1f;
				float num3 = Mathf.Clamp01(1f - Mathf.Sqrt(num * num + num2 * num2));
				num3 = num3 * num3 * (3f - 2f * num3);
				array2[j * 64 + k] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num3 * 255f));
			}
		}
		val2.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array2));
		val2.Apply(true, true);
		Object.DontDestroyOnLoad((Object)(object)val2);
		_flameMat = new Material(val);
		_flameMat.mainTexture = (Texture)(object)val2;
		if (_flameMat.HasProperty("_TintColor"))
		{
			_flameMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
		}
		Object.DontDestroyOnLoad((Object)(object)_flameMat);
		MelonLogger.Msg("[Karma] loading screen: crack flames use " + ((Object)val).name);
		return _flameMat;
	}

	private static bool IsStone(Renderer r, Material m)
	{
		string names = ((Object)r).name + " " + ((Object)m).name;
		try
		{
			Texture mainTexture = m.mainTexture;
			if ((Object)(object)mainTexture != (Object)null)
			{
				names = names + " " + ((Object)mainTexture).name;
			}
		}
		catch
		{
		}
		return Array.Exists(StoneWords, (string w) => names.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private static void TintStone(Material m, float accentHue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		float num = accentHue - 0.07f;
		Color val = Color.HSVToRGB(num - Mathf.Floor(num), 0.32f, 1f);
		string[] array = new string[2] { "_Color", "_BaseColor" };
		foreach (string text in array)
		{
			if (m.HasProperty(text))
			{
				Color color = m.GetColor(text);
				m.SetColor(text, new Color(color.r * val.r, color.g * val.g, color.b * val.b, color.a));
			}
		}
	}

	private static MinMaxGradient ReHue(MinMaxGradient g, float hue, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		ParticleSystemGradientMode mode = g.mode;
		return (int)mode switch
		{
			0 => new MinMaxGradient(HueMap(g.color, hue, value)), 
			2 => new MinMaxGradient(HueMap(g.colorMin, hue, value), HueMap(g.colorMax, hue, value)), 
			1 => new MinMaxGradient(ReHue(g.gradient, hue, value)), 
			3 => new MinMaxGradient(ReHue(g.gradientMin, hue, value), ReHue(g.gradientMax, hue, value)), 
			_ => g, 
		};
	}

	private static Gradient ReHue(Gradient g, float hue, float value)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (g == null)
		{
			return null;
		}
		Il2CppStructArray<GradientColorKey> colorKeys = g.colorKeys;
		GradientColorKey[] array = new GradientColorKey[((Il2CppArrayBase<GradientColorKey>)(object)colorKeys).Length];
		for (int i = 0; i < ((Il2CppArrayBase<GradientColorKey>)(object)colorKeys).Length; i++)
		{
			array[i] = new GradientColorKey(HueMap(((Il2CppArrayBase<GradientColorKey>)(object)colorKeys)[i].color, hue, value), ((Il2CppArrayBase<GradientColorKey>)(object)colorKeys)[i].time);
		}
		Gradient val = new Gradient();
		val.SetKeys(Il2CppStructArray<GradientColorKey>.op_Implicit(array), g.alphaKeys);
		val.mode = g.mode;
		return val;
	}

	private static bool IsColorTexture(string name)
	{
		if (Array.Exists(ColorTextures, (string c) => name.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0))
		{
			return !Array.Exists(DataTextures, (string d) => name.IndexOf(d, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		return false;
	}

	private static void ReHue(Material m, float hue, float value, bool textures)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Shader shader = m.shader;
		int propertyCount = shader.GetPropertyCount();
		for (int i = 0; i < propertyCount; i++)
		{
			string propertyName = shader.GetPropertyName(i);
			ShaderPropertyType propertyType = shader.GetPropertyType(i);
			if ((int)propertyType == 0)
			{
				if (m.HasProperty(propertyName))
				{
					m.SetColor(propertyName, HueMap(m.GetColor(propertyName), hue, value));
				}
			}
			else if (textures && (int)propertyType == 4 && IsColorTexture(propertyName))
			{
				Texture texture = m.GetTexture(propertyName);
				Texture2D val = (((Object)(object)texture != (Object)null) ? ReHue(texture, hue) : null);
				if ((Object)(object)val != (Object)null)
				{
					m.SetTexture(propertyName, (Texture)(object)val);
				}
			}
		}
	}

	private static Texture2D ReHue(Texture tex, float hue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if ((int)tex.dimension != 2)
		{
			return null;
		}
		if (_reHued.TryGetValue(((Il2CppObjectBase)tex).Pointer, out var value))
		{
			return value;
		}
		foreach (Texture2D value2 in _reHued.Values)
		{
			if ((Object)(object)value2 != (Object)null && ((Il2CppObjectBase)value2).Pointer == ((Il2CppObjectBase)tex).Pointer)
			{
				return null;
			}
		}
		float num = Mathf.Min(1f, 1024f / (float)Mathf.Max(tex.width, tex.height));
		int num2 = Mathf.Max(1, (int)((float)tex.width * num));
		int num3 = Mathf.Max(1, (int)((float)tex.height * num));
		RenderTexture temporary = RenderTexture.GetTemporary(num2, num3, 0, (RenderTextureFormat)0, (RenderTextureReadWrite)2);
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(tex, temporary);
		RenderTexture.active = temporary;
		Texture2D val = new Texture2D(num2, num3, (TextureFormat)4, true);
		val.ReadPixels(new Rect(0f, 0f, (float)num2, (float)num3), 0, 0);
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		Il2CppStructArray<Color32> pixels = val.GetPixels32();
		int num4 = 0;
		for (int i = 0; i < ((Il2CppArrayBase<Color32>)(object)pixels).Length; i++)
		{
			Color32 val2 = ((Il2CppArrayBase<Color32>)(object)pixels)[i];
			HueMapFast(ref val2.r, ref val2.g, ref val2.b, hue);
			((Il2CppArrayBase<Color32>)(object)pixels)[i] = val2;
			if (val2.r > num4)
			{
				num4 = val2.r;
			}
			if (val2.g > num4)
			{
				num4 = val2.g;
			}
			if (val2.b > num4)
			{
				num4 = val2.b;
			}
		}
		if (num4 < 4)
		{
			MelonLogger.Warning("[Karma] loading screen: read-back of " + ((Object)tex).name + " was black, left as is");
			Object.Destroy((Object)(object)val);
			_reHued[((Il2CppObjectBase)tex).Pointer] = null;
			return null;
		}
		val.SetPixels32(pixels);
		((Texture)val).wrapMode = tex.wrapMode;
		((Texture)val).filterMode = tex.filterMode;
		val.Apply(true, false);
		((Object)val).name = ((Object)tex).name + " [Karma]";
		Object.DontDestroyOnLoad((Object)(object)val);
		_reHued[((Il2CppObjectBase)tex).Pointer] = val;
		return val;
	}

	private static void SkinParticles(Transform root, Color accent)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Material val = null;
		bool flag = false;
		foreach (ParticleSystem componentsInChild in ((Component)root).GetComponentsInChildren<ParticleSystem>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null)
			{
				continue;
			}
			if (((Object)componentsInChild).name.IndexOf("snow", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				flag = true;
				SkinSnow(componentsInChild, accent);
				continue;
			}
			componentsInChild.main.startColor = new MinMaxGradient(accent);
			ColorOverLifetimeModule colorOverLifetime = componentsInChild.colorOverLifetime;
			if (colorOverLifetime.enabled)
			{
				colorOverLifetime.color = new MinMaxGradient(FadeGradient(Color.white));
			}
			ParticleSystemRenderer component = ((Component)componentsInChild).GetComponent<ParticleSystemRenderer>();
			if ((Object)(object)component != (Object)null && (Object)(object)((Renderer)component).material != (Object)null)
			{
				Tint(((Renderer)component).material, accent);
				if ((Object)(object)val == (Object)null || ((Object)componentsInChild).name == "FireFlies")
				{
					val = ((Renderer)component).material;
				}
			}
		}
		if (!flag)
		{
			AddKarmaParticles(root, accent, val);
		}
	}

	private static void Tint(Material m, Color c)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[3] { "_Color", "_TintColor", "_BaseColor" };
		foreach (string text in array)
		{
			if (m.HasProperty(text))
			{
				m.SetColor(text, new Color(c.r, c.g, c.b, m.GetColor(text).a));
			}
		}
		if (m.HasProperty("_EmissionColor"))
		{
			m.SetColor("_EmissionColor", c);
		}
	}

	private static Gradient FadeGradient(Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Gradient val = new Gradient();
		val.SetKeys(Il2CppStructArray<GradientColorKey>.op_Implicit(new GradientColorKey[2]
		{
			new GradientColorKey(c, 0f),
			new GradientColorKey(c, 1f)
		}), Il2CppStructArray<GradientAlphaKey>.op_Implicit(new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(1f, 0.2f),
			new GradientAlphaKey(1f, 0.8f),
			new GradientAlphaKey(0f, 1f)
		}));
		return val;
	}

	private static void AddKarmaParticles(Transform root, Color accent, Material template)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)root.Find("[Karma] Particles") != (Object)null)
		{
			return;
		}
		GameObject val = new GameObject("[Karma] Particles");
		val.SetActive(false);
		val.transform.SetParent(root, false);
		val.layer = SceneLayer(root);
		val.transform.localPosition = Vector3.up;
		ParticleSystem val2 = val.AddComponent<ParticleSystem>();
		MainModule main = val2.main;
		main.loop = true;
		main.prewarm = true;
		main.playOnAwake = true;
		main.maxParticles = 1500;
		main.simulationSpeed = 0.4f;
		main.startSpeed = new MinMaxCurve(0f, 0.2f);
		main.startSize = new MinMaxCurve(0.01f, 0.06f);
		main.startLifetime = new MinMaxCurve(8f, 20f);
		main.startColor = new MinMaxGradient(accent, Color.Lerp(accent, Color.white, 0.4f));
		main.simulationSpace = (ParticleSystemSimulationSpace)1;
		val2.emission.rateOverTime = new MinMaxCurve(70f);
		ShapeModule shape = val2.shape;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = 8f;
		ColorOverLifetimeModule colorOverLifetime = val2.colorOverLifetime;
		colorOverLifetime.enabled = true;
		colorOverLifetime.color = new MinMaxGradient(FadeGradient(Color.white));
		NoiseModule noise = val2.noise;
		noise.enabled = true;
		noise.frequency = 0.5f;
		noise.strength = new MinMaxCurve(0.3f);
		ForceOverLifetimeModule forceOverLifetime = val2.forceOverLifetime;
		forceOverLifetime.enabled = true;
		forceOverLifetime.y = new MinMaxCurve(0.05f);
		ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
		Material val3 = null;
		if ((Object)(object)template != (Object)null)
		{
			val3 = new Material(template);
		}
		else
		{
			Shader val4 = Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("UI/Default");
			if ((Object)(object)val4 != (Object)null)
			{
				val3 = new Material(val4);
			}
		}
		if ((Object)(object)val3 != (Object)null)
		{
			Tint(val3, Color.white);
			((Renderer)component).material = val3;
		}
		component.renderMode = (ParticleSystemRenderMode)0;
		val.SetActive(true);
	}

	private static void SkinSnow(ParticleSystem ps, Color accent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		bool activeSelf = ((Component)ps).gameObject.activeSelf;
		((Component)ps).gameObject.SetActive(false);
		MainModule main = ps.main;
		main.startColor = new MinMaxGradient(accent);
		main.prewarm = true;
		main.loop = true;
		main.playOnAwake = true;
		main.maxParticles = 1000;
		main.simulationSpeed = 0.3f;
		main.startSize = new MinMaxCurve(0f, 0.05f);
		main.startLifetime = new MinMaxCurve(0.0001f, 30f);
		ps.colorOverLifetime.enabled = false;
		ps.trails.enabled = false;
		NoiseModule noise = ps.noise;
		noise.frequency = 1f;
		noise.strength = new MinMaxCurve(0.3f);
		ForceOverLifetimeModule forceOverLifetime = ps.forceOverLifetime;
		forceOverLifetime.enabled = true;
		forceOverLifetime.x = new MinMaxCurve(0f);
		forceOverLifetime.y = new MinMaxCurve(0f);
		forceOverLifetime.z = new MinMaxCurve(-0.5f);
		ps.emission.rateOverTime = new MinMaxCurve(50f);
		ShapeModule shape = ps.shape;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = 2f;
		ParticleSystemRenderer component = ((Component)ps).GetComponent<ParticleSystemRenderer>();
		if ((Object)(object)component != (Object)null)
		{
			Shader val = Shader.Find("UI/Default");
			if ((Object)(object)val != (Object)null)
			{
				Material val2 = new Material(val);
				val2.color = accent;
				component.trailMaterial = val2;
			}
			if ((Object)(object)((Renderer)component).material != (Object)null)
			{
				((Renderer)component).material.color = accent;
			}
		}
		if (activeSelf)
		{
			((Component)ps).gameObject.SetActive(true);
		}
	}

	private static bool IsTeal(Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (c.a > 0.05f && c.g > 0.45f && c.b > 0.45f)
		{
			return c.r < 0.45f;
		}
		return false;
	}

	private static void SkinBanner(Transform root)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		Sprite val = Assets.KarmaLogo ?? Assets.LoadSprite("KarmaLogo.png");
		if ((Object)(object)val != (Object)null)
		{
			Assets.KarmaLogo = val;
		}
		else
		{
			val = Assets.KarmaSplash ?? Assets.LoadSprite("KarmaSplash.png");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			Assets.KarmaSplash = val;
		}
		foreach (Transform componentsInChild in ((Component)root).GetComponentsInChildren<Transform>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null || ((Object)componentsInChild).name != "Panel_LoadingScreen_Banner")
			{
				continue;
			}
			Transform parent = componentsInChild.parent;
			if (!((Object)(object)parent == (Object)null))
			{
				if (((Component)componentsInChild).gameObject.activeSelf)
				{
					((Component)componentsInChild).gameObject.SetActive(false);
				}
				Transform val2 = parent.Find("[Karma] LogoPanel");
				if ((Object)(object)val2 == (Object)null)
				{
					GameObject val3 = new GameObject("[Karma] LogoPanel");
					val3.transform.SetParent(parent, false);
					val3.AddComponent<RectTransform>().sizeDelta = new Vector2(1077f, 420f);
					LayoutElement val4 = val3.AddComponent<LayoutElement>();
					val4.minHeight = 420f;
					val4.preferredHeight = 420f;
					GameObject val5 = new GameObject("Logo");
					val5.transform.SetParent(val3.transform, false);
					RectTransform val6 = val5.AddComponent<RectTransform>();
					val6.anchorMin = Vector2.zero;
					val6.anchorMax = Vector2.one;
					val6.offsetMin = new Vector2(0f, 8f);
					val6.offsetMax = new Vector2(0f, -8f);
					Image val7 = val5.AddComponent<Image>();
					val7.sprite = val;
					val7.preserveAspect = true;
					((Graphic)val7).raycastTarget = false;
					_logos.Add(val6);
					val2 = val3.transform;
				}
				if (!((Component)val2).gameObject.activeSelf)
				{
					((Component)val2).gameObject.SetActive(true);
				}
				if (val2.GetSiblingIndex() > componentsInChild.GetSiblingIndex())
				{
					val2.SetSiblingIndex(componentsInChild.GetSiblingIndex());
				}
			}
		}
	}

	private static void PaintOver(Image img, Color color)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		try
		{
			text = ((MemberInfo)((Object)img).GetIl2CppType()).Name;
		}
		catch
		{
		}
		if (text == "Image")
		{
			((Graphic)img).color = color;
			return;
		}
		if (((Behaviour)img).enabled)
		{
			((Behaviour)img).enabled = false;
		}
		Transform val = ((Component)img).transform.Find("[Karma] Bg");
		Image val2;
		if ((Object)(object)val != (Object)null)
		{
			val2 = ((Component)val).GetComponent<Image>();
		}
		else
		{
			GameObject val3 = new GameObject("[Karma] Bg");
			val3.transform.SetParent(((Component)img).transform, false);
			RectTransform val4 = val3.AddComponent<RectTransform>();
			val4.anchorMin = Vector2.zero;
			val4.anchorMax = Vector2.one;
			Vector2 offsetMin = (val4.offsetMax = Vector2.zero);
			val4.offsetMin = offsetMin;
			val2 = val3.AddComponent<Image>();
			((Graphic)val2).raycastTarget = false;
			val3.transform.SetAsFirstSibling();
		}
		if ((Object)(object)val2 != (Object)null)
		{
			((Graphic)val2).color = color;
		}
	}

	private static void TintFill(Image img, Color accent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		((Graphic)img).color = accent;
		try
		{
			((Graphic)img).canvasRenderer.SetColor(accent);
		}
		catch
		{
		}
		try
		{
			((Graphic)img).SetAllDirty();
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)_barMat == (Object)null)
			{
				Shader val = Shader.Find("UI/Default");
				if ((Object)(object)val != (Object)null)
				{
					_barMat = new Material(val);
				}
			}
			if ((Object)(object)_barMat != (Object)null)
			{
				_barMat.color = accent;
				((Graphic)img).material = _barMat;
			}
		}
		catch
		{
		}
	}

	private static void SkinPanel(Transform root)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		Guard("banner", () =>
		{
			SkinBanner(root);
		});
		Color accent = Accent;
		foreach (Image componentsInChild in ((Component)root).GetComponentsInChildren<Image>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null)
			{
				continue;
			}
			string name = ((Object)componentsInChild).name;
			if (name.StartsWith("[Karma]") || (name == "Logo" && (Object)(object)((Component)componentsInChild).transform.parent != (Object)null && ((Object)((Component)componentsInChild).transform.parent).name == "[Karma] LogoPanel"))
			{
				continue;
			}
			switch (name)
			{
			case "Image_ProgressBackground":
			case "LOADING_BAR_BG":
				PaintOver(componentsInChild, new Color(0f, 0f, 0f, 0.85f));
				continue;
			case "Image_ProgressFill":
			case "LOADING_BAR":
				TintFill(componentsInChild, accent);
				continue;
			case "Image_Mask":
				if ((Object)(object)((Component)componentsInChild).transform.parent != (Object)null && ((Object)((Component)componentsInChild).transform.parent).name == "Panel_LoadingScreen_Banner")
				{
					continue;
				}
				break;
			case "Panel_LoadingScreen_Banner":
				continue;
			}
			if (name.StartsWith("Panel_LoadingScreen_") || name == "Panel_Backdrop")
			{
				PaintOver(componentsInChild, new Color(0f, 0f, 0f, 0.9f));
			}
			else if (!(name == "Background_Button"))
			{
				Color color = ((Graphic)componentsInChild).color;
				if (IsTeal(color))
				{
					PaintOver(componentsInChild, new Color(accent.r, accent.g, accent.b, color.a));
				}
			}
		}
		foreach (TextMeshProUGUI componentsInChild2 in ((Component)root).GetComponentsInChildren<TextMeshProUGUI>(true))
		{
			if (!((Object)(object)componentsInChild2 == (Object)null))
			{
				Color color2 = ((Graphic)componentsInChild2).color;
				if (IsTeal(color2) || (((Object)componentsInChild2).name == "Text_MM_H3" && (Object)(object)((TMP_Text)componentsInChild2).transform.parent != (Object)null && ((Object)((TMP_Text)componentsInChild2).transform.parent).name.StartsWith("Button_")))
				{
					((Graphic)componentsInChild2).color = new Color(accent.r, accent.g, accent.b, color2.a);
				}
			}
		}
		foreach (Text componentsInChild3 in ((Component)root).GetComponentsInChildren<Text>(true))
		{
			if (!((Object)(object)componentsInChild3 == (Object)null))
			{
				Color color3 = ((Graphic)componentsInChild3).color;
				if (IsTeal(color3))
				{
					((Graphic)componentsInChild3).color = new Color(accent.r, accent.g, accent.b, color3.a);
				}
			}
		}
		Guard("buttons", () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SkinButtons(root, accent);
		});
	}

	private static void SkinButtons(Transform root, Color accent)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (_fill == null)
		{
			_fill = RoundedSprite(outline: false);
		}
		if (_border == null)
		{
			_border = RoundedSprite(outline: true);
		}
		foreach (Transform componentsInChild in ((Component)root).GetComponentsInChildren<Transform>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null || ((Object)componentsInChild).name != "Background_Button" || (Object)(object)componentsInChild.parent == (Object)null)
			{
				continue;
			}
			Image component = ((Component)componentsInChild).GetComponent<Image>();
			if ((Object)(object)component == (Object)null)
			{
				continue;
			}
			bool flag = ((Object)componentsInChild.parent).name == "Button_Go";
			if (((Behaviour)component).enabled)
			{
				((Behaviour)component).enabled = false;
			}
			((Graphic)Layer(componentsInChild, "[Karma] Fill", _fill)).color = (flag ? new Color(accent.r, accent.g, accent.b, 0.9f) : new Color(0.05f, 0.05f, 0.06f, 0.95f));
			((Graphic)Layer(componentsInChild, "[Karma] Border", _border)).color = accent;
			foreach (TextMeshProUGUI componentsInChild2 in ((Component)componentsInChild.parent).GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				if ((Object)(object)componentsInChild2 != (Object)null)
				{
					((Graphic)componentsInChild2).color = (flag ? Color.white : accent);
				}
			}
		}
	}

	private static Image Layer(Transform parent, string name, Sprite sprite)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Transform val = parent.Find(name);
		if ((Object)(object)val != (Object)null)
		{
			return ((Component)val).GetComponent<Image>();
		}
		GameObject val2 = new GameObject(name);
		val2.transform.SetParent(parent, false);
		RectTransform val3 = val2.AddComponent<RectTransform>();
		val3.anchorMin = Vector2.zero;
		val3.anchorMax = Vector2.one;
		Vector2 offsetMin = (val3.offsetMax = Vector2.zero);
		val3.offsetMin = offsetMin;
		val2.AddComponent<LayoutElement>().ignoreLayout = true;
		Image val4 = val2.AddComponent<Image>();
		val4.sprite = sprite;
		val4.type = (Type)1;
		((Graphic)val4).raycastTarget = false;
		if (name == "[Karma] Fill")
		{
			val2.transform.SetAsFirstSibling();
		}
		return val4;
	}

	private static Sprite RoundedSprite(bool outline)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		Color32[] array = new Color32[4096];
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = Mathf.Max(Mathf.Abs((float)j + 0.5f - 32f) - 16f, 0f);
				float num2 = Mathf.Max(Mathf.Abs((float)i + 0.5f - 32f) - 16f, 0f);
				float num3 = Mathf.Sqrt(num * num + num2 * num2) - 16f;
				float num4 = Mathf.Clamp01(0.5f - num3);
				if (outline)
				{
					num4 *= Mathf.Clamp01(num3 + 3f + 0.5f);
				}
				array[i * 64 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num4 * 255f));
			}
		}
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		val.Apply(false, true);
		Object.DontDestroyOnLoad((Object)(object)val);
		Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(16f, 16f, 16f, 16f));
		Object.DontDestroyOnLoad((Object)(object)val2);
		return val2;
	}

	private static void SetMusic(Transform root)
	{
	}

	private static bool LoadingUp()
	{
		if (Time.unscaledTime < _nextLoadCheck)
		{
			return _loading;
		}
		_nextLoadCheck = Time.unscaledTime + 0.2f;
		bool flag = PopupUp();
		if (!flag)
		{
			try
			{
				flag = (Object)(object)_bg != (Object)null && _bg.activeInHierarchy;
			}
			catch
			{
				_bg = null;
			}
		}
		_loading = flag;
		return flag;
	}

	private static bool PopupUp()
	{
		foreach (Transform root in _roots)
		{
			if ((Object)(object)root != (Object)null && ((Component)root).gameObject.activeInHierarchy)
			{
				return true;
			}
		}
		return false;
	}

	private static bool LoadLikely()
	{
		if (!(Time.unscaledTime < 120f))
		{
			return PopupUp();
		}
		return true;
	}

	private static GameObject FindBackground()
	{
		try
		{
			if ((Object)(object)_bg != (Object)null && _bg.activeInHierarchy)
			{
				return _bg;
			}
		}
		catch
		{
		}
		_bg = null;
		if (Time.unscaledTime < _nextBgFind)
		{
			return null;
		}
		_nextBgFind = Time.unscaledTime + (LoadLikely() ? 0.2f : 2f);
		string[] backgroundNames = BackgroundNames;
		foreach (string text in backgroundNames)
		{
			try
			{
				_bg = GameObject.Find(text);
			}
			catch
			{
			}
			if ((Object)(object)_bg != (Object)null)
			{
				break;
			}
		}
		return _bg;
	}

	private static void Music()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		bool flag = MusicEnabled && LoadingUp();
		if (flag && !_wasLoading)
		{
			if ((Object)(object)_music == (Object)null)
			{
				GameObject val = new GameObject("[Karma] LoadingMusic");
				Object.DontDestroyOnLoad((Object)val);
				_music = val.AddComponent<AudioSource>();
				_music.loop = true;
				_music.playOnAwake = false;
				_music.spatialBlend = 0f;
				_music.priority = 0;
				_music.ignoreListenerPause = true;
				_music.ignoreListenerVolume = true;
				_music.volume = 0f;
			}
			AudioClip val2 = LoadingMusics.Random();
			if ((Object)(object)val2 != (Object)null)
			{
				_music.Stop();
				_music.clip = val2;
				_music.time = 0f;
				_music.Play();
			}
		}
		_wasLoading = flag;
		if ((Object)(object)_music == (Object)null)
		{
			return;
		}
		if (flag && (Object)(object)_music.clip == (Object)null)
		{
			AudioClip val3 = LoadingMusics.Random();
			if ((Object)(object)val3 != (Object)null)
			{
				_music.clip = val3;
				_music.Play();
			}
		}
		_musicFade = Mathf.MoveTowards(_musicFade, flag ? 1f : 0f, Time.unscaledDeltaTime / (flag ? 1f : 1.5f));
		_music.volume = 0.6f * _musicFade;
		if (!flag && _musicFade <= 0f && _music.isPlaying)
		{
			_music.Stop();
		}
	}

	private static void AnimateLogos()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		if (_logos.Count == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float level = SystemAudioPeak.GetLevel();
		_logoSmooth = Mathf.Lerp(_logoSmooth, level, unscaledDeltaTime * 14f);
		_logoPeak = Mathf.Max(_logoPeak * 0.993f, _logoSmooth);
		float num = ((_logoPeak > 0.001f) ? (_logoSmooth / _logoPeak) : 0f);
		if (_logoSmooth > _logoPrev * 1.3f + 0.005f)
		{
			_logoBeat = Mathf.Min(_logoBeat + 0.7f, 1f);
		}
		_logoBeat = Mathf.MoveTowards(_logoBeat, 0f, unscaledDeltaTime * 3.5f);
		_logoPrev = _logoSmooth;
		_logoAngle = (_logoAngle + (36f + num * 90f + _logoBeat * 120f) * unscaledDeltaTime) % 360f;
		Quaternion localRotation = Quaternion.Euler(0f, _logoAngle, 0f);
		Vector2 anchoredPosition = new Vector2(0f, Mathf.Sin(unscaledTime * 1.3f) * 10f + _logoBeat * 6f);
		float num2 = 1f + 0.03f * Mathf.Sin(unscaledTime * 2.2f) + _logoBeat * 0.12f + num * 0.06f;
		for (int num3 = _logos.Count - 1; num3 >= 0; num3--)
		{
			RectTransform val = _logos[num3];
			if ((Object)(object)val == (Object)null)
			{
				_logos.RemoveAt(num3);
			}
			else if (((Component)val).gameObject.activeInHierarchy)
			{
				((Transform)val).localRotation = localRotation;
				val.anchoredPosition = anchoredPosition;
				((Transform)val).localScale = new Vector3(num2, num2, 1f);
			}
		}
	}

	private static void Dump(List<Transform> roots)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Transform root in roots)
			{
				DumpNode(stringBuilder, root, 0);
			}
			string text = Path.Combine(Directories.KarmaPath, "LoadingScreen");
			Directory.CreateDirectory(text);
			File.WriteAllText(Path.Combine(text, "hierarchy.txt"), stringBuilder.ToString());
			MelonLogger.Msg($"[Karma] loading screen: found {roots.Count} VRChat loading object(s); hierarchy written to {text}\\hierarchy.txt");
		}
		catch
		{
		}
	}

	private static void DumpNode(StringBuilder sb, Transform t, int depth)
	{
		if ((Object)(object)t == (Object)null || depth > 12)
		{
			return;
		}
		sb.Append(' ', depth * 2).Append(((Object)t).name).Append(((Component)t).gameObject.activeSelf ? "" : " (off)")
			.Append("  [");
		try
		{
			foreach (Component component in ((Component)t).GetComponents<Component>())
			{
				if (!((Object)(object)component == (Object)null))
				{
					string name = ((MemberInfo)((Object)component).GetIl2CppType()).Name;
					if (!(name == "Transform") && !(name == "RectTransform"))
					{
						sb.Append(name).Append(' ');
					}
				}
			}
		}
		catch
		{
		}
		sb.Append("]\n");
		for (int i = 0; i < t.childCount; i++)
		{
			DumpNode(sb, t.GetChild(i), depth + 1);
		}
	}
}
