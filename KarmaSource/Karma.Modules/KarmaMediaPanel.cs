using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppTMPro;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class KarmaMediaPanel
{
	private static GameObject _root;

	private static RectTransform _panelRt;

	private static Image _bg;

	private static Image _accentBar;

	private static Image _progBg;

	private static Image _progFill;

	private static Image _glow;

	private static Image _cover;

	private static string _coverKey;

	private static int _coverSeen = -1;

	private static Sprite _coverSprite;

	private static TextMeshProUGUI _title;

	private static TextMeshProUGUI _artist;

	private static TextMeshProUGUI _lyric;

	private static TextMeshProUGUI _time;

	private static TextMeshProUGUI _template;

	private static Sprite _white;

	private const float PanelW = 400f;

	private const float PanelH = 104f;

	private static float _smoothLevel;

	private static float _peakLevel;

	public static void Update()
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		if (!KarmaWatermark.Enabled)
		{
			if ((Object)(object)_root != (Object)null)
			{
				_root.SetActive(false);
			}
			return;
		}
		if ((Object)(object)_root == (Object)null)
		{
			if (!MediaLyrics.Available)
			{
				MediaLyrics.Initialize();
				return;
			}
			Build();
			if ((Object)(object)_root == (Object)null)
			{
				return;
			}
		}
		MediaLyrics.Tick();
		string text = MediaLyrics.Current(out var title, out var artist);
		bool flag = text != null;
		if (_root.activeSelf != flag)
		{
			_root.SetActive(flag);
		}
		if (!flag)
		{
			return;
		}
		double num = MediaLyrics.Now();
		double length = MediaLyrics.Length;
		bool playing = MediaLyrics.Playing;
		((TMP_Text)_title).text = (string.IsNullOrEmpty(title) ? "Unknown" : title);
		((TMP_Text)_artist).text = artist ?? "";
		string text2 = "";
		if (playing)
		{
			List<MediaLyrics.Line> list = MediaLyrics.LinesFor(text);
			if (list != null)
			{
				for (int i = 0; i < list.Count && (double)list[i].Time <= num; i++)
				{
					text2 = list[i].Text;
				}
			}
		}
		((TMP_Text)_lyric).text = (playing ? (text2 ?? "") : "paused");
		((TMP_Text)_time).text = Clock(num) + " / " + Clock(length);
		if (text != _coverKey)
		{
			_coverKey = text;
			_coverSeen = -1;
			ClearCover();
		}
		if (MediaLyrics.TakeCover(text, ref _coverSeen, out var bytes))
		{
			SetCover(bytes);
		}
		float num2 = ((length > 0.0) ? Mathf.Clamp01((float)(num / length)) : 0f);
		float num3 = 284f;
		((Graphic)_progFill).rectTransform.sizeDelta = new Vector2(num3 * num2, 4f);
		float level = SystemAudioPeak.GetLevel();
		_smoothLevel = Mathf.Lerp(_smoothLevel, level, Time.unscaledDeltaTime * 14f);
		_peakLevel = Mathf.Max(_peakLevel * 0.993f, _smoothLevel);
		float num4 = ((_peakLevel > 0.001f) ? (_smoothLevel / _peakLevel) : 0f);
		Color color = Accent(1f);
		((Graphic)_accentBar).color = color;
		((Graphic)_progFill).color = color;
		((Graphic)_artist).color = color;
		((Graphic)_glow).color = Accent(0.12f + num4 * 0.33f);
		((Graphic)_title).color = new Color(1f, 1f, 1f, 0.95f);
		((Graphic)_lyric).color = new Color(1f, 1f, 1f, 0.6f + num4 * 0.4f);
	}

	private static void SetCover(byte[] bytes)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_cover == (Object)null)
		{
			return;
		}
		if (bytes == null || bytes.Length == 0)
		{
			ClearCover();
			return;
		}
		try
		{
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1
			};
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(bytes)))
			{
				Object.Destroy((Object)(object)val);
				ClearCover();
				return;
			}
			Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f);
			((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
			FreeCoverSprite();
			_coverSprite = val2;
			_cover.sprite = val2;
			((Graphic)_cover).color = Color.white;
		}
		catch
		{
			ClearCover();
		}
	}

	private static void ClearCover()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		FreeCoverSprite();
		if ((Object)(object)_cover != (Object)null)
		{
			_cover.sprite = _white;
			((Graphic)_cover).color = new Color(1f, 1f, 1f, 0.12f);
		}
	}

	private static void FreeCoverSprite()
	{
		if ((Object)(object)_coverSprite == (Object)null)
		{
			return;
		}
		try
		{
			Texture2D texture = _coverSprite.texture;
			Object.Destroy((Object)(object)_coverSprite);
			if ((Object)(object)texture != (Object)null)
			{
				Object.Destroy((Object)(object)texture);
			}
		}
		catch
		{
		}
		_coverSprite = null;
	}

	private static void Build()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		_template = KarmaUI.TextTemplate;
		if (!((Object)(object)_template == (Object)null))
		{
			_white = MakeWhiteSprite();
			_root = new GameObject("[Karma] MediaPanel");
			Object.DontDestroyOnLoad((Object)(object)_root);
			Canvas val = _root.AddComponent<Canvas>();
			val.renderMode = (RenderMode)0;
			val.sortingOrder = 9998;
			CanvasScaler val2 = _root.AddComponent<CanvasScaler>();
			val2.uiScaleMode = (ScaleMode)1;
			val2.referenceResolution = new Vector2(1920f, 1080f);
			GameObject val3 = new GameObject("Panel");
			val3.transform.SetParent(_root.transform, false);
			_panelRt = val3.AddComponent<RectTransform>();
			_panelRt.anchorMin = new Vector2(0f, 1f);
			_panelRt.anchorMax = new Vector2(0f, 1f);
			_panelRt.pivot = new Vector2(0f, 1f);
			_panelRt.anchoredPosition = new Vector2(150f, -40f);
			_panelRt.sizeDelta = new Vector2(400f, 104f);
			_glow = Img(_panelRt, "Glow", new Vector2(-10f, 10f), new Vector2(420f, 124f), new Vector2(0f, 1f));
			_glow.sprite = MakeGlowSprite();
			((Graphic)_glow).color = Accent(0.15f);
			_bg = Img(_panelRt, "BG", Vector2.zero, new Vector2(400f, 104f), new Vector2(0f, 1f));
			((Graphic)_bg).color = new Color(0.04f, 0.04f, 0.06f, 0.72f);
			_accentBar = Img(_panelRt, "AccentBar", Vector2.zero, new Vector2(4f, 104f), new Vector2(0f, 1f));
			((Graphic)_accentBar).color = Accent(1f);
			_cover = Img(_panelRt, "Cover", new Vector2(12f, -12f), new Vector2(80f, 80f), new Vector2(0f, 1f));
			_cover.preserveAspect = true;
			((Graphic)_cover).color = new Color(1f, 1f, 1f, 0.15f);
			_title = Txt(_panelRt, "Title", 22f, 1, 257, new Vector2(104f, -10f), new Vector2(186f, 28f));
			_artist = Txt(_panelRt, "Artist", 16f, 0, 257, new Vector2(104f, -38f), new Vector2(284f, 22f));
			_lyric = Txt(_panelRt, "Lyric", 17f, 2, 1025, new Vector2(104f, -54f), new Vector2(284f, 26f));
			_time = Txt(_panelRt, "Time", 13f, 0, 260, new Vector2(284f, -12f), new Vector2(100f, 20f));
			((Graphic)_time).color = new Color(1f, 1f, 1f, 0.5f);
			_progBg = Img(_panelRt, "ProgBg", new Vector2(104f, -94f), new Vector2(284f, 4f), new Vector2(0f, 1f));
			((Graphic)_progBg).color = new Color(1f, 1f, 1f, 0.15f);
			_progFill = Img(_panelRt, "ProgFill", new Vector2(104f, -94f), new Vector2(0f, 4f), new Vector2(0f, 1f));
			((Graphic)_progFill).color = Accent(1f);
		}
	}

	private static Image Img(RectTransform parent, string name, Vector2 pos, Vector2 size, Vector2 pivot)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent((Transform)(object)parent, false);
		RectTransform val2 = val.AddComponent<RectTransform>();
		val2.anchorMin = new Vector2(0f, 1f);
		val2.anchorMax = new Vector2(0f, 1f);
		val2.pivot = pivot;
		val2.anchoredPosition = pos;
		val2.sizeDelta = size;
		Image val3 = val.AddComponent<Image>();
		val3.sprite = _white;
		((Graphic)val3).raycastTarget = false;
		return val3;
	}

	private static TextMeshProUGUI Txt(RectTransform parent, string name, float size, int style, int align, Vector2 pos, Vector2 box)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(((Component)_template).gameObject, (Transform)(object)parent);
		((Object)val).name = name;
		val.SetActive(true);
		foreach (LayoutElement component3 in val.GetComponents<LayoutElement>())
		{
			try
			{
				Object.Destroy((Object)(object)component3);
			}
			catch
			{
			}
		}
		StripStyle(val);
		RectTransform component = val.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 1f);
		component.anchorMax = new Vector2(0f, 1f);
		component.pivot = new Vector2(0f, 1f);
		component.anchoredPosition = pos;
		component.sizeDelta = box;
		((Transform)component).localScale = Vector3.one;
		TextMeshProUGUI component2 = val.GetComponent<TextMeshProUGUI>();
		((TMP_Text)component2).richText = true;
		((TMP_Text)component2).enableWordWrapping = false;
		((TMP_Text)component2).overflowMode = (TextOverflowModes)1;
		((TMP_Text)component2).enableAutoSizing = false;
		((TMP_Text)component2).fontSize = size;
		((TMP_Text)component2).fontStyle = (FontStyles)style;
		((TMP_Text)component2).alignment = (TextAlignmentOptions)align;
		((Graphic)component2).raycastTarget = false;
		((TMP_Text)component2).text = "";
		((Graphic)component2).color = Color.white;
		return component2;
	}

	private static void StripStyle(GameObject go)
	{
		foreach (MonoBehaviour component in go.GetComponents<MonoBehaviour>())
		{
			try
			{
				if ((Object)(object)component != (Object)null && ((MemberInfo)((Object)component).GetIl2CppType()).Name == "StyleElement")
				{
					Object.Destroy((Object)(object)component);
				}
			}
			catch
			{
			}
		}
	}

	private static Color Accent(float alpha)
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

	private static string Clock(double s)
	{
		int num = Mathf.Max(0, (int)s);
		return num / 60 + ":" + (num % 60).ToString("00");
	}

	private static Sprite MakeWhiteSprite()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
		Color32[] array = new Color32[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		val.Apply(false, true);
		Object.DontDestroyOnLoad((Object)(object)val);
		return Sprite.Create(val, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f), 100f);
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
	}
}
