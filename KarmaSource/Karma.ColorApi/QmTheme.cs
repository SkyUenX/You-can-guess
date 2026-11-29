using System;
using System.Collections.Generic;
using System.IO;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Karma.Api;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ColorApi;

public static class QmTheme
{
	public static bool Enabled = true;

	private const float PanelFloor = 0.6f;

	public static float QmPanelOpacity = 0.6f;

	private static Image _solid;

	private static Color _panelRGB = new Color(0.034f, 0.049f, 0.11f, 1f);

	private static float _curAlpha = -1f;

	private static bool _loadedSave;

	private static bool _failedLogged;

	private static bool _paletteGone;

	private static bool _saveDue;

	private static string _lastHex;

	private static float _lastChange;

	private static readonly List<Graphic> _text = new List<Graphic>();

	private static string SavePath => Path.Combine(Directories.KarmaPath, "theme.txt");

	public static void RegisterText(Graphic g)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)g == (Object)null))
		{
			_text.Add(g);
			g.color = ColorScheme.ParseColor(Config.TextColor);
		}
	}

	public static void Tick()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ApplyOpacity();
		if (!Enabled)
		{
			return;
		}
		if (!_loadedSave)
		{
			LoadSave();
		}
		if (_saveDue && Time.unscaledTime - _lastChange > 1.5f)
		{
			Save();
		}
		try
		{
			Color? val = (_paletteGone ? ((Color?)null) : ReadPalette());
			if (!val.HasValue)
			{
				val = ReadProbe();
			}
			if (val.HasValue)
			{
				Use(val.Value);
			}
		}
		catch (Exception ex)
		{
			if (!_failedLogged)
			{
				_failedLogged = true;
				MelonLogger.Warning("[Karma] UI theme: " + ex.Message);
			}
		}
	}

	private static void ApplyOpacity()
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)_solid == (Object)null)
			{
				Transform val = null;
				Transform val2 = KarmaUI.Launchpad;
				while ((Object)(object)val2 != (Object)null)
				{
					if (((Object)val2).name == "QMParent")
					{
						val = val2;
						break;
					}
					val2 = val2.parent;
				}
				Transform val3 = (((Object)(object)val != (Object)null) ? val.Find("BackgroundLayer01") : null);
				if ((Object)(object)val3 == (Object)null)
				{
					return;
				}
				Transform val4 = val3.Find("Target");
				Image val5 = (((Object)(object)val4 != (Object)null) ? ((Component)val4).GetComponent<Image>() : null);
				if ((Object)(object)val5 != (Object)null)
				{
					_panelRGB = new Color(((Graphic)val5).color.r, ((Graphic)val5).color.g, ((Graphic)val5).color.b, 1f);
				}
				Transform val6 = val3.Find("[Karma] QM Solid");
				if ((Object)(object)val6 == (Object)null)
				{
					GameObject val7 = new GameObject("[Karma] QM Solid");
					val7.transform.SetParent(val3, false);
					RectTransform val8 = val7.AddComponent<RectTransform>();
					val8.anchorMin = Vector2.zero;
					val8.anchorMax = Vector2.one;
					Vector2 offsetMin = (val8.offsetMax = Vector2.zero);
					val8.offsetMin = offsetMin;
					Image val9 = val7.AddComponent<Image>();
					if ((Object)(object)val5 != (Object)null)
					{
						val9.sprite = val5.sprite;
						val9.type = val5.type;
						val9.pixelsPerUnitMultiplier = val5.pixelsPerUnitMultiplier;
					}
					((Graphic)val9).raycastTarget = false;
					val6 = val7.transform;
				}
				val6.SetAsLastSibling();
				_solid = ((Component)val6).GetComponent<Image>();
				if ((Object)(object)_solid == (Object)null)
				{
					return;
				}
			}
			float num = Mathf.Clamp01((Mathf.Clamp01(QmPanelOpacity) - 0.6f) / 0.39999998f);
			if (_curAlpha < 0f)
			{
				_curAlpha = num;
			}
			_curAlpha = Mathf.Lerp(_curAlpha, num, 1f - Mathf.Exp((0f - Time.unscaledDeltaTime) * 12f));
			if (Mathf.Abs(_curAlpha - num) < 0.002f)
			{
				_curAlpha = num;
			}
			Color val10 = new Color(_panelRGB.r, _panelRGB.g, _panelRGB.b, _curAlpha);
			if (((Graphic)_solid).color != val10)
			{
				((Graphic)_solid).color = val10;
			}
		}
		catch
		{
			_solid = null;
		}
	}

	private static Color? ReadPalette()
	{
		try
		{
			return ReadPaletteInner();
		}
		catch (TypeLoadException)
		{
			_paletteGone = true;
		}
		catch (TypeInitializationException)
		{
			_paletteGone = true;
		}
		return null;
	}

	private static Color? ReadPaletteInner()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UIColorPaletteManager val = UIColorPaletteManager.Method_Public_Static_get_UIColorPaletteManager_PDM_0();
		InterfacePublicAbstractSt1StLoCo1BoCoVoStUnique obj = ((val == null) ? null : val.Method_Public_Virtual_Final_New_get_ReactiveProperty_1_InterfacePublicAbstractSt1StLoCo1BoCoVoStUnique_1()?.Method_Public_Virtual_New_get_T_0());
		ReactiveProperty<Color> val2 = ((obj != null) ? obj.Method_Public_Abstract_Virtual_New_get_ReactiveProperty_1_Color_0() : null);
		if (val2 == null)
		{
			return null;
		}
		Color val3 = val2.Method_Public_Virtual_New_get_T_0();
		if (!(val3.a > 0.01f))
		{
			return null;
		}
		return val3;
	}

	private static Color? ReadProbe()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Transform launchpad = KarmaUI.Launchpad;
			Transform val = (((Object)(object)launchpad != (Object)null) ? launchpad.Find("Header_H1/RightItemContainer/Button_QM_Report/Icon") : null);
			Graphic val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Graphic>() : null);
			return ((Object)(object)val2 != (Object)null) ? new Color?(val2.color) : ((Color?)null);
		}
		catch
		{
			return null;
		}
	}

	private static void Use(Color accent)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		accent.a = 1f;
		string text = ColorUtility.ToHtmlStringRGB(accent);
		if (!(text == _lastHex))
		{
			_lastHex = text;
			float num = default;
			float num2 = default;
			float num3 = default;
			Color.RGBToHSV(accent, ref num, ref num2, ref num3);
			Color val = Color.HSVToRGB(num, Mathf.Clamp(num2 * 0.5f, 0.15f, 0.45f), 0.22f);
			Config.TextColor = new Color(accent.r * 255f, accent.g * 255f, accent.b * 255f, 255f);
			Config.BackgroundColor = new Color(val.r * 255f, val.g * 255f, val.b * 255f, 255f);
			_lastChange = Time.unscaledTime;
			_saveDue = true;
			Repaint(accent);
		}
	}

	private static void Repaint(Color accent)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		for (int num = _text.Count - 1; num >= 0; num--)
		{
			Graphic val = _text[num];
			try
			{
				if ((Object)(object)val == (Object)null || ((Il2CppObjectBase)val).Pointer == IntPtr.Zero)
				{
					_text.RemoveAt(num);
				}
				else
				{
					Color color = accent;
					color.a = val.color.a;
					val.color = color;
				}
			}
			catch
			{
				_text.RemoveAt(num);
			}
		}
		try
		{
			KarmaUI.ApplyColors();
		}
		catch
		{
		}
	}

	private static void Save()
	{
		_saveDue = false;
		MelonLogger.Msg("[Karma] UI theme colour: #" + _lastHex);
		try
		{
			File.WriteAllText(SavePath, _lastHex);
		}
		catch
		{
		}
	}

	private static void LoadSave()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		_loadedSave = true;
		try
		{
			Color accent = default;
			if (File.Exists(SavePath) && ColorUtility.TryParseHtmlString("#" + File.ReadAllText(SavePath).Trim(), ref accent))
			{
				Use(accent);
				_saveDue = false;
			}
		}
		catch
		{
		}
	}

	static QmTheme()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
