using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using Karma.ColorApi;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using Karma.Modules;
using Karma.Patches;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Karma.Api;

internal class KarmaUI
{
	private sealed class LyricShown
	{
		public TextMeshProUGUI Tmp;

		public RectTransform Rt;

		public float Y;

		public float Born;
	}

	public static TextMeshProUGUI Time;

	public static TextMeshProUGUI ServerStatus;

	public static TextMeshProUGUI ClientStatus;

	public static TextMeshProUGUI UsersAmount;

	public static TextMeshProUGUI AvatarsCount;

	public static GameObject Console;

	public static TextMeshProUGUI TextTemplate;

	public static GameObject PlayerList;

	public static GameObject MediaPanel;

	private const int KEYEVENTF_EXTENTEDKEY = 1;

	private const int KEYEVENTF_KEYUP = 2;

	private const int VK_MEDIA_NEXT_TRACK = 176;

	private const int VK_MEDIA_PLAY_PAUSE = 179;

	private const int VK_MEDIA_PREV_TRACK = 177;

	private const string LaunchpadPath = "Canvas_QuickMenu(Clone)/CanvasGroup/Container/Window/QMParent/Body/Menu_QM_Launchpad";

	private static readonly string[] HiddenQuickLinks = new string[3] { "Button_LiveNow", "Button_ViewGroups", "Button_Shop" };

	private static Transform _launchpad;

	private static bool _applying;

	private static bool _applied;

	private const float TopBarHeight = 110f;

	private static readonly Vector2 KarmaHeaderOffsetMin = new Vector2(0f, -110f);

	private static readonly Vector2 KarmaHeaderOffsetMax = new Vector2(0f, 0f);

	private static readonly Vector3 KarmaHeaderScale = new Vector3(1.08f, 1.58f, 1.24f);

	private static readonly Vector2 KarmaLogoSeat = new Vector2(0f, -87.34f);

	private static readonly Vector2 KarmaLogoSize = new Vector2(96f, 96f);

	private static readonly Vector2 KarmaButtonPlayerlistSeat = new Vector2(2.995f, -60.001f);

	private static readonly Vector2 KarmaButtonPlayerlistSize = new Vector2(72f, 72f);

	private static readonly Vector2 HeaderButtonStep = new Vector2(KarmaButtonPlayerlistSize.x + 12f, 0f);

	private static readonly Vector2 KarmaButtonDiscordDeafenSeat = new Vector2(898.63f, -59.999f);

	private static readonly Vector2 ChinOffsetMin = new Vector2(0f, 96.51f);

	private static readonly Vector2 ChinOffsetMax = new Vector2(0f, 227.51f);

	private static readonly Vector2 KarmaWordmarkOffsetMin = new Vector2(0f, 36.34f);

	private static readonly Vector2 KarmaWordmarkOffsetMax = new Vector2(0f, 84.34f);

	private static readonly Vector3 KarmaWordmarkScale = new Vector3(1.81f, 1.35f, 2.09f);

	private static readonly Vector2 PlayerlistSeat = new Vector2(-140.671f, 125.766f);

	internal const float PlayerlistScale = 1.23f;

	private static readonly Vector2 PlayerlistSize = new Vector2(565.8f, 1024f);

	private static readonly Vector3 PlayerlistZoom = new Vector3(1.18f, 1.18f, 1f);

	private static Image _ornament;

	private static Image _logo;

	private static Image _mediaBg;

	private static Image _mediaFillImg;

	private static TextMeshProUGUI _wordmark;

	private static readonly List<Image> _headerIcons = new List<Image>();

	private static readonly List<Image> _mediaIcons = new List<Image>();

	private static string _colorsKey;

	private static readonly Vector2 MediaPanelSeat = new Vector2(0f, 120f);

	private const float MediaPanelLowY = 16f;

	private static GameObject _debugInfo;

	private static Canvas _debugCanvas;

	private static GameObject _debugFps;

	private static GameObject _debugPing;

	private static RectTransform _mediaRect;

	private static readonly Vector2 MediaPanelSize = new Vector2(1000f, 140f);

	private const float MediaCoverSize = 108f;

	private const float MediaCoverInset = 16f;

	private const float MediaSkipSize = 40f;

	private const float MediaPlaySize = 56f;

	private const float MediaSkipOffset = 76f;

	private const float MediaButtonsY = 12f;

	private static readonly Vector2 MediaTrackSeat = new Vector2(0f, -38f);

	private static readonly Vector2 MediaTrackSize = new Vector2(360f, 8f);

	private const float MediaTextX = 112f;

	private const float MediaTextWidth = 372f;

	private static readonly Color MediaCoverIdle = new Color(0.12f, 0.12f, 0.16f, 1f);

	private static readonly Vector2 LyricBoxSeat = new Vector2(112f, 5.728f);

	private static readonly Vector2 SongLineSeat = new Vector2(-375.558f, 50.001f);

	private static readonly Vector2 LyricBoxSize = new Vector2(372f, 100f);

	private const float LyricLineH = 30f;

	private const float LyricBaseY = -26f;

	private const float LyricFadeY = 48f;

	private const float LyricCurrentSize = 24f;

	private const float LyricOlderSize = 19f;

	private const float LyricMinSize = 12f;

	private const float LyricLead = 0.2f;

	private const float LyricSeekSlack = 1f;

	private static TextMeshProUGUI _mediaTitle;

	private static TextMeshProUGUI _mediaArtist;

	private static TextMeshProUGUI _mediaHeader;

	private static RectTransform _lyricBox;

	private static TextMeshProUGUI _mediaFontFrom;

	private static Image _mediaCover;

	private static Texture2D _mediaCoverTex;

	private static int _mediaCoverSeen;

	private static RectTransform _mediaFill;

	private static Color _mediaAccent;

	private static string _mediaSong = "";

	private static int _mediaPoll;

	private static List<MediaLyrics.Line> _lyricSong;

	private static readonly List<LyricShown> _lyricShown = new List<LyricShown>();

	private static int _lyricNext;

	private static Transform _thankYou;

	private static float _nextThankYouFind;

	private static Sprite _petSprite;

	private static Transform _peekPet;

	public static Vector2 PetSize = new Vector2(190f, 190f);

	public static Vector2 PetOffset = new Vector2(-70f, -30f);

	private static long _petMtime = -1L;

	private static float _nextPetCheck;

	private static Vector2 _qmHalf;

	private static Sprite _reportIcon;

	internal const float QmOpacity = 0.6f;

	internal static Transform Launchpad => _launchpad;

	private static Vector2 KarmaButtonReportSeat
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return KarmaButtonDiscordDeafenSeat - HeaderButtonStep;
		}
	}

	[DllImport("user32.dll")]
	private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, IntPtr extraInfo);

	public static void ColorsAndScreenEdits()
	{
	}

	public static void Initialize()
	{
		if (!_applying && !_applied)
		{
			_applying = true;
			MelonCoroutines.Start(WaitAndApply());
		}
	}

	private static Transform UserInterface()
	{
		try
		{
			VRCUiManager val = VRCUiManager.Method_Internal_Static_get_VRCUiManager_PDM_0();
			Transform val2 = (((Object)(object)val != (Object)null) ? ((Component)val).transform : null);
			while ((Object)(object)val2 != (Object)null)
			{
				if (((Object)val2).name == "UserInterface")
				{
					return val2;
				}
				val2 = val2.parent;
			}
		}
		catch
		{
		}
		GameObject val3 = GameObject.Find("UserInterface");
		if (!((Object)(object)val3 != (Object)null))
		{
			return null;
		}
		return val3.transform;
	}

	private static IEnumerator WaitAndApply()
	{
		Transform worlds = null;
		float until = Time.realtimeSinceStartup + 120f;
		while (Time.realtimeSinceStartup < until)
		{
			Transform val = UserInterface();
			_launchpad = (((Object)(object)val != (Object)null) ? val.Find("Canvas_QuickMenu(Clone)/CanvasGroup/Container/Window/QMParent/Body/Menu_QM_Launchpad") : null);
			worlds = (((Object)(object)_launchpad != (Object)null) ? _launchpad.Find("ScrollRect/Viewport/VerticalLayoutGroup/Buttons_QuickLinks/Button_Worlds") : null);
			if ((Object)(object)worlds != (Object)null)
			{
				break;
			}
			yield return (object)new WaitForSeconds(0.5f);
		}
		_applying = false;
		if ((Object)(object)worlds == (Object)null)
		{
			Logger.Log("Karma UI: launchpad not found", Logger.Type.Debug);
			yield break;
		}
		try
		{
			Apply();
			_applied = true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] UI layout failed: " + ex);
		}
	}

	private static void Apply()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected Obj, but got Unknown
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		Color val = ColorScheme.ParseColor(Config.TextColor);
		Transform launchpad = _launchpad;
		Transform val2 = launchpad.Find("ScrollRect/Viewport/VerticalLayoutGroup");
		Transform val3 = val2.Find("Buttons_QuickLinks");
		Transform val4 = launchpad.Find("Chin");
		Transform val5 = launchpad.Find("Header_H1");
		Transform val6 = (((Object)(object)val5 != (Object)null) ? val5.Find("LeftItemContainer/Text_Title") : null);
		TextMeshProUGUI val7 = (((Object)(object)val6 != (Object)null) ? ((Component)val6).GetComponent<TextMeshProUGUI>() : null);
		Transform val8 = val3.Find("Button_Worlds/TextLayoutParent/Text_H4");
		TextMeshProUGUI val9 = (((Object)(object)val8 != (Object)null) ? ((Component)val8).GetComponent<TextMeshProUGUI>() : null);
		if ((Object)(object)val9 != (Object)null)
		{
			TextTemplate = val9;
		}
		if ((Object)(object)val7 != (Object)null)
		{
			((Component)val7).gameObject.SetActive(false);
		}
		Transform val10 = (((Object)(object)launchpad.parent != (Object)null) ? launchpad.parent.parent : null) ?? val5;
		if ((Object)(object)val10 != (Object)null)
		{
			Image val11 = (_ornament = NewImage("[Karma] Header", val10, Assets.Header, new Color(val.r, val.g, val.b, 0.35f)));
			RectTransform rectTransform = ((Graphic)val11).rectTransform;
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(0.5f, 1f);
			rectTransform.offsetMin = KarmaHeaderOffsetMin;
			rectTransform.offsetMax = KarmaHeaderOffsetMax;
			((Transform)rectTransform).localScale = KarmaHeaderScale;
			((Component)val11).transform.SetAsLastSibling();
			Image val12 = NewImage("[Karma] Logo", val10, Assets.KarmaIcon ?? Assets.KarmaLogo, ((Object)(object)Assets.KarmaIcon != (Object)null) ? val : Color.white);
			Center(((Graphic)val12).rectTransform, KarmaLogoSeat, KarmaLogoSize);
			val12.preserveAspect = true;
			if ((Object)(object)Assets.KarmaIcon != (Object)null)
			{
				_logo = val12;
			}
			((Component)val12).transform.SetAsLastSibling();
			((Graphic)val12).raycastTarget = true;
			Button val13 = ((Component)val12).gameObject.AddComponent<Button>();
			((Selectable)val13).targetGraphic = (Graphic)(object)val12;
			Navigation navigation = ((Selectable)val13).navigation;
			navigation.mode = (Mode)0;
			((Selectable)val13).navigation = navigation;
			((UnityEvent)val13.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
			{
				try
				{
					GameObject val24 = KarmaMenus.Tab?.GameObject;
					Button val25 = (((Object)(object)val24 != (Object)null && val24.activeInHierarchy) ? val24.GetComponent<Button>() : null);
					MenuPage value;
					if ((Object)(object)val25 != (Object)null)
					{
						((UnityEvent)val25.onClick).Invoke();
					}
					else if (MenuPage.ByName.TryGetValue("Karma Menus", out value))
					{
						value.Open();
					}
				}
				catch (Exception ex4)
				{
					MelonLogger.Warning("[Karma] logo: " + ex4.Message);
				}
			})));
		}
		Maintain();
		Transform val14 = (((Object)(object)val4 != (Object)null) ? val4.Find("Button_Capsule_Safety") : null);
		if ((Object)(object)val14 != (Object)null)
		{
			val14.SetParent(val3, false);
		}
		GridLayoutGroup component = ((Component)val3).GetComponent<GridLayoutGroup>();
		if ((Object)(object)component != (Object)null)
		{
			component.cellSize = new Vector2(230f, 80f);
			component.spacing = new Vector2(18f, 0f);
			component.constraint = (Constraint)1;
			component.constraintCount = 4;
			((LayoutGroup)component).childAlignment = (TextAnchor)1;
		}
		for (int num = 0; num < val3.childCount; num++)
		{
			TextOnly(val3.GetChild(num), 30f);
		}
		RectTransform component2 = ((Component)val3).GetComponent<RectTransform>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, 80f);
		}
		VerticalLayoutGroup component3 = ((Component)val2).GetComponent<VerticalLayoutGroup>();
		if ((Object)(object)component3 != (Object)null)
		{
			((HorizontalOrVerticalLayoutGroup)component3).spacing = 24f;
		}
		GameObject val15 = new GameObject("[Karma] VRConsole");
		val15.transform.SetParent(val2, false);
		val15.transform.SetSiblingIndex(val3.GetSiblingIndex() + 1);
		RectTransform val16 = val15.AddComponent<RectTransform>();
		val16.sizeDelta = new Vector2(val16.sizeDelta.x, 560f);
		GameObject val17 = new GameObject("Panel");
		val17.transform.SetParent(val15.transform, false);
		RectTransform val18 = val17.AddComponent<RectTransform>();
		Vector2 anchorMin = (val18.anchorMax = new Vector2(0.5f, 0.5f));
		val18.anchorMin = anchorMin;
		val18.pivot = new Vector2(0.5f, 0.5f);
		val18.anchoredPosition = Vector2.zero;
		val18.sizeDelta = new Vector2(940f, 560f);
		Image val20 = val17.AddComponent<Image>();
		val20.sprite = Assets.VRConsole;
		Color val21 = ColorScheme.ParseColor(Config.BackgroundColor);
		((Graphic)val20).color = new Color(val21.r, val21.g, val21.b, 0.6f);
		((Graphic)val20).raycastTarget = false;
		val17.AddComponent<RectMask2D>();
		Console = val17;
		if ((Object)(object)val9 != (Object)null)
		{
			VRConsole.Initialize(val9);
		}
		Transform val22 = (((Object)(object)launchpad.parent != (Object)null && (Object)(object)launchpad.parent.parent != (Object)null) ? launchpad.parent.parent.parent : null);
		if ((Object)(object)val22 != (Object)null)
		{
			try
			{
				BuildPlayerList(val22, val5, val9, val);
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] player list: " + ex.Message);
			}
			try
			{
				BuildClock(val22);
			}
			catch (Exception ex2)
			{
				MelonLogger.Warning("[Karma] clock: " + ex2.Message);
			}
			try
			{
				BuildMediaPlayer(val22, val, val9);
			}
			catch (Exception ex3)
			{
				MelonLogger.Warning("[Karma] media player: " + ex3.Message);
			}
		}
		if ((Object)(object)val4 != (Object)null)
		{
			for (int num2 = 0; num2 < val4.childCount; num2++)
			{
				TextOnly(val4.GetChild(num2), 28f);
			}
			RectTransform component4 = ((Component)val4).GetComponent<RectTransform>();
			if ((Object)(object)component4 != (Object)null)
			{
				component4.anchorMin = new Vector2(0f, 0f);
				component4.anchorMax = new Vector2(1f, 0f);
				component4.pivot = new Vector2(0.5f, 0f);
				component4.offsetMin = ChinOffsetMin;
				component4.offsetMax = ChinOffsetMax;
			}
		}
		if ((Object)(object)val7 != (Object)null)
		{
			GameObject val23 = Object.Instantiate<GameObject>(((Component)val7).gameObject, launchpad);
			((Object)val23).name = "[Karma] Wordmark";
			val23.SetActive(true);
			foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component7 in val23.GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
			{
				Object.Destroy((Object)(object)component7);
			}
			RectTransform component5 = val23.GetComponent<RectTransform>();
			component5.anchorMin = new Vector2(0f, 0f);
			component5.anchorMax = new Vector2(1f, 0f);
			component5.pivot = new Vector2(0.5f, 0f);
			component5.offsetMin = KarmaWordmarkOffsetMin;
			component5.offsetMax = KarmaWordmarkOffsetMax;
			((Transform)component5).localScale = KarmaWordmarkScale;
			TextMeshProUGUI component6 = val23.GetComponent<TextMeshProUGUI>();
			((TMP_Text)component6).text = "KΛRMΛ";
			((TMP_Text)component6).fontSize = 40f;
			((TMP_Text)component6).characterSpacing = 18f;
			((Graphic)component6).color = val;
			_wordmark = component6;
			((TMP_Text)component6).alignment = (TextAlignmentOptions)514;
		}
		Logger.Log("Applied Karma UI.", Logger.Type.Debug);
		VRConsole.Log("Applied Karma UI.", VRConsole.Type.Debug);
		if (!HarmonyPatches.Success)
		{
			VRConsole.Log("<color=#ff0000>Error when patching methods !</color>");
		}
		else
		{
			VRConsole.Log("Applied " + Global.Colorize(HarmonyPatches.Instance.GetPatchedMethods().Count().ToString()) + " patches");
		}
	}

	private static Vector2 HeaderButtonSeat(int slot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return KarmaButtonPlayerlistSeat + (float)slot * HeaderButtonStep;
	}

	private static void BuildPlayerList(Transform window, Transform header, TextMeshProUGUI template, Color accent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected Obj, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Expected Obj, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected Obj, but got Unknown
		Transform val = window.Find("Wing_Left");
		GameObject val2 = new GameObject("[Karma] Playerlist");
		val2.transform.SetParent(((Object)(object)val != (Object)null) ? val : window, false);
		RectTransform val3 = val2.AddComponent<RectTransform>();
		Vector2 anchorMin = (val3.anchorMax = new Vector2(0f, 1f));
		val3.anchorMin = anchorMin;
		val3.pivot = new Vector2(1f, 1f);
		val3.anchoredPosition = PlayerlistSeat;
		val3.sizeDelta = PlayerlistSize;
		((Transform)val3).localScale = PlayerlistZoom;
		Image val5 = val2.AddComponent<Image>();
		val5.sprite = Assets.PlayerList;
		Color val6 = ColorScheme.ParseColor(Config.BackgroundColor);
		((Graphic)val5).color = new Color(val6.r, val6.g, val6.b, 0.6f);
		((Graphic)val5).raycastTarget = false;
		val2.AddComponent<RectMask2D>();
		PlayerList = val2;
		Karma.Modules.PlayerList.Initialize(template);
		bool active = !ConfigFile.File.HasKey("PlayerList", "Enabled") || ConfigFile.File.GetBool("PlayerList", "Enabled", false, false);
		val2.SetActive(active);
		try
		{
			AvatarView.Initialize(window, template);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar view: " + ex.Message);
		}
		Transform val7 = (((Object)(object)header != (Object)null) ? header.Find("RightItemContainer/Button_QM_Report") : null);
		if ((Object)(object)val7 == (Object)null)
		{
			return;
		}
		GameObject val8 = Object.Instantiate<GameObject>(((Component)val7).gameObject, val7.parent);
		((Object)val8).name = "[Karma] Button_Playerlist";
		val8.transform.SetAsFirstSibling();
		(val8.GetComponent<LayoutElement>() ?? val8.AddComponent<LayoutElement>()).ignoreLayout = true;
		RectTransform component = val8.GetComponent<RectTransform>();
		anchorMin = (component.anchorMax = new Vector2(0f, 1f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0.5f, 0.5f);
		component.anchoredPosition = KarmaButtonPlayerlistSeat;
		component.sizeDelta = KarmaButtonPlayerlistSize;
		foreach (MonoBehaviour component5 in val8.GetComponents<MonoBehaviour>())
		{
			if (!((Object)(object)component5 == (Object)null) && !((Object)(object)((Il2CppObjectBase)component5).TryCast<Button>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component5).TryCast<Graphic>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component5).TryCast<LayoutElement>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component5).TryCast<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>() != (Object)null))
			{
				Object.DestroyImmediate((Object)(object)component5);
			}
		}
		Transform val10 = val8.transform.Find("Icon");
		Image val11 = (((Object)(object)val10 != (Object)null) ? ((Component)val10).GetComponent<Image>() : null);
		if ((Object)(object)val11 != (Object)null && (Object)(object)Assets.RoomIcon != (Object)null)
		{
			val11.sprite = Assets.RoomIcon;
			val11.overrideSprite = Assets.RoomIcon;
		}
		Button component2 = val8.GetComponent<Button>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.onClick = new ButtonClickedEvent();
			((UnityEvent)component2.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
			{
				PlayerList.SetActive(!PlayerList.activeSelf);
				ConfigFile.File.SetBool("PlayerList", "Enabled", PlayerList.activeSelf);
				Karma.Modules.PlayerList.Refresh();
			})));
		}
		GameObject val12 = Object.Instantiate<GameObject>(val8, val8.transform.parent);
		((Object)val12).name = "[Karma] Button_AvatarView";
		val12.GetComponent<RectTransform>().anchoredPosition = HeaderButtonSeat(1);
		Transform val13 = val12.transform.Find("Icon");
		Image val14 = (((Object)(object)val13 != (Object)null) ? ((Component)val13).GetComponent<Image>() : null);
		if ((Object)(object)val14 != (Object)null && (Object)(object)Assets.PlayerIcon != (Object)null)
		{
			val14.sprite = Assets.PlayerIcon;
			val14.overrideSprite = Assets.PlayerIcon;
		}
		Button component3 = val12.GetComponent<Button>();
		if ((Object)(object)component3 != (Object)null)
		{
			component3.onClick = new ButtonClickedEvent();
			((UnityEvent)component3.onClick).AddListener(UnityAction.op_Implicit((Action)AvatarView.Toggle));
		}
		GameObject val15 = Object.Instantiate<GameObject>(val8, val8.transform.parent);
		((Object)val15).name = "[Karma] Button_DiscordDeafen";
		val15.GetComponent<RectTransform>().anchoredPosition = KarmaButtonDiscordDeafenSeat;
		Transform val16 = val15.transform.Find("Icon");
		Image val17 = (((Object)(object)val16 != (Object)null) ? ((Component)val16).GetComponent<Image>() : null);
		Sprite val18 = Assets.LoadSprite("HeadsetIcon.png");
		if ((Object)(object)val17 != (Object)null && (Object)(object)val18 != (Object)null)
		{
			val17.sprite = val18;
			val17.overrideSprite = val18;
		}
		Button component4 = val15.GetComponent<Button>();
		if ((Object)(object)component4 != (Object)null)
		{
			component4.onClick = new ButtonClickedEvent();
			((UnityEvent)component4.onClick).AddListener(UnityAction.op_Implicit((Action)DiscordDeafen.Toggle));
		}
		Image[] array = new Image[3] { val11, val14, val17 };
		foreach (Image val19 in array)
		{
			if ((Object)(object)val19 != (Object)null)
			{
				_headerIcons.Add(val19);
			}
		}
	}

	internal static void ApplyColors()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_launchpad == (Object)null)
		{
			return;
		}
		Color val = ColorScheme.ParseColor(Config.TextColor);
		foreach (Image headerIcon in _headerIcons)
		{
			Paint(headerIcon, val);
		}
		Transform val2 = _launchpad.Find("Header_H1/RightItemContainer/Button_QM_Report/Icon");
		if ((Object)(object)val2 != (Object)null)
		{
			Paint(((Component)val2).GetComponent<Image>(), val);
		}
		Color textColor = Config.TextColor;
		string? text = ((object)textColor/*cast due to constrained. prefix*/).ToString();
		textColor = Config.BackgroundColor;
		string text2 = text + "|" + ((object)textColor/*cast due to constrained. prefix*/).ToString();
		if (text2 == _colorsKey)
		{
			return;
		}
		_colorsKey = text2;
		Color val3 = ColorScheme.ParseColor(Config.BackgroundColor);
		Color color = new Color(val.r, val.g, val.b, 0.75f);
		if ((Object)(object)_ornament != (Object)null)
		{
			((Graphic)_ornament).color = new Color(val.r, val.g, val.b, 0.35f);
		}
		if ((Object)(object)_logo != (Object)null)
		{
			((Graphic)_logo).color = val;
		}
		if ((Object)(object)_wordmark != (Object)null)
		{
			((Graphic)_wordmark).color = val;
		}
		_mediaAccent = val;
		if ((Object)(object)_mediaBg != (Object)null)
		{
			((Graphic)_mediaBg).color = new Color(val3.r, val3.g, val3.b, 0.92f);
		}
		foreach (Image mediaIcon in _mediaIcons)
		{
			if ((Object)(object)mediaIcon != (Object)null && (Object)(object)mediaIcon.sprite != (Object)null)
			{
				((Graphic)mediaIcon).color = val;
			}
		}
		if ((Object)(object)_mediaFillImg != (Object)null)
		{
			((Graphic)_mediaFillImg).color = val;
		}
		if ((Object)(object)_mediaTitle != (Object)null)
		{
			((Graphic)_mediaTitle).color = val;
		}
		if ((Object)(object)_mediaArtist != (Object)null)
		{
			((Graphic)_mediaArtist).color = color;
		}
		if ((Object)(object)_mediaHeader != (Object)null)
		{
			((Graphic)_mediaHeader).color = color;
		}
		Image val4 = (((Object)(object)PlayerList != (Object)null) ? PlayerList.GetComponent<Image>() : null);
		if ((Object)(object)val4 != (Object)null)
		{
			((Graphic)val4).color = new Color(val3.r, val3.g, val3.b, 0.6f);
		}
		Image val5 = (((Object)(object)Console != (Object)null) ? Console.GetComponent<Image>() : null);
		if ((Object)(object)val5 != (Object)null)
		{
			((Graphic)val5).color = new Color(val3.r, val3.g, val3.b, ((Graphic)val5).color.a);
		}
		VRConsole.Recolor();
		Karma.Modules.PlayerList.Recolor();
		AvatarView.Recolor();
	}

	private static void Paint(Image img, Color c)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)img == (Object)null))
		{
			c.a = ((Graphic)img).color.a;
			if (((Graphic)img).color != c)
			{
				((Graphic)img).color = c;
			}
		}
	}

	private static void BuildMediaPlayer(Transform window, Color accent, TextMeshProUGUI fontFrom)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		_mediaAccent = accent;
		_mediaFontFrom = fontFrom;
		GameObject val = new GameObject("[Karma] Media Player");
		val.transform.SetParent(window, false);
		RectTransform val2 = val.AddComponent<RectTransform>();
		Vector2 anchorMin = (val2.anchorMax = new Vector2(0.5f, 1f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(0.5f, 0f);
		val2.anchoredPosition = MediaPanelSeat;
		val2.sizeDelta = MediaPanelSize;
		_mediaRect = val2;
		Transform val4 = window.Find("Panel_QM_Widget/Panel_QM_DebugInfo");
		if ((Object)(object)val4 != (Object)null)
		{
			_debugInfo = ((Component)val4).gameObject;
			_debugCanvas = ((Component)val4).GetComponent<Canvas>();
			Transform val5 = val4.Find("Panel/Text_FPS");
			Transform val6 = val4.Find("Panel/Text_Ping");
			_debugFps = (((Object)(object)val5 != (Object)null) ? ((Component)val5).gameObject : null);
			_debugPing = (((Object)(object)val6 != (Object)null) ? ((Component)val6).gameObject : null);
		}
		val2.anchoredPosition = new Vector2(0f, DebugInfoShown() ? MediaPanelSeat.y : 16f);
		Image val7 = val.AddComponent<Image>();
		val7.sprite = Assets.HorizontalPanel;
		val7.type = (Type)1;
		Color val8 = ColorScheme.ParseColor(Config.BackgroundColor);
		((Graphic)val7).color = new Color(val8.r, val8.g, val8.b, 0.92f);
		_mediaBg = val7;
		GameObject val9 = new GameObject("AlbumCover");
		val9.transform.SetParent(val.transform, false);
		RectTransform val10 = val9.AddComponent<RectTransform>();
		anchorMin = (val10.anchorMax = new Vector2(0f, 0.5f));
		val10.anchorMin = anchorMin;
		val10.pivot = new Vector2(0f, 0.5f);
		val10.anchoredPosition = new Vector2(16f, 0f);
		val10.sizeDelta = new Vector2(108f, 108f);
		_mediaCover = val9.AddComponent<Image>();
		((Graphic)_mediaCover).color = MediaCoverIdle;
		_mediaCover.preserveAspect = true;
		((Graphic)_mediaCover).raycastTarget = false;
		MakeMediaButton(val.transform, "Button_Previous", Assets.MediaPrevious, accent, -76f, 40f, 177);
		MakeMediaButton(val.transform, "Button_PlayPause", Assets.MediaPlay, accent, 0f, 56f, 179);
		MakeMediaButton(val.transform, "Button_Next", Assets.MediaNext, accent, 76f, 40f, 176);
		GameObject val12 = new GameObject("Track");
		val12.transform.SetParent(val.transform, false);
		RectTransform val13 = val12.AddComponent<RectTransform>();
		anchorMin = (val13.anchorMax = new Vector2(0.5f, 0.5f));
		val13.anchorMin = anchorMin;
		val13.pivot = new Vector2(0.5f, 0.5f);
		val13.anchoredPosition = MediaTrackSeat;
		val13.sizeDelta = MediaTrackSize;
		Image val15 = val12.AddComponent<Image>();
		val15.sprite = Assets.MediaTrack;
		val15.type = (Type)1;
		((Graphic)val15).color = new Color(0.32f, 0.33f, 0.4f, 0.9f);
		((Graphic)val15).raycastTarget = false;
		GameObject val16 = new GameObject("Fill");
		val16.transform.SetParent(val12.transform, false);
		_mediaFill = val16.AddComponent<RectTransform>();
		_mediaFill.anchorMin = new Vector2(0f, 0f);
		_mediaFill.anchorMax = new Vector2(0f, 1f);
		_mediaFill.pivot = new Vector2(0f, 0.5f);
		_mediaFill.anchoredPosition = Vector2.zero;
		_mediaFill.sizeDelta = new Vector2(0f, 0f);
		Image val17 = val16.AddComponent<Image>();
		val17.sprite = Assets.MediaTrack;
		val17.type = (Type)1;
		((Graphic)val17).color = accent;
		_mediaFillImg = val17;
		((Graphic)val17).raycastTarget = false;
		val16.SetActive(false);
		Color color = new Color(accent.r, accent.g, accent.b, 0.75f);
		_mediaTitle = MediaText(val.transform, "Title", 26f, new Vector2(112f, 18f), accent);
		_mediaArtist = MediaText(val.transform, "Artist", 19f, new Vector2(112f, -16f), color);
		_mediaHeader = MediaText(val.transform, "SongLine", 15f, SongLineSeat, color);
		((TMP_Text)_mediaTitle).text = "Not playing";
		((TMP_Text)_mediaArtist).text = "";
		GameObject val18 = new GameObject("Lyrics");
		val18.transform.SetParent(val.transform, false);
		_lyricBox = val18.AddComponent<RectTransform>();
		RectTransform lyricBox = _lyricBox;
		anchorMin = (_lyricBox.anchorMax = new Vector2(0.5f, 0.5f));
		lyricBox.anchorMin = anchorMin;
		_lyricBox.pivot = new Vector2(0f, 0.5f);
		_lyricBox.anchoredPosition = LyricBoxSeat;
		_lyricBox.sizeDelta = LyricBoxSize;
		val18.AddComponent<RectMask2D>();
		ShowLyricsMode(lyrics: false);
		bool active = !ConfigFile.File.HasKey("MediaPlayer", "Enabled") || ConfigFile.File.GetBool("MediaPlayer", "Enabled", false, false);
		val.SetActive(active);
		MediaPanel = val;
		MediaLyrics.Initialize();
		UpdateMediaPlayer();
	}

	private static TextMeshProUGUI MediaText(Transform parent, string name, float size, Vector2 pos, Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		RectTransform val2 = val.AddComponent<RectTransform>();
		Vector2 anchorMin = (val2.anchorMax = new Vector2(0.5f, 0.5f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(0f, 0.5f);
		val2.anchoredPosition = pos;
		val2.sizeDelta = new Vector2(372f, size + 10f);
		TextMeshProUGUI val4 = val.AddComponent<TextMeshProUGUI>();
		StyleMediaText(val4, size, color);
		return val4;
	}

	private static void StyleMediaText(TextMeshProUGUI tmp, float size, Color color)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_mediaFontFrom != (Object)null)
		{
			((TMP_Text)tmp).font = ((TMP_Text)_mediaFontFrom).font;
			((TMP_Text)tmp).fontSharedMaterial = ((TMP_Text)_mediaFontFrom).fontSharedMaterial;
		}
		((TMP_Text)tmp).fontSize = size;
		((Graphic)tmp).color = color;
		((TMP_Text)tmp).alignment = (TextAlignmentOptions)513;
		((TMP_Text)tmp).enableWordWrapping = false;
		((TMP_Text)tmp).overflowMode = (TextOverflowModes)1;
		((TMP_Text)tmp).richText = false;
		((Graphic)tmp).raycastTarget = false;
	}

	private static void MakeMediaButton(Transform parent, string name, Sprite icon, Color accent, float x, float size, int vk)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		RectTransform val2 = val.AddComponent<RectTransform>();
		Vector2 anchorMin = (val2.anchorMax = new Vector2(0.5f, 0.5f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(0.5f, 0.5f);
		val2.anchoredPosition = new Vector2(x, 12f);
		val2.sizeDelta = new Vector2(size, size);
		Image val4 = val.AddComponent<Image>();
		val4.sprite = icon;
		val4.preserveAspect = true;
		((Graphic)val4).color = (((Object)(object)icon != (Object)null) ? accent : Color.clear);
		_mediaIcons.Add(val4);
		Button val5 = val.AddComponent<Button>();
		((Selectable)val5).targetGraphic = (Graphic)(object)val4;
		Navigation navigation = ((Selectable)val5).navigation;
		navigation.mode = (Mode)0;
		((Selectable)val5).navigation = navigation;
		val5.onClick = new ButtonClickedEvent();
		byte key = (byte)vk;
		((UnityEvent)val5.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			keybd_event(key, 0, 1u, IntPtr.Zero);
			keybd_event(key, 0, 3u, IntPtr.Zero);
			_mediaPoll = 0;
			MediaLyrics.Poke();
		})));
	}

	private static void ShowLyricsMode(bool lyrics)
	{
		((Component)_mediaTitle).gameObject.SetActive(!lyrics);
		((Component)_mediaArtist).gameObject.SetActive(!lyrics);
		((Component)_mediaHeader).gameObject.SetActive(lyrics);
		((Component)_lyricBox).gameObject.SetActive(lyrics);
	}

	private static void OnSong(string key, string title, string artist)
	{
		_lyricSong = null;
		ClearLyrics();
		ShowLyricsMode(lyrics: false);
		if (string.IsNullOrEmpty(key))
		{
			((TMP_Text)_mediaTitle).text = "Not playing";
			((TMP_Text)_mediaArtist).text = "";
			((TMP_Text)_mediaHeader).text = "";
			SetCover((Texture2D)null);
			return;
		}
		((TMP_Text)_mediaTitle).text = title;
		((TMP_Text)_mediaArtist).text = artist;
		((TMP_Text)_mediaHeader).text = ((artist.Length > 0) ? (title + "  ·  " + artist) : title);
		if (!MediaLyrics.Available)
		{
			MelonCoroutines.Start(FetchAlbumCover(key, artist, title));
		}
	}

	private static void SetCover(Texture2D tex)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_mediaCover == (Object)null))
		{
			Texture2D mediaCoverTex = _mediaCoverTex;
			Sprite sprite = _mediaCover.sprite;
			_mediaCoverTex = tex;
			_mediaCover.sprite = (((Object)(object)tex != (Object)null) ? Sprite.Create(tex, new Rect(0f, 0f, (float)((Texture)tex).width, (float)((Texture)tex).height), new Vector2(0.5f, 0.5f)) : null);
			((Graphic)_mediaCover).color = (((Object)(object)tex != (Object)null) ? Color.white : MediaCoverIdle);
			if ((Object)(object)sprite != (Object)null)
			{
				Object.Destroy((Object)(object)sprite);
			}
			if ((Object)(object)mediaCoverTex != (Object)null)
			{
				Object.Destroy((Object)(object)mediaCoverTex);
			}
		}
	}

	private static void SetCover(byte[] image)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
		if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(image)))
		{
			Object.Destroy((Object)(object)val);
			return;
		}
		((Texture)val).wrapMode = (TextureWrapMode)1;
		SetCover(val);
	}

	private static void UpdateMediaPlayer()
	{
		if ((Object)(object)MediaPanel == (Object)null || !MediaPanel.activeSelf || (Object)(object)_mediaTitle == (Object)null || MediaLyrics.Available || _mediaPoll-- > 0)
		{
			return;
		}
		_mediaPoll = 1;
		string text = "";
		try
		{
			Process[] processesByName = Process.GetProcessesByName("Spotify");
			for (int i = 0; i < processesByName.Length; i++)
			{
				string mainWindowTitle = processesByName[i].MainWindowTitle;
				if (!string.IsNullOrEmpty(mainWindowTitle) && mainWindowTitle != "Spotify" && mainWindowTitle != "Spotify Free" && mainWindowTitle != "Spotify Premium")
				{
					text = mainWindowTitle;
					break;
				}
			}
		}
		catch
		{
		}
		if (!(text == _mediaSong))
		{
			_mediaSong = text;
			int num = text.IndexOf(" - ", StringComparison.Ordinal);
			OnSong(text, (num > 0) ? text.Substring(num + 3) : text, (num > 0) ? text.Substring(0, num) : "");
		}
	}

	private static bool DebugInfoShown()
	{
		if ((Object)(object)_debugInfo == (Object)null || !_debugInfo.activeInHierarchy)
		{
			return false;
		}
		if ((Object)(object)_debugCanvas != (Object)null && !((Behaviour)_debugCanvas).enabled)
		{
			return false;
		}
		bool num = (Object)(object)_debugFps != (Object)null && _debugFps.activeInHierarchy;
		bool flag = (Object)(object)_debugPing != (Object)null && _debugPing.activeInHierarchy;
		if (!(num | flag))
		{
			if ((Object)(object)_debugFps == (Object)null)
			{
				return (Object)(object)_debugPing == (Object)null;
			}
			return false;
		}
		return true;
	}

	private static void SeatMediaPanel(float dt)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_mediaRect == (Object)null)
		{
			return;
		}
		float num = (DebugInfoShown() ? MediaPanelSeat.y : 16f);
		Vector2 anchoredPosition = _mediaRect.anchoredPosition;
		if (Mathf.Abs(anchoredPosition.y - num) < 0.5f)
		{
			if (anchoredPosition.y != num)
			{
				_mediaRect.anchoredPosition = new Vector2(anchoredPosition.x, num);
			}
		}
		else
		{
			_mediaRect.anchoredPosition = new Vector2(anchoredPosition.x, Mathf.Lerp(anchoredPosition.y, num, Mathf.Clamp01(10f * dt)));
		}
	}

	public static void MediaTick()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)MediaPanel == (Object)null)
		{
			return;
		}
		if (MediaPanel.activeInHierarchy)
		{
			SeatMediaPanel(Time.unscaledDeltaTime);
		}
		MediaLyrics.Tick();
		if (!MediaLyrics.Available || !MediaPanel.activeInHierarchy)
		{
			return;
		}
		string text = MediaLyrics.Current(out var title, out var artist) ?? "";
		if (text != _mediaSong)
		{
			_mediaSong = text;
			OnSong(text, title, artist);
		}
		if (MediaLyrics.TakeCover(text, ref _mediaCoverSeen, out var bytes))
		{
			if (bytes != null)
			{
				SetCover(bytes);
			}
			else
			{
				SetCover((Texture2D)null);
				MelonCoroutines.Start(FetchAlbumCover(text, artist, title));
			}
		}
		double num = MediaLyrics.Now();
		double length = MediaLyrics.Length;
		bool flag = text.Length > 0 && length > 0.0;
		if (((Component)_mediaFill).gameObject.activeSelf != flag)
		{
			((Component)_mediaFill).gameObject.SetActive(flag);
		}
		if (flag)
		{
			float num2 = Mathf.Clamp01((float)(num / length)) * MediaTrackSize.x;
			_003F val = _mediaFill;
			float num3;
			if (num2 < MediaTrackSize.y)
			{
				num3 = ((num2 > 0f) ? MediaTrackSize.y : 0f);
			}
			else
			{
				num3 = num2;
			}
			((RectTransform)val).sizeDelta = new Vector2(num3, 0f);
		}
		List<MediaLyrics.Line> list = MediaLyrics.LinesFor(text);
		if (list != _lyricSong)
		{
			_lyricSong = list;
			ClearLyrics();
			_lyricNext = 0;
			ShowLyricsMode(list != null && list.Count > 0);
		}
		if (_lyricSong == null || _lyricSong.Count == 0)
		{
			return;
		}
		float num4 = (float)num + 0.2f;
		int i;
		for (i = 0; i < _lyricSong.Count && _lyricSong[i].Time <= num4; i++)
		{
		}
		int j;
		for (j = i; j < _lyricSong.Count && _lyricSong[j].Time <= num4 + 1f; j++)
		{
		}
		if (j < _lyricNext || i - _lyricNext > 3)
		{
			ClearLyrics();
			_lyricNext = Math.Max(0, i - 1);
		}
		while (_lyricNext < i)
		{
			PushLyric(_lyricSong[_lyricNext++].Text);
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float unscaledTime = Time.unscaledTime;
		Color val2 = Color.Lerp(_mediaAccent, Color.white, 0.35f);
		for (int num5 = _lyricShown.Count - 1; num5 >= 0; num5--)
		{
			LyricShown lyricShown = _lyricShown[num5];
			if ((Object)(object)lyricShown.Rt == (Object)null)
			{
				_lyricShown.RemoveAt(num5);
			}
			else
			{
				int num6 = _lyricShown.Count - 1 - num5;
				lyricShown.Y = Mathf.Lerp(lyricShown.Y, -26f + (float)num6 * 30f, Mathf.Clamp01(8f * unscaledDeltaTime));
				lyricShown.Rt.anchoredPosition = new Vector2(0f, lyricShown.Y);
				((TMP_Text)lyricShown.Tmp).fontSizeMax = Mathf.Lerp(((TMP_Text)lyricShown.Tmp).fontSizeMax, (num6 == 0) ? 24f : 19f, Mathf.Clamp01(8f * unscaledDeltaTime));
				float num7 = Mathf.Clamp01((48f - lyricShown.Y) / 30f);
				float num8 = Mathf.Clamp01((unscaledTime - lyricShown.Born) / 0.25f);
				Color color = ((num6 == 0) ? _mediaAccent : val2);
				color.a = ((num6 == 0) ? 1f : 0.7f) * num7 * num8;
				((Graphic)lyricShown.Tmp).color = color;
				if (num7 <= 0f && num6 > 0)
				{
					Object.Destroy((Object)(object)((Component)lyricShown.Rt).gameObject);
					_lyricShown.RemoveAt(num5);
				}
			}
		}
	}

	private static void PushLyric(string text)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Line");
		val.transform.SetParent((Transform)(object)_lyricBox, false);
		RectTransform val2 = val.AddComponent<RectTransform>();
		Vector2 anchorMin = (val2.anchorMax = new Vector2(0f, 0.5f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(0f, 0.5f);
		float num = -44f;
		val2.anchoredPosition = new Vector2(0f, num);
		val2.sizeDelta = new Vector2(372f, 30f);
		TextMeshProUGUI val4 = val.AddComponent<TextMeshProUGUI>();
		StyleMediaText(val4, 24f, new Color(_mediaAccent.r, _mediaAccent.g, _mediaAccent.b, 0f));
		((TMP_Text)val4).enableAutoSizing = true;
		((TMP_Text)val4).fontSizeMin = 12f;
		((TMP_Text)val4).fontSizeMax = 24f;
		((TMP_Text)val4).text = text;
		_lyricShown.Add(new LyricShown
		{
			Tmp = val4,
			Rt = val2,
			Y = num,
			Born = Time.unscaledTime
		});
		while (_lyricShown.Count > 5)
		{
			Object.Destroy((Object)(object)((Component)_lyricShown[0].Rt).gameObject);
			_lyricShown.RemoveAt(0);
		}
	}

	private static void ClearLyrics()
	{
		foreach (LyricShown item in _lyricShown)
		{
			try
			{
				if ((Object)(object)item.Rt != (Object)null)
				{
					Object.Destroy((Object)(object)((Component)item.Rt).gameObject);
				}
			}
			catch
			{
			}
		}
		_lyricShown.Clear();
	}

	private static IEnumerator FetchAlbumCover(string song, string artist, string title)
	{
		artist = artist.Replace("feat.", "").Replace("ft.", "").Trim();
		string text = title.Split('(')[0].Split('[')[0].Trim();
		string[] array = new string[2]
		{
			(artist + " " + text).Trim(),
			text
		};
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			UnityWebRequest req = UnityWebRequest.Get("https://itunes.apple.com/search?term=" + UnityWebRequest.EscapeURL(text2) + "&entity=song&limit=1");
			yield return req.SendWebRequest();
			if (_mediaSong != song)
			{
				break;
			}
			if ((int)req.result != 1)
			{
				continue;
			}
			string text3 = req.downloadHandler.text;
			int num = text3.IndexOf("\"artworkUrl100\":\"", StringComparison.Ordinal);
			if (num < 0)
			{
				continue;
			}
			num += 17;
			string text4 = text3.Substring(num, text3.IndexOf('"', num) - num).Replace("\\/", "/").Replace("100x100bb", "300x300bb");
			UnityWebRequest texReq = UnityWebRequestTexture.GetTexture(text4);
			yield return texReq.SendWebRequest();
			if (_mediaSong != song)
			{
				break;
			}
			if ((int)texReq.result == 1)
			{
				Texture2D content = DownloadHandlerTexture.GetContent(texReq);
				if (!((Object)(object)content == (Object)null) && !((Object)(object)_mediaCover == (Object)null))
				{
					SetCover(content);
				}
				break;
			}
		}
	}

	private static void BuildClock(Transform window)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Transform val = window.Find("Panel_QM_Widget/Panel_QM_DebugInfo/Panel");
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Il2CppArrayBase<TextMeshProUGUI> componentsInChildren = ((Component)val).GetComponentsInChildren<TextMeshProUGUI>(true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		TextMeshProUGUI val2 = componentsInChildren[componentsInChildren.Length - 1];
		GameObject val3 = Object.Instantiate<GameObject>(((Component)val2).gameObject, ((TMP_Text)val2).transform.parent);
		((Object)val3).name = "[Karma] Text_Time";
		foreach (MonoBehaviour component2 in val3.GetComponents<MonoBehaviour>())
		{
			if (!((Object)(object)component2 == (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<Graphic>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<LayoutElement>() != (Object)null))
			{
				Object.DestroyImmediate((Object)(object)component2);
			}
		}
		Time = val3.GetComponent<TextMeshProUGUI>();
		(val3.GetComponent<LayoutElement>() ?? val3.AddComponent<LayoutElement>()).ignoreLayout = true;
		RectTransform component = val3.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0.5f, 1f);
		component.anchoredPosition = new Vector2(0f, -6f);
		component.sizeDelta = new Vector2(320f, 40f);
		((TMP_Text)Time).enableWordWrapping = false;
		((TMP_Text)Time).alignment = (TextAlignmentOptions)514;
		val3.SetActive(true);
		UpdateClock();
	}

	public static void HideThankYou()
	{
		if ((Object)(object)_thankYou == (Object)null)
		{
			if ((Object)(object)_launchpad == (Object)null || Time.unscaledTime < _nextThankYouFind)
			{
				return;
			}
			_nextThankYouFind = Time.unscaledTime + 2f;
			Transform val = _launchpad;
			while ((Object)(object)val != (Object)null && ((Object)val).name != "Canvas_QuickMenu(Clone)")
			{
				val = val.parent;
			}
			_thankYou = (((Object)(object)val != (Object)null) ? val.Find("CanvasGroup/Container/ThankYouCharacter") : null);
			if ((Object)(object)_thankYou == (Object)null)
			{
				return;
			}
		}
		try
		{
			if ((Object)(object)_peekPet != (Object)null)
			{
				try
				{
					Object.Destroy((Object)(object)((Component)_peekPet).gameObject);
				}
				catch
				{
				}
				_peekPet = null;
			}
			if (((Component)_thankYou).gameObject.activeSelf)
			{
				((Component)_thankYou).gameObject.SetActive(false);
			}
		}
		catch
		{
			_thankYou = null;
		}
	}

	private static void EnsurePet()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		float unscaledTime = Time.unscaledTime;
		if ((Object)(object)_petSprite != (Object)null && unscaledTime < _nextPetCheck)
		{
			return;
		}
		_nextPetCheck = unscaledTime + 3f;
		try
		{
			string text = Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Assets");
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, "ThankYouPet.png");
			if (!File.Exists(path))
			{
				SeedDefaultPet(path);
			}
			long num = (File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks : 0);
			if (num != _petMtime || !((Object)(object)_petSprite != (Object)null))
			{
				_petMtime = num;
				Sprite val = LoadPetFromDisk(path) ?? Assets.LoadSprite("ThankYouPet.png");
				if ((Object)(object)val != (Object)null)
				{
					_petSprite = val;
				}
			}
		}
		catch
		{
			if ((Object)(object)_petSprite == (Object)null)
			{
				_petSprite = Assets.LoadSprite("ThankYouPet.png");
			}
		}
	}

	private static void SeedDefaultPet(string path)
	{
		try
		{
			using Stream stream = typeof(KarmaUI).Assembly.GetManifestResourceStream("Karma.Resources.ThankYouPet.png");
			if (stream == null)
			{
				return;
			}
			using FileStream destination = File.Create(path);
			stream.CopyTo(destination);
		}
		catch
		{
		}
	}

	private static Sprite LoadPetFromDisk(string path)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1
			};
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(File.ReadAllBytes(path))))
			{
				Object.Destroy((Object)(object)val);
				return null;
			}
			Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f);
			((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
			return val2;
		}
		catch
		{
			return null;
		}
	}

	public static void Maintain()
	{
		if ((Object)(object)_launchpad == (Object)null)
		{
			return;
		}
		try
		{
			Transform val = _launchpad.Find("ScrollRect/Viewport/VerticalLayoutGroup");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			Off(val.Find("Carousel_Banners"));
			FitClickArea();
			ApplyColors();
			HideSocialIdentity();
			HideWallet();
			HideChinBackground();
			SeeThroughBackground();
			ShowSitStand();
			MatchCapsules(val.Find("Buttons_QuickLinks"));
			Transform val2 = _launchpad.Find("Header_H1/RightItemContainer");
			if ((Object)(object)val2 != (Object)null)
			{
				Off(val2.Find("Button_QM_Calendar"));
				Off(val2.Find("Button_QM_Inventory"));
				SeatReport(val2.Find("Button_QM_Report"));
			}
			Off(val.Find("VRC+_Banners"));
			Transform val3 = val.Find("Buttons_QuickLinks");
			if ((Object)(object)val3 != (Object)null)
			{
				string[] hiddenQuickLinks = HiddenQuickLinks;
				foreach (string text in hiddenQuickLinks)
				{
					Off(val3.Find(text));
				}
			}
		}
		catch
		{
		}
	}

	private static void FitClickArea()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		Transform val = (((Object)(object)_launchpad.parent != (Object)null && (Object)(object)_launchpad.parent.parent != (Object)null) ? _launchpad.parent.parent.parent : null);
		BoxCollider val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<BoxCollider>() : null);
		if ((Object)(object)val2 == (Object)null)
		{
			return;
		}
		if (_qmHalf == Vector2.zero)
		{
			_qmHalf = new Vector2(val2.size.x, val2.size.y) * 0.5f;
		}
		Vector2 val3 = -_qmHalf;
		Vector2 val4 = _qmHalf;
		Il2CppStructArray<Vector3> val5 = new Il2CppStructArray<Vector3>(4L);
		GameObject[] array = new GameObject[3]
		{
			PlayerList,
			AvatarView.Panel,
			MediaPanel
		};
		foreach (GameObject val6 in array)
		{
			if (!((Object)(object)val6 == (Object)null) && val6.activeInHierarchy)
			{
				val6.GetComponent<RectTransform>().GetWorldCorners(val5);
				for (int j = 0; j < 4; j++)
				{
					Vector3 val7 = val.InverseTransformPoint(((Il2CppArrayBase<Vector3>)(object)val5)[j]);
					val3 = Vector2.Min(val3, new Vector2(val7.x, val7.y));
					val4 = Vector2.Max(val4, new Vector2(val7.x, val7.y));
				}
			}
		}
		Vector3 val8 = new Vector3(val4.x - val3.x, val4.y - val3.y, val2.size.z);
		Vector3 val9 = new Vector3((val3.x + val4.x) * 0.5f, (val3.y + val4.y) * 0.5f, val2.center.z);
		Vector3 val10 = val2.size - val8;
		if (!(val10.sqrMagnitude > 1f))
		{
			val10 = val2.center - val9;
			if (!(val10.sqrMagnitude > 1f))
			{
				return;
			}
		}
		val2.size = val8;
		val2.center = val9;
	}

	private static void HideWallet()
	{
		Transform val = UserInterface();
		if (!((Object)(object)val == (Object)null))
		{
			Transform val2 = val.Find("Canvas_MainMenu(Clone)/Container/MMParent/Panel_MM_Header/Content/HeaderRight/Cell_Wallet_Contents");
			if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeSelf)
			{
				((Component)val2).gameObject.SetActive(false);
			}
		}
	}

	private static void HideSocialIdentity()
	{
		Transform val = (((Object)(object)_launchpad.parent != (Object)null) ? _launchpad.parent.parent : null);
		Off(((Object)(object)val != (Object)null) ? val.Find("Menu_QM_SocialIdentity") : null);
	}

	private static void HideChinBackground()
	{
		Transform val = _launchpad.Find("Chin");
		Image val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Image>() : null);
		if ((Object)(object)val2 != (Object)null && ((Behaviour)val2).enabled)
		{
			((Behaviour)val2).enabled = false;
		}
	}

	private static void MatchCapsules(Transform links)
	{
		Transform val = (((Object)(object)links != (Object)null) ? links.Find("Button_Worlds/Background") : null);
		Image val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Image>() : null);
		if ((Object)(object)val2 == (Object)null)
		{
			return;
		}
		Transform val3 = _launchpad.Find("Chin");
		Capsule(links.Find("Button_Capsule_Safety"), val2);
		if ((Object)(object)val3 == (Object)null)
		{
			return;
		}
		for (int i = 0; i < val3.childCount; i++)
		{
			Transform child = val3.GetChild(i);
			if (((Object)child).name.StartsWith("Button_Capsule_"))
			{
				Capsule(child, val2);
			}
		}
	}

	private static void Capsule(Transform button, Image src)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)button == (Object)null)
		{
			return;
		}
		Transform val = button.Find("Background");
		Image val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Image>() : null);
		if ((Object)(object)val2 != (Object)null)
		{
			if ((Object)(object)val2.overrideSprite != (Object)(object)src.sprite)
			{
				val2.overrideSprite = src.sprite;
			}
			if (val2.type != src.type)
			{
				val2.type = src.type;
			}
			if (val2.pixelsPerUnitMultiplier != src.pixelsPerUnitMultiplier)
			{
				val2.pixelsPerUnitMultiplier = src.pixelsPerUnitMultiplier;
			}
			if (((Graphic)val2).color != ((Graphic)src).color)
			{
				((Graphic)val2).color = ((Graphic)src).color;
			}
		}
		Off(button.Find("Foreground"));
	}

	private static void SeatReport(Transform report)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)report == (Object)null))
		{
			LayoutElement val = ((Component)report).GetComponent<LayoutElement>() ?? ((Component)report).gameObject.AddComponent<LayoutElement>();
			if (!val.ignoreLayout)
			{
				val.ignoreLayout = true;
			}
			RectTransform component = ((Component)report).GetComponent<RectTransform>();
			Vector2 karmaButtonReportSeat = KarmaButtonReportSeat;
			if (component.anchoredPosition != karmaButtonReportSeat || component.sizeDelta != KarmaButtonPlayerlistSize)
			{
				Vector2 anchorMin = (component.anchorMax = new Vector2(0f, 1f));
				component.anchorMin = anchorMin;
				component.pivot = new Vector2(0.5f, 0.5f);
				component.anchoredPosition = karmaButtonReportSeat;
				component.sizeDelta = KarmaButtonPlayerlistSize;
			}
			if ((Object)(object)_reportIcon == (Object)null)
			{
				_reportIcon = Assets.LoadSprite("ReportIcon.png");
			}
			Transform val3 = report.Find("Icon");
			Image val4 = (((Object)(object)val3 != (Object)null) ? ((Component)val3).GetComponent<Image>() : null);
			if ((Object)(object)val4 != (Object)null && (Object)(object)_reportIcon != (Object)null && (Object)(object)val4.overrideSprite != (Object)(object)_reportIcon)
			{
				val4.overrideSprite = _reportIcon;
			}
		}
	}

	private static void ShowSitStand()
	{
		Transform val = _launchpad.Find("Chin/Button_Capsule_SitStand");
		if (!((Object)(object)val == (Object)null))
		{
			if (!((Component)val).gameObject.activeSelf)
			{
				((Component)val).gameObject.SetActive(true);
			}
			On(val.Find("Background"));
			On(val.Find("Text_H4"));
		}
	}

	private static void On(Transform t)
	{
		if ((Object)(object)t != (Object)null && !((Component)t).gameObject.activeSelf)
		{
			((Component)t).gameObject.SetActive(true);
		}
	}

	private static void SeeThroughBackground()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Transform val = (((Object)(object)_launchpad.parent != (Object)null) ? _launchpad.parent.parent : null);
		Transform val2 = (((Object)(object)val != (Object)null) ? val.Find("BackgroundLayer01") : null);
		if ((Object)(object)val2 == (Object)null)
		{
			return;
		}
		foreach (Image componentsInChild in ((Component)val2).GetComponentsInChildren<Image>(true))
		{
			if (!((Object)(object)componentsInChild == (Object)null) && !((Object)componentsInChild).name.StartsWith("[Karma]"))
			{
				Color color = ((Graphic)componentsInChild).color;
				if (color.a > 0.61f)
				{
					((Graphic)componentsInChild).color = new Color(color.r, color.g, color.b, 0.6f);
				}
			}
		}
	}

	private static void Off(Transform t)
	{
		if ((Object)(object)t != (Object)null && ((Component)t).gameObject.activeSelf)
		{
			((Component)t).gameObject.SetActive(false);
		}
	}

	private static void TextOnly(Transform button, float fontSize)
	{
		if ((Object)(object)button == (Object)null)
		{
			return;
		}
		Transform val = button.Find("Icons");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(false);
		}
		Transform val2 = button.Find("TextLayoutParent/Text_H4") ?? button.Find("Text_H4");
		TextMeshProUGUI val3 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<TextMeshProUGUI>() : null);
		if (!((Object)(object)val3 != (Object)null))
		{
			return;
		}
		((TMP_Text)val3).fontSize = fontSize;
		((TMP_Text)val3).alignment = (TextAlignmentOptions)514;
		foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component in ((Component)val3).GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
		{
			Object.Destroy((Object)(object)component);
		}
		QmTheme.RegisterText((Graphic)(object)val3);
	}

	private static Image NewImage(string name, Transform parent, Sprite sprite, Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.AddComponent<RectTransform>();
		val.AddComponent<LayoutElement>().ignoreLayout = true;
		Image val2 = val.AddComponent<Image>();
		val2.sprite = sprite;
		((Graphic)val2).color = (((Object)(object)sprite != (Object)null) ? color : Color.clear);
		((Graphic)val2).raycastTarget = false;
		return val2;
	}

	private static void Center(RectTransform rt, Vector2 pos, Vector2 size)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 anchorMin = (rt.anchorMax = new Vector2(0.5f, 1f));
		rt.anchorMin = anchorMin;
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = pos;
		rt.sizeDelta = size;
	}

	public static void UpdateClock()
	{
		Maintain();
		if ((Object)(object)Time != (Object)null)
		{
			DateTime now = DateTime.Now;
			((TMP_Text)Time).SetText($"TIME: {now:HH:mm:ss}", true);
		}
		UpdateMediaPlayer();
	}

	static KarmaUI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
	}
}
