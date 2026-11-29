using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using Karma.ButtonAPI;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Api;

public class WingMenu : UiElement
{
	private static readonly List<WingMenu> All = new List<WingMenu>();

	private readonly bool _left;

	private readonly Transform _container;

	private WingMenu _parent;

	private static float _nextTick;

	internal static Transform Inner(bool left)
	{
		APIBase.IsReady();
		return APIBase.QuickMenu.transform.Find("CanvasGroup/Container/Window/" + (left ? "Wing_Left" : "Wing_Right") + "/Container/InnerContainer");
	}

	private static GameObject CloneInactive(bool left, string title)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Transform val = Inner(left);
		GameObject val2 = new GameObject("[Karma] WingHolder");
		val2.SetActive(false);
		val2.transform.SetParent(val, false);
		GameObject val3 = Object.Instantiate<GameObject>(((Component)val.Find("WingMenu")).gameObject, val2.transform);
		((Object)val3).name = UiElement.SanitizeName("Karma_" + title);
		foreach (MonoBehaviour component in val3.GetComponents<MonoBehaviour>())
		{
			if (!((Object)(object)component == (Object)null) && !((Object)(object)((Il2CppObjectBase)component).TryCast<Canvas>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component).TryCast<CanvasGroup>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component).TryCast<GraphicRaycaster>() != (Object)null))
			{
				Object.DestroyImmediate((Object)(object)component);
			}
		}
		val3.SetActive(false);
		val3.transform.SetParent(val, false);
		Object.Destroy((Object)(object)val2);
		return val3;
	}

	public WingMenu(string title, bool leftWing = true)
		: base(CloneInactive(leftWing, title))
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		_left = leftWing;
		Transform val = ((Transform)RectTransform).Find("WngHeader_H1");
		if ((Object)(object)val != (Object)null)
		{
			Transform val2 = val.Find("LeftItemContainer/Text_Title");
			TextMeshProUGUI val3 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<TextMeshProUGUI>() : null);
			if ((Object)(object)val3 != (Object)null)
			{
				((TMP_Text)val3).text = title;
				((TMP_Text)val3).richText = true;
			}
			Transform val4 = val.Find("LeftItemContainer/Button_Back");
			if ((Object)(object)val4 != (Object)null)
			{
				((Component)val4).gameObject.SetActive(true);
				for (int i = 0; i < val4.childCount; i++)
				{
					((Component)val4.GetChild(i)).gameObject.SetActive(true);
				}
				Button component = ((Component)val4).GetComponent<Button>();
				if ((Object)(object)component != (Object)null)
				{
					component.onClick = new ButtonClickedEvent();
					((UnityEvent)component.onClick).AddListener(UnityAction.op_Implicit((Action)Back));
				}
			}
		}
		_container = ((Transform)RectTransform).Find("ScrollRect/Viewport/VerticalLayoutGroup");
		for (int num = _container.childCount - 1; num >= 0; num--)
		{
			Object.Destroy((Object)(object)((Component)_container.GetChild(num)).gameObject);
		}
		All.Add(this);
	}

	public void Open()
	{
		try
		{
			Transform val = Inner(_left);
			for (int i = 0; i < val.childCount; i++)
			{
				Transform child = val.GetChild(i);
				if (!(((Object)child).name == "Background") && !((Object)child).name.StartsWith("[Karma]") && !((Object)(object)child == (Object)(object)RectTransform) && ((Component)child).gameObject.activeSelf)
				{
					((Component)child).gameObject.SetActive(false);
				}
			}
			GameObject.SetActive(true);
			GameObject.transform.SetAsLastSibling();
			Show(GameObject);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] wing open failed: " + ex.Message);
		}
	}

	private static void Show(GameObject page)
	{
		Canvas component = page.GetComponent<Canvas>();
		if ((Object)(object)component != (Object)null)
		{
			((Behaviour)component).enabled = true;
		}
		CanvasGroup component2 = page.GetComponent<CanvasGroup>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.alpha = 1f;
			component2.interactable = true;
			component2.blocksRaycasts = true;
		}
		GraphicRaycaster component3 = page.GetComponent<GraphicRaycaster>();
		if ((Object)(object)component3 != (Object)null)
		{
			((Behaviour)component3).enabled = true;
		}
		Transform val = page.transform.Find("ScrollRect");
		Transform val2 = (((Object)(object)val != (Object)null) ? val.Find("Viewport") : null);
		if ((Object)(object)val2 != (Object)null)
		{
			VRCRectMask2D component4 = ((Component)val2).GetComponent<VRCRectMask2D>();
			if ((Object)(object)component4 != (Object)null)
			{
				((Behaviour)component4).enabled = true;
				component4.Method_Public_set_Void_Boolean_0(true);
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			VRCScrollRect component5 = ((Component)val).GetComponent<VRCScrollRect>();
			if ((Object)(object)component5 != (Object)null)
			{
				((Behaviour)component5).enabled = true;
				component5.field_Public_Boolean_0 = true;
			}
		}
	}

	private void Back()
	{
		GameObject.SetActive(false);
		if (_parent != null)
		{
			_parent.Open();
			return;
		}
		Transform val = Inner(_left).Find("WingMenu");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(true);
			Show(((Component)val).gameObject);
		}
	}

	public static void Tick()
	{
		if (All.Count == 0 || Time.unscaledTime < _nextTick)
		{
			return;
		}
		_nextTick = Time.unscaledTime + 0.1f;
		for (int i = 0; i < 2; i++)
		{
			bool flag = i == 0;
			WingMenu wingMenu = null;
			foreach (WingMenu item in All)
			{
				if (item._left == flag && (Object)(object)item.GameObject != (Object)null && item.GameObject.activeSelf)
				{
					wingMenu = item;
					break;
				}
			}
			if (wingMenu == null)
			{
				continue;
			}
			Transform val = Inner(flag);
			for (int j = 0; j < val.childCount; j++)
			{
				Transform child = val.GetChild(j);
				if (!(((Object)child).name == "Background") && !((Object)child).name.StartsWith("Karma_") && !((Object)child).name.StartsWith("[Karma]") && ((Component)child).gameObject.activeSelf)
				{
					wingMenu.GameObject.SetActive(false);
					break;
				}
			}
		}
	}

	public WingButton AddButton(string text, string tooltip, Action onClick, Sprite icon = null, bool arrow = true, bool background = true, bool separator = false)
	{
		return new WingButton(_container, text, tooltip, onClick, icon, arrow, background, separator);
	}

	public WingMenu AddSubMenu(string text, string tooltip, Sprite icon = null, Action onClick = null)
	{
		WingMenu menu = new WingMenu(text, _left);
		menu._parent = this;
		AddButton(text, tooltip, () =>
		{
			menu.Open();
			if (onClick != null)
			{
				onClick();
			}
		}, icon);
		return menu;
	}
}
