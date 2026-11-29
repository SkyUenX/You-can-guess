using System;
using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.ColorApi;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class MainMenuFavorites
{
	private const string ListPath = "Canvas_MainMenu(Clone)/Container/MMParent/HeaderOffset/Menu_MM_Avatars(Clone)/Panel_MM_DynamicSidePanel/Main/Panel_MM_Avatars/Panel_MM_ScrollRect/Viewport/VerticalLayoutGroup";

	private const string GridPath = "Cell_MM_AvatarListView/CellGrid_MM_3Column";

	private const string SectionName = "[Karma] Favorites";

	public static int Version;

	private static Transform _list;

	private static GameObject _section;

	private static GameObject _grid;

	private static TextMeshProUGUI _header;

	private static int _builtVersion = -1;

	private static bool _folded;

	private static readonly Dictionary<string, Texture2D> _thumbs = new Dictionary<string, Texture2D>();

	private static readonly HashSet<string> _fetching = new HashSet<string>();

	public static void Tick()
	{
		try
		{
			if ((Object)(object)_list == (Object)null)
			{
				Transform val = UserInterface();
				_list = (((Object)(object)val != (Object)null) ? val.Find("Canvas_MainMenu(Clone)/Container/MMParent/HeaderOffset/Menu_MM_Avatars(Clone)/Panel_MM_DynamicSidePanel/Main/Panel_MM_Avatars/Panel_MM_ScrollRect/Viewport/VerticalLayoutGroup") : null);
				if ((Object)(object)_list == (Object)null)
				{
					return;
				}
			}
			if (!((Component)_list).gameObject.activeInHierarchy)
			{
				return;
			}
			AvatarFavorites karmaFavorites = AvatarFavorites.KarmaFavorites;
			if (karmaFavorites == null)
			{
				return;
			}
			if ((Object)(object)_section == (Object)null)
			{
				_builtVersion = -1;
				if (!BuildSection())
				{
					return;
				}
			}
			if (_section.transform.GetSiblingIndex() != 0)
			{
				_section.transform.SetAsFirstSibling();
			}
			if (_builtVersion != Version)
			{
				Fill(karmaFavorites);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] main menu favorites: " + ex.Message);
			_section = null;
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

	private static Transform TemplateCell()
	{
		Transform val = _list.Find("Cell_MM_AvatarListView/CellGrid_MM_3Column");
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		for (int i = 0; i < val.childCount; i++)
		{
			Transform child = val.GetChild(i);
			if (((Object)child).name.StartsWith("Cell_MM_MarketplaceAvatar", StringComparison.Ordinal))
			{
				return child;
			}
		}
		return null;
	}

	private static bool BuildSection()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		Transform val = TemplateCell();
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		GridLayoutGroup component = ((Component)_list.Find("Cell_MM_AvatarListView/CellGrid_MM_3Column")).GetComponent<GridLayoutGroup>();
		Transform val2 = val.Find("Detail/AvatarAttributes/Text_AvatarName");
		TextMeshProUGUI val3 = ((val2 != null) ? ((Component)val2).GetComponent<TextMeshProUGUI>() : null);
		_section = new GameObject("[Karma] Favorites");
		_section.transform.SetParent(_list, false);
		_section.transform.SetAsFirstSibling();
		_section.AddComponent<RectTransform>();
		VerticalLayoutGroup val4 = _section.AddComponent<VerticalLayoutGroup>();
		((HorizontalOrVerticalLayoutGroup)val4).spacing = 12f;
		((HorizontalOrVerticalLayoutGroup)val4).childControlWidth = true;
		((HorizontalOrVerticalLayoutGroup)val4).childForceExpandWidth = true;
		((HorizontalOrVerticalLayoutGroup)val4).childControlHeight = true;
		((HorizontalOrVerticalLayoutGroup)val4).childForceExpandHeight = false;
		GameObject val5 = new GameObject("Header");
		val5.transform.SetParent(_section.transform, false);
		val5.AddComponent<RectTransform>();
		val5.AddComponent<LayoutElement>().preferredHeight = 64f;
		_header = val5.AddComponent<TextMeshProUGUI>();
		if ((Object)(object)val3 != (Object)null)
		{
			((TMP_Text)_header).font = ((TMP_Text)val3).font;
			((TMP_Text)_header).fontSharedMaterial = ((TMP_Text)val3).fontSharedMaterial;
		}
		((TMP_Text)_header).fontSize = 36f;
		((TMP_Text)_header).alignment = (TextAlignmentOptions)513;
		((Graphic)_header).color = GlowTheme.Current;
		((Graphic)_header).raycastTarget = true;
		Button val6 = val5.AddComponent<Button>();
		((Selectable)val6).targetGraphic = (Graphic)(object)_header;
		((UnityEvent)val6.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			_folded = !_folded;
			if ((Object)(object)_grid != (Object)null)
			{
				_grid.SetActive(!_folded);
			}
			UpdateHeader();
		})));
		_grid = new GameObject("Grid");
		_grid.transform.SetParent(_section.transform, false);
		_grid.AddComponent<RectTransform>();
		GridLayoutGroup val7 = _grid.AddComponent<GridLayoutGroup>();
		val7.cellSize = (Vector2)(((Object)(object)component != (Object)null) ? component.cellSize : new Vector2(288f, 297f));
		val7.spacing = (Vector2)(((Object)(object)component != (Object)null) ? component.spacing : new Vector2(20f, 20f));
		((LayoutGroup)val7).childAlignment = (TextAnchor)0;
		_grid.SetActive(!_folded);
		MelonLogger.Msg("[Karma] main menu favorites: added to the avatar page");
		return true;
	}

	private static void UpdateHeader()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_header == (Object)null))
		{
			int num = AvatarFavorites.KarmaFavorites?.Json.Count ?? 0;
			((TMP_Text)_header).text = (_folded ? "+  " : "-  ") + "Karma Favorites (" + num + ")";
			((Graphic)_header).color = GlowTheme.Current;
		}
	}

	private static void Fill(AvatarFavorites favs)
	{
		Transform val = TemplateCell();
		if ((Object)(object)val == (Object)null || (Object)(object)_grid == (Object)null)
		{
			return;
		}
		for (int num = _grid.transform.childCount - 1; num >= 0; num--)
		{
			Object.Destroy((Object)(object)((Component)_grid.transform.GetChild(num)).gameObject);
		}
		for (int num2 = favs.Json.Count - 1; num2 >= 0; num2--)
		{
			Types.AvatarJson avatarJson = favs.Json[num2];
			if (avatarJson != null && !string.IsNullOrEmpty(avatarJson.Id))
			{
				try
				{
					MakeCell(val, avatarJson);
				}
				catch (Exception ex)
				{
					MelonLogger.Warning("[Karma] main menu favorites: cell for " + avatarJson.Name + ": " + ex.Message);
				}
			}
		}
		_builtVersion = Version;
		UpdateHeader();
	}

	private static void MakeCell(Transform template, Types.AvatarJson fav)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		GameObject val = Object.Instantiate<GameObject>(((Component)template).gameObject, _grid.transform);
		((Object)val).name = "[Karma] " + fav.Id;
		val.SetActive(true);
		Strip(val);
		CanvasGroup component = val.GetComponent<CanvasGroup>();
		if ((Object)(object)component != (Object)null)
		{
			component.alpha = 1f;
			component.interactable = true;
			component.blocksRaycasts = true;
		}
		Text(val.transform, "Detail/AvatarAttributes/Text_AvatarName", string.IsNullOrEmpty(fav.Name) ? fav.Id : fav.Name);
		Text(val.transform, "Detail/AvatarAttributes/Text_AuthorName", "Karma favorite");
		Off(val.transform, "Detail/AvatarAttributes/Text_CreditPrice");
		Off(val.transform, "Detail/SelectedState");
		Off(val.transform, "Detail/Gradient/ContentWarningBanner");
		Off(val.transform, "Image_Mask/Cell_Avatar_Attribute_Row");
		Off(val.transform, "Image_Mask/Thumbnail_AvatarUnavailable");
		Transform val2 = val.transform.Find("Image_Mask/ContentImage");
		RawImage val3 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<RawImage>() : null);
		if ((Object)(object)val3 != (Object)null)
		{
			val3.texture = null;
			((Graphic)val3).color = new Color(1f, 1f, 1f, 1f);
			if (_thumbs.TryGetValue(fav.Id, out var value) && (Object)(object)value != (Object)null)
			{
				val3.texture = (Texture)(object)value;
			}
			else if (!string.IsNullOrEmpty(fav.ThumbnailImageUrl))
			{
				MelonCoroutines.Start(LoadThumb(fav.Id, fav.ThumbnailImageUrl));
			}
		}
		Graphic component2 = val.GetComponent<Graphic>();
		Button val4 = val.GetComponent<Button>() ?? val.AddComponent<Button>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.raycastTarget = true;
			((Selectable)val4).targetGraphic = component2;
		}
		Navigation navigation = ((Selectable)val4).navigation;
		navigation.mode = (Mode)0;
		((Selectable)val4).navigation = navigation;
		string id = fav.Id;
		val4.onClick = new ButtonClickedEvent();
		((UnityEvent)val4.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			AvatarExtensions.ChangeAvatar(id);
		})));
	}

	private static void Strip(GameObject cell)
	{
		foreach (MonoBehaviour componentsInChild in cell.GetComponentsInChildren<MonoBehaviour>(true))
		{
			if (!((Object)(object)componentsInChild == (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<Graphic>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<LayoutElement>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<LayoutGroup>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<ContentSizeFitter>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<AspectRatioFitter>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<Mask>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<RectMask2D>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)componentsInChild).TryCast<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>() != (Object)null))
			{
				Object.DestroyImmediate((Object)(object)componentsInChild);
			}
		}
	}

	private static void Text(Transform root, string path, string text)
	{
		Transform val = root.Find(path);
		TextMeshProUGUI val2 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<TextMeshProUGUI>() : null);
		if ((Object)(object)val2 != (Object)null)
		{
			((Component)val2).gameObject.SetActive(true);
			((TMP_Text)val2).text = text;
		}
	}

	private static void Off(Transform root, string path)
	{
		Transform val = root.Find(path);
		if ((Object)(object)val != (Object)null && ((Component)val).gameObject.activeSelf)
		{
			((Component)val).gameObject.SetActive(false);
		}
	}

	private static IEnumerator LoadThumb(string id, string url)
	{
		if (!_fetching.Add(id))
		{
			yield break;
		}
		UnityWebRequest req = UnityWebRequestTexture.GetTexture(url);
		try
		{
			string authToken = ApiCredentials.authToken;
			if (!string.IsNullOrEmpty(authToken))
			{
				req.SetRequestHeader("Cookie", "auth=" + authToken);
			}
		}
		catch
		{
		}
		yield return req.SendWebRequest();
		_fetching.Remove(id);
		if ((int)req.result != 1)
		{
			yield break;
		}
		Texture2D content = DownloadHandlerTexture.GetContent(req);
		if (!((Object)(object)content == (Object)null))
		{
			((Object)content).hideFlags = (HideFlags)(((Object)content).hideFlags | 0x20);
			_thumbs[id] = content;
			Transform val = (((Object)(object)_grid != (Object)null) ? _grid.transform.Find("[Karma] " + id) : null);
			object obj2;
			if (!((Object)(object)val != (Object)null))
			{
				obj2 = null;
			}
			else
			{
				Transform val2 = val.Find("Image_Mask/ContentImage");
				obj2 = ((val2 != null) ? ((Component)val2).GetComponent<RawImage>() : null);
			}
			RawImage val3 = (RawImage)obj2;
			if ((Object)(object)val3 != (Object)null)
			{
				val3.texture = (Texture)(object)content;
			}
		}
	}
}
