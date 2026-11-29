using System;
using System.Collections.Generic;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

public static class MenuGlow
{
	private sealed class Particle
	{
		public RectTransform Rt;

		public Image Img;

		public float U;

		public float Born;

		public float Life;

		public float Size;

		public float Off;

		public float Phase;

		public float Rot;

		public int Sprite;

		public bool Placed;

		public float LastW;

		public float LastH;

		public float LastRot;
	}

	private sealed class Glow
	{
		public RectTransform Target;

		public Graphic TargetGraphic;

		public Image Shape;

		public CanvasGroup Fade;

		public Transform Holder;

		public RectTransform Rt;

		public Image Img;

		public bool Circle;

		public float Radius;

		public int Cut;

		public readonly List<Particle> Parts = new List<Particle>();

		public string PartsFor;
	}

	private sealed class Plate
	{
		public RectTransform Art;

		public Image ArtImg;

		public RectTransform Rt;

		public Image Img;

		public float NextLayout;

		public Color Shown = new Color(-1f, 0f, 0f, 0f);

		public Plate()
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	private static MelonPreferences_Category _cat;

	private static MelonPreferences_Entry<bool> _enabled;

	private static MelonPreferences_Entry<bool> _radial;

	private static MelonPreferences_Entry<bool> _nameplates;

	private static MelonPreferences_Entry<float> _intensity;

	private static MelonPreferences_Entry<float> _spread;

	private static MelonPreferences_Entry<string> _effectName;

	private static GlowEffect _effect;

	private const string QmWindowPath = "Canvas_QuickMenu(Clone)/CanvasGroup/Container/Window";

	private const string ActionMenuPath = "UnscaledUI/ActionMenu/Container/{0}/ActionMenu/Main/Background";

	private static readonly string[] KarmaPanels = new string[3] { "[Karma] Playerlist", "[Karma] Media Player", "[Karma] Avatar" };

	private static readonly List<Glow> _glows = new List<Glow>();

	private static float _nextFind;

	private static float _stutterUntil;

	private static float _nextStutter;

	private static readonly HashSet<string> _loggedErrors = new HashSet<string>();

	private static readonly Random _rng = new Random();

	private static GlowEffect _fx;

	private static int _frameIndex;

	private static Color _col;

	private static Color _baseCol;

	private static float _alpha;

	private static readonly Dictionary<IntPtr, float> _discFraction = new Dictionary<IntPtr, float>();

	private static readonly Dictionary<string, Sprite> _cuts = new Dictionary<string, Sprite>();

	private static readonly Dictionary<IntPtr, Color32[]> _framePixels = new Dictionary<IntPtr, Color32[]>();

	private static readonly Vector2 VUp = new Vector2(0f, 1f);

	private static readonly Vector2 VDown = new Vector2(0f, -1f);

	private static readonly Vector2 VLeft = new Vector2(-1f, 0f);

	private static readonly Vector2 VRight = new Vector2(1f, 0f);

	private static readonly List<Plate> _plates = new List<Plate>();

	private const int HaloPad = 40;

	private const int HaloBlur = 9;

	private const int ArtEnd = 104;

	private static Sprite _halo;

	private static int _haloArtH;

	private static readonly HashSet<string> _layoutLogged = new HashSet<string>();

	public static bool Enabled
	{
		get
		{
			Prefs();
			return _enabled?.Value ?? true;
		}
		set
		{
			Prefs();
			if (_enabled != null)
			{
				_enabled.Value = value;
				Save();
			}
		}
	}

	public static bool RadialGlow
	{
		get
		{
			Prefs();
			return _radial?.Value ?? true;
		}
		set
		{
			Prefs();
			if (_radial != null)
			{
				_radial.Value = value;
				Save();
			}
			if (value)
			{
				_nextFind = 0f;
			}
		}
	}

	public static bool NameplateGlow
	{
		get
		{
			Prefs();
			return _nameplates?.Value ?? true;
		}
		set
		{
			Prefs();
			if (_nameplates != null)
			{
				_nameplates.Value = value;
				Save();
			}
		}
	}

	public static float Intensity
	{
		get
		{
			Prefs();
			return Mathf.Clamp(_intensity?.Value ?? 0.85f, 0.05f, 1f);
		}
		set
		{
			Prefs();
			if (_intensity != null)
			{
				_intensity.Value = value;
			}
		}
	}

	public static float Spread
	{
		get
		{
			Prefs();
			return Mathf.Clamp(_spread?.Value ?? 70f, 10f, 300f);
		}
		set
		{
			Prefs();
			if (_spread != null)
			{
				_spread.Value = value;
			}
		}
	}

	public static GlowEffect Effect
	{
		get
		{
			if (_effect == null)
			{
				Prefs();
				_effect = GlowEffects.Find(_effectName?.Value ?? "Karma") ?? GlowEffects.All[0];
				if (!_effect.EnsureLoaded())
				{
					_effect = GlowEffects.Find("Classic");
				}
				_effect.EnsureLoaded();
			}
			return _effect;
		}
	}

	public static string EffectLabel => Effect.Label;

	private static Color Theme
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return GlowTheme.Current;
		}
	}

	private static void Prefs()
	{
		if (_cat != null)
		{
			return;
		}
		try
		{
			_cat = MelonPreferences.CreateCategory("KarmaMenuGlow", "Karma Menu Glow");
			_enabled = _cat.CreateEntry<bool>("Enabled", true, "Menu glow on", (string)null, false, false, (ValueValidator)null, (string)null);
			_intensity = _cat.CreateEntry<float>("Intensity", 0.85f, "Glow strength (0.1 - 1)", (string)null, false, false, (ValueValidator)null, (string)null);
			_spread = _cat.CreateEntry<float>("Spread", 70f, "How far the glow reaches past the menu (UI units)", (string)null, false, false, (ValueValidator)null, (string)null);
			_effectName = _cat.CreateEntry<string>("Effect", "Wraith", "Effect: a folder name in UserData\\Karma\\Assets\\Glow (or Classic)", (string)null, false, false, (ValueValidator)null, (string)null);
			_radial = _cat.CreateEntry<bool>("Radial", true, "Glow round the Action Menu wheel", (string)null, false, false, (ValueValidator)null, (string)null);
			_nameplates = _cat.CreateEntry<bool>("Nameplates", true, "Glow round Karma's nameplates", (string)null, false, false, (ValueValidator)null, (string)null);
			MelonPreferences_Entry<bool> val = _cat.CreateEntry<bool>("WraithApplied", false, "internal", (string)null, false, false, (ValueValidator)null, (string)null);
			if (!val.Value)
			{
				_effectName.Value = "Wraith";
				val.Value = true;
				_effect = null;
				_enabled.Value = true;
				Save();
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Glow settings: " + ex.Message);
		}
	}

	private static void Save()
	{
		try
		{
			MelonPreferences_Category cat = _cat;
			if (cat != null)
			{
				cat.SaveToFile(false);
			}
		}
		catch
		{
		}
	}

	public static string NextEffect(int dir = 1)
	{
		List<GlowEffect> all = GlowEffects.All;
		int num = Math.Max(0, all.IndexOf(Effect));
		for (int i = 0; i < all.Count; i++)
		{
			num = (num + dir + all.Count) % all.Count;
			if (all[num].EnsureLoaded())
			{
				break;
			}
		}
		SetEffect(all[num]);
		return all[num].Label;
	}

	public static void SetEffect(GlowEffect e)
	{
		if (e == null || !e.EnsureLoaded())
		{
			return;
		}
		_effect = e;
		Prefs();
		if (_effectName != null)
		{
			_effectName.Value = e.Name;
			Save();
		}
		foreach (Glow glow in _glows)
		{
			ClearParticles(glow);
		}
		ClearCuts();
		_stutterUntil = 0f;
		MelonLogger.Msg("[Karma] Menu Glow effect: " + e.Label);
	}

	public static void ReloadEffects()
	{
		string text = _effect?.Name;
		GlowEffects.Scan();
		_effect = null;
		if (text != null)
		{
			Prefs();
			if (_effectName != null)
			{
				_effectName.Value = text;
			}
		}
		foreach (Glow glow in _glows)
		{
			ClearParticles(glow);
		}
		ClearCuts();
		_ = Effect;
	}

	public static void OnToggle(bool state)
	{
		Enabled = state;
		if (!state)
		{
			foreach (Glow glow in _glows)
			{
				try
				{
					if ((Object)(object)glow.Rt != (Object)null && !glow.Circle)
					{
						((Component)glow.Rt).gameObject.SetActive(false);
					}
				}
				catch
				{
				}
			}
		}
		else
		{
			_nextFind = 0f;
		}
		MelonLogger.Msg("[Karma] Menu Glow: " + (state ? "ON" : "OFF") + (state ? $" ({_glows.Count} panel(s), {EffectLabel})" : ""));
	}

	public static void OnUpdate()
	{
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		bool enabled = Enabled;
		bool radialGlow = RadialGlow;
		bool nameplateGlow = NameplateGlow;
		if (!enabled && !radialGlow && !nameplateGlow && _plates.Count == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime >= _nextFind)
		{
			_nextFind = unscaledTime + 3f;
			FindTargets();
		}
		GlowEffect effect = Effect;
		Sprite[] frames = effect.Frames;
		if (frames == null || frames.Length == 0)
		{
			return;
		}
		_fx = effect;
		_frameIndex = ((effect.Fps > 0f && frames.Length > 1) ? ((int)(unscaledTime * effect.Fps) % frames.Length) : 0);
		_baseCol = (effect.HueCycle ? Cycle(unscaledTime, effect.HueSpeed) : Theme);
		_alpha = Mathf.Clamp01(Intensity * Pulse(effect, unscaledTime));
		_col = new Color(_baseCol.r, _baseCol.g, _baseCol.b, _alpha);
		float spread = Spread * (1f + effect.SizePulse * Mathf.Sin(unscaledTime * 1.6f));
		for (int num = _glows.Count - 1; num >= 0; num--)
		{
			Glow glow = _glows[num];
			try
			{
				if ((Object)(object)glow.Target == (Object)null || (Object)(object)glow.Rt == (Object)null)
				{
					Drop(num);
				}
				else
				{
					bool flag = (glow.Circle ? radialGlow : enabled) && ((Component)glow.Target).gameObject.activeInHierarchy && ((Object)(object)glow.TargetGraphic == (Object)null || ((Behaviour)glow.TargetGraphic).enabled);
					if (((Component)glow.Rt).gameObject.activeSelf != flag)
					{
						((Component)glow.Rt).gameObject.SetActive(flag);
					}
					if (flag)
					{
						Vector2 panel = (glow.Circle ? FitCircle(glow, spread) : Fit(glow, spread));
						float num2 = 1f;
						try
						{
							if ((Object)(object)glow.Fade != (Object)null)
							{
								num2 = glow.Fade.alpha;
							}
						}
						catch
						{
						}
						((Graphic)glow.Img).color = new Color(_col.r, _col.g, _col.b, _col.a * num2);
						if (effect.Particles != null && effect.Count > 0 && effect.ParticleSprites != null && effect.ParticleSprites.Length != 0)
						{
							UpdateParticles(glow, effect, unscaledTime, panel, spread, _baseCol, _alpha * num2);
						}
						else if (glow.Parts.Count > 0)
						{
							ClearParticles(glow);
						}
					}
				}
			}
			catch (Exception e)
			{
				LogOnce("update " + (((Object)(object)glow.Target != (Object)null) ? ((Object)glow.Target).name : "?"), e);
				Drop(num);
			}
		}
		UpdatePlates();
	}

	private static float Pulse(GlowEffect fx, float t)
	{
		switch (fx.Pulse)
		{
		case "breathe":
			return 0.72f + 0.28f * Mathf.Sin(t * 2f);
		case "flicker":
			return 0.8f + 0.2f * Mathf.Sin(t * 2.4f) + 0.06f * Mathf.Sin(t * 17f);
		case "strobe":
			if (!(Mathf.Sin(t * 9f) > 0f))
			{
				return 0.35f;
			}
			return 1f;
		case "neon":
		{
			if (t >= _nextStutter)
			{
				_stutterUntil = t + 0.12f + (float)_rng.NextDouble() * 0.25f;
				_nextStutter = t + 3f + (float)_rng.NextDouble() * 6f;
			}
			float num = 0.93f + 0.07f * Mathf.Sin(t * 1.3f);
			if (t < _stutterUntil && Mathf.PerlinNoise(t * 38f, 0.5f) > 0.45f)
			{
				num *= 0.25f;
			}
			return num;
		}
		default:
			return 1f;
		}
	}

	private static Color Cycle(float t, float speed)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		float num = default;
		float num2 = default;
		float num3 = default;
		Color.RGBToHSV(Theme, ref num, ref num2, ref num3);
		float num4 = t * speed;
		Color result = Color.HSVToRGB(num4 - Mathf.Floor(num4), Mathf.Max(num2, 0.75f), Mathf.Max(num3, 0.95f));
		result.a = 1f;
		return result;
	}

	private static float CornerRadius(Image shape, Vector2 size)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)shape == (Object)null)
		{
			return 0f;
		}
		try
		{
			if ((int)shape.type != 1 || (Object)(object)shape.sprite == (Object)null)
			{
				return 0f;
			}
			Vector4 border = shape.sprite.border;
			float num = Mathf.Max(Mathf.Max(border.x, border.y), Mathf.Max(border.z, border.w));
			float pixelsPerUnit = shape.pixelsPerUnit;
			if (num <= 0f || pixelsPerUnit <= 0f)
			{
				return 0f;
			}
			return Mathf.Min(num / pixelsPerUnit, Mathf.Min(size.x, size.y) * 0.5f);
		}
		catch
		{
			return 0f;
		}
	}

	private static int CutFor(float radius, float spread, int border, int max)
	{
		if (radius <= 0.5f)
		{
			return 0;
		}
		return Mathf.Clamp(Mathf.RoundToInt(radius * (float)border / Mathf.Max(10f, spread) / 4f) * 4, 0, max);
	}

	private static Vector2 Fit(Glow g, float spread)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Invalid comparison between Unknown and I4
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		Transform parent = ((Transform)g.Rt).parent;
		Rect rect = g.Target.rect;
		Vector3 val = parent.InverseTransformPoint(((Transform)g.Target).TransformPoint(new Vector3(rect.x, rect.y, 0f)));
		Vector3 val2 = parent.InverseTransformPoint(((Transform)g.Target).TransformPoint(new Vector3(rect.x + rect.width, rect.y + rect.height, 0f)));
		Vector2 val3 = new Vector2(MathF.Abs(val2.x - val.x), MathF.Abs(val2.y - val.y));
		((Transform)g.Rt).localPosition = new Vector3((val.x + val2.x) * 0.5f, (val.y + val2.y) * 0.5f, (val.z + val2.z) * 0.5f);
		g.Rt.sizeDelta = new Vector2(val3.x + spread * 2f, val3.y + spread * 2f);
		float num = ((rect.width > 0.01f) ? (val3.x / rect.width) : 1f);
		g.Radius = CornerRadius(g.Shape, new Vector2(rect.width, rect.height)) * num;
		g.Cut = CutFor(g.Radius, Spread, _fx.Border, 96);
		Sprite val4 = ((g.Cut > 0) ? Rounded(_fx, _frameIndex, g.Cut) : _fx.Frames[_frameIndex]);
		if ((Object)(object)val4 == (Object)null)
		{
			val4 = _fx.Frames[_frameIndex];
		}
		if ((Object)(object)g.Img.sprite == (Object)null || ((Il2CppObjectBase)g.Img.sprite).Pointer != ((Il2CppObjectBase)val4).Pointer)
		{
			g.Img.sprite = val4;
		}
		if ((int)g.Img.type != 1)
		{
			g.Img.type = (Type)1;
		}
		float num2 = (float)(_fx.Border + g.Cut) / Mathf.Max(10f, spread + ((g.Cut > 0) ? g.Radius : 0f));
		if (MathF.Abs(g.Img.pixelsPerUnitMultiplier - num2) > 0.001f)
		{
			g.Img.pixelsPerUnitMultiplier = num2;
		}
		int siblingIndex = g.Holder.GetSiblingIndex();
		int siblingIndex2 = ((Transform)g.Rt).GetSiblingIndex();
		if (siblingIndex2 != siblingIndex - 1)
		{
			((Transform)g.Rt).SetSiblingIndex((siblingIndex2 < siblingIndex) ? (siblingIndex - 1) : siblingIndex);
		}
		return val3;
	}

	private static Vector2 FitCircle(Glow g, float spread)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		Transform parent = ((Transform)g.Rt).parent;
		Rect rect = g.Target.rect;
		Vector3 val = parent.InverseTransformPoint(((Transform)g.Target).TransformPoint(new Vector3(rect.x, rect.y, 0f)));
		Vector3 val2 = parent.InverseTransformPoint(((Transform)g.Target).TransformPoint(new Vector3(rect.x + rect.width, rect.y + rect.height, 0f)));
		float num = MathF.Min(MathF.Abs(val2.x - val.x), MathF.Abs(val2.y - val.y)) * DiscFraction(g.TargetGraphic);
		g.Radius = num * 0.5f;
		((Transform)g.Rt).localPosition = new Vector3((val.x + val2.x) * 0.5f, (val.y + val2.y) * 0.5f, (val.z + val2.z) * 0.5f);
		g.Rt.sizeDelta = new Vector2(num + spread * 2f, num + spread * 2f);
		g.Cut = Mathf.Clamp(Mathf.RoundToInt(g.Radius * (float)_fx.Border / Mathf.Max(10f, Spread) / 8f) * 8, 8, 640);
		Sprite val3 = Ring(_fx, _frameIndex, g.Cut);
		if ((Object)(object)val3 != (Object)null && ((Object)(object)g.Img.sprite == (Object)null || ((Il2CppObjectBase)g.Img.sprite).Pointer != ((Il2CppObjectBase)val3).Pointer))
		{
			g.Img.sprite = val3;
		}
		if ((int)g.Img.type != 0)
		{
			g.Img.type = (Type)0;
		}
		int siblingIndex = g.Holder.GetSiblingIndex();
		int siblingIndex2 = ((Transform)g.Rt).GetSiblingIndex();
		if (siblingIndex2 != siblingIndex - 1)
		{
			((Transform)g.Rt).SetSiblingIndex((siblingIndex2 < siblingIndex) ? (siblingIndex - 1) : siblingIndex);
		}
		return new Vector2(num, num);
	}

	private static float DiscFraction(Graphic g)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Texture val = null;
		try
		{
			val = (((Object)(object)g != (Object)null) ? g.mainTexture : null);
		}
		catch
		{
		}
		if ((Object)(object)val == (Object)null)
		{
			return 0.52f;
		}
		if (_discFraction.TryGetValue(((Il2CppObjectBase)val).Pointer, out var value))
		{
			return value;
		}
		value = 1f;
		RenderTexture val2 = null;
		RenderTexture active = null;
		Texture2D val3 = null;
		try
		{
			val2 = RenderTexture.GetTemporary(256, 256, 0, (RenderTextureFormat)0);
			Graphics.Blit(val, val2);
			active = RenderTexture.active;
			RenderTexture.active = val2;
			val3 = new Texture2D(256, 256, (TextureFormat)4, false);
			val3.ReadPixels(new Rect(0f, 0f, 256f, 256f), 0, 0);
			val3.Apply(false);
			Color32[] array = Il2CppArrayBase<Color32>.op_Implicit((Il2CppArrayBase<Color32>)(object)val3.GetPixels32());
			int num = 128;
			int num2 = 0;
			int[,] array2 = new int[4, 2]
			{
				{ 1, 0 },
				{ -1, 0 },
				{ 0, 1 },
				{ 0, -1 }
			};
			for (int i = 0; i < 4; i++)
			{
				for (int num3 = num - 1; num3 > 0; num3--)
				{
					int num4 = num + array2[i, 0] * num3;
					int num5 = num + array2[i, 1] * num3;
					if (num4 >= 0 && num5 >= 0 && num4 < 256 && num5 < 256 && array[num5 * 256 + num4].a > 128)
					{
						num2 = Math.Max(num2, num3);
						break;
					}
				}
			}
			if (num2 > 8)
			{
				value = Mathf.Clamp01(((float)num2 + 1f) / (float)num);
			}
			if (value > 0.95f)
			{
				value = 0.52f;
			}
			MelonLogger.Msg($"[Karma] Menu Glow: Action Menu disc is {value:P0} of its graphic");
		}
		catch (Exception e)
		{
			LogOnce("measuring the Action Menu", e);
		}
		finally
		{
			try
			{
				RenderTexture.active = active;
			}
			catch
			{
			}
			if ((Object)(object)val2 != (Object)null)
			{
				try
				{
					RenderTexture.ReleaseTemporary(val2);
				}
				catch
				{
				}
			}
			if ((Object)(object)val3 != (Object)null)
			{
				try
				{
					Object.Destroy((Object)(object)val3);
				}
				catch
				{
				}
			}
		}
		_discFraction[((Il2CppObjectBase)val).Pointer] = value;
		return value;
	}

	private static void ClearCuts()
	{
		foreach (Sprite value in _cuts.Values)
		{
			try
			{
				if ((Object)(object)value != (Object)null)
				{
					Texture2D texture = value.texture;
					Object.Destroy((Object)(object)value);
					if ((Object)(object)texture != (Object)null)
					{
						Object.Destroy((Object)(object)texture);
					}
				}
			}
			catch
			{
			}
		}
		_cuts.Clear();
		_framePixels.Clear();
	}

	private static Color32[] Pixels(Sprite frame, out int n)
	{
		Texture2D texture = frame.texture;
		n = ((Texture)texture).width;
		if (!_framePixels.TryGetValue(((Il2CppObjectBase)texture).Pointer, out var value))
		{
			value = Il2CppArrayBase<Color32>.op_Implicit((Il2CppArrayBase<Color32>)(object)texture.GetPixels32());
			_framePixels[((Il2CppObjectBase)texture).Pointer] = value;
		}
		return value;
	}

	private static Sprite Store(string key, Color32[] px, int w, int border)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(w, w, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(px));
		val.Apply(false, false);
		Sprite val2 = ((border > 0) ? Sprite.Create(val, new Rect(0f, 0f, (float)w, (float)w), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4((float)border, (float)border, (float)border, (float)border)) : Sprite.Create(val, new Rect(0f, 0f, (float)w, (float)w), new Vector2(0.5f, 0.5f), 100f));
		((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
		_cuts[key] = val2;
		return val2;
	}

	private static Sprite Rounded(GlowEffect fx, int fi, int cut)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		string key = fx.Name + "|" + fi + "|r" + cut;
		if (_cuts.TryGetValue(key, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		try
		{
			Color32[] array = Pixels(fx.Frames[fi], out var n);
			int num = Math.Min(fx.Border, n / 2 - 1) + cut;
			int num2 = n + 2 * cut;
			int num3 = num;
			int num4 = num2 - 1 - num;
			Color32[] array2 = new Color32[num2 * num2];
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					int num5;
					if (j < num3)
					{
						num5 = num3;
					}
					else
					{
						num5 = ((j > num4) ? num4 : j);
					}
					int num6;
					if (i < num3)
					{
						num6 = num3;
					}
					else
					{
						num6 = ((i > num4) ? num4 : i);
					}
					float num7 = j - num5;
					float num8 = i - num6;
					float num9 = MathF.Sqrt(num7 * num7 + num8 * num8);
					float num10 = num9 - (float)cut;
					if (!(num10 <= 0f))
					{
						float num11 = (float)(num5 - cut) + num7 / num9 * num10;
						float num12 = (float)(num6 - cut) + num8 / num9 * num10;
						int num13 = Math.Clamp((int)(num11 + 0.5f), 0, n - 1);
						int num14 = Math.Clamp((int)(num12 + 0.5f), 0, n - 1);
						array2[i * num2 + j] = array[num14 * n + num13];
					}
				}
			}
			return Store(key, array2, num2, num);
		}
		catch (Exception e)
		{
			LogOnce("rounding " + fx.Name, e);
			_cuts[key] = null;
			return null;
		}
	}

	private static Sprite Ring(GlowEffect fx, int fi, int r)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		string key = fx.Name + "|" + fi + "|o" + r;
		if (_cuts.TryGetValue(key, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		try
		{
			Color32[] array = Pixels(fx.Frames[fi], out var n);
			int num = Math.Min(fx.Border, n / 2 - 1);
			float num2 = Math.Min(1f, 1024f / (2f * (float)(r + num)));
			int num3 = (int)((float)r * num2);
			int num4 = Math.Max(8, (int)((float)num * num2));
			int num5 = 2 * (num3 + num4);
			float num6 = (float)num5 * 0.5f;
			float num7 = n - 1 - 2 * num;
			Color32[] array2 = new Color32[num5 * num5];
			for (int i = 0; i < num5; i++)
			{
				for (int j = 0; j < num5; j++)
				{
					float num8 = (float)j + 0.5f - num6;
					float num9 = (float)i + 0.5f - num6;
					float num10 = (MathF.Sqrt(num8 * num8 + num9 * num9) - (float)num3) / (float)num4 * (float)num;
					if (!(num10 <= 0f) && !(num10 >= (float)num))
					{
						float num11 = MathF.Atan2(num9, num8) / ((float)Math.PI * 2f) + 0.5f;
						int num12 = Math.Clamp((int)((float)num - num10), 0, n - 1);
						int num13 = Math.Clamp((int)((float)num + num11 * num7), 0, n - 1);
						array2[i * num5 + j] = array[num13 * n + num12];
					}
				}
			}
			return Store(key, array2, num5, 0);
		}
		catch (Exception e)
		{
			LogOnce("ring " + fx.Name, e);
			_cuts[key] = null;
			return null;
		}
	}

	private static Vector2 Mad(Vector2 a, Vector2 b, float k)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(a.x + b.x * k, a.y + b.y * k);
	}

	private static Color ToWhite(Color c, float k)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		return new Color(c.r + (1f - c.r) * k, c.g + (1f - c.g) * k, c.b + (1f - c.b) * k, c.a + (1f - c.a) * k);
	}

	private static void Edge(float u, float hw, float hh, float rad, bool circle, out Vector2 pos, out Vector2 normal, out Vector2 tangent)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		u -= MathF.Floor(u);
		if (circle)
		{
			float x = (float)Math.PI / 2f - u * 2f * (float)Math.PI;
			normal = new Vector2(MathF.Cos(x), MathF.Sin(x));
			pos = new Vector2(normal.x * hw, normal.y * hw);
			tangent = new Vector2(normal.y, 0f - normal.x);
			return;
		}
		rad = MathF.Min(rad, MathF.Min(hw, hh));
		float num = 2f * (hw - rad);
		float num2 = 2f * (hh - rad);
		float num3 = (float)Math.PI / 2f * rad;
		float num4 = 2f * (num + num2) + 4f * num3;
		float num5 = u * num4;
		if (num5 < num)
		{
			pos = new Vector2(0f - hw + rad + num5, hh);
			normal = VUp;
			tangent = VRight;
			return;
		}
		num5 -= num;
		if (num5 < num3)
		{
			Corner(hw - rad, hh - rad, rad, (float)Math.PI / 2f - num5 / MathF.Max(rad, 0.001f), out pos, out normal, out tangent);
			return;
		}
		num5 -= num3;
		if (num5 < num2)
		{
			pos = new Vector2(hw, hh - rad - num5);
			normal = VRight;
			tangent = VDown;
			return;
		}
		num5 -= num2;
		if (num5 < num3)
		{
			Corner(hw - rad, 0f - (hh - rad), rad, (0f - num5) / MathF.Max(rad, 0.001f), out pos, out normal, out tangent);
			return;
		}
		num5 -= num3;
		if (num5 < num)
		{
			pos = new Vector2(hw - rad - num5, 0f - hh);
			normal = VDown;
			tangent = VLeft;
			return;
		}
		num5 -= num;
		if (num5 < num3)
		{
			Corner(0f - (hw - rad), 0f - (hh - rad), rad, -(float)Math.PI / 2f - num5 / MathF.Max(rad, 0.001f), out pos, out normal, out tangent);
			return;
		}
		num5 -= num3;
		if (num5 < num2)
		{
			pos = new Vector2(0f - hw, 0f - hh + rad + num5);
			normal = VLeft;
			tangent = VUp;
		}
		else
		{
			num5 -= num2;
			Corner(0f - (hw - rad), hh - rad, rad, (float)Math.PI - num5 / MathF.Max(rad, 0.001f), out pos, out normal, out tangent);
		}
	}

	private static void Corner(float cx, float cy, float rad, float ang, out Vector2 pos, out Vector2 normal, out Vector2 tangent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		normal = new Vector2(MathF.Cos(ang), MathF.Sin(ang));
		pos = new Vector2(cx + normal.x * rad, cy + normal.y * rad);
		tangent = new Vector2(normal.y, 0f - normal.x);
	}

	private static float Perimeter(float hw, float hh, float rad, bool circle)
	{
		if (circle)
		{
			return MathF.Max(1f, (float)Math.PI * 2f * hw);
		}
		rad = MathF.Min(rad, MathF.Min(hw, hh));
		return MathF.Max(1f, 4f * (hw - rad) + 4f * (hh - rad) + (float)Math.PI * 2f * rad);
	}

	private static float Rand(float a, float b)
	{
		return a + (float)_rng.NextDouble() * (b - a);
	}

	private static int ParticleCount(GlowEffect fx)
	{
		if (fx.Particles == "comet")
		{
			return fx.Count * 10;
		}
		if (fx.Particles == "snake")
		{
			return fx.Count * fx.Length;
		}
		return fx.Count;
	}

	private static void UpdateParticles(Glow g, GlowEffect fx, float t, Vector2 panel, float spread, Color baseCol, float alpha)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		string particles = fx.Particles;
		int num = ParticleCount(fx);
		if (g.PartsFor != fx.Name || g.Parts.Count != num)
		{
			ClearParticles(g);
			g.PartsFor = fx.Name;
			for (int i = 0; i < num; i++)
			{
				g.Parts.Add(NewParticle(g, fx, i));
			}
		}
		float hw = panel.x * 0.5f;
		float hh = panel.y * 0.5f;
		float rad = (g.Circle ? 0f : g.Radius);
		bool circle = g.Circle;
		float num2 = Perimeter(hw, hh, rad, circle);
		Color val = ToWhite(baseCol, 0.35f);
		for (int j = 0; j < g.Parts.Count; j++)
		{
			Particle particle = g.Parts[j];
			float num3 = 0f;
			float num4 = particle.Size * spread;
			float num5 = 0f;
			Vector2 pos;
			Vector2 normal;
			Vector2 tangent;
			switch (particles)
			{
			case "snake":
			{
				int num10 = Math.Max(2, fx.Length);
				int num11 = j / num10;
				int num12 = num10 - 1 - j % num10;
				float num13 = fx.Size * spread * 0.45f / num2;
				float num14 = t * fx.Speed + (float)num11 / (float)fx.Count;
				Vector2 val2 = SnakePoint(num14 - (float)num12 * num13, num12, t, hw, hh, rad, circle, spread);
				Vector2 val3 = SnakePoint(num14 - ((float)num12 - 0.6f) * num13, (float)num12 - 0.6f, t, hw, hh, rad, circle, spread);
				num5 = MathF.Atan2(val3.y - val2.y, val3.x - val2.x) * 57.29578f - 90f;
				float num15 = 1f - 0.6f * (float)num12 / ((float)num10 - 1f);
				float num16 = ((num12 == 0) ? 1f : (0.78f * num15)) * fx.Size * spread;
				Color c;
				if (num12 != 0)
				{
					c = ((num12 % 3 == 0) ? ToWhite(baseCol, 0.22f) : baseCol);
				}
				else
				{
					c = ToWhite(baseCol, 0.3f);
				}
				num3 = ((num12 == num10 - 1) ? 0.55f : 1f);
				SetParticle(particle, val2, num16, num16, num5, c, num3 * alpha);
				break;
			}
			case "comet":
			{
				int num18 = j / 10;
				int num19 = j % 10;
				Edge(t * fx.Speed + (float)num18 / (float)fx.Count - (float)num19 * (spread * 0.22f / num2), hw, hh, rad, circle, out pos, out normal, out tangent);
				float num20 = 1f - (float)num19 / 10f;
				num4 *= 0.35f + 0.65f * num20;
				num3 = num20 * num20;
				SetParticle(particle, pos, num4, num4, 0f, (num19 == 0) ? val : baseCol, num3 * alpha);
				break;
			}
			case "bolt":
			{
				if (t - particle.Born > particle.Life)
				{
					Respawn(particle, fx, t, spread);
				}
				Edge(particle.U, hw, hh, rad, circle, out pos, out normal, out tangent);
				num5 = MathF.Atan2(normal.y, normal.x) * 57.29578f - 90f + particle.Rot;
				num3 = ((_rng.NextDouble() > 0.2) ? 1f : 0.35f);
				Rect rect = fx.ParticleSprites[particle.Sprite].rect;
				float num9 = num4;
				float w = num9 * rect.width / MathF.Max(1f, rect.height);
				SetParticle(particle, Mad(pos, normal, -2f), w, num9, num5, ToWhite(baseCol, 0.25f), num3 * alpha);
				break;
			}
			case "star":
			{
				if (t - particle.Born > particle.Life)
				{
					Respawn(particle, fx, t, spread);
				}
				Edge(particle.U, hw, hh, rad, circle, out pos, out normal, out tangent);
				float num17 = MathF.Sin((float)Math.PI * Mathf.Clamp01((t - particle.Born) / particle.Life));
				num3 = num17 * num17;
				SetParticle(particle, Mad(pos, normal, particle.Off), num4 * (0.6f + 0.4f * num17), num4 * (0.6f + 0.4f * num17), particle.Rot, ToWhite(baseCol, 0.3f * num17), num3 * alpha);
				break;
			}
			default:
			{
				if (t - particle.Born > particle.Life)
				{
					Respawn(particle, fx, t, spread);
				}
				Edge(particle.U, hw, hh, rad, circle, out pos, out normal, out tangent);
				float num6 = t - particle.Born;
				float num7 = Mathf.Clamp01(num6 / particle.Life);
				float k = num6 * fx.Speed * spread;
				Vector2 pos2 = Mad(Mad(pos, normal, k), tangent, MathF.Sin(num6 * 3f + particle.Phase) * spread * 0.08f);
				num3 = MathF.Pow(1f - num7, 1.3f) * Mathf.Clamp01(num6 * 6f);
				float num8 = num4 * (1f - 0.5f * num7);
				SetParticle(particle, pos2, num8, num8, 0f, ToWhite(baseCol, 0.2f * (1f - num7)), num3 * alpha);
				break;
			}
			}
		}
	}

	private static Vector2 SnakePoint(float u, float k, float t, float hw, float hh, float rad, bool circle, float spread)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Edge(u, hw, hh, rad, circle, out var pos, out var normal, out var _);
		float num = MathF.Sin(t * 5f - k * 0.55f) * spread * 0.13f;
		return Mad(pos, normal, spread * 0.32f + num);
	}

	private static Particle NewParticle(Glow g, GlowEffect fx, int i)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Karma_GlowFx")
		{
			layer = ((Component)g.Rt).gameObject.layer
		};
		RectTransform val2 = val.AddComponent<RectTransform>();
		((Transform)val2).SetParent((Transform)(object)g.Rt, false);
		Vector2 val3 = (val2.pivot = new Vector2(0.5f, 0.5f));
		Vector2 anchorMin = (val2.anchorMax = val3);
		val2.anchorMin = anchorMin;
		Image val6 = val.AddComponent<Image>();
		((Graphic)val6).raycastTarget = false;
		if (fx.Particles == "bolt")
		{
			val2.pivot = new Vector2(0.5f, 0f);
		}
		Particle particle = new Particle
		{
			Rt = val2,
			Img = val6
		};
		if (fx.Particles == "snake")
		{
			int num = Math.Max(2, fx.Length);
			bool flag = i % num == num - 1;
			int num2 = fx.ParticleIndex("head");
			int num3 = fx.ParticleIndex("body");
			particle.Sprite = ((!flag) ? ((num3 >= 0) ? num3 : 0) : ((num2 >= 0) ? num2 : 0));
		}
		else
		{
			particle.Sprite = ((!(fx.Particles == "comet")) ? _rng.Next(fx.ParticleSprites.Length) : 0);
		}
		val6.sprite = fx.ParticleSprites[Math.Min(particle.Sprite, fx.ParticleSprites.Length - 1)];
		particle.Born = Time.unscaledTime - Rand(0f, fx.Life);
		particle.Life = fx.Life * Rand(0.6f, 1.4f);
		particle.U = Rand(0f, 1f);
		particle.Size = fx.Size * Rand(0.7f, 1.3f);
		particle.Off = Rand(0.15f, 0.8f);
		particle.Phase = Rand(0f, 6.3f);
		ref float rot = ref particle.Rot;
		float num4;
		if (fx.Particles == "star")
		{
			num4 = ((_rng.Next(2) == 0) ? 0f : 45f);
		}
		else
		{
			num4 = Rand(-12f, 12f);
		}
		rot = num4;
		if (fx.Particles == "comet" || fx.Particles == "snake")
		{
			particle.Size = fx.Size;
		}
		return particle;
	}

	private static void Respawn(Particle p, GlowEffect fx, float t, float spread)
	{
		p.Born = t;
		p.Life = fx.Life * Rand(0.6f, 1.4f);
		p.U = Rand(0f, 1f);
		p.Size = fx.Size * Rand(0.7f, 1.3f);
		p.Off = Rand(0.15f, 0.8f);
		p.Phase = Rand(0f, 6.3f);
		ref float rot = ref p.Rot;
		float num;
		if (fx.Particles == "star")
		{
			num = ((_rng.Next(2) == 0) ? 0f : 45f);
		}
		else
		{
			num = Rand(-12f, 12f);
		}
		rot = num;
		if (fx.ParticleSprites.Length > 1)
		{
			p.Sprite = _rng.Next(fx.ParticleSprites.Length);
			p.Img.sprite = fx.ParticleSprites[p.Sprite];
		}
	}

	private static void SetParticle(Particle p, Vector2 pos, float w, float h, float rot, Color c, float a)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		p.Rt.anchoredPosition = pos;
		if (!p.Placed || w != p.LastW || h != p.LastH)
		{
			p.Rt.sizeDelta = new Vector2(w, h);
			p.LastW = w;
			p.LastH = h;
		}
		if (!p.Placed || rot != p.LastRot)
		{
			((Transform)p.Rt).localEulerAngles = new Vector3(0f, 0f, rot);
			p.LastRot = rot;
		}
		p.Placed = true;
		c.a = Mathf.Clamp01(a);
		((Graphic)p.Img).color = c;
	}

	private static void ClearParticles(Glow g)
	{
		foreach (Particle part in g.Parts)
		{
			try
			{
				if ((Object)(object)part.Rt != (Object)null)
				{
					Object.Destroy((Object)(object)((Component)part.Rt).gameObject);
				}
			}
			catch
			{
			}
		}
		g.Parts.Clear();
		g.PartsFor = null;
	}

	private static void Drop(int i)
	{
		ClearParticles(_glows[i]);
		try
		{
			if ((Object)(object)_glows[i].Rt != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)_glows[i].Rt).gameObject);
			}
		}
		catch
		{
		}
		_glows.RemoveAt(i);
	}

	private static void LogOnce(string what, Exception e)
	{
		if (_loggedErrors.Add(what + e.GetType().Name))
		{
			MelonLogger.Warning("[Karma] Menu Glow: " + what + ": " + e.Message);
		}
	}

	private static Sprite Halo()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_halo != (Object)null)
		{
			return _halo;
		}
		Sprite val = Assets.LoadSprite("NameplateBase.png");
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		Texture2D texture = val.texture;
		int width = ((Texture)texture).width;
		int height = ((Texture)texture).height;
		Color32[] array = Il2CppArrayBase<Color32>.op_Implicit((Il2CppArrayBase<Color32>)(object)texture.GetPixels32());
		int num = width + 80;
		int num2 = height + 80;
		float[] array2 = new float[num * num2];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				array2[(i + 40) * num + j + 40] = (float)(int)array[i * width + j].a / 255f;
			}
		}
		float[] array3 = Blur(Blur(array2, num, num2, 9), num, num2, 9);
		Color32[] array4 = new Color32[num * num2];
		for (int k = 0; k < array4.Length; k++)
		{
			float num3 = Math.Min(1f, array3[k] * 2.4f);
			num3 = num3 * num3 * (3f - 2f * num3);
			float num4 = Math.Min(1f, array3[k] * 6f) * (1f - array2[k]);
			float num5 = Math.Min(1f, (num3 * 0.75f + num4 * 0.35f) * (1f - array2[k] * 0.85f));
			array4[k] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num5 * 255f));
		}
		Texture2D val2 = new Texture2D(num, num2, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
		val2.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array4));
		val2.Apply(false, true);
		_halo = Sprite.Create(val2, new Rect(0f, 0f, (float)num, (float)num2), new Vector2(0.5f, 0.5f), val.pixelsPerUnit, 0u, (SpriteMeshType)0, new Vector4(144f, 0f, 144f, 0f));
		Sprite halo = _halo;
		((Object)halo).hideFlags = (HideFlags)(((Object)halo).hideFlags | 0x20);
		_haloArtH = height;
		return _halo;
	}

	private static float[] Blur(float[] src, int W, int H, int r)
	{
		float[] array = new float[W * H];
		float[] array2 = new float[W * H];
		float num = 2 * r + 1;
		for (int i = 0; i < H; i++)
		{
			float num2 = 0f;
			int num3 = i * W;
			for (int j = -r; j <= r; j++)
			{
				num2 += src[num3 + Math.Clamp(j, 0, W - 1)];
			}
			for (int k = 0; k < W; k++)
			{
				array[num3 + k] = num2 / num;
				num2 += src[num3 + Math.Min(W - 1, k + r + 1)] - src[num3 + Math.Max(0, k - r)];
			}
		}
		for (int l = 0; l < W; l++)
		{
			float num4 = 0f;
			for (int m = -r; m <= r; m++)
			{
				num4 += array[Math.Clamp(m, 0, H - 1) * W + l];
			}
			for (int n = 0; n < H; n++)
			{
				array2[n * W + l] = num4 / num;
				num4 += array[Math.Min(H - 1, n + r + 1) * W + l] - array[Math.Max(0, n - r) * W + l];
			}
		}
		return array2;
	}

	public static void AttachNameplate(Transform nameBar)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Transform val = nameBar.Find("Art");
			RectTransform val2 = (((Object)(object)val != (Object)null) ? ((Il2CppObjectBase)val).TryCast<RectTransform>() : null);
			Sprite val3 = Halo();
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)val3 == (Object)null))
			{
				GameObject val4 = new GameObject("Karma_Glow_Nameplate")
				{
					layer = ((Component)nameBar).gameObject.layer
				};
				RectTransform val5 = val4.AddComponent<RectTransform>();
				((Transform)val5).SetParent(nameBar, false);
				val4.AddComponent<LayoutElement>().ignoreLayout = true;
				((Transform)val5).SetAsFirstSibling();
				val5.anchorMin = val2.anchorMin;
				val5.anchorMax = val2.anchorMax;
				val5.pivot = val2.pivot;
				Image val6 = val4.AddComponent<Image>();
				val6.sprite = val3;
				val6.type = (Type)1;
				val6.fillCenter = true;
				((Graphic)val6).raycastTarget = false;
				((Graphic)val6).color = new Color(0f, 0f, 0f, 0f);
				val4.SetActive(false);
				_plates.Add(new Plate
				{
					Art = val2,
					ArtImg = ((Component)val2).GetComponent<Image>(),
					Rt = val5,
					Img = val6
				});
			}
		}
		catch (Exception e)
		{
			LogOnce("nameplate", e);
		}
	}

	private static void UpdatePlates()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		if (_plates.Count == 0 || _fx == null)
		{
			return;
		}
		bool nameplateGlow = NameplateGlow;
		float unscaledTime = Time.unscaledTime;
		for (int num = _plates.Count - 1; num >= 0; num--)
		{
			Plate plate = _plates[num];
			try
			{
				if ((Object)(object)plate.Art == (Object)null || (Object)(object)plate.Img == (Object)null)
				{
					_plates.RemoveAt(num);
				}
				else
				{
					if (((Component)plate.Img).gameObject.activeSelf != nameplateGlow)
					{
						((Component)plate.Img).gameObject.SetActive(nameplateGlow);
					}
					if (nameplateGlow && ((Component)plate.Art).gameObject.activeInHierarchy)
					{
						Color col = _col;
						if (Mathf.Abs(col.a - plate.Shown.a) > 0.004f || Mathf.Abs(col.r - plate.Shown.r) > 0.004f || Mathf.Abs(col.g - plate.Shown.g) > 0.004f || Mathf.Abs(col.b - plate.Shown.b) > 0.004f)
						{
							((Graphic)plate.Img).color = col;
							plate.Shown = col;
						}
						if (!(unscaledTime < plate.NextLayout))
						{
							plate.NextLayout = unscaledTime + 0.5f + (float)(num % 8) * 0.02f;
							float num2 = (((Object)(object)plate.ArtImg != (Object)null) ? (plate.ArtImg.pixelsPerUnit * Mathf.Max(0.01f, plate.ArtImg.pixelsPerUnitMultiplier)) : 1f);
							if ((Object)(object)plate.ArtImg != (Object)null && MathF.Abs(plate.Img.pixelsPerUnitMultiplier - plate.ArtImg.pixelsPerUnitMultiplier) > 0.001f)
							{
								plate.Img.pixelsPerUnitMultiplier = plate.ArtImg.pixelsPerUnitMultiplier;
							}
							float num3 = 40f / Mathf.Max(0.01f, num2);
							Rect rect = plate.Art.rect;
							float num4 = 40f * rect.height / Mathf.Max(1f, (float)_haloArtH);
							Vector2 val = plate.Art.offsetMin - new Vector2(num3, num4);
							Vector2 val2 = plate.Art.offsetMax + new Vector2(num3, num4);
							if (plate.Rt.offsetMin != val || plate.Rt.offsetMax != val2)
							{
								plate.Rt.offsetMin = val;
								plate.Rt.offsetMax = val2;
							}
						}
					}
				}
			}
			catch
			{
				_plates.RemoveAt(num);
			}
		}
	}

	private static Transform UserInterface()
	{
		Transform val = KarmaUI.Launchpad;
		while ((Object)(object)val != (Object)null)
		{
			if (((Object)val).name == "UserInterface")
			{
				return val;
			}
			val = val.parent;
		}
		GameObject val2 = GameObject.Find("UserInterface");
		if (!((Object)(object)val2 != (Object)null))
		{
			return null;
		}
		return val2.transform;
	}

	private static void FindTargets()
	{
		try
		{
			Transform val = UserInterface();
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			try
			{
				Transform val2 = val.Find("Canvas_MainMenu(Clone)/Container/MMParent");
				if ((Object)(object)val2 != (Object)null)
				{
					RectTransform val3 = PanelRect(val2, 3, out var graphic);
					Attach(val3 ?? RT(val2), graphic, "Main Menu");
					if ((Object)(object)val3 == (Object)null)
					{
						LogLayoutOnce(val2);
					}
				}
			}
			catch (Exception e)
			{
				LogOnce("finding the Main Menu", e);
			}
			string[] array = new string[2] { "MenuL", "MenuR" };
			foreach (string text in array)
			{
				try
				{
					Transform val4 = val.Find($"UnscaledUI/ActionMenu/Container/{text}/ActionMenu/Main/Background");
					if ((Object)(object)val4 != (Object)null)
					{
						Attach(RT(val4), ((Component)val4).GetComponent<Graphic>(), "Action Menu " + text, circle: true);
					}
				}
				catch (Exception e2)
				{
					LogOnce("finding the Action Menu", e2);
				}
			}
			Transform val5 = val.Find("Canvas_QuickMenu(Clone)/CanvasGroup/Container/Window");
			if ((Object)(object)val5 == (Object)null)
			{
				return;
			}
			Transform val6 = val5.Find("QMParent");
			if ((Object)(object)val6 != (Object)null)
			{
				RectTransform val7 = PanelRect(val6, 3, out var graphic2);
				Attach(val7 ?? RT(val6), graphic2, "Quick Menu");
				if ((Object)(object)val7 == (Object)null)
				{
					LogLayoutOnce(val6);
				}
			}
			array = new string[2] { "Wing_Left", "Wing_Right" };
			foreach (string text2 in array)
			{
				Transform val8 = val5.Find(text2 + "/Container/InnerContainer/Background");
				if ((Object)(object)val8 != (Object)null)
				{
					Attach(RT(val8), ((Component)val8).GetComponent<Graphic>(), text2);
				}
			}
			array = KarmaPanels;
			foreach (string text3 in array)
			{
				Transform val9 = FindByName(val5, text3, 4);
				if ((Object)(object)val9 != (Object)null)
				{
					Attach(RT(val9), ((Component)val9).GetComponent<Graphic>(), text3);
				}
			}
		}
		catch (Exception e3)
		{
			LogOnce("finding the panels", e3);
		}
	}

	private static RectTransform RT(Transform t)
	{
		if ((Object)(object)t == (Object)null)
		{
			return null;
		}
		try
		{
			return ((Il2CppObjectBase)t).TryCast<RectTransform>();
		}
		catch
		{
			return null;
		}
	}

	private static Image ShapeOf(RectTransform target)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		try
		{
			Image component = ((Component)target).GetComponent<Image>();
			if ((Object)(object)component != (Object)null)
			{
				return component;
			}
			for (int i = 0; i < ((Transform)target).childCount; i++)
			{
				Image component2 = ((Component)((Transform)target).GetChild(i)).GetComponent<Image>();
				if ((Object)(object)component2 != (Object)null && (int)component2.type == 1)
				{
					return component2;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static Image FindBackground(Transform root, int maxDepth)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		Image val = null;
		Image val2 = null;
		int num = int.MaxValue;
		float num2 = 0f;
		float num3 = 0f;
		RectTransform val3 = RT(root);
		float num4 = 0f;
		try
		{
			if ((Object)(object)val3 != (Object)null)
			{
				Rect rect = val3.rect;
				num4 = Mathf.Abs(rect.width * rect.height);
			}
		}
		catch
		{
		}
		foreach (Image componentsInChild in ((Component)root).GetComponentsInChildren<Image>(true))
		{
			if ((Object)(object)componentsInChild == (Object)null || ((Object)componentsInChild).name.StartsWith("Karma_", StringComparison.Ordinal) || ((Object)componentsInChild).name.StartsWith("[Karma]", StringComparison.Ordinal))
			{
				continue;
			}
			int num5 = 0;
			Transform val4 = ((Component)componentsInChild).transform;
			while ((Object)(object)val4 != (Object)null && ((Il2CppObjectBase)val4).Pointer != ((Il2CppObjectBase)root).Pointer)
			{
				num5++;
				val4 = val4.parent;
			}
			if (num5 > maxDepth)
			{
				continue;
			}
			Rect rect2 = ((Graphic)componentsInChild).rectTransform.rect;
			float num6 = Mathf.Abs(rect2.width * rect2.height);
			if (((Object)componentsInChild).name.StartsWith("BackgroundLayer", StringComparison.Ordinal) || (((Object)componentsInChild).name.StartsWith("Background", StringComparison.Ordinal) && num5 <= 1))
			{
				if (num5 < num || (num5 == num && num6 > num2))
				{
					val = componentsInChild;
					num = num5;
					num2 = num6;
				}
			}
			else if (num5 <= 2 && num6 > num3 && (num4 <= 0f || num6 >= num4 * 0.5f))
			{
				val2 = componentsInChild;
				num3 = num6;
			}
		}
		return val ?? val2;
	}

	private static RectTransform PanelRect(Transform root, int maxDepth, out Graphic graphic)
	{
		graphic = null;
		Transform val = FindByPrefix(root, "BackgroundLayer", maxDepth);
		if ((Object)(object)val != (Object)null)
		{
			RectTransform val2 = RT(val);
			if ((Object)(object)val2 != (Object)null)
			{
				try
				{
					graphic = ((Component)val).GetComponent<Graphic>();
				}
				catch
				{
				}
				return val2;
			}
		}
		Image val3 = FindBackground(root, maxDepth);
		if ((Object)(object)val3 == (Object)null)
		{
			return null;
		}
		Transform parent = ((Component)val3).transform.parent;
		if ((Object)(object)parent != (Object)null && ((Il2CppObjectBase)parent).Pointer != ((Il2CppObjectBase)root).Pointer && ((Object)parent).name.StartsWith("BackgroundLayer", StringComparison.Ordinal))
		{
			RectTransform val4 = RT(parent);
			if ((Object)(object)val4 != (Object)null)
			{
				return val4;
			}
		}
		graphic = (Graphic)(object)val3;
		return ((Graphic)val3).rectTransform;
	}

	private static Transform FindByPrefix(Transform root, string prefix, int maxDepth)
	{
		List<Transform> list = new List<Transform> { root };
		for (int i = 0; i < maxDepth; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			List<Transform> list2 = new List<Transform>();
			foreach (Transform item in list)
			{
				for (int j = 0; j < item.childCount; j++)
				{
					Transform child = item.GetChild(j);
					if (((Object)child).name.StartsWith(prefix, StringComparison.Ordinal))
					{
						return child;
					}
					list2.Add(child);
				}
			}
			list = list2;
		}
		return null;
	}

	private static void LogLayoutOnce(Transform root)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!_layoutLogged.Add(((Object)root).name))
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < root.childCount && i < 24; i++)
			{
				Transform child = root.GetChild(i);
				Image component = ((Component)child).GetComponent<Image>();
				RectTransform val = RT(child);
				stringBuilder.Append((i == 0) ? "" : ", ").Append(((Object)child).name);
				if ((Object)(object)component != (Object)null)
				{
					stringBuilder.Append("[img]");
				}
				if ((Object)(object)val != (Object)null)
				{
					Rect rect = val.rect;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
					handler.AppendLiteral("(");
					handler.AppendFormatted(rect.width, "0");
					handler.AppendLiteral("x");
					handler.AppendFormatted(rect.height, "0");
					handler.AppendLiteral(")");
					stringBuilder2.Append(ref handler);
				}
			}
			MelonLogger.Msg($"[Karma] Menu Glow: no background image under {((Object)root).name}, glowing the whole panel. Children: {stringBuilder}");
		}
		catch
		{
		}
	}

	private static Transform FindByName(Transform root, string name, int maxDepth)
	{
		if (maxDepth < 0)
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (((Object)child).name == name)
			{
				return child;
			}
			Transform val = FindByName(child, name, maxDepth - 1);
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
		}
		return null;
	}

	private static void Attach(RectTransform target, Graphic graphic, string label, bool circle = false)
	{
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)target == (Object)null)
		{
			return;
		}
		foreach (Glow glow2 in _glows)
		{
			if ((Object)(object)glow2.Target != (Object)null && ((Il2CppObjectBase)glow2.Target).Pointer == ((Il2CppObjectBase)target).Pointer)
			{
				return;
			}
		}
		Sprite[] frames = Effect.Frames;
		if (frames == null || frames.Length == 0)
		{
			LogOnce("no frames", new Exception("the effect has no frames"));
			return;
		}
		Transform parent = ((Transform)target).parent;
		Transform parent2 = ((Transform)target).parent;
		while ((Object)(object)parent2 != (Object)null && !((Object)(object)((Component)parent2).GetComponent<Canvas>() != (Object)null))
		{
			if ((Object)(object)((Component)parent2).GetComponent<RectMask2D>() != (Object)null || (Object)(object)((Component)parent2).GetComponent<Mask>() != (Object)null)
			{
				parent = parent2.parent;
			}
			parent2 = parent2.parent;
		}
		if (!((Object)(object)parent == (Object)null))
		{
			Transform val = (Transform)(object)target;
			while ((Object)(object)val.parent != (Object)null && ((Il2CppObjectBase)val.parent).Pointer != ((Il2CppObjectBase)parent).Pointer)
			{
				val = val.parent;
			}
			GameObject val2 = new GameObject("Karma_Glow_" + ((Object)target).name)
			{
				layer = ((Component)target).gameObject.layer
			};
			RectTransform val3 = val2.AddComponent<RectTransform>();
			((Transform)val3).SetParent(parent, false);
			Vector2 val4 = (val3.pivot = new Vector2(0.5f, 0.5f));
			Vector2 anchorMin = (val3.anchorMax = val4);
			val3.anchorMin = anchorMin;
			((Transform)val3).SetSiblingIndex(val.GetSiblingIndex());
			val2.AddComponent<LayoutElement>().ignoreLayout = true;
			Image val7 = val2.AddComponent<Image>();
			val7.sprite = frames[0];
			val7.type = (Type)(!circle);
			val7.fillCenter = false;
			((Graphic)val7).raycastTarget = false;
			((Graphic)val7).color = Theme;
			Glow glow = new Glow
			{
				Target = target,
				TargetGraphic = graphic,
				Holder = val,
				Rt = val3,
				Img = val7,
				Circle = circle,
				Shape = (circle ? null : ShapeOf(target))
			};
			try
			{
				glow.Fade = ((Component)target).GetComponent<CanvasGroup>() ?? ((circle && (Object)(object)((Transform)target).parent != (Object)null) ? ((Component)((Transform)target).parent).GetComponent<CanvasGroup>() : null);
			}
			catch
			{
			}
			_glows.Add(glow);
			Rect rect = target.rect;
			MelonLogger.Msg($"[Karma] Menu Glow: {label} -> {Path((Transform)(object)target)} ({rect.width:0}x{rect.height:0}){(((Object)(object)parent != (Object)(object)((Transform)target).parent) ? (", above a mask at " + ((Object)parent).name) : "")}");
		}
	}

	private static string Path(Transform t)
	{
		string text = ((Object)t).name;
		for (int i = 0; i < 3; i++)
		{
			if (!((Object)(object)t.parent != (Object)null))
			{
				break;
			}
			t = t.parent;
			text = ((Object)t).name + "/" + text;
		}
		return text;
	}

	static MenuGlow()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
	}
}
