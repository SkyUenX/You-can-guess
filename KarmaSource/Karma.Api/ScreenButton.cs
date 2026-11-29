using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Api;

internal class ScreenButton
{
	public enum Menu
	{
		VRCPlus,
		Worlds,
		Social,
		Avatar,
		Settings,
		Safety,
		UserInfo,
		WorldInfo
	}

	public Button Button;

	public GameObject GameObject;

	public Text ButtonText;

	public static ScreenButton Create(Menu menu, string text, float x, float y, Action onClick = null)
	{
		GameObject val = GameObject.Find("UserInterface/MenuContent/Screens");
		return menu switch
		{
			Menu.Worlds => new ScreenButton(val.transform.Find("Worlds"), text, x, y, onClick), 
			Menu.Social => new ScreenButton(val.transform.Find("Social"), text, x, y, onClick), 
			Menu.Settings => new ScreenButton(val.transform.Find("Settings"), text, x, y, onClick), 
			Menu.Safety => new ScreenButton(val.transform.Find("Settings_Safety"), text, x, y, onClick), 
			Menu.WorldInfo => new ScreenButton(val.transform.Find("WorldInfo"), text, x, y, onClick), 
			Menu.Avatar => new ScreenButton(val.transform.Find("Avatar"), text, x, y, onClick), 
			Menu.UserInfo => new ScreenButton(val.transform.Find("UserInfo"), text, x, y, onClick), 
			Menu.VRCPlus => new ScreenButton(val.transform.Find("VRC+"), text, x, y, onClick), 
			_ => null, 
		};
	}

	public ScreenButton(ScreenButtonGroup screenButtonGroup, string text, Action onClick = null)
		: this(screenButtonGroup.GameObject.transform, text, 0f, 0f, onClick)
	{
	}

	public ScreenButton(Transform parent, string text, float x, float y, Action onClick = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		GameObject = Object.Instantiate<GameObject>(GameObject.Find("UserInterface/MenuContent/Screens/UserInfo/Buttons/RightSideButtons/RightUpperButtonColumn/PlaylistsButton"), parent);
		Transform transform = GameObject.transform;
		transform.localPosition += new Vector3(x, 80f * y);
		Button = GameObject.GetComponentInChildren<Button>();
		ButtonText = GameObject.GetComponentInChildren<Text>();
		Button.onClick = new ButtonClickedEvent();
		ButtonText.text = text;
		if (onClick != null)
		{
			((UnityEvent)Button.onClick).AddListener(UnityAction.op_Implicit(onClick));
		}
	}

	public void SetAction(Action onClick)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		Button.onClick = new ButtonClickedEvent();
		((UnityEvent)Button.onClick).AddListener(UnityAction.op_Implicit(onClick));
	}

	public void SetText(string text)
	{
		ButtonText.text = text;
	}

	public void SetInteractable(bool interactable)
	{
		((Selectable)Button).interactable = interactable;
	}
}
