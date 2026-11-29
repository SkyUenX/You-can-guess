using System.Collections.Generic;
using Il2CppTMPro;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ColorApi;

public class ColorScheme
{
	public static Color Nuisance;

	public static Color Visitor;

	public static Color NewUser;

	public static Color User;

	public static Color Known;

	public static Color Trusted;

	public static Color Veteran;

	public static Color Legendary;

	public static Color Friend;

	public static Color Moderator;

	public static Color Admin;

	public static Color Blocked;

	public static Color Muted;

	private static List<Image> Images;

	private static List<Text> Texts;

	private static List<TextMeshProUGUI> TextMeshProUGUI;

	private static List<TextMeshPro> TextMeshPro;

	private static List<Button> Buttons;

	public string MenuColorBase { get; private set; } = "";

	public string MenuColorHighlight { get; private set; } = "";

	public string MenuColorBackground { get; private set; } = "";

	public string MenuColorDarklight { get; private set; } = "";

	public string MenuColorText { get; private set; } = "";

	public string MenuColorTextHigh { get; private set; } = "";

	public string MenuColorAccent { get; private set; } = "";

	public string MenuColorAccentDarker { get; private set; } = "";

	private static string PartToHex(float f)
	{
		return ((int)(f * 255f)).ToString("x2");
	}

	private static string ColorToHex(Color c)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return "#" + PartToHex(c.r) + PartToHex(c.g) + PartToHex(c.b);
	}

	public static Color ParseColor(Color Color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return new Color(Color.r / 255f, Color.g / 255f, Color.b / 255f, Color.a / 255f);
	}

	public string ReplacePlaceholders(string input)
	{
		return input.Replace("$BASE$", MenuColorBase).Replace("$HIGH$", MenuColorHighlight).Replace("$BG$", MenuColorBackground)
			.Replace("$DARK$", MenuColorDarklight)
			.Replace("$TEXT$", MenuColorText)
			.Replace("$TEXTHI$", MenuColorTextHigh)
			.Replace("$ACCT$", MenuColorAccent)
			.Replace("$ACCDK$", MenuColorAccentDarker);
	}

	public ColorScheme()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		QMColors(ParseColor(Config.BackgroundColor), ParseColor(Config.TextColor), ParseColor(Config.TextColor));
	}

	public static void FindObjects()
	{
	}

	public static void LoginColors()
	{
	}

	public static void ScreenColors()
	{
	}

	public void QMColors(Color Background, Color Accent, Color Text)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		MenuColorBase = ColorToHex(Background);
		MenuColorHighlight = ColorToHex(Text / 2f);
		MenuColorBackground = ColorToHex(Background);
		MenuColorDarklight = ColorToHex(Background);
		MenuColorText = ColorToHex(Text);
		MenuColorTextHigh = ColorToHex(Text.RGBMultiplied(1f));
		MenuColorAccent = ColorToHex(Text);
		MenuColorAccentDarker = ColorToHex(Text.Brighten(0.7f));
	}

	static ColorScheme()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Nuisance = new Color(0f, 0f, 0f, 1f);
		Visitor = new Color(0.6f, 0.6f, 0.6f, 1f);
		NewUser = new Color(0f, 0.4f, 1f, 1f);
		User = new Color(0f, 1f, 0.4f, 1f);
		Known = new Color(1f, 0.5f, 0f, 1f);
		Trusted = new Color(0.5f, 0f, 1f, 1f);
		Veteran = new Color(0.5f, 0f, 1f, 1f);
		Legendary = new Color(0f, 1f, 1f, 1f);
		Friend = new Color(1f, 1f, 0f, 1f);
		Moderator = new Color(1f, 0f, 0f, 1f);
		Admin = new Color(1f, 0f, 0f, 1f);
		Blocked = new Color(0.4f, 0f, 0f, 1f);
		Muted = new Color(0f, 0f, 0.5f, 1f);
		Images = new List<Image>();
		Texts = new List<Text>();
		TextMeshProUGUI = new List<TextMeshProUGUI>();
		TextMeshPro = new List<TextMeshPro>();
		Buttons = new List<Button>();
	}
}
