using System;
using Il2Cpp;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Buttons;

public class VRCButton : ExtentedControl
{
	public VRCButton(Transform menu, string text, string tooltip, Action<VRCButton> listener, bool Half = false, bool SubMenuIcon = false, Sprite Icon = null, HalfType Type = HalfType.Normal, bool IsGroup = false)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		if ((Object)(object)Icon == (Object)null)
		{
			Icon = APIBase.DefaultButtonSprite;
		}
		((Object)(transform = Object.Instantiate<Transform>(APIBase.Button, menu))).name = "Button_" + text;
		gameObject = ((Component)transform).gameObject;
		gameObject.SetActive(true);
		TMProCompnt = ((Component)transform).GetComponentInChildren<TextMeshProUGUI>();
		if ((Object)(object)TMProCompnt == (Object)null)
		{
			throw new NullReferenceException("Unable to grab Text Object");
		}
		((TMP_Text)TMProCompnt).text = text;
		((TMP_Text)TMProCompnt).richText = true;
		Text = text;
		ButtonCompnt = ((Component)transform).GetComponent<Button>();
		if ((Object)(object)ButtonCompnt == (Object)null)
		{
			throw new NullReferenceException("Unable to grab Button Componet");
		}
		ButtonCompnt.onClick = new ButtonClickedEvent();
		if (listener != null)
		{
			SetAction(listener);
		}
		else
		{
			((Selectable)ButtonCompnt).interactable = false;
		}
		ImgCompnt = ((Component)((Component)transform).transform.Find("Icons/Icon")).GetComponent<Image>();
		MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component = ((Component)ImgCompnt).gameObject.GetComponent<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>();
		if ((Object)(object)component != (Object)null)
		{
			((Behaviour)component).enabled = false;
		}
		if (((Graphic)ImgCompnt).color == Color.black)
		{
			((Graphic)ImgCompnt).color = Color.white;
		}
		Object.Destroy((Object)(object)((Component)((Component)transform).transform.Find("Icons/Icon_Secondary")).gameObject);
		if ((Object)(object)Icon != (Object)null)
		{
			SetSprite(Icon);
		}
		else
		{
			((Component)((Component)transform).transform.Find("Icons/Icon")).gameObject.active = false;
			ResetTextPox();
		}
		ShowSubMenuIcon(SubMenuIcon);
		SetToolTip(tooltip);
		if (Half)
		{
			TurnHalf(Type, IsGroup);
		}
		inst = this;
	}

	public VRCButton(Transform menu, string text, string tooltip, Action click, bool Half = false, bool subMenuIcon = false, Sprite icon = null, HalfType Type = HalfType.Normal, bool IsGroup = false)
		: this(menu, text, tooltip, (VRCButton _) =>
		{
			click();
		}, Half, subMenuIcon, icon, Type, IsGroup)
	{
	}

	public VRCButton(ButtonGroupControl buttonGroup, string text, string tooltip, Action click, bool Half = false, bool subMenuIcon = false, Sprite icon = null, HalfType Type = HalfType.Normal, bool IsGroup = false)
		: this(buttonGroup, text, tooltip, (VRCButton _) =>
		{
			click();
		}, Half, subMenuIcon, icon, Type, IsGroup)
	{
	}

	public VRCButton(ButtonGroupControl buttonGroup, string text, string tooltip, Action<VRCButton> click, bool Half = false, bool subMenuIcon = false, Sprite icon = null, HalfType Type = HalfType.Normal, bool IsGroup = false)
		: this(buttonGroup.GroupContents.transform, text, tooltip, click, Half, subMenuIcon, icon, Type, IsGroup)
	{
		buttonGroup._buttons.Add(this);
	}
}
