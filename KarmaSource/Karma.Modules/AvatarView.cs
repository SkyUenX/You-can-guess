using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Il2CppVRC.SDK3.Avatars.Components;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class AvatarView
{
	private const float Fov = 30f;

	private const float LookHeight = 0.55f;

	private const float DefaultDistance = 2.5f;

	private const float MinDistance = 0.8f;

	private const float MaxDistance = 5f;

	private const float DefaultPitch = 5f;

	private const float MinPitch = -30f;

	private const float MaxPitch = 60f;

	private const float DragYaw = 0.35f;

	private const float DragPitch = 0.25f;

	private const float ScrollZoom = 0.12f;

	private const float OrbitSpeed = 30f;

	private static float _yaw;

	private static float _pitch = 5f;

	private static float _distance = 2.5f;

	private static bool _dragging;

	private static bool _orbit;

	private static Image _orbitBg;

	private static TextMeshProUGUI _orbitText;

	private static readonly Vector2 Seat = new Vector2(140.671f, 125.766f);

	private const int TexWidth = 512;

	private const int TexHeight = 768;

	private const int PlayerLocalLayer = 10;

	private const int MirrorReflectionLayer = 18;

	private const float Pad = 30f;

	private static GameObject _panel;

	private static RawImage _image;

	private static TextMeshProUGUI _info;

	private static GameObject _camGo;

	private static Camera _cam;

	private static RenderTexture _rt;

	private static GameObject _avatar;

	private static float _nextFind;

	private static GameObject _licenseGo;

	private static TextMeshProUGUI _license;

	private static Image _licenseBg;

	private static float _nextLicense;

	private static bool? _licenseAbove;

	private static float _panelWidth = 565.8f;

	private static Image _bg;

	private static TextMeshProUGUI _title;

	private static bool _redescribe;

	private static VRCPlayer _target;

	private static bool _picking;

	private static IntPtr _pickBaseline;

	private static Image _targetBg;

	private static TextMeshProUGUI _targetText;

	private static bool Enabled
	{
		get
		{
			if (ConfigFile.File.HasKey("AvatarView", "Enabled"))
			{
				return ConfigFile.File.GetBool("AvatarView", "Enabled", false, false);
			}
			return true;
		}
	}

	public static GameObject Panel => _panel;

	public static void Toggle()
	{
		if (!((Object)(object)_panel == (Object)null))
		{
			bool flag = !_panel.activeSelf;
			_panel.SetActive(flag);
			ConfigFile.File.SetBool("AvatarView", "Enabled", flag);
			PositionLicense();
		}
	}

	public static void Initialize(Transform window, TextMeshProUGUI template)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected Obj, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected Obj, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected Obj, but got Unknown
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_panel != (Object)null || (Object)(object)KarmaUI.PlayerList == (Object)null || (Object)(object)template == (Object)null)
		{
			return;
		}
		RectTransform component = KarmaUI.PlayerList.GetComponent<RectTransform>();
		Transform val = window.Find("Wing_Right");
		_panel = new GameObject("[Karma] Avatar");
		_panel.transform.SetParent(((Object)(object)val != (Object)null) ? val : window, false);
		RectTransform val2 = _panel.AddComponent<RectTransform>();
		Vector2 anchorMin = (val2.anchorMax = new Vector2(1f, 1f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(0f, 1f);
		val2.anchoredPosition = Seat;
		val2.sizeDelta = component.sizeDelta;
		((Transform)val2).localScale = ((Transform)component).localScale;
		Image val4 = _panel.AddComponent<Image>();
		val4.sprite = Assets.PlayerList;
		Color val5 = ColorScheme.ParseColor(Config.BackgroundColor);
		((Graphic)val4).color = new Color(val5.r, val5.g, val5.b, 0.6f);
		((Graphic)val4).raycastTarget = false;
		_bg = val4;
		_panel.AddComponent<RectMask2D>();
		float x = val2.sizeDelta.x;
		float y = val2.sizeDelta.y;
		TextMeshProUGUI val6 = Text(template, "Title", 36.9f, new Vector2(30f, y - 92f), new Vector2(x - 60f, 64f));
		((TMP_Text)val6).fontStyle = (FontStyles)1;
		((TMP_Text)val6).text = "Avatar";
		_title = val6;
		float num = 150f;
		float num2 = x - 60f;
		float num3 = Mathf.Min(num2 * 768f / 512f, y - 120f - num - 20f);
		num2 = num3 * 512f / 768f;
		GameObject val7 = new GameObject("View");
		val7.transform.SetParent(_panel.transform, false);
		RectTransform val8 = val7.AddComponent<RectTransform>();
		anchorMin = (val8.anchorMax = new Vector2(0f, 0f));
		val8.anchorMin = anchorMin;
		val8.pivot = new Vector2(0.5f, 1f);
		val8.anchoredPosition = new Vector2(x * 0.5f, y - 120f);
		val8.sizeDelta = new Vector2(num2, num3);
		_image = val7.AddComponent<RawImage>();
		((Graphic)_image).color = Color.clear;
		((Graphic)_image).raycastTarget = true;
		EventTrigger trig = val7.AddComponent<EventTrigger>();
		On(trig, (EventTriggerType)13, (BaseEventData _) =>
		{
			_dragging = true;
		});
		On(trig, (EventTriggerType)14, (BaseEventData _) =>
		{
			_dragging = false;
		});
		On(trig, (EventTriggerType)5, (BaseEventData d) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			PointerEventData val18 = ((Il2CppObjectBase)d).TryCast<PointerEventData>();
			if (val18 != null)
			{
				_yaw += val18.delta.x * 0.35f;
				_pitch = Mathf.Clamp(_pitch - val18.delta.y * 0.25f, -30f, 60f);
			}
		});
		On(trig, (EventTriggerType)7, (BaseEventData d) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			PointerEventData val18 = ((Il2CppObjectBase)d).TryCast<PointerEventData>();
			if (val18 != null && val18.scrollDelta.y != 0f)
			{
				_distance = Mathf.Clamp(_distance * (1f - Mathf.Sign(val18.scrollDelta.y) * 0.12f), 0.8f, 5f);
			}
		});
		_orbit = ConfigFile.File.HasKey("AvatarView", "Orbit") && ConfigFile.File.GetBool("AvatarView", "Orbit", false, false);
		GameObject val10 = new GameObject("Button_Orbit");
		val10.transform.SetParent(_panel.transform, false);
		RectTransform val11 = val10.AddComponent<RectTransform>();
		anchorMin = (val11.anchorMax = new Vector2(0f, 0f));
		val11.anchorMin = anchorMin;
		val11.pivot = new Vector2(1f, 0.5f);
		val11.anchoredPosition = new Vector2(x - 30f, y - 92f + 32f);
		val11.sizeDelta = new Vector2(130f, 52f);
		_orbitBg = val10.AddComponent<Image>();
		_orbitBg.sprite = Assets.HorizontalPanel;
		_orbitBg.type = (Type)1;
		Button val13 = val10.AddComponent<Button>();
		((Selectable)val13).targetGraphic = (Graphic)(object)_orbitBg;
		Navigation navigation = ((Selectable)val13).navigation;
		navigation.mode = (Mode)0;
		((Selectable)val13).navigation = navigation;
		val13.onClick = new ButtonClickedEvent();
		((UnityEvent)val13.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			_orbit = !_orbit;
			ConfigFile.File.SetBool("AvatarView", "Orbit", _orbit);
			StyleOrbit();
		})));
		_orbitText = Text(template, "Text", 24f, Vector2.zero, Vector2.zero);
		((TMP_Text)_orbitText).transform.SetParent(val10.transform, false);
		RectTransform rectTransform = ((TMP_Text)_orbitText).rectTransform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		anchorMin = (rectTransform.offsetMax = Vector2.zero);
		rectTransform.offsetMin = anchorMin;
		((TMP_Text)_orbitText).alignment = (TextAlignmentOptions)514;
		((TMP_Text)_orbitText).fontStyle = (FontStyles)1;
		((TMP_Text)_orbitText).text = "Orbit";
		StyleOrbit();
		GameObject val14 = new GameObject("Button_Target");
		val14.transform.SetParent(_panel.transform, false);
		RectTransform val15 = val14.AddComponent<RectTransform>();
		anchorMin = (val15.anchorMax = new Vector2(0f, 0f));
		val15.anchorMin = anchorMin;
		val15.pivot = new Vector2(1f, 0.5f);
		val15.anchoredPosition = new Vector2(x - 30f - 130f - 12f, y - 92f + 32f);
		val15.sizeDelta = new Vector2(130f, 52f);
		_targetBg = val14.AddComponent<Image>();
		_targetBg.sprite = Assets.HorizontalPanel;
		_targetBg.type = (Type)1;
		Button val17 = val14.AddComponent<Button>();
		((Selectable)val17).targetGraphic = (Graphic)(object)_targetBg;
		Navigation navigation2 = ((Selectable)val17).navigation;
		navigation2.mode = (Mode)0;
		((Selectable)val17).navigation = navigation2;
		val17.onClick = new ButtonClickedEvent();
		((UnityEvent)val17.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			if ((Object)(object)_target != (Object)null)
			{
				SetTarget(null);
			}
			else
			{
				_picking = !_picking;
				if (_picking)
				{
					try
					{
						VRCPlayer selectedVRCPlayer = QuickMenuUtils.GetSelectedVRCPlayer();
						_pickBaseline = (((Object)(object)selectedVRCPlayer != (Object)null) ? ((Il2CppObjectBase)selectedVRCPlayer).Pointer : IntPtr.Zero);
					}
					catch
					{
						_pickBaseline = IntPtr.Zero;
					}
				}
				StyleTarget();
			}
		})));
		_targetText = Text(template, "Text", 24f, Vector2.zero, Vector2.zero);
		((TMP_Text)_targetText).transform.SetParent(val14.transform, false);
		RectTransform rectTransform2 = ((TMP_Text)_targetText).rectTransform;
		rectTransform2.anchorMin = Vector2.zero;
		rectTransform2.anchorMax = Vector2.one;
		anchorMin = (rectTransform2.offsetMax = Vector2.zero);
		rectTransform2.offsetMin = anchorMin;
		((TMP_Text)_targetText).alignment = (TextAlignmentOptions)514;
		((TMP_Text)_targetText).fontStyle = (FontStyles)1;
		StyleTarget();
		_info = Text(template, "Info", 26f, new Vector2(30f, 20f), new Vector2(x - 60f, num));
		((TMP_Text)_info).alignment = (TextAlignmentOptions)257;
		((TMP_Text)_info).enableAutoSizing = true;
		((TMP_Text)_info).fontSizeMin = 10f;
		((TMP_Text)_info).fontSizeMax = 26f;
		((TMP_Text)_info).text = Dim("waiting for your avatar");
		_panel.SetActive(Enabled);
		BuildLicense(template, x, ((Transform)val2).localScale);
	}

	private static void BuildLicense(TextMeshProUGUI template, float width, Vector3 scale)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		_licenseGo = new GameObject("[Karma] License");
		_licenseGo.transform.SetParent(_panel.transform.parent, false);
		RectTransform val = _licenseGo.AddComponent<RectTransform>();
		val.sizeDelta = new Vector2(width, 58f);
		((Transform)val).localScale = scale;
		_panelWidth = width;
		_licenseBg = _licenseGo.AddComponent<Image>();
		_licenseBg.sprite = Assets.PlayerList;
		Color val2 = ColorScheme.ParseColor(Config.BackgroundColor);
		((Graphic)_licenseBg).color = new Color(val2.r, val2.g, val2.b, 0.6f);
		((Graphic)_licenseBg).raycastTarget = false;
		GameObject val3 = Object.Instantiate<GameObject>(((Component)template).gameObject, _licenseGo.transform);
		((Object)val3).name = "Text";
		val3.SetActive(true);
		foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component2 in val3.GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
		{
			Object.Destroy((Object)(object)component2);
		}
		RectTransform component = val3.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0f);
		component.anchorMax = new Vector2(1f, 1f);
		component.pivot = new Vector2(0.5f, 0.5f);
		component.offsetMin = new Vector2(16f, 6f);
		component.offsetMax = new Vector2(-16f, -6f);
		((Transform)component).localScale = Vector3.one;
		_license = val3.GetComponent<TextMeshProUGUI>();
		((TMP_Text)_license).richText = true;
		((TMP_Text)_license).enableWordWrapping = false;
		((TMP_Text)_license).overflowMode = (TextOverflowModes)0;
		((TMP_Text)_license).autoSizeTextContainer = false;
		((TMP_Text)_license).enableAutoSizing = false;
		((TMP_Text)_license).fontSize = 22f;
		((TMP_Text)_license).fontStyle = (FontStyles)0;
		((TMP_Text)_license).alignment = (TextAlignmentOptions)516;
		((Graphic)_license).raycastTarget = false;
		((Graphic)_license).color = ColorScheme.ParseColor(Config.TextColor);
		UpdateLicense();
		PositionLicense();
	}

	private static void PositionLicense()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_licenseGo == (Object)null)
		{
			return;
		}
		bool flag = (Object)(object)_panel != (Object)null && _panel.activeSelf;
		if (_licenseAbove == flag)
		{
			return;
		}
		_licenseAbove = flag;
		RectTransform component = _licenseGo.GetComponent<RectTransform>();
		if (!((Object)(object)component == (Object)null))
		{
			Vector2 anchorMin = (component.anchorMax = new Vector2(1f, 1f));
			component.anchorMin = anchorMin;
			component.pivot = new Vector2(0f, 1f);
			if (flag)
			{
				component.sizeDelta = new Vector2(_panelWidth, 58f);
				component.anchoredPosition = new Vector2(Seat.x + Config.LicenseNudgeX, Seat.y + 58f + 14f + Config.LicenseNudgeY);
			}
			else
			{
				component.sizeDelta = new Vector2(200f, 58f);
				component.anchoredPosition = new Vector2(174f + Config.LicenseNudgeX, -480f + Config.LicenseNudgeY);
			}
		}
	}

	private static void UpdateLicense()
	{
		if (!((Object)(object)_license == (Object)null))
		{
			string text = KarmaAuth.Username;
			if (string.IsNullOrEmpty(text))
			{
				text = "KARMA";
			}
			string rankName = KarmaAuth.RankName;
			string value = (string.IsNullOrEmpty(rankName) ? text : (text + " <size=75%>[" + rankName + "]</size>"));
			((TMP_Text)_license).text = $"<b>{value}</b>\n<size=90%>{KarmaAuth.LicenseLine()}</size>";
		}
	}

	private static TextMeshProUGUI Text(TextMeshProUGUI template, string name, float size, Vector2 pos, Vector2 box)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(((Component)template).gameObject, _panel.transform);
		((Object)val).name = name;
		val.SetActive(true);
		foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component3 in val.GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
		{
			Object.Destroy((Object)(object)component3);
		}
		RectTransform component = val.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0f, 0f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0f, 0f);
		component.anchoredPosition = pos;
		component.sizeDelta = box;
		((Transform)component).localScale = Vector3.one;
		TextMeshProUGUI component2 = val.GetComponent<TextMeshProUGUI>();
		((TMP_Text)component2).richText = true;
		((TMP_Text)component2).enableWordWrapping = false;
		((TMP_Text)component2).overflowMode = (TextOverflowModes)0;
		((TMP_Text)component2).autoSizeTextContainer = false;
		((TMP_Text)component2).enableAutoSizing = false;
		((TMP_Text)component2).fontSize = size;
		((TMP_Text)component2).fontStyle = (FontStyles)0;
		((TMP_Text)component2).alignment = (TextAlignmentOptions)513;
		((Graphic)component2).color = ColorScheme.ParseColor(Config.TextColor);
		((Graphic)component2).raycastTarget = false;
		return component2;
	}

	public static void Recolor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_panel == (Object)null))
		{
			Color val = ColorScheme.ParseColor(Config.BackgroundColor);
			if ((Object)(object)_bg != (Object)null)
			{
				((Graphic)_bg).color = new Color(val.r, val.g, val.b, 0.6f);
			}
			if ((Object)(object)_title != (Object)null)
			{
				((Graphic)_title).color = ColorScheme.ParseColor(Config.TextColor);
			}
			if ((Object)(object)_licenseBg != (Object)null)
			{
				((Graphic)_licenseBg).color = new Color(val.r, val.g, val.b, 0.6f);
			}
			if ((Object)(object)_license != (Object)null)
			{
				((Graphic)_license).color = ColorScheme.ParseColor(Config.TextColor);
			}
			StyleOrbit();
			StyleTarget();
			_redescribe = true;
		}
	}

	private static void SetTarget(VRCPlayer who)
	{
		bool flag = false;
		try
		{
			flag = (Object)(object)who != (Object)null && who.Method_Public_get_VRCPlayerApi_0() != null && who.Method_Public_get_VRCPlayerApi_0().isLocal;
		}
		catch
		{
		}
		_target = (flag ? null : who);
		_picking = false;
		_avatar = null;
		_nextFind = 0f;
		string text = null;
		try
		{
			VRCPlayer target = _target;
			object obj2;
			if (target == null)
			{
				obj2 = null;
			}
			else
			{
				VRCPlayerApi val = target.Method_Public_get_VRCPlayerApi_0();
				obj2 = ((val != null) ? val.displayName : null);
			}
			text = (string)obj2;
		}
		catch
		{
		}
		if ((Object)(object)_title != (Object)null)
		{
			_003F val2 = _title;
			string text2;
			if (text == null)
			{
				text2 = "Avatar";
			}
			else
			{
				text2 = ((text.Length > 18) ? (text.Substring(0, 17) + "…") : text);
			}
			((TMP_Text)val2).text = text2;
		}
		StyleTarget();
	}

	private static void StyleTarget()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_targetBg == (Object)null) && !((Object)(object)_targetText == (Object)null))
		{
			Color val = ColorScheme.ParseColor(Config.TextColor);
			Color val2 = ColorScheme.ParseColor(Config.BackgroundColor);
			bool picking = _picking;
			((Graphic)_targetBg).color = (Color)(picking ? val : new Color(val2.r, val2.g, val2.b, 0.95f));
			((Graphic)_targetText).color = (Color)(picking ? new Color(val2.r, val2.g, val2.b, 1f) : val);
			_003F val3 = _targetText;
			string text;
			if (_picking)
			{
				text = "Pick…";
			}
			else
			{
				text = (((Object)(object)_target != (Object)null) ? "Me" : "Target");
			}
			((TMP_Text)val3).text = text;
		}
	}

	private static void WatchPick()
	{
		if (_picking)
		{
			VRCPlayer val = null;
			try
			{
				val = QuickMenuUtils.GetSelectedVRCPlayer();
			}
			catch
			{
			}
			if (!((Object)(object)val == (Object)null) && !(((Il2CppObjectBase)val).Pointer == _pickBaseline))
			{
				SetTarget(val);
			}
		}
	}

	private static void On(EventTrigger trig, EventTriggerType type, Action<BaseEventData> fn)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Entry val = new Entry();
		val.eventID = type;
		((UnityEvent<BaseEventData>)(object)val.callback).AddListener(UnityAction<BaseEventData>.op_Implicit(fn));
		trig.triggers.Add(val);
	}

	private static void StyleOrbit()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_orbitBg == (Object)null) && !((Object)(object)_orbitText == (Object)null))
		{
			Color val = ColorScheme.ParseColor(Config.TextColor);
			Color val2 = ColorScheme.ParseColor(Config.BackgroundColor);
			((Graphic)_orbitBg).color = (Color)(_orbit ? val : new Color(val2.r, val2.g, val2.b, 0.95f));
			((Graphic)_orbitText).color = (Color)(_orbit ? new Color(val2.r, val2.g, val2.b, 1f) : val);
		}
	}

	private static string DimHex()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.LogsColor) * 1.6f);
	}

	private static string Dim(string s)
	{
		return $"<color=#{DimHex()}>{s}</color>";
	}

	public static void Tick()
	{
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_panel == (Object)null)
		{
			return;
		}
		if ((Object)(object)_license != (Object)null && Time.unscaledTime >= _nextLicense)
		{
			_nextLicense = Time.unscaledTime + 1f;
			UpdateLicense();
			PositionLicense();
		}
		bool flag = _panel.activeInHierarchy && PlayerList.SafeToRead();
		if (flag)
		{
			WatchPick();
		}
		if ((Object)(object)_target != (Object)null)
		{
			bool flag2 = true;
			try
			{
				flag2 = (Object)(object)_target == (Object)null || (Object)(object)((Component)_target).gameObject == (Object)null || _target.Method_Public_get_VRCPlayerApi_0() == null || !_target.Method_Public_get_VRCPlayerApi_0().IsValid();
			}
			catch
			{
			}
			if (flag2)
			{
				SetTarget(null);
			}
		}
		VRCPlayer val = (flag ? (_target ?? VRCPlayer.field_Internal_Static_VRCPlayer_0) : null);
		if ((Object)(object)val == (Object)null)
		{
			if ((Object)(object)_cam != (Object)null && ((Behaviour)_cam).enabled)
			{
				((Behaviour)_cam).enabled = false;
			}
			return;
		}
		if ((Object)(object)_avatar == (Object)null && Time.unscaledTime >= _nextFind)
		{
			_nextFind = Time.unscaledTime + 1f;
			VRCAvatarDescriptor componentInChildren = ((Component)val).GetComponentInChildren<VRCAvatarDescriptor>(true);
			if ((Object)(object)componentInChildren != (Object)null)
			{
				_avatar = ((Component)componentInChildren).gameObject;
				_yaw = 0f;
				_pitch = 5f;
				_distance = 2.5f;
				Describe(val, _avatar);
			}
		}
		if ((Object)(object)_avatar == (Object)null)
		{
			if ((Object)(object)_cam != (Object)null && ((Behaviour)_cam).enabled)
			{
				((Behaviour)_cam).enabled = false;
			}
			return;
		}
		if (_redescribe)
		{
			_redescribe = false;
			Describe(val, _avatar);
		}
		if (!EnsureCamera())
		{
			return;
		}
		int num = (1 << _avatar.layer) | 0x400 | 0x40000;
		if (_cam.cullingMask != num)
		{
			_cam.cullingMask = num;
		}
		float num2 = 1.6f;
		try
		{
			float avatarEyeHeightAsMeters = (val.Method_Public_get_VRCPlayerApi_0() ?? Networking.LocalPlayer).GetAvatarEyeHeightAsMeters();
			if (avatarEyeHeightAsMeters > 0.2f && avatarEyeHeightAsMeters <= 20f)
			{
				num2 = avatarEyeHeightAsMeters;
			}
		}
		catch
		{
		}
		if (_orbit && !_dragging)
		{
			_yaw += 30f * Time.unscaledDeltaTime;
		}
		_yaw %= 360f;
		Transform transform = _avatar.transform;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		Vector2 val2 = new Vector2(forward.x, forward.z);
		float num3 = ((val2.sqrMagnitude > 1E-06f) ? (Mathf.Atan2(forward.x, forward.z) * 57.29578f) : 0f);
		Quaternion val3 = Quaternion.Euler(_pitch, num3 + 180f + _yaw, 0f);
		Vector3 val4 = position + Vector3.up * (num2 * 0.55f);
		((Component)_cam).transform.SetPositionAndRotation(val4 - val3 * Vector3.forward * (num2 * _distance), val3);
		if (_cam.fieldOfView != 30f)
		{
			_cam.fieldOfView = 30f;
		}
		if (((Behaviour)_cam).enabled)
		{
			((Behaviour)_cam).enabled = false;
		}
		try
		{
			_cam.Render();
		}
		catch
		{
		}
		if ((Object)(object)_image.texture != (Object)(object)_rt)
		{
			_image.texture = (Texture)(object)_rt;
		}
		if (((Graphic)_image).color != Color.white)
		{
			((Graphic)_image).color = Color.white;
		}
	}

	private static bool EnsureCamera()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_cam != (Object)null && (Object)(object)_rt != (Object)null)
		{
			return true;
		}
		try
		{
			if ((Object)(object)_rt == (Object)null)
			{
				_rt = new RenderTexture(512, 768, 16);
				((Object)_rt).name = "[Karma] AvatarView";
				_rt.Create();
			}
			if ((Object)(object)_camGo == (Object)null)
			{
				_camGo = new GameObject("[Karma] AvatarCamera");
				Object.DontDestroyOnLoad((Object)(object)_camGo);
			}
			_cam = _camGo.GetComponent<Camera>() ?? _camGo.AddComponent<Camera>();
			_cam.clearFlags = (CameraClearFlags)2;
			_cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
			_cam.allowHDR = false;
			_cam.allowMSAA = false;
			_cam.useOcclusionCulling = false;
			_cam.stereoTargetEye = (StereoTargetEyeMask)0;
			_cam.depth = -10f;
			_cam.nearClipPlane = 0.05f;
			_cam.fieldOfView = 30f;
			_cam.targetTexture = _rt;
			((Behaviour)_cam).enabled = false;
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar view: camera: " + ex.Message);
			return false;
		}
	}

	private static void Describe(VRCPlayer vp, GameObject avatar)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		string value = "unnamed";
		string value2 = "unknown";
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = vp.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				if (!string.IsNullOrEmpty(((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name))
				{
					value = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name;
				}
				if (!string.IsNullOrEmpty(((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorName))
				{
					value2 = ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).authorName;
				}
			}
		}
		catch
		{
		}
		int num = 0;
		int num2 = 0;
		HashSet<IntPtr> hashSet = new HashSet<IntPtr>();
		try
		{
			foreach (Renderer componentsInChild in avatar.GetComponentsInChildren<Renderer>(true))
			{
				if ((Object)(object)componentsInChild == (Object)null)
				{
					continue;
				}
				Mesh val = null;
				SkinnedMeshRenderer val2 = ((Il2CppObjectBase)componentsInChild).TryCast<SkinnedMeshRenderer>();
				if ((Object)(object)val2 != (Object)null)
				{
					val = val2.sharedMesh;
					Il2CppReferenceArray<Transform> bones = val2.bones;
					if (bones != null)
					{
						foreach (Transform item in (Il2CppArrayBase<Transform>)(object)bones)
						{
							if ((Object)(object)item != (Object)null)
							{
								hashSet.Add(((Il2CppObjectBase)item).Pointer);
							}
						}
					}
				}
				else
				{
					MeshFilter component = ((Component)componentsInChild).GetComponent<MeshFilter>();
					if ((Object)(object)component != (Object)null)
					{
						val = component.sharedMesh;
					}
				}
				if ((Object)(object)val != (Object)null)
				{
					for (int i = 0; i < val.subMeshCount; i++)
					{
						num += (int)(val.GetIndexCount(i) / 3);
					}
				}
				Il2CppReferenceArray<Material> sharedMaterials = componentsInChild.sharedMaterials;
				if (sharedMaterials != null)
				{
					num2 += ((Il2CppArrayBase<Material>)(object)sharedMaterials).Length;
				}
			}
		}
		catch
		{
		}
		string value3 = ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.TextColor));
		string s = $"{((num >= 1000) ? (num / 1000 + "k") : num.ToString())} tris · {num2} mats · {hashSet.Count} bones";
		((TMP_Text)_info).text = $"<color=#{value3}><b>{value}</b></color>\n{Dim("by")} <color=#ffffff>{value2}</color>\n{Dim(s)}";
	}

	static AvatarView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
