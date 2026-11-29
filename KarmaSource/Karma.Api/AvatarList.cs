using System;
using Il2Cpp;
using Il2CppSystem;
using Karma.Compat;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Api;

public class AvatarList
{
	public GameObject GameObject;

	public UiAvatarList UIAvatarList;

	public Button Button;

	public Text Title;

	public static AvatarList Create(string title, int siblingIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		AvatarList avatarList = new AvatarList();
		GameObject val = Object.Instantiate<GameObject>(GameObject.Find("UserInterface/MenuContent/Screens/Avatar/Vertical Scroll View/Viewport/Content/Legacy Avatar List"), GameObject.Find("UserInterface/MenuContent/Screens/Avatar/Vertical Scroll View/Viewport/Content/").transform);
		Transform val2 = val.transform.Find("Button");
		UiAvatarList component = val.GetComponent<UiAvatarList>();
		((Component)val2).GetComponentInChildren<Text>().text = "New List";
		component.field_Public_Category_0 = (Object)(Category)Object.op_Implicit(4);
		((MonoBehaviour)component).StopAllCoroutines();
		avatarList.GameObject = val;
		avatarList.GameObject.transform.SetSiblingIndex(siblingIndex);
		avatarList.UIAvatarList = avatarList.GameObject.GetComponent<UiAvatarList>();
		avatarList.Button = ((Component)avatarList.UIAvatarList).GetComponentInChildren<Button>();
		avatarList.Title = ((Component)avatarList.UIAvatarList).GetComponentInChildren<Text>();
		avatarList.Title.text = title;
		avatarList.UIAvatarList.hideWhenEmpty = true;
		avatarList.UIAvatarList.clearUnseenListOnCollapse = true;
		avatarList.UIAvatarList.field_Private_Dictionary_2_String_ApiAvatar_0.Clear();
		avatarList.GameObject.SetActive(true);
		return avatarList;
	}

	public void SetAction(Action onClick)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		Button.onClick = new ButtonClickedEvent();
		((UnityEvent)Button.onClick).AddListener(UnityAction.op_Implicit(onClick));
	}
}
