using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.ColorApi;
using Karma.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class KarmaWatermark
{
	private static GameObject _root;

	private static RectTransform _logoRt;

	private static Image _logoImg;

	private static Image _glowImg;

	private static RectTransform _glowRt;

	private static bool _enabled = true;

	private static float _size = 110f;

	private static float _alpha = 0.7f;

	private static float _smoothLevel;

	private static float _beatPulse;

	private static float _prevLevel;

	private static float _peakLevel;

	public static bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
			if ((Object)(object)_root != (Object)null)
			{
				_root.SetActive(value);
			}
			if (!value)
			{
				Destroy();
			}
		}
	}

	public static float Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = Mathf.Clamp(value, 24f, 256f);
			ApplySize();
		}
	}

	public static float Alpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			_alpha = Mathf.Clamp01(value);
		}
	}

	public static void Update()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		if (!_enabled)
		{
			return;
		}
		if ((Object)(object)_root == (Object)null)
		{
			Sprite val = Assets.KarmaLogo ?? Assets.LoadSprite("KarmaLogo.png");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			Assets.KarmaLogo = val;
			Build(val);
		}
		if (!((Object)(object)_logoRt == (Object)null))
		{
			float unscaledTime = Time.unscaledTime;
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			float level = SystemAudioPeak.GetLevel();
			_smoothLevel = Mathf.Lerp(_smoothLevel, level, unscaledDeltaTime * 14f);
			_peakLevel = Mathf.Max(_peakLevel * 0.993f, _smoothLevel);
			float num = ((_peakLevel > 0.001f) ? (_smoothLevel / _peakLevel) : 0f);
			if (_smoothLevel > _prevLevel * 1.3f + 0.005f)
			{
				_beatPulse = Mathf.Min(_beatPulse + 0.7f, 1f);
			}
			_beatPulse = Mathf.MoveTowards(_beatPulse, 0f, unscaledDeltaTime * 3.5f);
			_prevLevel = _smoothLevel;
			float num2 = 36f + num * 60f;
			((Transform)_logoRt).localRotation = Quaternion.Euler(0f, unscaledTime * num2 % 360f, 0f);
			float num3 = Mathf.Sin(unscaledTime * 1.3f) * 5f;
			_logoRt.anchoredPosition = new Vector2(_size * 0.8f, (0f - _size) * 0.8f + num3);
			float num4 = 1f + 0.03f * Mathf.Sin(unscaledTime * 2.2f) + _beatPulse * 0.18f + num * 0.1f;
			((Transform)_logoRt).localScale = new Vector3(num4, num4, 1f);
			float num5 = _alpha * (0.5f + num * 0.5f + _beatPulse * 0.3f);
			((Graphic)_logoImg).color = new Color(1f, 1f, 1f, Mathf.Clamp01(num5));
			float num6 = num * 0.4f + _beatPulse * 0.55f;
			float num7 = 1.2f + _beatPulse * 0.5f + num * 0.25f;
			((Graphic)_glowImg).color = AccentColor(Mathf.Clamp01(num6));
			((Transform)_glowRt).localScale = new Vector3(num7, num7, 1f);
		}
	}

	private static void Build(Sprite sprite)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		_root = new GameObject("[Karma] Watermark");
		Object.DontDestroyOnLoad((Object)(object)_root);
		Canvas val = _root.AddComponent<Canvas>();
		val.renderMode = (RenderMode)0;
		val.sortingOrder = 9999;
		CanvasScaler val2 = _root.AddComponent<CanvasScaler>();
		val2.uiScaleMode = (ScaleMode)1;
		val2.referenceResolution = new Vector2(1920f, 1080f);
		GameObject val3 = new GameObject("Glow");
		val3.transform.SetParent(_root.transform, false);
		_glowRt = val3.AddComponent<RectTransform>();
		_glowRt.anchorMin = new Vector2(0f, 1f);
		_glowRt.anchorMax = new Vector2(0f, 1f);
		_glowRt.pivot = new Vector2(0.5f, 0.5f);
		_glowRt.anchoredPosition = new Vector2(_size * 0.8f, (0f - _size) * 0.8f);
		_glowRt.sizeDelta = new Vector2(_size * 1.6f, _size * 1.6f);
		_glowImg = val3.AddComponent<Image>();
		_glowImg.sprite = MakeGlowSprite();
		((Graphic)_glowImg).raycastTarget = false;
		((Graphic)_glowImg).color = new Color(1f, 0f, 0.8f, 0f);
		GameObject val4 = new GameObject("Logo");
		val4.transform.SetParent(_root.transform, false);
		_logoRt = val4.AddComponent<RectTransform>();
		_logoRt.anchorMin = new Vector2(0f, 1f);
		_logoRt.anchorMax = new Vector2(0f, 1f);
		_logoRt.pivot = new Vector2(0.5f, 0.5f);
		_logoRt.anchoredPosition = new Vector2(_size * 0.8f, (0f - _size) * 0.8f);
		_logoRt.sizeDelta = new Vector2(_size, _size);
		_logoImg = val4.AddComponent<Image>();
		_logoImg.sprite = sprite;
		_logoImg.preserveAspect = true;
		((Graphic)_logoImg).raycastTarget = false;
		((Graphic)_logoImg).color = new Color(1f, 1f, 1f, _alpha);
	}

	private static void ApplySize()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_logoRt != (Object)null)
		{
			_logoRt.sizeDelta = new Vector2(_size, _size);
		}
		if ((Object)(object)_glowRt != (Object)null)
		{
			_glowRt.sizeDelta = new Vector2(_size * 1.6f, _size * 1.6f);
		}
	}

	private static Color AccentColor(float alpha)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Color val = ColorScheme.ParseColor(Config.TextColor);
			return new Color(val.r, val.g, val.b, alpha);
		}
		catch
		{
			return new Color(1f, 0f, 0.8f, alpha);
		}
	}

	private static Sprite MakeGlowSprite()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)1;
		Color32[] array = new Color32[4096];
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = ((float)j + 0.5f) / 64f * 2f - 1f;
				float num2 = ((float)i + 0.5f) / 64f * 2f - 1f;
				float num3 = Mathf.Sqrt(num * num + num2 * num2);
				float num4 = Mathf.Clamp01(1f - num3);
				num4 = num4 * num4 * (3f - 2f * num4);
				array[i * 64 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num4 * 255f));
			}
		}
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		val.Apply(false, true);
		Object.DontDestroyOnLoad((Object)(object)val);
		return Sprite.Create(val, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 100f);
	}

	public static void Destroy()
	{
		if ((Object)(object)_root != (Object)null)
		{
			Object.Destroy((Object)(object)_root);
		}
		_root = null;
		_logoRt = null;
		_logoImg = null;
		_glowImg = null;
		_glowRt = null;
	}
}
