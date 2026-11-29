using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using Karma.Core;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class Nameplates
{
	public static List<Types.Karmaplate> AllNameplates = new List<Types.Karmaplate>();

	private static Sprite _pillSprite;

	private static Sprite _dotSprite;

	private static Sprite _starSprite;

	private static Sprite _baseSprite;

	private static Sprite _accentSprite;

	private static readonly Vector4 ArtBorder = new Vector4(104f, 0f, 104f, 0f);

	private static readonly Color DotGrey = Color32.op_Implicit(new Color32((byte)136, (byte)153, (byte)170, byte.MaxValue));

	private static readonly Color DotGreen = Color32.op_Implicit(new Color32((byte)85, (byte)204, (byte)85, byte.MaxValue));

	private static readonly Color StarYellow = Color32.op_Implicit(new Color32((byte)242, (byte)214, (byte)0, byte.MaxValue));

	private static readonly Color StatsBgColor = new Color(0.24f, 0.29f, 0.36f, 0.8f);

	private static readonly Color NameBgColor = new Color(0.18f, 0.22f, 0.29f, 0.88f);

	private static readonly Color WarnBgColor = new Color(0.22f, 0.27f, 0.34f, 0.78f);

	private const string ManagerPath = "_Application 50016693-0cfb-464e-9f7f-6e5801fc835d/NameplateManager";

	private const string KarmaName = "[Karma] Nameplate";

	private const float TickInterval = 1f;

	public static float Scale = 3f;

	private static Transform _manager;

	private static float _nextTick;

	private static int _cursor;

	private static float _nextPrune;

	public static float AccentAlpha = 1f;

	public static float PlateAlpha = 0.85f;

	public static float WarnAlpha = 0.45f;

	public static float StatsAlpha = 0.35f;

	private static bool _managerPathBroken;

	private static TextMeshProUGUI _template;

	private static Sprite PillSprite
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)_pillSprite != (Object)null)
			{
				return _pillSprite;
			}
			_pillSprite = MakeRoundedRect(128, 128, 28, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			return _pillSprite;
		}
	}

	private static Sprite BaseSprite
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)_baseSprite != (Object)null))
			{
				return _baseSprite = Assets.LoadSprite("NameplateBase.png", ArtBorder);
			}
			return _baseSprite;
		}
	}

	private static Sprite AccentSprite
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)_accentSprite != (Object)null))
			{
				return _accentSprite = Assets.LoadSprite("NameplateAccent.png", ArtBorder);
			}
			return _accentSprite;
		}
	}

	private static Sprite DotSprite
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)_dotSprite != (Object)null))
			{
				return _dotSprite = MakeRoundedRect(64, 64, 32, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			}
			return _dotSprite;
		}
	}

	private static Sprite StarSprite
	{
		get
		{
			if (!((Object)(object)_starSprite != (Object)null))
			{
				return _starSprite = MakeStar(64);
			}
			return _starSprite;
		}
	}

	private static Image AddArt(Transform nameBar, Sprite sprite, Color color)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Art");
		val.transform.SetParent(nameBar, false);
		val.transform.SetAsFirstSibling();
		RectTransform val2 = val.AddComponent<RectTransform>();
		val.AddComponent<LayoutElement>().ignoreLayout = true;
		val2.anchorMin = Vector2.zero;
		val2.anchorMax = Vector2.one;
		float num = 59.705883f;
		val2.offsetMin = new Vector2(-74f, 0f - num);
		val2.offsetMax = new Vector2(74f, num);
		Image val3 = val.AddComponent<Image>();
		val3.sprite = sprite;
		val3.type = (Type)1;
		val3.fillCenter = true;
		((Graphic)val3).color = color;
		((Graphic)val3).raycastTarget = false;
		return val3;
	}

	private static Transform Manager()
	{
		if ((Object)(object)_manager != (Object)null)
		{
			return _manager;
		}
		GameObject val = GameObject.Find("_Application 50016693-0cfb-464e-9f7f-6e5801fc835d/NameplateManager");
		if ((Object)(object)val == (Object)null)
		{
			val = GameObject.Find("NameplateManager");
		}
		_manager = (((Object)(object)val != (Object)null) ? val.transform : null);
		return _manager;
	}

	public static Types.Karmaplate Find(VRCPlayer vrcPlayer)
	{
		if ((Object)(object)vrcPlayer == (Object)null)
		{
			return null;
		}
		for (int num = AllNameplates.Count - 1; num >= 0; num--)
		{
			Types.Karmaplate karmaplate = AllNameplates[num];
			try
			{
				if ((Object)(object)karmaplate == (Object)null || (Object)(object)karmaplate.VRCPlayer == (Object)null)
				{
					AllNameplates.RemoveAt(num);
				}
				else if (((Il2CppObjectBase)karmaplate.VRCPlayer).Pointer == ((Il2CppObjectBase)vrcPlayer).Pointer)
				{
					return karmaplate;
				}
			}
			catch
			{
				AllNameplates.RemoveAt(num);
			}
		}
		return null;
	}

	public static void Tick()
	{
		Transform val = Manager();
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		if (Time.unscaledTime >= _nextPrune)
		{
			_nextPrune = Time.unscaledTime + 5f;
			for (int num = AllNameplates.Count - 1; num >= 0; num--)
			{
				bool flag;
				try
				{
					flag = (Object)(object)AllNameplates[num] == (Object)null;
				}
				catch
				{
					flag = true;
				}
				if (flag)
				{
					AllNameplates.RemoveAt(num);
				}
			}
		}
		int childCount = val.childCount;
		if (childCount == 0)
		{
			return;
		}
		float num2 = Mathf.Clamp(1f / Mathf.Max(0.001f, Time.unscaledDeltaTime), 10f, 240f);
		int num3 = Mathf.Clamp(Mathf.CeilToInt((float)childCount / (num2 * 1f)), 1, childCount);
		if (_nextTick < 0f)
		{
			num3 = childCount;
		}
		_nextTick = 0f;
		for (int i = 0; i < num3; i++)
		{
			if (_cursor >= childCount)
			{
				_cursor = 0;
			}
			Transform child = val.GetChild(_cursor++);
			try
			{
				Visit(child);
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] nameplate " + ((Object)child).name + ": " + ex.Message);
			}
		}
	}

	private static void Visit(Transform container)
	{
		if (!((Component)container).gameObject.activeInHierarchy)
		{
			return;
		}
		VRCPlayer val = Owner(container);
		Transform val2 = container.Find("PlayerNameplate");
		if ((Object)(object)val == (Object)null || (Object)(object)val2 == (Object)null)
		{
			return;
		}
		Types.Karmaplate component = ((Component)val2).gameObject.GetComponent<Types.Karmaplate>();
		if ((Object)(object)component != (Object)null && (Object)(object)component.VRCPlayer != (Object)null && ((Il2CppObjectBase)component.VRCPlayer).Pointer == ((Il2CppObjectBase)val).Pointer)
		{
			Maintain(component);
			return;
		}
		if ((Object)(object)component != (Object)null)
		{
			AllNameplates.Remove(component);
			RestoreVrcName(component);
			if ((Object)(object)component.TagsKeeper != (Object)null)
			{
				Object.DestroyImmediate((Object)(object)component.TagsKeeper);
			}
			Object.DestroyImmediate((Object)(object)component);
		}
		Build(val, val2);
	}

	private static VRCPlayer Owner(Transform container)
	{
		try
		{
			MonoBehaviourPublic78VoUnique component = ((Component)container).GetComponent<MonoBehaviourPublic78VoUnique>();
			if ((Object)(object)component != (Object)null && (Object)(object)component.field_Public_VRCPlayer_0 != (Object)null)
			{
				return component.field_Public_VRCPlayer_0;
			}
		}
		catch
		{
		}
		try
		{
			PlayerNameplate componentInChildren = ((Component)container).GetComponentInChildren<PlayerNameplate>(true);
			if ((Object)(object)componentInChildren != (Object)null)
			{
				return componentInChildren.Method_Public_get_VRCPlayer_0();
			}
		}
		catch
		{
		}
		return null;
	}

	public static void Create(VRCPlayer vrcPlayer)
	{
		_nextTick = -1f;
		Tick();
	}

	private static void HideOriginals(Transform fragment)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < fragment.childCount; i++)
		{
			Transform child = fragment.GetChild(i);
			if (!(((Object)child).name == "[Karma] Nameplate") && child.localScale != Vector3.zero)
			{
				child.localScale = Vector3.zero;
			}
		}
	}

	private static Graphic PlateGraphic(Transform fragment)
	{
		Transform val = fragment.Find("Background");
		Graphic val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Graphic>() : null);
		if ((Object)(object)val2 == (Object)null)
		{
			foreach (Graphic componentsInChild in ((Component)fragment).GetComponentsInChildren<Graphic>(true))
			{
				if (!((Object)(object)componentsInChild == (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<TextMeshProUGUI>() != (Object)null) && !((Component)componentsInChild).transform.IsChildOf(fragment.Find("[Karma] Nameplate") ?? ((Component)componentsInChild).transform.root))
				{
					val2 = componentsInChild;
					break;
				}
			}
		}
		return val2;
	}

	private static TextMeshProUGUI TextTmp(Transform fragment)
	{
		Transform val = fragment.Find("Content/Rows/TopRow/Name") ?? FindDeep(fragment.parent, "Name");
		if (!((Object)(object)val != (Object)null))
		{
			return null;
		}
		return ((Component)val).GetComponent<TextMeshProUGUI>();
	}

	private static void Restyle(Types.Karmaplate kp)
	{
		if ((Object)(object)kp.Fragment == (Object)null || (Object)(object)kp.TagsKeeper == (Object)null)
		{
			return;
		}
		if ((Object)(object)kp.MatGraphic == (Object)null)
		{
			kp.MatGraphic = PlateGraphic(kp.Fragment);
		}
		if ((Object)(object)kp.MatText == (Object)null)
		{
			kp.MatText = TextTmp(kp.Fragment);
		}
		Material val = null;
		Material val2 = null;
		try
		{
			if ((Object)(object)kp.MatGraphic != (Object)null)
			{
				val = kp.MatGraphic.material;
			}
		}
		catch
		{
			kp.MatGraphic = null;
		}
		try
		{
			if ((Object)(object)kp.MatText != (Object)null)
			{
				val2 = ((TMP_Text)kp.MatText).fontSharedMaterial;
			}
		}
		catch
		{
			kp.MatText = null;
		}
		if ((Object)(object)val == (Object)(object)kp.PlateMaterial && (Object)(object)val2 == (Object)(object)kp.TextMaterial)
		{
			return;
		}
		kp.PlateMaterial = val;
		kp.TextMaterial = val2;
		foreach (Graphic componentsInChild in kp.TagsKeeper.GetComponentsInChildren<Graphic>(true))
		{
			TextMeshProUGUI val3 = ((Il2CppObjectBase)componentsInChild).TryCast<TextMeshProUGUI>();
			if ((Object)(object)val3 != (Object)null && (Object)(object)kp.VrcName != (Object)null && (Object)(object)((TMP_Text)val3).transform == (Object)(object)kp.VrcName)
			{
				continue;
			}
			if ((Object)(object)val3 != (Object)null)
			{
				if ((Object)(object)val2 != (Object)null)
				{
					((TMP_Text)val3).fontSharedMaterial = val2;
				}
			}
			else if ((Object)(object)val != (Object)null)
			{
				componentsInChild.material = val;
			}
		}
		MelonLogger.Msg("[Karma] nameplate materials: " + (((Object)(object)val != (Object)null) ? ((Object)val).name : "none") + " / " + (((Object)(object)val2 != (Object)null) ? ((Object)val2).name : "none"));
	}

	private static void HideFallbackGlyphs(Types.Karmaplate kp)
	{
		if ((Object)(object)kp.TagsKeeper == (Object)null)
		{
			return;
		}
		foreach (TMP_SubMeshUI componentsInChild in kp.TagsKeeper.GetComponentsInChildren<TMP_SubMeshUI>(true))
		{
			if (!((Object)(object)componentsInChild == (Object)null) && ((Component)componentsInChild).gameObject.activeSelf)
			{
				Transform parent = ((Component)componentsInChild).transform.parent;
				if (!((Object)(object)parent != (Object)null) || !((Object)(object)((Component)parent).GetComponent<NameplateTextMeshProUGUI>() != (Object)null))
				{
					((Component)componentsInChild).gameObject.SetActive(false);
				}
			}
		}
	}

	private static void Register(NameplateMaterialManager manager, NameplateTextMeshProUGUI text)
	{
		try
		{
			List<NameplateTextMeshProUGUI> field_Private_List_1_NameplateTextMeshProUGUI_ = manager.field_Private_List_1_NameplateTextMeshProUGUI_0;
			if (field_Private_List_1_NameplateTextMeshProUGUI_ == null || field_Private_List_1_NameplateTextMeshProUGUI_.Contains(text))
			{
				return;
			}
			try
			{
				manager.Method_Public_Void_NameplateTextMeshProUGUI_PDM_0(text);
			}
			catch
			{
			}
			if (!field_Private_List_1_NameplateTextMeshProUGUI_.Contains(text))
			{
				try
				{
					manager.Method_Public_Void_NameplateTextMeshProUGUI_PDM_1(text);
				}
				catch
				{
				}
				if (!field_Private_List_1_NameplateTextMeshProUGUI_.Contains(text))
				{
					MelonLogger.Warning("[Karma] nameplate name: material manager didn't take the text");
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] nameplate name: " + ex.Message);
		}
	}

	private static void Maintain(Types.Karmaplate kp)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)kp.Fragment != (Object)null)
		{
			HideOriginals(kp.Fragment);
		}
		Restyle(kp);
		HideFallbackGlyphs(kp);
		if ((Object)(object)kp.TagsKeeper != (Object)null && kp.TagsKeeper.transform.localScale.x != Scale)
		{
			kp.TagsKeeper.transform.localScale = Vector3.one * Scale;
		}
		VRCPlayerApi val = kp.VRCPlayer.Method_Public_get_VRCPlayerApi_0();
		if (val == null)
		{
			return;
		}
		if ((Object)(object)kp.VrcName != (Object)null)
		{
			CenterVrcName(kp);
		}
		if ((Object)(object)kp.NameText != (Object)null && (Object)(object)kp.VrcName == (Object)null)
		{
			string text = CurrentName(kp, val);
			if (text != null && text != kp.ShownName)
			{
				kp.ShownName = text;
				((TMP_Text)kp.NameText).text = text;
			}
		}
		if (kp.RankTag != null)
		{
			string value = "Unknown";
			Color val2 = Color.gray;
			try
			{
				value = kp.VRCPlayer.GetRank();
				val2 = kp.VRCPlayer.GetRankColor();
			}
			catch
			{
			}
			string text2 = $"<color=#{ColorUtility.ToHtmlStringRGB(val2)}>{value}</color>";
			if (kp.RankText != text2)
			{
				kp.RankText = text2;
				kp.RankTag.SetText(text2);
			}
			Tint(kp.NameBarImage, val2, AccentAlpha);
			Tint(kp.StatsBarImage, val2 * 0.7f, StatsAlpha);
		}
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = val.isMaster;
		}
		catch
		{
		}
		try
		{
			flag2 = val.IsUserInVR();
		}
		catch
		{
		}
		if (kp.MasterTag != null)
		{
			SetActive(kp.MasterTag.GameObject, Config.MasterTag & flag);
		}
		if (kp.PlatformTag != null)
		{
			string text3 = (flag2 ? "<color=#8855ff>VR</color>" : "<color=#aaaaaa>Desktop</color>") ?? "";
			if (kp.PlatformText != text3)
			{
				kp.PlatformText = text3;
				kp.PlatformTag.SetText(text3);
			}
			SetActive(kp.PlatformTag.GameObject, Config.PlatformTag);
		}
		if (kp.ActorTag != null)
		{
			SetActive(kp.ActorTag.GameObject, Config.ActorTag);
		}
		if (kp.AvatarReleaseTag != null)
		{
			string text4 = AvatarRelease(kp.VRCPlayer);
			string text5;
			if (text4 == null)
			{
				text5 = null;
			}
			else
			{
				text5 = ((text4 == "public") ? "<color=#00ff6e>Public avatar</color>" : "<color=#a10000>Private avatar</color>");
			}
			if (text5 != null && text5 != kp.ReleaseText)
			{
				kp.ReleaseText = text5;
				kp.AvatarReleaseTag.SetText(text5);
				Image component = kp.AvatarReleaseTag.GameObject.GetComponent<Image>();
				if ((Object)(object)component != (Object)null)
				{
					((Graphic)component).color = ((text4 == "public") ? new Color(0f, 1f, 0.43f, WarnAlpha) : new Color(0.63f, 0f, 0f, WarnAlpha));
				}
			}
			SetActive(kp.AvatarReleaseTag.GameObject, Config.AvatarReleaseTag && text5 != null);
		}
		if (kp.PingFramesTag != null)
		{
			SetActive(kp.PingFramesTag.GameObject, Config.PingFramesTag);
		}
		kp.Refresh();
	}

	private static void Tint(Image img, Color rank, float alpha)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)img == (Object)null))
		{
			Color val = new Color(rank.r, rank.g, rank.b, alpha);
			if (((Graphic)img).color != val)
			{
				((Graphic)img).color = val;
			}
		}
	}

	private static string AvatarRelease(VRCPlayer player)
	{
		foreach (ApiAvatar item in AvatarSources(player))
		{
			try
			{
				string text = ((ApiContentModel<ApiAvatar>)(object)item)?.releaseStatus;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static IEnumerable<ApiAvatar> AvatarSources(VRCPlayer player)
	{
		if ((Object)(object)player == (Object)null)
		{
			yield break;
		}
		ApiAvatar val = null;
		try
		{
			val = player.field_Private_ApiAvatar_0;
		}
		catch
		{
		}
		if (val != null)
		{
			yield return val;
		}
		val = null;
		try
		{
			val = player.field_Private_ApiAvatar_1;
		}
		catch
		{
		}
		if (val != null)
		{
			yield return val;
		}
		VRCAvatarManager mgr = null;
		try
		{
			mgr = player.Method_Public_get_VRCAvatarManager_0();
		}
		catch
		{
		}
		if ((Object)(object)mgr != (Object)null)
		{
			val = null;
			try
			{
				val = mgr.field_Private_ApiAvatar_0;
			}
			catch
			{
			}
			if (val != null)
			{
				yield return val;
			}
			val = null;
			try
			{
				val = mgr.field_Private_ApiAvatar_1;
			}
			catch
			{
			}
			if (val != null)
			{
				yield return val;
			}
			val = null;
			try
			{
				val = mgr.field_Private_ApiAvatar_2;
			}
			catch
			{
			}
			if (val != null)
			{
				yield return val;
			}
		}
	}

	private static void SetActive(GameObject go, bool on)
	{
		if ((Object)(object)go != (Object)null && go.activeSelf != on)
		{
			go.SetActive(on);
		}
	}

	private static void Build(VRCPlayer vrcPlayer, Transform plate)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Expected Obj, but got Unknown
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Types.Karmaplate karmaplate = ((Component)plate).gameObject.AddComponent<Types.Karmaplate>();
			karmaplate.VRCPlayer = vrcPlayer;
			karmaplate.Player = vrcPlayer._player;
			Transform val = plate.Find("Canvas/NameplateGroup/NameplateFragment");
			Transform val2;
			if ((Object)(object)val != (Object)null)
			{
				try
				{
					HorizontalLayoutGroup component = ((Component)val).GetComponent<HorizontalLayoutGroup>();
					if ((Object)(object)component != (Object)null)
					{
						((Behaviour)component).enabled = false;
					}
				}
				catch
				{
				}
				try
				{
					ContentSizeFitter component2 = ((Component)val).GetComponent<ContentSizeFitter>();
					if ((Object)(object)component2 != (Object)null)
					{
						((Behaviour)component2).enabled = false;
					}
				}
				catch
				{
				}
				HideOriginals(val);
				karmaplate.Fragment = val;
				val2 = val;
			}
			else
			{
				val2 = plate.Find("Canvas") ?? plate;
			}
			_template = null;
			try
			{
				Transform val3 = (((Object)(object)val != (Object)null) ? val.Find("Content/Rows/TopRow/Name") : null);
				if ((Object)(object)val3 != (Object)null)
				{
					_template = ((Component)val3).GetComponent<TextMeshProUGUI>();
				}
			}
			catch
			{
			}
			GameObject val4 = new GameObject("[Karma] Nameplate");
			val4.transform.SetParent(val2, false);
			val4.transform.localScale = Vector3.one * Scale;
			val4.transform.localRotation = Quaternion.identity;
			VerticalLayoutGroup val5 = val4.AddComponent<VerticalLayoutGroup>();
			((LayoutGroup)val5).childAlignment = (TextAnchor)7;
			((HorizontalOrVerticalLayoutGroup)val5).spacing = 4f;
			((HorizontalOrVerticalLayoutGroup)val5).childControlHeight = false;
			((HorizontalOrVerticalLayoutGroup)val5).childForceExpandHeight = false;
			((HorizontalOrVerticalLayoutGroup)val5).childControlWidth = false;
			((HorizontalOrVerticalLayoutGroup)val5).childForceExpandWidth = false;
			RectTransform component3 = val4.GetComponent<RectTransform>();
			component3.anchorMin = new Vector2(0.5f, 0f);
			component3.anchorMax = new Vector2(0.5f, 0f);
			component3.pivot = new Vector2(0.5f, 0f);
			component3.anchoredPosition = new Vector2(0f, 0f);
			component3.sizeDelta = new Vector2(500f, 200f);
			val4.AddComponent<ContentSizeFitter>().verticalFit = (FitMode)2;
			karmaplate.TagsKeeper = val4;
			VRCPlayerApi val6 = vrcPlayer.Method_Public_get_VRCPlayerApi_0();
			string text = "?";
			bool flag = false;
			bool flag2 = false;
			int value = 0;
			string value2 = "Unknown";
			Color val7 = Color.gray;
			try
			{
				text = val6.displayName;
			}
			catch
			{
			}
			try
			{
				flag = val6.IsUserInVR();
			}
			catch
			{
			}
			try
			{
				flag2 = val6.isMaster;
			}
			catch
			{
			}
			try
			{
				value = val6.playerId;
			}
			catch
			{
			}
			try
			{
				value2 = vrcPlayer.GetRank();
			}
			catch
			{
			}
			try
			{
				val7 = vrcPlayer.GetRankColor();
			}
			catch
			{
			}
			GameObject val8 = CreatePill(val4.transform, "StatsBar", 280f, 32f, StatsBgColor);
			karmaplate.StatsBarImage = val8.GetComponent<Image>();
			HorizontalLayoutGroup val9 = val8.AddComponent<HorizontalLayoutGroup>();
			((LayoutGroup)val9).childAlignment = (TextAnchor)4;
			((HorizontalOrVerticalLayoutGroup)val9).spacing = 6f;
			((HorizontalOrVerticalLayoutGroup)val9).childControlHeight = false;
			((HorizontalOrVerticalLayoutGroup)val9).childForceExpandHeight = false;
			((HorizontalOrVerticalLayoutGroup)val9).childControlWidth = true;
			((HorizontalOrVerticalLayoutGroup)val9).childForceExpandWidth = false;
			((LayoutGroup)val9).padding = new RectOffset(14, 14, 0, 0);
			ContentSizeFitter val10 = val8.AddComponent<ContentSizeFitter>();
			val10.horizontalFit = (FitMode)2;
			val10.verticalFit = (FitMode)0;
			string value3 = ColorUtility.ToHtmlStringRGB(val7);
			karmaplate.RankText = $"<color=#{value3}>{value2}</color>";
			karmaplate.RankTag = AddInlineTag(val8.transform, "Rank", karmaplate.RankText, 14f, DotSprite, DotGrey);
			karmaplate.RankTag.GameObject.SetActive(true);
			string text2 = (flag ? "<color=#8855ff>VR</color>" : "<color=#aaaaaa>Desktop</color>");
			karmaplate.PlatformText = text2 ?? "";
			karmaplate.PlatformTag = AddInlineTag(val8.transform, "Platform", karmaplate.PlatformText, 14f, DotSprite, DotGreen);
			karmaplate.PlatformTag.GameObject.SetActive(Config.PlatformTag);
			karmaplate.MasterTag = AddInlineTag(val8.transform, "Master", "<color=#f2d600>Master</color>", 14f, StarSprite, StarYellow, 16f);
			karmaplate.MasterTag.GameObject.SetActive(Config.MasterTag & flag2);
			karmaplate.ActorTag = AddInlineTag(val8.transform, "Actor", $"<color=#00ffec>#{value}</color>", 14f);
			karmaplate.ActorTag.GameObject.SetActive(Config.ActorTag);
			GameObject val11 = CreatePill(val4.transform, "NameBar", 340f, 58f, NameBgColor);
			((Behaviour)val11.GetComponent<Image>()).enabled = false;
			AddArt(val11.transform, BaseSprite, new Color(1f, 1f, 1f, PlateAlpha));
			karmaplate.NameBarImage = AddArt(val11.transform, AccentSprite, val7);
			MenuGlow.AttachNameplate(val11.transform);
			VerticalLayoutGroup val12 = val11.AddComponent<VerticalLayoutGroup>();
			((LayoutGroup)val12).childAlignment = (TextAnchor)4;
			((HorizontalOrVerticalLayoutGroup)val12).spacing = 1f;
			((HorizontalOrVerticalLayoutGroup)val12).childControlHeight = false;
			((HorizontalOrVerticalLayoutGroup)val12).childForceExpandHeight = false;
			((HorizontalOrVerticalLayoutGroup)val12).childControlWidth = false;
			((HorizontalOrVerticalLayoutGroup)val12).childForceExpandWidth = false;
			((LayoutGroup)val12).padding = new RectOffset(16, 16, 4, 4);
			ContentSizeFitter val13 = val11.AddComponent<ContentSizeFitter>();
			val13.horizontalFit = (FitMode)2;
			val13.verticalFit = (FitMode)0;
			karmaplate.NameText = AddNameText(val11.transform, text, val);
			karmaplate.ShownName = text;
			BorrowVrcName(karmaplate, val);
			RaiseChatBubble(karmaplate, plate);
			karmaplate.PingFramesTag = AddInlineTag(val11.transform, "PingFrames", "<color=#00cc00>Online</color>", 13f, DotSprite, new Color(0f, 0.8f, 0f, 1f));
			try
			{
				short ping = vrcPlayer.GetPing();
				int frames = vrcPlayer.GetFrames();
				if (ping > 0 || frames > 0)
				{
					karmaplate.PingFramesTag.SetText("[P]: " + vrcPlayer.GetPingColored() + " | [F]: " + vrcPlayer.GetFramesColored());
				}
			}
			catch
			{
			}
			karmaplate.PingFramesTag.GameObject.SetActive(Config.PingFramesTag);
			karmaplate.AvatarReleaseTag = AddWarningTag(val4.transform, "AvatarRelease", "", null);
			karmaplate.BlockedTag = AddWarningTag(val4.transform, "Blocked", "<color=#fc033d>Blocked</color>", Color32.op_Implicit(new Color32((byte)252, (byte)3, (byte)61, byte.MaxValue)));
			karmaplate.MutedTag = AddWarningTag(val4.transform, "Muted", "<color=#0047fc>Muted</color>", Color32.op_Implicit(new Color32((byte)0, (byte)71, (byte)252, byte.MaxValue)));
			karmaplate.LaggingTag = AddWarningTag(val4.transform, "Lagging", "<color=#ff8000>Lagging</color>", Color32.op_Implicit(new Color32(byte.MaxValue, (byte)128, (byte)0, byte.MaxValue)));
			karmaplate.CrashedTag = AddWarningTag(val4.transform, "Crashed", "<color=#ff0000>Crashed</color>", Color32.op_Implicit(new Color32(byte.MaxValue, (byte)0, (byte)0, byte.MaxValue)));
			NameplateSpeaking.Attach(val4.transform, plate, vrcPlayer);
			Restyle(karmaplate);
			karmaplate.Timer = Stopwatch.StartNew();
			AllNameplates.Add(karmaplate);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Nameplates.Build: " + ex.Message);
		}
	}

	private static void Styled(TextMeshProUGUI tmp)
	{
		if ((Object)(object)_template == (Object)null)
		{
			return;
		}
		try
		{
			if ((Object)(object)((TMP_Text)_template).font != (Object)null)
			{
				((TMP_Text)tmp).font = ((TMP_Text)_template).font;
			}
			if ((Object)(object)((TMP_Text)_template).fontSharedMaterial != (Object)null)
			{
				((TMP_Text)tmp).fontSharedMaterial = ((TMP_Text)_template).fontSharedMaterial;
			}
		}
		catch
		{
		}
	}

	private static GameObject CreatePill(Transform parent, string name, float width, float height, Color bgColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.AddComponent<RectTransform>().sizeDelta = new Vector2(width, height);
		Image val2 = val.AddComponent<Image>();
		val2.sprite = PillSprite;
		val2.type = (Type)1;
		((Graphic)val2).color = bgColor;
		return val;
	}

	private static GameObject IconRow(Transform parent, string name, string text, float fontSize, Sprite icon, Color iconColor, float iconSize, out Image iconImage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.AddComponent<RectTransform>().sizeDelta = new Vector2(0f, fontSize + 12f);
		HorizontalLayoutGroup val2 = val.AddComponent<HorizontalLayoutGroup>();
		((LayoutGroup)val2).childAlignment = (TextAnchor)4;
		((HorizontalOrVerticalLayoutGroup)val2).spacing = 5f;
		((HorizontalOrVerticalLayoutGroup)val2).childControlWidth = true;
		((HorizontalOrVerticalLayoutGroup)val2).childControlHeight = false;
		((HorizontalOrVerticalLayoutGroup)val2).childForceExpandWidth = false;
		((HorizontalOrVerticalLayoutGroup)val2).childForceExpandHeight = false;
		ContentSizeFitter val3 = val.AddComponent<ContentSizeFitter>();
		val3.horizontalFit = (FitMode)2;
		val3.verticalFit = (FitMode)0;
		iconImage = null;
		if ((Object)(object)icon != (Object)null)
		{
			GameObject val4 = new GameObject("Icon");
			val4.transform.SetParent(val.transform, false);
			val4.AddComponent<RectTransform>().sizeDelta = new Vector2(iconSize, iconSize);
			LayoutElement val5 = val4.AddComponent<LayoutElement>();
			float minWidth = (val5.preferredWidth = iconSize);
			val5.minWidth = minWidth;
			val5.flexibleWidth = 0f;
			iconImage = val4.AddComponent<Image>();
			iconImage.sprite = icon;
			iconImage.type = (Type)0;
			iconImage.preserveAspect = true;
			((Graphic)iconImage).color = iconColor;
			((Graphic)iconImage).raycastTarget = false;
		}
		GameObject val6 = new GameObject("Text");
		val6.transform.SetParent(val.transform, false);
		val6.AddComponent<RectTransform>().sizeDelta = new Vector2(0f, fontSize + 12f);
		TextMeshProUGUI val7 = val6.AddComponent<TextMeshProUGUI>();
		Styled(val7);
		((TMP_Text)val7).text = text;
		((TMP_Text)val7).richText = true;
		((TMP_Text)val7).enableAutoSizing = false;
		((TMP_Text)val7).fontSize = fontSize;
		((TMP_Text)val7).alignment = (TextAlignmentOptions)514;
		((TMP_Text)val7).overflowMode = (TextOverflowModes)0;
		((Graphic)val7).color = Color.white;
		((TMP_Text)val7).enableWordWrapping = false;
		((Graphic)val7).raycastTarget = false;
		return val;
	}

	private static Types.Tag AddInlineTag(Transform parent, string name, string text, float fontSize, Sprite icon = null, Color iconColor = default(Color), float iconSize = 11f)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Types.Tag tag = new Types.Tag
		{
			Name = name
		};
		tag.GameObject = IconRow(parent, name, text, fontSize, icon, iconColor, iconSize, out tag.Icon);
		tag.GameObject.SetActive(false);
		return tag;
	}

	private static Types.Tag AddWarningTag(Transform parent, string name, string text, Color? dot)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		Types.Tag tag = new Types.Tag
		{
			Name = name
		};
		tag.GameObject = new GameObject(name);
		tag.GameObject.transform.SetParent(parent, false);
		tag.GameObject.AddComponent<RectTransform>().sizeDelta = new Vector2(200f, 26f);
		Image val = tag.GameObject.AddComponent<Image>();
		val.sprite = PillSprite;
		val.type = (Type)1;
		((Graphic)val).color = (Color)(dot.HasValue ? new Color(dot.Value.r, dot.Value.g, dot.Value.b, WarnAlpha) : WarnBgColor);
		HorizontalLayoutGroup val2 = tag.GameObject.AddComponent<HorizontalLayoutGroup>();
		((LayoutGroup)val2).childAlignment = (TextAnchor)4;
		((HorizontalOrVerticalLayoutGroup)val2).childControlWidth = false;
		((HorizontalOrVerticalLayoutGroup)val2).childControlHeight = false;
		((HorizontalOrVerticalLayoutGroup)val2).childForceExpandWidth = false;
		((HorizontalOrVerticalLayoutGroup)val2).childForceExpandHeight = false;
		IconRow(tag.GameObject.transform, "Row", text, 14f, dot.HasValue ? DotSprite : null, dot ?? Color.white, 11f, out tag.Icon);
		tag.GameObject.SetActive(false);
		return tag;
	}

	private static TextMeshProUGUI AddNameText(Transform parent, string displayName, Transform fragment)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("DisplayName");
		val.transform.SetParent(parent, false);
		val.AddComponent<RectTransform>().sizeDelta = new Vector2(320f, 30f);
		NameplateTextMeshProUGUI val2 = null;
		NameplateMaterialManager val3 = null;
		try
		{
			Transform val4 = (((Object)(object)fragment != (Object)null) ? fragment.Find("Content/Rows/TopRow/Name") : null);
			val2 = (((Object)(object)val4 != (Object)null) ? ((Component)val4).GetComponent<NameplateTextMeshProUGUI>() : null);
			val3 = (((Object)(object)val2 != (Object)null) ? val2.field_Public_NameplateMaterialManager_0 : null);
		}
		catch
		{
		}
		TextMeshProUGUI val5 = null;
		if ((Object)(object)val3 != (Object)null && !_managerPathBroken)
		{
			try
			{
				val.SetActive(false);
				NameplateTextMeshProUGUI val6 = val.AddComponent<NameplateTextMeshProUGUI>();
				val6.field_Public_NameplateMaterialManager_0 = val3;
				try
				{
					if ((Object)(object)((TMP_Text)val2).font != (Object)null)
					{
						((TMP_Text)val6).font = ((TMP_Text)val2).font;
					}
				}
				catch
				{
				}
				val.SetActive(true);
				Register(val3, val6);
				val5 = (TextMeshProUGUI)(object)val6;
			}
			catch (Exception ex)
			{
				_managerPathBroken = true;
				MelonLogger.Msg("[Karma] nameplate name: manager path unavailable on this build, using the borrowed name (" + ex.Message + ")");
				val5 = null;
			}
		}
		if ((Object)(object)val5 == (Object)null)
		{
			if (!val.activeSelf)
			{
				val.SetActive(true);
			}
			try
			{
				val5 = val.GetComponent<TextMeshProUGUI>();
			}
			catch
			{
			}
			if ((Object)(object)val5 == (Object)null)
			{
				val5 = val.AddComponent<TextMeshProUGUI>();
			}
		}
		Styled(val5);
		((TMP_Text)val5).text = displayName;
		((TMP_Text)val5).richText = true;
		((TMP_Text)val5).enableAutoSizing = false;
		((TMP_Text)val5).fontSize = 22f;
		((TMP_Text)val5).alignment = (TextAlignmentOptions)514;
		((TMP_Text)val5).overflowMode = (TextOverflowModes)1;
		((Graphic)val5).color = Color.white;
		((TMP_Text)val5).fontStyle = (FontStyles)1;
		((TMP_Text)val5).enableWordWrapping = false;
		return val5;
	}

	private static void BorrowVrcName(Types.Karmaplate kp, Transform fragment)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected I4, but got Unknown
		try
		{
			Transform val = (((Object)(object)fragment != (Object)null) ? fragment.Find("Content/Rows/TopRow/Name") : null);
			TextMeshProUGUI val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<TextMeshProUGUI>() : null);
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)kp.NameText == (Object)null))
			{
				kp.VrcName = val;
				kp.VrcNameParent = val.parent;
				kp.VrcNameIndex = val.GetSiblingIndex();
				kp.VrcNameScale = val.localScale;
				RectTransform component = ((Component)val).GetComponent<RectTransform>();
				kp.VrcNameAnchorMin = component.anchorMin;
				kp.VrcNameAnchorMax = component.anchorMax;
				kp.VrcNamePivot = component.pivot;
				kp.VrcNamePos = component.anchoredPosition;
				kp.VrcNameSize = component.sizeDelta;
				Transform transform = ((TMP_Text)kp.NameText).transform;
				val.SetParent(transform, false);
				(((Component)val).GetComponent<LayoutElement>() ?? ((Component)val).gameObject.AddComponent<LayoutElement>()).ignoreLayout = true;
				Vector2 val3 = (component.pivot = new Vector2(0.5f, 0.5f));
				Vector2 anchorMin = (component.anchorMax = val3);
				component.anchorMin = anchorMin;
				component.anchoredPosition = Vector2.zero;
				float num = ((((TMP_Text)val2).fontSize > 1f) ? ((TMP_Text)val2).fontSize : 60f);
				val.localScale = Vector3.one * (22f / num);
				((TMP_Text)kp.NameText).text = "";
				kp.VrcNameAlignment = (int)((TMP_Text)val2).alignment;
				((TMP_Text)val2).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val2).enableWordWrapping = false;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] nameplate name: " + ex.Message);
			kp.VrcName = null;
		}
	}

	private static void RaiseChatBubble(Types.Karmaplate kp, Transform plate)
	{
		try
		{
			object obj = ((Component)plate).GetComponentInChildren<PlayerNameplate>(true);
			if (obj == null)
			{
				Transform parent = plate.parent;
				obj = ((parent != null) ? ((Component)parent).GetComponentInChildren<PlayerNameplate>(true) : null);
			}
			PlayerNameplate val = (PlayerNameplate)obj;
			if (!((Object)(object)val == (Object)null) && !((Object)(object)kp.TagsKeeper == (Object)null))
			{
				kp.Nameplate = val;
				kp.BubbleRect = val.NameplateRectForChatBubble;
				val.NameplateRectForChatBubble = kp.TagsKeeper.GetComponent<RectTransform>();
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] nameplate chat bubble: " + ex.Message);
		}
	}

	private static void RestoreChatBubble(Types.Karmaplate kp)
	{
		try
		{
			if ((Object)(object)kp?.Nameplate != (Object)null && (Object)(object)kp.BubbleRect != (Object)null)
			{
				kp.Nameplate.NameplateRectForChatBubble = kp.BubbleRect;
			}
		}
		catch
		{
		}
		if ((Object)(object)kp != (Object)null)
		{
			kp.Nameplate = null;
			kp.BubbleRect = null;
		}
	}

	private static void CenterVrcName(Types.Karmaplate kp)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_ = ((Component)kp.VrcName).gameObject;
			TextMeshProUGUI component = ((Component)kp.VrcName).GetComponent<TextMeshProUGUI>();
			RectTransform component2 = ((Component)kp.VrcName).GetComponent<RectTransform>();
			if (!((Object)(object)component == (Object)null) && !((Object)(object)component2 == (Object)null))
			{
				if ((int)((TMP_Text)component).alignment != 514)
				{
					((TMP_Text)component).alignment = (TextAlignmentOptions)514;
				}
				float preferredWidth = ((TMP_Text)component).preferredWidth;
				if (preferredWidth > 1f && Mathf.Abs(component2.sizeDelta.x - preferredWidth) > 0.5f)
				{
					component2.sizeDelta = new Vector2(preferredWidth, component2.sizeDelta.y);
				}
				if (component2.anchoredPosition != Vector2.zero)
				{
					component2.anchoredPosition = Vector2.zero;
				}
			}
		}
		catch
		{
			kp.VrcName = null;
		}
	}

	private static void RestoreVrcName(Types.Karmaplate kp)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		RestoreChatBubble(kp);
		if ((Object)(object)kp == (Object)null || (Object)(object)kp.VrcName == (Object)null)
		{
			return;
		}
		try
		{
			if ((Object)(object)kp.VrcNameParent != (Object)null)
			{
				kp.VrcName.SetParent(kp.VrcNameParent, false);
				kp.VrcName.SetSiblingIndex(kp.VrcNameIndex);
			}
			kp.VrcName.localScale = kp.VrcNameScale;
			TextMeshProUGUI component = ((Component)kp.VrcName).GetComponent<TextMeshProUGUI>();
			if ((Object)(object)component != (Object)null)
			{
				((TMP_Text)component).alignment = (TextAlignmentOptions)kp.VrcNameAlignment;
			}
			RectTransform component2 = ((Component)kp.VrcName).GetComponent<RectTransform>();
			component2.anchorMin = kp.VrcNameAnchorMin;
			component2.anchorMax = kp.VrcNameAnchorMax;
			component2.pivot = kp.VrcNamePivot;
			component2.anchoredPosition = kp.VrcNamePos;
			component2.sizeDelta = kp.VrcNameSize;
			LayoutElement component3 = ((Component)kp.VrcName).GetComponent<LayoutElement>();
			if ((Object)(object)component3 != (Object)null)
			{
				component3.ignoreLayout = false;
			}
		}
		catch
		{
		}
		kp.VrcName = null;
	}

	private static Transform FindDeep(Transform root, string name)
	{
		if ((Object)(object)root == (Object)null)
		{
			return null;
		}
		foreach (Transform componentsInChild in ((Component)root).GetComponentsInChildren<Transform>(true))
		{
			if (((Object)componentsInChild).name == name && (Object)(object)((Component)componentsInChild).GetComponent<TextMeshProUGUI>() != (Object)null)
			{
				return componentsInChild;
			}
		}
		return null;
	}

	private static string CurrentName(Types.Karmaplate kp, VRCPlayerApi api)
	{
		string text = null;
		try
		{
			Transform val = (((Object)(object)kp.Fragment != (Object)null) ? kp.Fragment.Find("Content/Rows/TopRow/Name") : null);
			TextMeshProUGUI val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<TextMeshProUGUI>() : null);
			if ((Object)(object)val2 != (Object)null)
			{
				text = ((TMP_Text)val2).text;
			}
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			try
			{
				text = api.displayName;
			}
			catch
			{
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return null;
	}

	private static Sprite MakeStar(int size)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] array = new Vector2[10];
		float num = (float)size / 2f;
		float num2 = (float)size * 0.48f;
		float num3 = num2 * 0.42f;
		for (int i = 0; i < 10; i++)
		{
			float num4 = (float)Math.PI / 2f + (float)i * (float)Math.PI / 5f;
			float num5 = ((i % 2 == 0) ? num2 : num3);
			array[i] = new Vector2(num + num5 * Mathf.Cos(num4), num + num5 * Mathf.Sin(num4) - (float)size * 0.03f);
		}
		Texture2D val = new Texture2D(size, size, (TextureFormat)4, false);
		for (int j = 0; j < size; j++)
		{
			for (int k = 0; k < size; k++)
			{
				int num6 = 0;
				for (int l = 0; l < 4; l++)
				{
					for (int m = 0; m < 4; m++)
					{
						if (Inside(array, new Vector2((float)k + ((float)m + 0.5f) / 4f, (float)j + ((float)l + 0.5f) / 4f)))
						{
							num6++;
						}
					}
				}
				val.SetPixel(k, j, new Color(1f, 1f, 1f, (float)num6 / 16f));
			}
		}
		val.Apply();
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)size, (float)size), new Vector2(0.5f, 0.5f), 100f);
		((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
		return val2;
	}

	private static bool Inside(Vector2[] poly, Vector2 p)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int num = 0;
		int num2 = poly.Length - 1;
		while (num < poly.Length)
		{
			if (poly[num].y > p.y != poly[num2].y > p.y && p.x < (poly[num2].x - poly[num].x) * (p.y - poly[num].y) / (poly[num2].y - poly[num].y) + poly[num].x)
			{
				flag = !flag;
			}
			num2 = num++;
		}
		return flag;
	}

	private static Sprite MakeRoundedRect(int w, int h, int r, Color32 col)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(w, h, (TextureFormat)4, false);
		Color32 val2 = new Color32((byte)0, (byte)0, (byte)0, (byte)0);
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				bool flag = true;
				if (j < r && i < r)
				{
					flag = (j - r) * (j - r) + (i - r) * (i - r) <= r * r;
				}
				else if (j >= w - r && i < r)
				{
					flag = (j - (w - r - 1)) * (j - (w - r - 1)) + (i - r) * (i - r) <= r * r;
				}
				else if (j < r && i >= h - r)
				{
					flag = (j - r) * (j - r) + (i - (h - r - 1)) * (i - (h - r - 1)) <= r * r;
				}
				else if (j >= w - r && i >= h - r)
				{
					flag = (j - (w - r - 1)) * (j - (w - r - 1)) + (i - (h - r - 1)) * (i - (h - r - 1)) <= r * r;
				}
				val.SetPixel(j, i, Color32.op_Implicit(flag ? col : val2));
			}
		}
		val.Apply();
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		float num = r;
		Sprite val3 = Sprite.Create(val, new Rect(0f, 0f, (float)w, (float)h), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(num, num, num, num));
		((Object)val3).hideFlags = (HideFlags)(((Object)val3).hideFlags | 0x20);
		return val3;
	}

	static Nameplates()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
	}
}
