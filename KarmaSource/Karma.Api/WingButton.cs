using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Api;

public class WingButton : UiElement
{
	private static GameObject WingButtonPrefab => ((Component)WingMenu.Inner(left: true).Find("WingMenu/ScrollRect/Viewport/VerticalLayoutGroup/Button_Profile")).gameObject;

	private static Transform MainList(bool left)
	{
		return WingMenu.Inner(left).Find("WingMenu/ScrollRect/Viewport/VerticalLayoutGroup");
	}

	public WingButton(string text, string tooltip, Action onClick, Sprite icon = null, bool leftWing = true, bool arrow = true, bool background = true, bool separator = false, bool first = false)
		: this(MainList(leftWing), text, tooltip, onClick, icon, arrow, background, separator, first)
	{
	}

	public WingButton(Transform text, string tooltip, string onClick, Action icon, Sprite leftWing = null, bool arrow = true, bool background = true, bool separator = false, bool first = false)
		: this(text, tooltip, onClick, icon, leftWing, arrow, background, separator, first, 0)
	{
	}

	private WingButton(Transform parent, string label, string tooltip, Action onClick, Sprite icon, bool arrow, bool background, bool separator, bool first, int _ = 0)
		: base(WingButtonPrefab, parent, "Button_" + label)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		foreach (MonoBehaviour component2 in GameObject.GetComponents<MonoBehaviour>())
		{
			if (!((Object)(object)component2 == (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<Button>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<Graphic>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<LayoutGroup>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<LayoutElement>() != (Object)null) && !((Object)(object)((Il2CppObjectBase)component2).TryCast<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>() != (Object)null))
			{
				Object.DestroyImmediate((Object)(object)component2);
			}
		}
		Transform val = ((Transform)RectTransform).Find("Container");
		Toggle(val.Find("Background"), background);
		Toggle(val.Find("Icon_Arrow"), arrow);
		Toggle(((Transform)RectTransform).Find("Separator"), separator);
		Transform val2 = val.Find("Icon");
		Image val3 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<Image>() : null);
		if ((Object)(object)val3 != (Object)null)
		{
			if ((Object)(object)icon == (Object)null)
			{
				((Component)val3).gameObject.SetActive(false);
			}
			else
			{
				val3.sprite = icon;
				val3.overrideSprite = icon;
				((Graphic)val3).color = Color.white;
				((Component)val3).gameObject.SetActive(true);
			}
		}
		Transform val4 = val.Find("Text_QM_H3");
		TextMeshProUGUI val5 = (((Object)(object)val4 != (Object)null) ? ((Component)val4).GetComponent<TextMeshProUGUI>() : ((Component)val).GetComponentInChildren<TextMeshProUGUI>(true));
		if ((Object)(object)val5 != (Object)null)
		{
			((TMP_Text)val5).text = label;
			((TMP_Text)val5).richText = true;
		}
		Button component = GameObject.GetComponent<Button>();
		if ((Object)(object)component != (Object)null)
		{
			component.onClick = new ButtonClickedEvent();
			if (onClick != null)
			{
				((UnityEvent)component.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
				{
					MelonLogger.Msg("[Karma] wing: " + label);
					try
					{
						onClick();
					}
					catch (Exception value)
					{
						MelonLogger.Warning($"[Karma] wing '{label}' failed: {value}");
					}
				})));
			}
		}
		GameObject.SetActive(true);
		if (first)
		{
			GameObject.transform.SetAsFirstSibling();
		}
	}

	private static void Toggle(Transform t, bool on)
	{
		if ((Object)(object)t != (Object)null)
		{
			((Component)t).gameObject.SetActive(on);
		}
	}

	public static void Create(string text, string tooltip, Action onClick, Sprite sprite = null, WingSide side = WingSide.Both, bool arrow = true, bool background = true, bool separator = true, bool first = false)
	{
		if ((side & WingSide.Left) == WingSide.Left)
		{
			new WingButton(text, tooltip, onClick, sprite, leftWing: true, arrow, background, separator, first);
		}
		if ((side & WingSide.Right) == WingSide.Right)
		{
			new WingButton(text, tooltip, onClick, sprite, leftWing: false, arrow, background, separator, first);
		}
	}
}
