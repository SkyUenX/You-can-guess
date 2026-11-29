using System;
using Il2Cpp;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.ButtonAPI;

public class Tab : ExtentedControl
{
	private MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique element;

	public GameObject badgeGameObject { get; private set; }

	public TextMeshProUGUI badgeText { get; private set; }

	public Image tabIcon { get; private set; }

	public Button Button { get; private set; }

	public VRCPage Menu { get; private set; }

	public Tab(VRCPage menu, string tooltip, Sprite icon = null, Transform parent = null, bool openMenu = true)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got Unknown
		Tab _this = this;
		if (!APIBase.IsReady())
		{
			throw new Exception();
		}
		if ((Object)(object)parent == (Object)null)
		{
			parent = APIBase.Tab.parent;
		}
		Menu = menu;
		((Object)(gameObject = Object.Instantiate<GameObject>(((Component)APIBase.Tab).gameObject, parent))).name = menu.MenuName + "_Tab";
		(tabIcon = ((Component)gameObject.transform.Find("Icon")).GetComponent<Image>()).overrideSprite = icon;
		(element = gameObject.GetComponent<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>()).field_Private_Selectable_0 = (Selectable)(object)(Button = gameObject.GetComponent<Button>());
		Button button = Button;
		ButtonClickedEvent val2 = new ButtonClickedEvent();
		ButtonClickedEvent val3 = val2;
		button.onClick = val2;
		((UnityEvent)val3).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			_this.gameObject.GetComponent<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>().field_Private_Selectable_0 = (Selectable)(object)_this.Button;
			if (openMenu)
			{
				_this.Menu?.OpenMenu();
			}
			_this.onClickAction?.Invoke();
		})));
		badgeGameObject = ((Component)gameObject.transform.GetChild(0)).gameObject;
		badgeText = badgeGameObject.GetComponentInChildren<TextMeshProUGUI>();
		SetToolTip(tooltip);
		gameObject.active = true;
	}
}
